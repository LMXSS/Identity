using Identity.Domain.Contracts;
using Identity.Domain.Models;
using Identity.Infrastructure.Data;
using MassTransit;

namespace Identity.Application.Consumers;

public class MensagemTesteConsumer(AppDbContext db) : IConsumer<MensagemTeste>
{
    public async Task Consume(ConsumeContext<MensagemTeste> context)
    {
        var log = new MessageLog
        {
            Content = context.Message.Texto,
            ReceivedAt = DateTime.Now
        };
        db.MessageLogs.Add(log);
        await db.SaveChangesAsync();
        Console.WriteLine($"[RabbitMQ -> SQLite] Salvo: {log.Content}");
    }
}
