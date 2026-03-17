using Microsoft.Playwright;
using RoyConsult.SalesAgent.Core.Interfaces;
using RoyConsult.SalesAgent.Core.Models;
using System.Reflection;

namespace RoyConsult.SalesAgent.Designer.Services;

public class PlaywrightMockupGenerator : IMockupGenerator
{
    private readonly string _templateFolder;

    public PlaywrightMockupGenerator()
    {
        // For testing/mockup, locate the templates relative to execution path
        var baseDir = AppContext.BaseDirectory;
        _templateFolder = Path.Combine(baseDir, "Templates");
    }

    public async Task<Screenshot?> GenerateMockupAsync(Lead lead, CancellationToken cancellationToken = default)
    {
        var templatePath = Path.Combine(_templateFolder, "Template.html");
        
        if (!File.Exists(templatePath))
        {
            throw new FileNotFoundException($"Mockup template not found at {templatePath}");
        }

        var templateContent = await File.ReadAllTextAsync(templatePath, cancellationToken);
        var finalHtml = templateContent
            .Replace("{{BUSINESS_NAME}}", lead.BusinessName)
            .Replace("{{SUGGESTED_DOMAIN}}", lead.SuggestedDomainName ?? (lead.BusinessName.Replace(" ", "").ToLower() + ".com"));

        // Generate Playwright screenshot
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Headless = true });
        
        // Use 1920x1080 for high res standard view
        var page = await browser.NewPageAsync(new BrowserNewPageOptions
        {
            ViewportSize = new ViewportSize { Width = 1920, Height = 1080 }
        });

        // Set content directly into the page
        await page.SetContentAsync(finalHtml);
        
        // Wait till fonts are loaded
        await page.EvaluateAsync("document.fonts.ready");

        var outputFolder = Path.Combine(Path.GetTempPath(), "RoyConsultMockups");
        Directory.CreateDirectory(outputFolder);

        var outputFileName = $"{lead.Id}.png";
        var outputPath = Path.Combine(outputFolder, outputFileName);

        await page.ScreenshotAsync(new PageScreenshotOptions
        {
            Path = outputPath,
            FullPage = true
        });

        return new Screenshot
        {
            Id = Guid.NewGuid(),
            LeadId = lead.Id,
            FilePath = outputPath,
            CapturedAt = DateTime.UtcNow
        };
    }
}
