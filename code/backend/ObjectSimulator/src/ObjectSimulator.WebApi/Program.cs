using Microsoft.EntityFrameworkCore;
using ObjectSimulator.DataAccess;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var services = builder.Services;
var configuration = builder.Configuration;

services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
services.AddEndpointsApiExplorer();
services.AddSwaggerGen();

var objectSimulatorConnectionString = configuration.GetConnectionString("ObjectSimulator");
if(string.IsNullOrEmpty(objectSimulatorConnectionString))
{
    throw new InvalidOperationException("ObjectSimulator connection string is missing.");
}

services.AddDbContext<DbContext, ObjectSimulatorDbContext>(options =>
{
    options.UseLazyLoadingProxies();
    options.UseSqlServer(objectSimulatorConnectionString,
        sqlOptions =>
        {
            sqlOptions.MigrationsAssembly("ObjectSimulator.DataAccess.Migrations");
            sqlOptions.EnableRetryOnFailure();
        });
});

var app = builder.Build();

// Configure the HTTP request pipeline.

// Configure the HTTP request pipeline.
if(app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

await app.RunAsync();
