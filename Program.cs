using MudBlazor.Services;
using SurgeonQualityDashboard.Components;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Negotiate;
using Microsoft.AspNetCore.Components.Authorization;
using SurgeonQualityDashboard.Data;
using SurgeonQualityDashboard.Services;
using SurgeonQualityDashboard.Repositories;
using System.Security.Claims;
 
var builder = WebApplication.CreateBuilder(args);
 
// Load connection string from environment variable

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? Environment.GetEnvironmentVariable("SQD_DB_CONNECTION_STRING");
 
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException("Connection string 'SQD_DB_CONNECTION_STRING' not found.");
}
 
// Register DbContext with SQL Server
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
 
// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddCascadingAuthenticationState(); 

builder.Services.AddAuthentication(NegotiateDefaults.AuthenticationScheme).AddNegotiate();
builder.Services.AddAuthorization();

builder.Services.AddMudServices();  
builder.Services.AddScoped<IProcedure, ProcedureService>();
builder.Services.AddScoped<IProcedureLog, ProcedureLogService>();
builder.Services.AddScoped<IProcedureLogRepository, ProcedureLogRepository>();
// Use a factory to create the service using the current user's ClaimsPrincipal
if (builder.Environment.IsDevelopment())
{
    builder.Services.AddScoped<IUserContext>(_ =>
    {
        var fakeClaims = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.Name, builder.Configuration["SQD_DEV_USERNAME"] ?? "demo-surgeon"),
            new Claim(ClaimTypes.Role, "Admin")
        }, "FakeAuth"));

        return new UserAuthService(fakeClaims);
    });
}
else
{
    builder.Services.AddScoped<IUserContext>(provider =>
    {
        var authStateProvider = provider.GetRequiredService<AuthenticationStateProvider>();
        // GetAuthenticationStateAsync retrieves the user principle for the current circuit
        var authState = authStateProvider.GetAuthenticationStateAsync().Result;
        var user = authState.User;
        
        return new UserAuthService(user);
    });
}

builder.Services.AddScoped<ISurgeonRepository, SurgeonRepository>();
builder.Services.AddScoped<ISurgeonService, SurgeonService>();
 
var app = builder.Build();
 
// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
 
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();