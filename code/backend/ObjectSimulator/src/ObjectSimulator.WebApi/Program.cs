using System.Diagnostics.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using ObjectSimulator.Factory;
using ObjectSimulator.WebApi.Configuration;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Add services to the container.
IServiceCollection services = builder.Services;
ConfigurationManager configuration = builder.Configuration;

services.AddWebApiServices();

var connectionString = builder.Configuration.GetConnectionString("ObjectSimulator");
if(string.IsNullOrEmpty(connectionString))
{
    throw new InvalidOperationException("ObjectSimulator connection string is missing.");
}

builder.Services.BusinessServicesFactorySetup();

builder.Services.PersistenceServicesFactorySetup(connectionString);

WebApplication app = builder.Build();

// Configure the HTTP request pipeline.
if(app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.MapHealthChecks("/health");

app.UseHttpsRedirection();

app.UseCors("AllowAllOrigins");

app.UseAuthorization();

app.MapControllers();

await app.RunAsync();


[ExcludeFromCodeCoverage]
public partial class Program
{
    // This class is for the purpose of testing only.
    // It is not used in the production code.
}
