using System.Text;
using ClinicaApi.Data;
// Asegurate de que este using coincida con la carpeta de tu repositorio
using ClinicaApi.Repositorios;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// --- 1. SERVICIOS ---

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configuración de la base de datos
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<ClinicaContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString))
);

builder.Services.AddScoped<RepositorioPaciente>();
builder.Services.AddScoped<RepositorioUsuario>();
builder.Services.AddScoped<RepositorioProfesional>();
builder.Services.AddScoped<RepositorioTurno>();

// Configuración de JWT
var key = Encoding.ASCII.GetBytes(builder.Configuration["Jwt:Key"]);
builder
    .Services.AddAuthentication(x =>
    {
        x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(x =>
    {
        x.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(key),
            ValidateIssuer = false,
            ValidateAudience = false,
        };
    });

// --- 2. CONSTRUCCIÓN ---

var app = builder.Build();

// --- 3. PIPELINE (ORDEN DE EJECUCIÓN) ---

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication(); // Primero: ¿Quién sos?
app.UseAuthorization(); // Segundo: ¿Qué podés hacer?
app.UseStaticFiles();

app.MapControllers();

app.MapGet("/", () => "La API de la Clínica está corriendo correctamente");

app.Run();
