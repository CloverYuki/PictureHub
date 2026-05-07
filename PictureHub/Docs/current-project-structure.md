# 当前项目结构说明

## 文档目的

这份文档描述 `PictureHub` 仓库当前已经落地的实际结构，用来和设计文档对照，并作为后续继续演进时的现状基线。

当前项目已经不再是最初那个单一 ASP.NET Core 模板，而是搭好了第一版多项目骨架，但还没有接入数据库、Pixiv 抓取逻辑和管理前端。

## 仓库顶层结构

当前仓库顶层内容如下：

- `.vs/`
  - Visual Studio 本地缓存目录
- `.dotnet/`
  - 当前工作区内的本地 .NET CLI 缓存目录
- `PictureHub/`
  - 实际项目目录
- `NuGet.Config`
  - 当前仓库使用的本地 NuGet 配置
- `PictureHub.sln`
  - 标准 Visual Studio 解决方案文件
- `PictureHub.slnx`
  - XML 版解决方案文件

## 项目主目录结构

当前 `G:\PictureHub\PictureHub` 目录下主要有：

- `Docs/`
- `src/`
- `bin/`
- `obj/`
- `Controllers/`
- `Properties/`
- `PictureHub.csproj.user`

说明：

- `Docs/` 存放项目设计和结构文档
- `src/` 是当前真正承载代码的目录
- `bin/`、`obj/`、`Controllers/`、`Properties/`、`PictureHub.csproj.user` 是旧模板遗留，后续可以继续清理

## 当前源码结构

当前源码位于 `G:\PictureHub\PictureHub\src`，包含 4 个项目：

- `PictureHub.Api`
- `PictureHub.Domain`
- `PictureHub.Infrastructure`
- `PictureHub.Worker`

这 4 个项目都已经加入两个解决方案文件：

- [PictureHub.sln](G:\PictureHub\PictureHub.sln)
- [PictureHub.slnx](G:\PictureHub\PictureHub.slnx)

## 各项目职责

### `PictureHub.Api`

路径：

- [PictureHub.Api.csproj](G:\PictureHub\PictureHub\src\PictureHub.Api\PictureHub.Api.csproj)

当前职责：

- 作为 ASP.NET Core Web API 入口
- 注册控制器
- 暴露最小可用系统探针接口

当前关键文件：

- [Program.cs](G:\PictureHub\PictureHub\src\PictureHub.Api\Program.cs)
- [SystemController.cs](G:\PictureHub\PictureHub\src\PictureHub.Api\Controllers\SystemController.cs)
- [appsettings.json](G:\PictureHub\PictureHub\src\PictureHub.Api\appsettings.json)
- [launchSettings.json](G:\PictureHub\PictureHub\src\PictureHub.Api\Properties\launchSettings.json)

当前状态说明：

- 已移除模板自带的 `WeatherForecast`
- 现在保留了一个 `GET /api/system/ping` 用于验证 API 骨架是否工作
- 当前为了保证宿主项目可独立编译，尚未接入 `Domain` / `Infrastructure`
- 还没有导入任务、作品查询、整理操作等真实业务接口

### `PictureHub.Domain`

路径：

- [PictureHub.Domain.csproj](G:\PictureHub\PictureHub\src\PictureHub.Domain\PictureHub.Domain.csproj)

当前职责：

- 放置领域层的基础枚举、模型和接口
- 不依赖具体站点和具体存储实现

当前已存在的内容：

- [CrawlMode.cs](G:\PictureHub\PictureHub\src\PictureHub.Domain\Ingestion\CrawlMode.cs)
- [ImportJob.cs](G:\PictureHub\PictureHub\src\PictureHub.Domain\Ingestion\ImportJob.cs)
- [ImportJobStatus.cs](G:\PictureHub\PictureHub\src\PictureHub.Domain\Ingestion\ImportJobStatus.cs)
- [ISourceProvider.cs](G:\PictureHub\PictureHub\src\PictureHub.Domain\Sources\ISourceProvider.cs)
- `CrawlRequest`、`CrawlFilter`、`CrawlPlan`、`CrawlCursor`
- `RemoteWork`、`RemoteWorkDetail`、`RemoteImage`

当前状态说明：

- 这部分还是骨架级定义
- 还没有作品、作者、标签、资产、集合等正式实体
- 但已经把“抓取模式”和“来源 Provider 接口”搭出来了

### `PictureHub.Infrastructure`

路径：

- [PictureHub.Infrastructure.csproj](G:\PictureHub\PictureHub\src\PictureHub.Infrastructure\PictureHub.Infrastructure.csproj)

当前职责：

- 放置具体基础设施实现
- 负责依赖注入装配
- 放置来源 Provider 注册和后续文件存储、数据库实现

当前已存在的内容：

- [ServiceCollectionExtensions.cs](G:\PictureHub\PictureHub\src\PictureHub.Infrastructure\ServiceCollectionExtensions.cs)
- [ISourceProviderRegistry.cs](G:\PictureHub\PictureHub\src\PictureHub.Infrastructure\Sources\ISourceProviderRegistry.cs)
- [SourceProviderRegistry.cs](G:\PictureHub\PictureHub\src\PictureHub.Infrastructure\Sources\SourceProviderRegistry.cs)
- [NullSourceProvider.cs](G:\PictureHub\PictureHub\src\PictureHub.Infrastructure\Sources\NullSourceProvider.cs)

当前状态说明：

- 目前只有一个占位用的 `NullSourceProvider`
- 真实的 `PixivProvider` 还没有实现
- 还没有 EF Core、数据库上下文、文件存储、图片处理等内容
- 当前 `Infrastructure` 已经单独可编译，但尚未由 `Api` 和 `Worker` 重新接入

### `PictureHub.Worker`

路径：

- [PictureHub.Worker.csproj](G:\PictureHub\PictureHub\src\PictureHub.Worker\PictureHub.Worker.csproj)

当前职责：

- 作为后台 Worker 进程入口
- 负责未来的抓取、下载、重试、限流、补抓和缩略图生成

当前关键文件：

- [Program.cs](G:\PictureHub\PictureHub\src\PictureHub.Worker\Program.cs)
- [IngestionWorker.cs](G:\PictureHub\PictureHub\src\PictureHub.Worker\IngestionWorker.cs)

当前状态说明：

- 已经有一个可运行的后台服务骨架
- 当前只输出启动和心跳日志
- 当前为了保证宿主项目可独立编译，尚未接入 `Domain` / `Infrastructure`
- 还没有真正消费导入任务

## 当前依赖关系

当前项目引用关系如下：

- `PictureHub.Infrastructure` -> `PictureHub.Domain`

这说明当前已经形成了第一版分层方向，但宿主层和业务层的重新接线还在下一步：

- `Domain` 负责定义抽象
- `Infrastructure` 负责装配和具体实现
- `Api` 和 `Worker` 作为两个宿主层分别承载 HTTP 入口和后台任务入口
- `Api` / `Worker` 目前是独立可编译骨架，后续再逐步接回 `Infrastructure`

## 当前项目类型判断

基于现有结构，当前项目属于：

- ASP.NET Core 多项目后端骨架
- Web API + Worker 双宿主结构
- 面向后续采集平台扩展的分层初始版

当前仍然不包含：

- 数据库接入
- Pixiv 抓取实现
- 管理后台前端
- 正式领域实体
- 任务调度与持久化

## 当前代码状态总结

当前代码库已经从“单项目模板”进入了“可扩展骨架阶段”，主要特征是：

- 解决方案已拆成 4 个项目
- API 与 Worker 已分离
- Domain 与 Infrastructure 已拆出
- 抓取 Provider 的接口和注册点已存在
- API、Worker、Domain、Infrastructure 四个项目都可以单独编译
- 真实业务逻辑仍基本为空

## 当前与目标设计的差距

相对 [picturehub-ingestion-design.md](G:\PictureHub\PictureHub\Docs\picturehub-ingestion-design.md) 中的目标设计，当前仍缺少：

- 导入任务持久化
- 作品、作者、标签、资产、集合等正式实体
- EF Core 和数据库
- `PixivProvider`
- 登录态或账号能力管理
- 原图抓取与补抓
- 网络错误重试与断点续跑
- 去重逻辑
- 管理前端
- 人工整理流程

## 建议的后续维护方式

这份文档后续建议按下面方式维护：

- 每次完成一轮结构性调整后更新本文件
- 当旧模板遗留完全清理后，把遗留目录说明删掉
- 当 `PixivProvider`、数据库和管理前端落地后，继续补充各项目职责
- 保持与设计文档互相引用，避免“文档目标”和“代码现状”脱节
