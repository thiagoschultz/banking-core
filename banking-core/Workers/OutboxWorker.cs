public class OutboxWorker : BackgroundService
{
    private readonly IServiceProvider sp;

    public OutboxWorker(IServiceProvider sp)
    {
        this.sp = sp;
    }

    protected override async Task ExecuteAsync(
    CancellationToken stoppingToken)
    {

        while (!stoppingToken.IsCancellationRequested)
        {

            using var scope = sp.CreateScope();

            var db = scope.ServiceProvider
            .GetRequiredService<BankingDbContext>();

            var bus = scope.ServiceProvider
            .GetRequiredService<IBus>();

            var messages = db.Outbox
            .Where(x => !x.Processed)
            .Take(100)
            .ToList();

            foreach (var m in messages)
            {

                await bus.Publish(m.Payload);

                m.Processed = true;

            }

            await db.SaveChangesAsync();

            await Task.Delay(2000);

        }

    }
}