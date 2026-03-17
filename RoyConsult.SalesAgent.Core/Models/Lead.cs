namespace RoyConsult.SalesAgent.Core.Models;

public class Lead
{
    public Guid Id { get; set; }
    
    // Scraped details
    public required string BusinessName { get; set; }
    public string? ScrapedEmail { get; set; }
    public string? ScrapedPhone { get; set; }
    public string? RegistryNumber { get; set; }
    public string? RegistrySource { get; set; } // e.g., UK Companies House, TrueLocal, etc.
    public DateTime RegistrationDate { get; set; }
    public bool HasExistingWebsite { get; set; }
    
    // AI Enriched data
    public string? SuggestedDomainName { get; set; }
    
    // Workflow tracking
    public DateTime CreatedAt { get; set; }
    public DateTime? ProcessedAt { get; set; }
    
    public EmailCampaign? EmailCampaign { get; set; }
    public Screenshot? Screenshot { get; set; }
}
