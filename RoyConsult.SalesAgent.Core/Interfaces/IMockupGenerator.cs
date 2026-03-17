using RoyConsult.SalesAgent.Core.Models;

namespace RoyConsult.SalesAgent.Core.Interfaces;

public interface IMockupGenerator
{
    /// <summary>
    /// Captures a mockup screenshot for a given lead.
    /// </summary>
    /// <param name="lead">The lead containing the business name and suggested domain</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A Screenshot entity</returns>
    Task<Screenshot?> GenerateMockupAsync(Lead lead, CancellationToken cancellationToken = default);
}
