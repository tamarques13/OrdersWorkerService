using Microsoft.EntityFrameworkCore;
using OrdersWorkerService.Application.DTOs;
using OrdersWorkerService.Application.Interfaces;
using OrdersWorkerService.Application.Services;
using OrdersWorkerService.Infrastructure.Data;
using OrdersWorkerService.Infrastructure.Hosting;
using OrdersWorkerService.Infrastructure.Interfaces;
using OrdersWorkerService.Infrastructure.RabbitMQ;
using OrdersWorkerService.Infrastructure.Repositories;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddHostedService<BackgroundWorker>();

builder.Services.AddSingleton<IOrderValidationService, OrderValidationService>();
builder.Services.AddSingleton<IRabbitMQConnectionManager, RabbitMQConnectionManager>();

builder.Services.AddScoped<IMessageHandlerService<OrderMessageDto>, OrderMessageHandlerService>();
builder.Services.AddScoped<IOrderProcessService, OrderProcessService>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IOrderItemRepository, OrderItemRepository>();
builder.Services.AddScoped<IRepository, Repository>();

var host = builder.Build();
host.Run();