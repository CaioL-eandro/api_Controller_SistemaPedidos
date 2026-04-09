using Microsoft.EntityFrameworkCore;
using SistemaPedidos.Data;
using SistemaPedidos.Interfaces;
using SistemaPedidos.Service;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IPedidoService,PedidoService>();
builder.Services.AddDbContext<AppDbContext>(
   options=>options.UseSqlServer(
      "Server=localhost\\SQLEXPRESS;Database=SistemaPedidosDb;Trusted_Connection=True;TrustServerCertificate=True"
));
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
   app.UseSwagger();
   app.UseSwaggerUI();
}
app.UseHttpsRedirection();

app.MapControllers();
app.Run();

