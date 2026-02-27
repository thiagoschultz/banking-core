using Microsoft.AspNetCore.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<BankingDbContext>(x =>
    x.UseSqlServer(
        builder.Configuration.GetConnectionString("sql")));

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();

builder.Services.AddMediatR(typeof(Program));

builder.Services.AddMassTransit(x =>
{
    x.UsingRabbitMq((ctx, cfg) =>
    {
        cfg.Host("rabbitmq");

        cfg.UseMessageRetry(r =>
            r.Interval(3, TimeSpan.FromSeconds(5)));
    });
});

builder.Services.AddStackExchangeRedisCache(x =>
{
    x.Configuration = "redis:6379";
});

builder.Services.AddHealthChecks()
.AddSqlServer(
builder.Configuration.GetConnectionString("sql"))
.AddRedis("redis:6379");

builder.Services.AddRateLimiter(opt =>
{
    opt.AddFixedWindowLimiter("bank",
    x =>
    {
        x.PermitLimit = 10;
        x.Window = TimeSpan.FromSeconds(1);
    });
});

builder.Services.AddOpenTelemetry()
.WithTracing(b =>
b.AddAspNetCoreInstrumentation()
.AddSqlClientInstrumentation()
.AddJaegerExporter());

var app = builder.Build();

app.UseSwagger();

app.UseSwaggerUI();

app.UseMiddleware<SecurityMiddleware>();

app.UseMiddleware<IdempotencyMiddleware>();

app.UseRateLimiter();

app.MapHealthChecks("/health");

app.MapControllers();

app.Run();