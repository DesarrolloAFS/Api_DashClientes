using Microsoft.EntityFrameworkCore;
using Api_DashClientes.Data;

var builder = WebApplication.CreateBuilder(args);

// 1. Obtener el Connection String
var connectionString = builder.Configuration.GetConnectionString("globalpc");

// 2. Registrar el DbContext para SQL Server
var serverVersion = new MySqlServerVersion(new Version(8, 0, 31)); // O la versión de tu server
builder.Services.AddDbContext<MySqlDbContext>(options =>
    options.UseMySql(connectionString, serverVersion));
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configurar Swagger para pruebas rápidas
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();