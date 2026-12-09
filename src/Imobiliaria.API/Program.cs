using System.Text;
using Imobiliaria.Application;
using Imobiliaria.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// ---- Serilog ----
builder.Host.UseSerilog((context, config) =>
    config.ReadFrom.Configuration(context.Configuration));

// ---- Controllers + Swagger ----
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ---- Autenticação JWT ----
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("Jwt:Key não configurada");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization(options =>
{
    // Baseada na claim "perfil" que o JwtTokenGenerator inclui no token.
    options.AddPolicy("Administrador", p => p.RequireClaim("perfil", "Administrador"));
    options.AddPolicy("Financeiro", p => p.RequireClaim("perfil", "Administrador", "Financeiro"));

    // Operações do dia a dia (imóveis, clientes, visitas) — quem faz isso na imobiliária
    // hoje é a Larissa (Administrativo) e os corretores; Administrador sempre tem acesso.
    options.AddPolicy("Atendimento", p => p.RequireClaim("perfil", "Administrador", "Administrativo", "Corretor"));
});

// ---- Registro das camadas ----
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);

// ---- Job de notificações automáticas (contrato vencendo, aluguel atrasado, reajuste, visita) ----
builder.Services.AddHostedService<Imobiliaria.API.BackgroundServices.NotificacaoBackgroundService>();

var app = builder.Build();

// ---- Seed do usuário administrador inicial (só roda se não existir nenhum usuário) ----
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<Imobiliaria.Infrastructure.Persistence.AppDbContext>();
    var hasher = scope.ServiceProvider.GetRequiredService<Imobiliaria.Application.Common.Interfaces.IPasswordHasher>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

    await Imobiliaria.Infrastructure.Persistence.DbInitializer.SeedAsync(db, hasher, logger);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseMiddleware<Imobiliaria.API.Middlewares.ExceptionHandlingMiddleware>();

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
