namespace RoyConsult.SalesAgent.Core.Models;

public class EmailCampaign
{
    public Guid Id { get; set; }
    public Guid LeadId { get; set; }
    public Lead Lead { get; set; } = null!;
    
    public CampaignStatus Status { get; set; }
    public DateTime? SentAt { get; set; }
    public DateTime? OpenedAt { get; set; }
    public DateTime? RepliedAt { get; set; }
}

public enum CampaignStatus
{
    Pending,
    Sent,
    Opened,
    Replied,
    Bounced,
    Failed
}
