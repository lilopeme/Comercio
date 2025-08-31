using Comercio.Data;
using Comercio.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Registro de servicios
builder.Services.AddScoped<IClienteService, ClienteService>();
builder.Services.AddScoped<IProductoService, ProductoService>();
builder.Services.AddScoped<IFacturaService, FacturaService>();
builder.Services.AddScoped<IFacturaDetalleService, FacturaDetalleService>();

// Registro AutoMapper
builder.Services.AddAutoMapper(typeof(MappingProfile));

// Configuración de CORS para permitir WordPress
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowWordPress", policy =>
    {
        policy.WithOrigins("http://prueba-wp.local") // Cambia al dominio de tu sitio real si aplica
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Habilitar CORS correctamente
app.UseCors("AllowWordPress");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Desactiva esto si no tienes HTTPS en local
// app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
