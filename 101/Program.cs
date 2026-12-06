using _101.Features;
using _101.Infrastructure;
using _101.Infrastructure.Auth;
using _101.Infrastructure.Http;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi()
    .AddJwtAuthentication(builder.Configuration)
    .AddInfrastructure(builder.Configuration)
    .AddFeatures()
    .AddPaymentHandlers(typeof(Program).Assembly)
    .AddCompanies()
    .AddMoneyTransferRules(typeof(Program).Assembly)
    .AddApiDocs()
    .AddExternalApis(builder.Configuration);   // HttpClient: two outside APIs, two base URLs


//.AddLifetimeDemo()
//.AddExternalApis(builder.Configuration);   // HttpClient: two outside APIs, two base URLs

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();


app.MapFeatureEndpoints();

app.Run();

