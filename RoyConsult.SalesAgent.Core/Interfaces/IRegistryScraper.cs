using RoyConsult.SalesAgent.Core.Models;

namespace RoyConsult.SalesAgent.Core.Interfaces;

public interface IRegistryScraper
{
    /// <summary>
    /// Scrapes a given registry to find new businesses without a website.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A collection of newly discovered leads</returns>
    Task<IEnumerable<Lead>> ScrapeNewLeadsAsync(CancellationToken cancellationToken = default);
}
