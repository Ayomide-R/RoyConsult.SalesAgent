namespace RoyConsult.SalesAgent.Core.Models;

public class Screenshot
{
    public Guid Id { get; set; }
    public Guid LeadId { get; set; }
    public Lead Lead { get; set; } = null!;
    
    public required string FilePath { get; set; } // Local path or cloud blob URL
    public DateTime CapturedAt { get; set; }
}
