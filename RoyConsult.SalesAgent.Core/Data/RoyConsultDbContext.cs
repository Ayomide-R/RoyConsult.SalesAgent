using Microsoft.EntityFrameworkCore;
using RoyConsult.SalesAgent.Core.Models;

namespace RoyConsult.SalesAgent.Core.Data;

public class RoyConsultDbContext : DbContext
{
    public RoyConsultDbContext(DbContextOptions<RoyConsultDbContext> options) : base(options)
    {
    }

    public DbSet<Lead> Leads => Set<Lead>();
    public DbSet<EmailCampaign> EmailCampaigns => Set<EmailCampaign>();
    public DbSet<Screenshot> Screenshots => Set<Screenshot>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Lead>()
            .HasOne(l => l.EmailCampaign)
            .WithOne(e => e.Lead)
            .HasForeignKey<EmailCampaign>(e => e.LeadId);
            
        modelBuilder.Entity<Lead>()
            .HasOne(l => l.Screenshot)
            .WithOne(s => s.Lead)
            .HasForeignKey<Screenshot>(s => s.LeadId);
    }
}
