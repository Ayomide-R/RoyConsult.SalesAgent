using RoyConsult.SalesAgent.Core.Models;

namespace RoyConsult.SalesAgent.Core.Interfaces;

public interface IAiEnricher
{
    /// <summary>
    /// Suggests a professional domain name based on the business name using Gemini AI.
    /// </summary>
    /// <param name="businessName">The name of the business</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A suggested domain name (e.g., example.com)</returns>
    Task<string?> SuggestDomainNameAsync(string businessName, CancellationToken cancellationToken = default);
}
