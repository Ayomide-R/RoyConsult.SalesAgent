using Microsoft.EntityFrameworkCore;
using RoyConsult.SalesAgent.Core.Data;
using RoyConsult.SalesAgent.Core.Interfaces;

namespace RoyConsult.SalesAgent.Scout;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly IServiceScopeFactory _scopeFactory;

    public Worker(ILogger<Worker> logger, IServiceScopeFactory scopeFactory)
    {
        _logger = logger;
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("RoyConsult Scout Worker starting at: {time}", DateTimeOffset.Now);

        while (!stoppingToken.IsCancellationRequested)
        {
            if (_logger.IsEnabled(LogLevel.Information))
            {
                _logger.LogInformation("Scout Worker running at: {time}", DateTimeOffset.Now);
            }
            
            await ProcessLeadsAsync(stoppingToken);

            // Delay for an hour before polling again (or configure via appsettings)
            await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
        }
    }

    private async Task ProcessLeadsAsync(CancellationToken cancellationToken)
    {
        try
        {
            // Scoped resolution for DB context
            using var scope = _scopeFactory.CreateScope();
            var scraper = scope.ServiceProvider.GetRequiredService<IRegistryScraper>();
            var enricher = scope.ServiceProvider.GetRequiredService<IAiEnricher>();
            var dbContext = scope.ServiceProvider.GetRequiredService<RoyConsultDbContext>();

            // 1. Scrape new leads
            _logger.LogInformation("Initiating scraping cycle...");
            var newLeads = await scraper.ScrapeNewLeadsAsync(cancellationToken);

            foreach (var lead in newLeads)
            {
                // Check if already exists in DB
                var exists = await dbContext.Leads.AnyAsync(l => l.BusinessName == lead.BusinessName, cancellationToken);
                if (exists)
                {
                    _logger.LogInformation("Lead '{BusinessName}' already tracked. Skipping.", lead.BusinessName);
                    continue;
                }

                // 2. Enrich with AI
                _logger.LogInformation("Enriching lead '{BusinessName}'...", lead.BusinessName);
                var domain = await enricher.SuggestDomainNameAsync(lead.BusinessName, cancellationToken);
                lead.SuggestedDomainName = domain;

                // 3. Save to DB
                dbContext.Leads.Add(lead);
                await dbContext.SaveChangesAsync(cancellationToken);
                
                _logger.LogInformation("Successfully tracked and enriched lead: {BusinessName} with domain {Domain}", lead.BusinessName, domain);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to process leads in tracking cycle");
        }
    }
}
