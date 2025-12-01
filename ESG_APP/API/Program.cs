using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Api.Data;
using Api.Middlewares;
using Api.Repositories;
using Api.Services;

var builder = WebApplication.CreateBuilder(args);

// ----------------------------------------------------
// 1. CONFIGURAÇÃO DO BANCO DE DADOS (SQL SERVER)
// ----------------------------------------------------
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

// ----------------------------------------------------
// 2. ADD CONTROLLERS
// ----------------------------------------------------
builder.Services.AddControllers();

// ----------------------------------------------------
// 3. INJEÇÃO DE DEPENDÊNCIA (SERVICES + REPOSITORIES)
// ----------------------------------------------------
builder.Services.AddScoped<IReciclagemService, ReciclagemService>();
builder.Services.AddScoped<IReciclagemRepository, ReciclagemRepository>();

builder.Services.AddScoped<IUsuarioService, UsuarioService>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();

builder.Services.AddScoped<IPontosService, PontosService>();
builder.Services.AddScoped<IPontosRepository, PontosRepository>();

builder.Services.AddScoped<IParceiroService, ParceiroService>();
builder.Services.AddScoped<IParceiroRepository, ParceiroRepository>();

// ----------------------------------------------------
// 4. AUTENTICAÇÃO JWT (caso tenha endpoints protegidos)
// ----------------------------------------------------
var secretKey = builder.Configuration["Jwt:Key"];
var keyBytes = Encoding.UTF8.GetBytes(secretKey);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(keyBytes)
        };
    });

// ----------------------------------------------------
// 5. SWAGGER
// ----------------------------------------------------
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ----------------------------------------------------
// 6. CORS (permite o app mobile acessar a API)
// ----------------------------------------------------
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

// ----------------------------------------------------
// 7. MIDDLEWARE DE ERROS PERSONALIZADO
// ----------------------------------------------------
app.UseMiddleware<ErrorHandlingMiddleware>();

// ----------------------------------------------------
// 8. SWAGGER NA DEV
// ----------------------------------------------------
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// ----------------------------------------------------
// 9. HTTPS + CORS + AUTH
// ----------------------------------------------------
app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();

// ----------------------------------------------------
// 10. MAPEAMENTO DOS CONTROLLERS
// ----------------------------------------------------
app.MapControllers();

app.Run();