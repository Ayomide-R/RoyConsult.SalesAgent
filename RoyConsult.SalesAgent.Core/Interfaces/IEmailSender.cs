using RoyConsult.SalesAgent.Core.Models;

namespace RoyConsult.SalesAgent.Core.Interfaces;

public interface IEmailSender
{
    /// <summary>
    /// Sends a pitch email to the lead featuring the generated mockup.
    /// </summary>
    /// <param name="campaign">The email campaign associated with the lead</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if the email was sent successfully.</returns>
    Task<bool> SendPitchEmailAsync(EmailCampaign campaign, CancellationToken cancellationToken = default);
}
