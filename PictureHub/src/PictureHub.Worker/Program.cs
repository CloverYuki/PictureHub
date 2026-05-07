using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PictureHub.Worker;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddHostedService<IngestionWorker>();

var app = builder.Build();
app.Run();
