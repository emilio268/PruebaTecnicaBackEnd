using PruebaTecnica.Servicios;
using Microsoft.EntityFrameworkCore;
using PruebaTecnica.DB;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

var builder = WebApplication.CreateBuilder(args);


var jwtSecretKey = builder.Configuration["Jwt:Key"] ?? "....-----....SecretKeyPruebaTecnicaGodoyCordoba08082025....-----....";
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "localhost"; // localhost o 127.0.0.1 ???
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "PruebaTecnica";

builder.Services.AddControllers();
builder.Services.AddDbContext<ProyectoDB>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddHttpClient();
builder.Services.AddScoped<IServicioFact, ServicioFact>();
builder.Services.AddScoped<IServicioGif, ServicioGif>();
builder.Services.AddScoped<IServicioHistorial, ServicioHistorial>();

//Token 
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = false, //Expiración del token (tiempo o ilimitado?)
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecretKey)) //Validar el paso del valor
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// IMPORTANTE: Se dejan todas las cors habilitadas pero desde el front tengo que pasarle el token para que a pesar de habilitarlo, no dejarlo abierto !!!
app.UseCors(policy =>
{
    policy.AllowAnyOrigin()
          .AllowAnyMethod()
          .AllowAnyHeader();
});

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
