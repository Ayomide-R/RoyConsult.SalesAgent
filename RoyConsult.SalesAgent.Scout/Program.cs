using Microsoft.EntityFrameworkCore;
using RoyConsult.SalesAgent.Core.Data;
using RoyConsult.SalesAgent.Core.Interfaces;
using RoyConsult.SalesAgent.Scout;
using RoyConsult.SalesAgent.Scout.Services;

var builder = Host.CreateApplicationBuilder(args);

// Register DbContext with connection string from config
builder.Services.AddDbContext<RoyConsultDbContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    options.UseNpgsql(connectionString);
});

// Register services
builder.Services.AddHttpClient<IAiEnricher, GeminiAiEnricher>();
builder.Services.AddTransient<IRegistryScraper, PlaywrightRegistryScraper>();

// Register the worker
builder.Services.AddHostedService<Worker>();

var host = builder.Build();

// Wait for DB creation (useful for testing phase, in production use migrations)
using (var scope = host.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<RoyConsultDbContext>();
    await dbContext.Database.EnsureCreatedAsync();
}

host.Run();
