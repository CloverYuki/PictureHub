# PictureHub 采集与整理设计

## 文档目的

PictureHub 不应被设计成一个只服务于 Pixiv 的下载器，而应该是一套“面向多来源站点的图像采集与人工整理平台”，Pixiv 只是第一个接入源。

第一阶段要实现的核心能力包括：

- 从 Pixiv 导入图片及其元数据
- 支持按 Tag、画师 ID、作品 ID、排行榜发起导入
- 支持多个查询条件的组合，条件之间可配置为 `AND` 或 `OR`
- 将作品、作者、标签、图片资产规范化存储到本地
- 提供管理前端用于人工审核、修正、打标签、归类和归档
- 保持核心架构可扩展，后续新增其他站点时不需要重写整条采集链路

## 产品范围

### 第一阶段包含

- 管理员主动创建导入任务
- 异步抓取、下载与入库
- 原图抓取与保存
- 作品、作者、标签、图片的规范化存储
- 重复内容检测
- 人工整理后台
- 面向未来站点扩展的 Provider 抽象

### 第一阶段不包含

- 面向最终用户的公开浏览站点
- 推荐系统
- 自动语义打标
- 首个版本不落地分布式爬虫集群，但架构需要为此预留扩展空间
- 高级相似图检索

## 核心能力定义

管理员通过后台或接口创建导入任务。系统根据任务选择对应的来源 Provider，拉取远端作品和图片，优先获取并下载原图，保存规范化元数据，然后把导入结果送入“待整理队列”。

后续整理工作由管理前端中的人工审核流程完成。

这里的“元数据”主要指：

- 作品级信息，如标题、描述、来源链接、发布时间、页数、内容分级
- 作者级信息，如作者 ID、显示名、主页链接、头像链接
- 图片级信息，如原图地址、宽高、文件类型、页序号
- 标签级信息，如来源标签、人工标签、标签语言或别名
- 抓取上下文信息，如来源站点、抓取模式、排序方式、导入任务 ID、抓取时间
- 原始响应快照，如上游站点返回的原始 JSON，用于后续补字段或修复解析逻辑

对于导入条件，系统不应只支持“单一入口模式”，而应支持“条件组合”：

- `AND`：同时满足多个条件
- `OR`：满足任一条件即可

例如：

- Tag 为 `初音ミク` 且画师 ID 为某作者
- Tag 为 `VOCALOID` 或 `初音ミク`
- 排行榜结果中再附加标签过滤

说明：

- `作品 ID` 本质上更接近“直接定位单个作品”，它和其他条件组合时，更适合作为精确导入或导入后校验条件，而不是大范围检索条件

## 架构总览

建议最终拆分为以下项目：

- `PictureHub.Api`
  - ASP.NET Core Web API
  - 提供认证、后台接口、导入任务接口、整理接口
- `PictureHub.Worker`
  - 后台任务进程
  - 负责抓取、下载、重试、限流、缩略图生成
- `PictureHub.Domain`
  - 放实体、枚举、值对象、核心接口
- `PictureHub.Infrastructure`
  - 放 EF Core 持久化
  - 放文件存储
  - 放 `PixivProvider` 等具体站点实现
- `PictureHub.Admin`
  - 管理前端，用于导入管理和人工整理

这样可以把请求响应型 API 和长时间运行的采集任务拆开。

## 高层流程

1. 管理员创建导入任务。
2. API 校验请求并保存任务。
3. Worker 异步拉取待执行任务。
4. Worker 解析出对应的来源 Provider。
5. Provider 从远端站点抓取作品和元数据。
6. Worker 下载图片并生成缩略图。
7. 系统把数据规范化后写入本地存储。
8. 新导入作品被标记为 `Pending`，进入待整理状态。
9. 管理员在后台完成审核、打标、归档等操作。

## 来源 Provider 模型

每个站点都应该被视为一个独立 Provider，并隐藏在统一接口后面。

```csharp
public interface ISourceProvider
{
    string SourceKey { get; }

    bool Supports(CrawlMode mode);

    Task<CrawlPlan> BuildPlanAsync(CrawlRequest request, CancellationToken ct);

    Task<IReadOnlyList<RemoteWork>> FetchWorksAsync(
        CrawlCursor cursor,
        CancellationToken ct);

    Task<RemoteWorkDetail> FetchWorkDetailAsync(
        string remoteWorkId,
        CancellationToken ct);

    Task<Stream> DownloadImageAsync(
        RemoteImage image,
        CancellationToken ct);
}
```

Pixiv 第一阶段需要支持的抓取模式：

- `Tag`
- `Artist`
- `Artwork`
- `Ranking`

未来新增其他站点时，只要实现同一套 `ISourceProvider` 接口，就可以复用统一的入库、去重、整理流程。

同时，导入请求层不应被限制为只能传一个模式。推荐在模式之上增加统一的查询表达能力，例如：

- 基础入口模式：`Tag`、`Artist`、`Artwork`、`Ranking`
- 附加过滤条件：多个条件可 `AND` / `OR` 组合
- Provider 根据来源能力决定哪些组合是原生支持，哪些组合需要本地二次过滤

## 导入任务模型

每个导入任务都应该是明确、可追踪、可恢复的。

建议字段：

- `Id`
- `Source`
- `Mode`
- `LogicalOperator`
- `ParametersJson`
- `Status`
- `CreatedAtUtc`
- `StartedAtUtc`
- `CompletedAtUtc`
- `LastError`
- `TotalDiscovered`
- `TotalImported`
- `TotalFailed`

建议状态：

- `Pending`
- `Running`
- `Completed`
- `PartiallyCompleted`
- `Failed`
- `Cancelled`

建议支持的查询条件结构：

- `EntryMode`
- `Filters`
- `LogicalOperator`

建议示例：

```json
{
  "source": "pixiv",
  "entryMode": "tag",
  "logicalOperator": "AND",
  "filters": [
    { "field": "tag", "operator": "eq", "value": "hatsune_miku" },
    { "field": "artistId", "operator": "eq", "value": "123456" }
  ]
}
```

这样可以兼容：

- 以某一种入口方式开始抓取
- 在抓取前或抓取后叠加额外筛选条件
- 后续新增站点时复用相同的查询契约

## 数据模型

系统需要把“远端来源身份”和“本地整理身份”区分开。

### Source

表示上游来源站点，例如：

- `pixiv`
- 后续可能是 `danbooru`、`twitter` 或其他来源

### Artist

规范化后的作者记录。

建议字段：

- `Id`
- `Source`
- `ExternalArtistId`
- `DisplayName`
- `ProfileUrl`
- `AvatarUrl`
- `RawPayloadJson`

唯一键：

- `(Source, ExternalArtistId)`

### Work

规范化后的作品记录。

建议字段：

- `Id`
- `Source`
- `ExternalWorkId`
- `ArtistId`
- `Title`
- `Description`
- `SourceUrl`
- `PostedAtUtc`
- `PageCount`
- `ContentRating`
- `RawPayloadJson`

唯一键：

- `(Source, ExternalWorkId)`

### WorkImage

表示一个作品下的每一张图或每一页。

建议字段：

- `Id`
- `WorkId`
- `PageIndex`
- `Width`
- `Height`
- `MimeType`
- `OriginalImageUrl`
- `PreviewImageUrl`
- `OriginalUrl`
- `AssetId`

唯一键：

- `(WorkId, PageIndex)`

### Asset

表示已经存到本地的文件资产。

建议字段：

- `Id`
- `StoragePath`
- `ThumbnailPath`
- `Sha256`
- `FileSize`
- `Width`
- `Height`
- `MimeType`
- `Variant`

唯一键：

- `Sha256`

建议 `Variant` 至少区分：

- `Original`
- `Preview`
- `Thumbnail`

### Tag

表示规范化后的标签，可同时容纳来源原始标签和本地人工标签。

建议字段：

- `Id`
- `Name`
- `Type`

建议标签类型：

- `SourceRaw`
- `LocalCurated`

### WorkTag

作品和标签的关联表。

建议字段：

- `WorkId`
- `TagId`

### CurationEntry

记录人工整理状态。

建议字段：

- `Id`
- `WorkId`
- `Status`
- `ReviewedBy`
- `ReviewedAtUtc`
- `Notes`

建议状态：

- `Pending`
- `Approved`
- `Rejected`
- `Archived`

### Collection 与 CollectionItem

用于人工把作品整理到图集、专题、系列或其他集合中。

## 去重策略

去重至少要分两层。

### 业务去重

防止同一个来源作品被重复入库，依赖唯一键：

- `(Source, ExternalWorkId)`
- `(Source, ExternalArtistId)`

### 文件去重

防止同一张图片内容重复保存，依赖：

- `Sha256`

后续可扩展：

- 感知哈希 `pHash`，用于近似重复图检测

## 存储策略

第一阶段建议采用最简单稳定的方式：

- 元数据存关系型数据库
- 原图存本地磁盘
- 缩略图存本地磁盘

抓取目标应以原图为优先：

- 如果来源同时提供预览图和原图，系统默认抓取原图
- 如果当前请求上下文只能获取预览图，系统要记录“原图未成功获取”的状态，支持后续补抓
- 不应把预览图误认为最终归档资产

建议的文件路径格式：

- `/storage/{source}/{artistId}/{workId}/{pageIndex}.ext`

这种方式适合单机部署，后续再替换为对象存储也比较容易。

## 管理前端

管理前端是给运营或管理员使用的工具，不是公开图库。

第一阶段建议页面：

- 导入任务列表
- 新建导入任务
- 导入任务详情页，显示进度和错误
- 待整理作品网格页
- 作品详情页
- 作者详情页
- 集合管理页

第一阶段建议操作：

- 按 Tag 创建导入任务
- 按画师 ID 创建导入任务
- 按作品 ID 创建导入任务
- 按排行榜创建导入任务
- 重试失败任务
- 批准作品
- 拒绝作品
- 归档作品
- 编辑本地标签
- 加入集合
- 批量整理选中的作品

## API 设计

建议从一开始就使用带版本号的后台接口。

推荐前缀：

- `/api/v1`

建议接口：

- `POST /api/v1/import-jobs`
- `GET /api/v1/import-jobs`
- `GET /api/v1/import-jobs/{id}`
- `POST /api/v1/import-jobs/{id}/retry`
- `GET /api/v1/works`
- `GET /api/v1/works/{id}`
- `PATCH /api/v1/works/{id}/curation`
- `POST /api/v1/works/bulk-curation`
- `GET /api/v1/artists`
- `GET /api/v1/tags`
- `POST /api/v1/collections`
- `POST /api/v1/collections/{id}/items`

建议的新建导入任务请求体：

```json
{
  "source": "pixiv",
  "mode": "tag",
  "query": {
    "tag": "hatsune_miku",
    "pageLimit": 5
  }
}
```

其中 `query` 的结构可以随模式变化，但最外层请求结构应保持稳定。

示例：

- Tag 模式：`tag`、`sort`、`pageLimit`
- Artist 模式：`artistId`、`pageLimit`
- Artwork 模式：`artworkId`
- Ranking 模式：`rankingType`、`date`、`pageLimit`

如果要支持组合条件，接口也可以扩展为：

```json
{
  "source": "pixiv",
  "entryMode": "ranking",
  "logicalOperator": "AND",
  "filters": [
    { "field": "rankingType", "operator": "eq", "value": "daily" },
    { "field": "tag", "operator": "eq", "value": "landscape" }
  ]
}
```

## Worker 职责

所有长耗时、高失败率、需要恢复能力的工作，都应该由 Worker 负责，包括：

- 翻页抓取
- 限流
- 重试与退避
- 局部进度持久化
- 图片下载
- 原图补抓
- 缩略图生成
- 结构化日志
- 无法恢复错误的死信处理

这些工作不能放在 HTTP 请求生命周期内执行。

面对网络问题，Worker 必须具备韧性设计：

- 请求超时控制
- 指数退避重试
- 可区分临时失败和永久失败
- 分页断点续跑
- 单图失败不拖垮整任务
- 任务级别暂停、恢复、重试
- 对来源站点的限流与并发控制

## Pixiv 特有约束

Pixiv 是第一个接入源，但它的站点细节必须被隔离在 `PixivProvider` 及其配套服务中，而不是泄漏到整套系统里。

典型例子：

- 登录态或认证处理
- 会员能力或高级排序能力控制
- 请求头与远端 API 调用约定
- 排行榜抓取的特殊逻辑
- 多图作品处理
- 预览图与原图区分
- 内容分级标识
- 被删除或无权限访问作品的处理

系统的其他部分不应该知道这些 Provider 细节。

如果某些排序、筛选或原图访问依赖登录态或特定账号权限，系统设计上必须支持：

- Provider 绑定一个或多个来源账号
- 安全保存会话或凭据
- 记录账号当前状态，如可用、失效、限流中
- 根据账号能力决定可用抓取模式
- 当高级能力不可用时，返回“能力不足”或自动降级到基础模式

## 安全与运维约束

- 不要硬编码凭据
- Provider 相关凭据放到配置或密钥存储中
- 持久化敏感 Token 时要加密
- 所有后台输入都在 API 边界做校验
- 对导入接口做频率限制
- 记录错误日志时不要泄漏敏感信息
- 保存原始 Provider Payload 时不要把敏感数据一并落库

账号相关补充约束：

- 不把明文密码直接写入业务表
- 会话 Cookie、Refresh Token、访问令牌等都视为敏感信息
- 账号失效后要支持重新登录或重新绑定
- 如果后续支持多账号轮换，要记录每个账号的限流状态与最近错误

## 推荐实施阶段

### Phase 1

- 把当前单项目拆成 API、Worker、Domain、Infrastructure
- 引入数据库与 EF Core Migration
- 实现导入任务持久化
- 实现本地文件存储抽象

### Phase 2

- 优先实现 `PixivProvider` 的 `Artwork` 和 `Artist` 模式
- 持久化作品、作者、图片和文件资产
- 引入待整理状态

### Phase 3

- 增加 `Tag` 和 `Ranking` 模式
- 增加重试、断点续跑和进度追踪
- 增加原图补抓与失败重试机制

### Phase 4

- 构建管理前端
- 实现人工审核和批量整理

### Phase 5

- 增加重复项管理和集合管理
- 为新增来源站点做抽象收口
- 如果吞吐量需求上来，再演进为分布式 Worker 或爬虫集群

## 分布式扩展方向

分布式爬虫集群是可以做的，但不建议作为第一阶段落地目标。

如果后续需要分布式化，架构上要提前满足以下条件：

- 导入任务可被多个 Worker 安全抢占和消费
- 任务执行具备幂等性，重复执行不会造成脏数据
- 进度、锁、状态需要放在共享存储中，而不是进程内内存
- 图片存储要使用共享磁盘或对象存储
- 限流要以 Provider、账号、IP 或代理维度统一协调
- 日志、监控、失败告警需要集中化

建议演进路径：

1. 单机 API + 单 Worker
2. 单机 API + 多 Worker 进程
3. 多机 Worker + 共享数据库 + 共享存储
4. 再视需要引入队列系统、调度中心、代理池

## 未决问题

在进入详细实现前，仍需要明确以下问题：

- 第一阶段数据库是 SQLite 还是 PostgreSQL
- 生产环境图片资产存本地磁盘还是对象存储
- 后台认证是本地单管理员模式还是多账号模式
- 人工整理时哪些元数据允许编辑
- 来源原始标签是否要完整保留
- 是否需要 NSFW 或其他受限内容过滤
- 导入任务的限流策略要保守到什么程度
- 需要支持哪些依赖登录态或会员能力的来源功能
- 原图抓取失败后是否允许先入预览图，再异步补原图

## 建议下一步

把本文档作为基础设计文档，接下来继续细化为：

- 具体实体定义
- DTO 与 API 契约
- EF Core 表结构
- Worker 任务执行模型
- 管理前端的信息架构
