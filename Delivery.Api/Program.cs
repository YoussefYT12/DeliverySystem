using Delivery.Api.services;
using Delivery.Application.Abstractions.IRopositories;
using Delivery.Application.Abstractions.IServices;
using Delivery.Application.Abstractions.Services;
using Delivery.Application.Implementation;
using Delivery.Application.Payments;
using Delivery.Application.Services.Orders.AssignDeliveryAgent;
using Delivery.Application.Services.Orders.CreateOrder;
using Delivery.Application.Services.Pricing;
using Delivery.Infrastructure;

//using Delivery.Domain.Interfaces;
using Delivery.Infrastructure.DependencyInjection;
using Delivery.Infrastructure.Payments;
using Delivery.Infrastructure.Persistence.MyDbContext;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();




builder.Services.AddDbContext<DeliveryDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddControllers();


builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

builder.Services.AddScoped<CreateOrderHandler>();

builder.Services.AddScoped<AssignDeliveryAgentHandler>();

builder.Services.AddScoped<IPricingService, PricingService>();

builder.Services.AddScoped<PricingService>();




builder.Services.AddScoped<IPaymentGateway, StripePaymentGateway>();

builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();

builder.Services.AddScoped<IRequestHandler<CreatePaymentCommand, string>, CreatePaymentHandler>();



builder.Services.AddScoped<StripePaymentGateway>();
builder.Services.AddScoped<ApplePayGateway>();
builder.Services.AddScoped<GooglePayGateway>();

builder.Services.AddScoped<IPaymentGatewayFactory, PaymentGatewayFactory>();













var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
