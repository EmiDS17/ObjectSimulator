using Microsoft.EntityFrameworkCore;
using ObjectSimulator.DataAccess;
using ObjectSimulator.WebApi.Configuration;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var services = builder.Services;
var configuration = builder.Configuration;

services.AddWebApiServices();

var objectSimulatorConnectionString = configuration.GetConnectionString("ObjectSimulator");
if(string.IsNullOrEmpty(objectSimulatorConnectionString))
{
    throw new InvalidOperationException("ObjectSimulator connection string is missing.");
}

services.AddDbContext<DbContext, ObjectSimulatorDbContext>(options =>
{
    options.UseLazyLoadingProxies();
    options.UseSqlServer(objectSimulatorConnectionString,
        sqlOptions => sqlOptions.EnableRetryOnFailure()
                .MigrationsAssembly("ObjectSimulator.DataAccess.Migrations"));
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if(app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.MapHealthChecks("/health");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

await app.RunAsync();
