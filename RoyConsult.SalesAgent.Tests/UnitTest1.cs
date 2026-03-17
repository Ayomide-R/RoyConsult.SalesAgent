using RoyConsult.SalesAgent.Core.Models;
using Xunit;

namespace RoyConsult.SalesAgent.Tests;

public class LeadTests
{
    [Fact]
    public void Lead_Initialization_SetsDefaults()
    {
        // Arrange & Act
        var lead = new Lead
        {
            Id = Guid.NewGuid(),
            BusinessName = "Test Company"
        };

        // Assert
        Assert.Equal("Test Company", lead.BusinessName);
        Assert.False(lead.HasExistingWebsite);
    }
}
