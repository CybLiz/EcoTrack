using Microsoft.EntityFrameworkCore;
using EnergyMicroService.Infrastructure.Persistence;
using EnergyMicroService.Infrastructure.Data;
using EnergyMicroService.Application.Service;
using EnergyMicroService.Domain.Entity;
using EnergyMicroService.Domain.Ports;


using EnergyMicroService.Application.Dto;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();

// Repository et service
builder.Services.AddScoped<IRepository<Energy>, EnergyRepository>();
builder.Services.AddScoped<IService<EnergyReceiveDto, EnergySendDto>, EnergyServiceImpl>();

// DbContext
string connectionString = builder.Configuration.GetConnectionString("Default");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

app.Run();
