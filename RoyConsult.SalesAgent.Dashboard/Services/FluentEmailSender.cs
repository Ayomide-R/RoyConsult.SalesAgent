using FluentEmail.Core;
using FluentEmail.Core.Models;
using Microsoft.Extensions.Logging;
using RoyConsult.SalesAgent.Core.Interfaces;
using RoyConsult.SalesAgent.Core.Models;

namespace RoyConsult.SalesAgent.Dashboard.Services;

public class FluentEmailSender : IEmailSender
{
    private readonly IFluentEmailFactory _emailFactory;
    private readonly ILogger<FluentEmailSender> _logger;

    public FluentEmailSender(IFluentEmailFactory emailFactory, ILogger<FluentEmailSender> logger)
    {
        _emailFactory = emailFactory;
        _logger = logger;
    }

    public async Task<bool> SendPitchEmailAsync(EmailCampaign campaign, CancellationToken cancellationToken = default)
    {
        try
        {
            var lead = campaign.Lead;
            var screenshotPath = lead.Screenshot?.FilePath;
            
            if (string.IsNullOrEmpty(lead.ScrapedEmail))
            {
                _logger.LogWarning("Cannot send email to lead {LeadId} because ScrapedEmail is null.", lead.Id);
                return false;
            }

            var email = _emailFactory
                .Create()
                .To(lead.ScrapedEmail, lead.BusinessName)
                .Subject($"Your Website Mockup - {lead.BusinessName}")
                .UsingTemplateFromFile(@"Templates\EmailTemplate.cshtml", lead)
                .Tag($"Campaign-{lead.Id}");

            // Attach the screenshot inline if it exists
            if (!string.IsNullOrEmpty(screenshotPath) && File.Exists(screenshotPath))
            {
                var bytes = await File.ReadAllBytesAsync(screenshotPath, cancellationToken);
                var attachment = new Attachment
                {
                    Data = new MemoryStream(bytes),
                    ContentType = "image/png",
                    Filename = "mockup.png",
                    ContentId = "mockup-image",
                    IsInline = true
                };
                email.Attach(attachment);
            }

            var response = await email.SendAsync(cancellationToken);
            
            if (response.Successful)
            {
                _logger.LogInformation("Successfully sent pitch email to {Email}", lead.ScrapedEmail);
                return true;
            }
            
            _logger.LogError("Failed to send pitch email to {Email}. Errors: {Errors}", lead.ScrapedEmail, string.Join(", ", response.ErrorMessages));
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Exception while sending pitch email for Campaign {CampaignId}", campaign.Id);
            return false;
        }
    }
}
