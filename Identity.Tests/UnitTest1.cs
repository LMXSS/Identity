using Identity.Application.Consumers;
using Identity.Domain.Contracts;
using Identity.Infrastructure.Data;
using MassTransit.Testing;
using Microsoft.EntityFrameworkCore;
using Xunit;

public class ConsumerTests
{
    [Fact]
    public async Task Consumer_DeveSalvarMensagemNoBanco()
    {
        // 1. Setup do Banco em Memória
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: "TestDb")
            .Options;

        using var dbContext = new AppDbContext(options);

        // 2. Setup do MassTransit Testing
        var harness = new InMemoryTestHarness();
        var consumerHarness = harness.Consumer(() => new MensagemTesteConsumer(dbContext));

        await harness.Start();
        try
        {
            // 3. Act: Publica a mensagem
            var texto = "Teste Unitário";
            await harness.InputQueueSendEndpoint.Send(new MensagemTeste(texto, DateTime.Now));

            // 4. Assert: Verificações
            Assert.True(await consumerHarness.Consumed.Any<MensagemTeste>());
            var logNoBanco = await dbContext.MessageLogs.FirstOrDefaultAsync(x => x.Content == texto);
            Assert.NotNull(logNoBanco);
        }
        finally
        {
            await harness.Stop();
        }
    }
}