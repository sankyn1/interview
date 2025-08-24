using Interview.Mvc.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using Serilog;

// ------------------------------------
// MVC Program.cs (cleaned and organized)
// ------------------------------------
var builder = WebApplication.CreateBuilder(args);

// Serilog
builder.Host.UseSerilog((ctx, lc) => lc
    .ReadFrom.Configuration(ctx.Configuration)
    .Enrich.WithEnvironmentName()
    .Enrich.FromLogContext());

// Auth (cookie) — must match API cookie config
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, o =>
    {
        o.Cookie.Name = ".Interview.Auth";
        o.Cookie.SameSite = SameSiteMode.None;           // cross-port
        o.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        o.LoginPath = "/Account/Login";
        o.AccessDeniedPath = "/Error/Status?code=403";
        o.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();

// Shared data-protection keys with API
builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(@"D:\InterviewKeys"))
    .SetApplicationName("Interview.Auth");

// MVC
builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();

// Pipeline handlers for API HttpClient
builder.Services.AddTransient<AuthCookieHandler>();
builder.Services.AddTransient<ApiErrorHandler>();
builder.Services.AddTransient<CorrelationHandler>();

// Simple request logger to verify URL & status of API calls
builder.Services.AddTransient<LoggingHandler>();

// Base URL for API
var apiBase = builder.Configuration["Api:BaseUrl"] ?? "https://localhost:7173";

// Typed HttpClients (all target API base)
builder.Services.AddHttpClient<IQuestionsApiClient, QuestionsApiClient>(c =>
{
    c.BaseAddress = new Uri(apiBase);
})
.AddHttpMessageHandler<LoggingHandler>()
.AddHttpMessageHandler<AuthCookieHandler>()
.AddHttpMessageHandler<ApiErrorHandler>()
.AddHttpMessageHandler<CorrelationHandler>();

builder.Services.AddHttpClient<IAiProvidersApiClient, AiProvidersApiClient>(c =>
{
    c.BaseAddress = new Uri(apiBase);
})
.AddHttpMessageHandler<LoggingHandler>()
.AddHttpMessageHandler<AuthCookieHandler>()
.AddHttpMessageHandler<ApiErrorHandler>()
.AddHttpMessageHandler<CorrelationHandler>();

builder.Services.AddHttpClient<IAiApiClient, AiApiClient>(c =>
{
    c.BaseAddress = new Uri(apiBase);
})
.AddHttpMessageHandler<LoggingHandler>()
.AddHttpMessageHandler<AuthCookieHandler>()
.AddHttpMessageHandler<ApiErrorHandler>()
.AddHttpMessageHandler<CorrelationHandler>();

builder.Services.AddHttpClient<IInterviewsApiClient, InterviewsApiClient>(c =>
{
    c.BaseAddress = new Uri(apiBase);
})
.AddHttpMessageHandler<LoggingHandler>()
.AddHttpMessageHandler<AuthCookieHandler>()
.AddHttpMessageHandler<ApiErrorHandler>()
.AddHttpMessageHandler<CorrelationHandler>();

var app = builder.Build();

app.UseSerilogRequestLogging();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Error/Status?code=500");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// AuthZ must be between UseRouting and Map...
app.UseAuthentication();
app.UseAuthorization();

app.UseStatusCodePagesWithReExecute("/Error/Status", "?code={0}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

// -------------
// Helper class:
// -------------
public class LoggingHandler : DelegatingHandler
{
    private readonly ILogger<LoggingHandler> _log;
    public LoggingHandler(ILogger<LoggingHandler> log) => _log = log;

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
    {
        _log.LogInformation("API CALL: {Method} {Url}", request.Method, request.RequestUri);
        var resp = await base.SendAsync(request, ct);
        _log.LogInformation("API RESP: {Status} for {Method} {Url}", (int)resp.StatusCode, request.Method, request.RequestUri);
        return resp;
    }
}
