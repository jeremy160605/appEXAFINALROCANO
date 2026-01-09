using appEXAFINAL_JSRR.Datos;
using appEXAFINAL_JSRR.EntrenadorMapper;
using appEXAFINAL_JSRR.Repositorio;
using appEXAFINAL_JSRR.Repositorio.IRepositorio;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<AplicacionDbContext>(opciones =>
    opciones.UseSqlServer(builder.Configuration.GetConnectionString("ConexionSql")));

builder.Services.AddScoped<IEntrenadorRepositorio, EntrenadorRepositorio>();

builder.Services.AddAutoMapper(typeof(EntrenadorMapper));

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

app.Run();
