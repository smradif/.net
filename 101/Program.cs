using Scalar.AspNetCore;

using _101.Features;
using _101.Infrastructure;
using _101.Infrastructure.Auth;
using _101.Infrastructure.Http;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi()
    .AddJwtAuthentication(builder.Configuration)
    .AddPersistence(builder)
    .AddCache(builder.Configuration)
    .AddInfrastructure(builder.Configuration)
    .AddExceptionHandlers()
    .AddFeatures()
    .AddPaymentHandlers(typeof(Program).Assembly)
    .AddCompanies()
    .AddMoneyTransferRules(typeof(Program).Assembly)
    .AddApiDocs()
    .AddExternalApis(builder.Configuration);   // HttpClient: two outside APIs, two base URLs


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();


app.UseExceptionHandler();
app.MapFeatureEndpoints();

app.Run();

public partial class Program { }

