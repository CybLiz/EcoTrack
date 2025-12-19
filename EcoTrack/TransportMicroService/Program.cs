using Microsoft.EntityFrameworkCore;
using TransportMicroService.Application.Dto;
using TransportMicroService.Application.Service;
using TransportMicroService.Domain.Entity;
using TransportMicroService.Domain.Ports;
using TransportMicroService.Infrastructure.Data;
using TransportMicroService.Infrastructure.Persistense;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();

// Repository et service
builder.Services.AddScoped<IRepository<Transport>, TransportRepository>();
builder.Services.AddScoped<IService<TransportReceiveDto, TransportSendDto>, TransportServiceImpl>();

// DbContext
string connectionString = builder.Configuration.GetConnectionString("default");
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
