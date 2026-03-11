using Identity.Application.Consumers;
using Identity.Domain.Contracts;
using Identity.Domain.Models;
using Identity.Infrastructure.Data;
using MassTransit;
using Microsoft.EntityFrameworkCore;
    
var builder = WebApplication.CreateBuilder(args);

// --- 1. CONFIGURAÇÃO DE SERVIÇOS (Tudo antes do builder.Build) ---

var connectionString = "Data Source=local.db";
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));

builder.Services.AddIdentityApiEndpoints<ApplicationUser>()
    .AddEntityFrameworkStores<AppDbContext>();

// CONFIGURAÇÃO DO MASSTRANSIT
builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<MensagemTesteConsumer>();
    x.UsingRabbitMq((context, cfg) =>
    {
        // Se a variável 'DOCKER_ENV' existir, usa o nome do serviço, senão localhost
        var host = Environment.GetEnvironmentVariable("RABBITMQ_HOST") ?? "localhost";

        cfg.Host(host, "/", h =>
        {
            h.Username("guest");
            h.Password("guest");
        });
        cfg.ConfigureEndpoints(context);
    });
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddAuthorization();

// --- 2. CONSTRUÇÃO DO APP ---
var app = builder.Build();

// --- 3. MIDDLEWARES E ROTAS ---

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    // DICA: O comando abaixo aplica a migration automaticamente ao subir
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.Database.Migrate();
    }
}

app.MapGroup("/auth").MapIdentityApi<ApplicationUser>().WithTags("Autenticação");

app.MapGet("/protegido", () => Results.Ok("Se você está vendo isso, está autenticado!"))
   .RequireAuthorization()
   .WithTags("Testes");

// ROTA DE TESTE PARA O RABBITMQ
app.MapPost("/enviar-mensagem", async (IPublishEndpoint publishEndpoint, string texto) =>
{
    await publishEndpoint.Publish(new MensagemTeste(texto, DateTime.Now));
    return Results.Accepted();
}).WithTags("RabbitMQ");

app.Run();