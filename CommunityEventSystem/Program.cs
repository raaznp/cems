using CommunityEventSystem.Components;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.DataProtection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo("keys"));

builder.Services.AddDbContext<CommunityEventSystem.Data.AppDbContext>(options =>
    options.UseSqlite("Data Source=app.db"));

// Register Custom Services
builder.Services.AddScoped<CommunityEventSystem.Services.IEventService, CommunityEventSystem.Services.EventService>();
builder.Services.AddScoped<CommunityEventSystem.Services.IBlogService, CommunityEventSystem.Services.BlogService>();
builder.Services.AddScoped<CommunityEventSystem.Services.IContactService, CommunityEventSystem.Services.ContactService>();
builder.Services.AddScoped<CommunityEventSystem.Services.UserSession>();

// Authentication & Authorization
builder.Services.AddAuthentication("Cookies")
    .AddCookie("Cookies"); // Basic cookie scheme to satisfy middleware requirements
builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<Microsoft.AspNetCore.Components.Authorization.AuthenticationStateProvider, CommunityEventSystem.Services.CustomAuthenticationStateProvider>();

var app = builder.Build();

// Ensure Database is Created and Seeded
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<CommunityEventSystem.Data.AppDbContext>();
    // context.Database.EnsureCreated(); // Removed as per request
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
// app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
