using DomainDrivenDesignExample.API.BoundedContexts.Catalog.SupplierCustomerContextMap;
using DomainDrivenDesignExample.API.BoundedContexts.Scheduling.Services.SupplierCustomerContextMap;
using DomainDrivenDesignExample.API.BoundedContexts.Ticketing.Aggregate;
using DomainDrivenDesignExample.API.BoundedContexts.Ticketing.DomainServices;
using DomainDrivenDesignExample.API.BoundedContexts.Ticketing.SeatHoldAggregate;
using DomainDrivenDesignExample.API.BoundedContexts.Ticketing.TicketingAggregate;
using DomainDrivenDesignExample.API.Endpoints.Ticketing;
using DomainDrivenDesignExample.API.Infrastructure.Identities;
using DomainDrivenDesignExample.API.Infrastructure.MessageBroker;
using DomainDrivenDesignExample.API.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Reflection;


var builder = WebApplication.CreateBuilder(args);



builder.Services.AddPersistence(builder.Configuration).AddIdentity(builder.Configuration); //.RegisterServiceBus(builder.Configuration);

builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(Program).Assembly);
});

builder.Services.AddScoped<IScheduleQueryService, ScheduleQueryService>();
builder.Services.AddScoped<ICatalogQueryService, CatalogQueryService>();




builder.Services.AddScoped<ITicketIssuanceApplicationService, TicketIssuanceApplicationService>();
builder.Services.AddScoped<ISeatHoldApplicationService, SeatHoldApplicationService>();

// Domain Services (Singleton - stateless, pure business logic)
builder.Services.AddSingleton<SeatAvailabilityDomainService>();


builder.AddServiceDefaults();

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

//Seed database on startup
//using (var scope = app.Services.CreateScope())
//{
//    var seeder = scope.ServiceProvider.GetRequiredService<DataSeeder>();
//    await seeder.SeedAsync();
//}

app.MapDefaultEndpoints();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

//Minimal APIs

app.AddTicketingGroupEndpointExt();
app.Run();


