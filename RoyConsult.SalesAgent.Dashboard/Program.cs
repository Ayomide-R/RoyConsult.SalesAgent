using Microsoft.EntityFrameworkCore;
using RoyConsult.SalesAgent.Core.Data;
using RoyConsult.SalesAgent.Dashboard.Components;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Configure DB
builder.Services.AddDbContext<RoyConsultDbContext>(options =>
{
    // Real app uses appsettings.json. Defaulting here for local dev.
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
                           ?? "Host=localhost;Database=RoyConsultAgent;Username=postgres;Password=optimumAR@05?";
    options.UseNpgsql(connectionString);
});

// Configure FluentEmail
builder.Services.AddFluentEmail("agent@royconsult.com", "Roy Consult Resource")
    .AddRazorRenderer()
    .AddSmtpSender("localhost", 25); // Replace with actual SMTP settings

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
