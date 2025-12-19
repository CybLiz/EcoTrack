using Microsoft.EntityFrameworkCore;

using WasteMicroService.Domain.Ports;
using WasteMicroService.Domain.Entity;
using WasteMicroService.Application.Service;
using WasteMicroService.Application.Dto;
using WasteMicroService.Infrastructure.Data;
using WasteMicroService.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();

// Repository et service
builder.Services.AddScoped<IRepository<Waste>, WasteRepository>();
builder.Services.AddScoped<IService<WasteReceiveDto, WasteSendDto>, WasteServiceImpl>();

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
