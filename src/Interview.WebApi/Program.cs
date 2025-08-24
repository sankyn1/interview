using AutoMapper;
using FluentValidation;
using FluentValidation.AspNetCore;
using Interview.Application.Ai;
using Interview.Application.Common;
using Interview.Application.Interviews.Abstractions;
using Interview.Application.Interviews.Mapping;
using Interview.Application.Interviews.Validation;
using Interview.Application.Questions;
using Interview.Application.Questions.Abstractions;
using Interview.Application.Questions.Mapping;
using Interview.Infrastructure.Ai;
using Interview.Infrastructure.Email;
using Interview.Infrastructure.Files;
using Interview.Infrastructure.Identity;
using Interview.Infrastructure.Interviews;
using Interview.Infrastructure.Persistence;
using Interview.Infrastructure.Persistence.Repositories;
using Interview.Infrastructure.Persistence.Seed;
using Interview.Infrastructure.Security;
using Interview.Infrastructure.Transcription;
using Interview.WebApi.Middleware;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using System.Reflection;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Serilog
builder.Host.UseSerilog((ctx, lc) => lc
    .ReadFrom.Configuration(ctx.Configuration)
    .Enrich.WithEnvironmentName()
    .Enrich.FromLogContext());

// Controllers + ProblemDetails
builder.Services.AddControllers().ConfigureApiBehaviorOptions(opt =>
{
    opt.SuppressModelStateInvalidFilter = true;
});
builder.Services.AddProblemDetails();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Interview API", Version = "v1" });
    c.MapType<IFormFile>(() => new OpenApiSchema { Type = "string", Format = "binary" });
});

builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
builder.Services.AddValidatorsFromAssembly(typeof(PagedRequest).Assembly);

// ===== AutoMapper (single registration; scans both assemblies) =====
builder.Services.AddAutoMapper(
    typeof(QuestionMappingProfile).Assembly,
    typeof(InterviewMappingProfile).Assembly
);

// EF Core: PostgreSQL
var conn = builder.Configuration.GetConnectionString("Default");
builder.Services.AddDbContext<InterviewDbContext>(opt => opt.UseNpgsql(conn));
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

// Identity Core (no cookies for API)
builder.Services.AddIdentityCore<ApplicationUser>(o =>
{
    o.Password.RequireNonAlphanumeric = false;
    o.Password.RequireUppercase = false;
    o.Password.RequiredLength = 6;
})
.AddRoles<IdentityRole<Guid>>()
.AddEntityFrameworkStores<InterviewDbContext>()
.AddSignInManager<SignInManager<ApplicationUser>>();

// ===== Authentication: JWT Bearer ONLY =====
var jwtSection = builder.Configuration.GetSection("Jwt");
var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSection["Key"]!));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.RequireHttpsMetadata = true;
        o.SaveToken = false;
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = jwtSection["Issuer"],
            ValidAudience = jwtSection["Audience"],
            IssuerSigningKey = key,
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(1)
        };
        // Also accept token from cookie "auth_token" (for MVC calls)
        o.Events = new JwtBearerEvents
        {
            OnMessageReceived = ctx =>
            {
                if (string.IsNullOrEmpty(ctx.Token))
                {
                    var cookieToken = ctx.Request.Cookies["auth_token"];
                    if (!string.IsNullOrWhiteSpace(cookieToken))
                        ctx.Token = cookieToken;
                }
                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddAuthorization(opt =>
{
    opt.AddPolicy("CanManageQuestions", p => p.RequireRole("SuperAdmin", "HR"));
});

// DI registrations
builder.Services.AddScoped<IQuestionRepository, QuestionRepository>();
builder.Services.AddScoped<IQuestionService, QuestionService>();

builder.Services.AddScoped<ISecretCrypto, SecretCrypto>();
builder.Services.AddScoped<IAiProviderService, AiProviderService>();
builder.Services.AddScoped<IAiRouter, AiRouter>();
builder.Services.AddScoped<IAiUsageService, AiUsageService>();
builder.Services.Configure<RecordingStorageOptions>(builder.Configuration.GetSection("Recording"));
builder.Services.AddScoped<IRecordingStorage, RecordingStorage>();
builder.Services.AddScoped<ITranscriptionService, TranscriptionService>();

builder.Services.AddScoped<IInterviewRepository, InterviewRepository>();
builder.Services.AddScoped<IInterviewService, InterviewService>();
builder.Services.AddScoped<IEmailSender, ConsoleEmailSender>();
builder.Services.AddScoped<IGuestTokenService, GuestTokenService>();

builder.Services.AddValidatorsFromAssembly(typeof(CreateInterviewRequestValidator).Assembly);

// Outbound AI clients
builder.Services.AddHttpClient("openai", c =>
{
    c.BaseAddress = new Uri(builder.Configuration["Ai:OpenAI:BaseUrl"] ?? "https://api.openai.com/v1/");
    c.Timeout = TimeSpan.FromSeconds(45);
});
builder.Services.AddHttpClient("gemini", c =>
{
    c.BaseAddress = new Uri(builder.Configuration["Ai:Gemini:BaseUrl"] ?? "https://generativelanguage.googleapis.com/v1/");
    c.Timeout = TimeSpan.FromSeconds(45);
});
builder.Services.AddHttpClient("claude", c =>
{
    c.BaseAddress = new Uri(builder.Configuration["Ai:Claude:BaseUrl"] ?? "https://api.anthropic.com/v1/");
    c.Timeout = TimeSpan.FromSeconds(45);
});
builder.Services.AddHttpClient("ollama", c =>
{
    c.BaseAddress = new Uri(builder.Configuration["Ai:Ollama:BaseUrl"] ?? "http://localhost:11434/api/");
    c.Timeout = TimeSpan.FromSeconds(60);
});

// Multi-provider AI client registrations
builder.Services.AddScoped<IAiProviderClient, OpenAiProviderClient>();
builder.Services.AddScoped<IAiProviderClient, GeminiProviderClient>();
builder.Services.AddScoped<IAiProviderClient, ClaudeProviderClient>();
builder.Services.AddScoped<IAiProviderClient, OllamaProviderClient>();

// CORS for MVC origin
var mvcOrigin = builder.Configuration["MvcOrigin"] ?? "https://localhost:7177";
builder.Services.AddCors(o => o.AddPolicy("mvc", p =>
    p.WithOrigins(mvcOrigin).AllowAnyHeader().AllowAnyMethod().AllowCredentials()));

var app = builder.Build();

app.UseSerilogRequestLogging();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Middleware pipeline
app.UseCorrelationId();
app.UseApiErrorHandling();

app.UseCors("mvc");
app.UseHttpsRedirection();

app.UseRouting();

// ?? AUTH must be before Authorization
app.UseAuthentication();
app.UseAuthorization();

// Dev-only: apply migrations and seed
using (var scope = app.Services.CreateScope())
{
    var sp = scope.ServiceProvider;
    var db = sp.GetRequiredService<InterviewDbContext>();
    var roleMgr = sp.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
    var userMgr = sp.GetRequiredService<UserManager<ApplicationUser>>();
    var crypto = sp.GetRequiredService<ISecretCrypto>();
    await db.Database.MigrateAsync();
    await DbSeeder.SeedAsync(db, roleMgr, userMgr, crypto);
}

// Version diagnostics
Log.Information("AutoMapper: {Version}", typeof(IMapper).Assembly.GetName().Version?.ToString());
Log.Information("EF Core: {Version}", typeof(DbContext).Assembly.GetName().Version?.ToString());

app.MapControllers();

// DB health
app.MapGet("/api/health/db", async (InterviewDbContext db) =>
{
    var canConnect = await db.Database.CanConnectAsync();
    var count = await db.Questions.CountAsync();
    return Results.Ok(new { database = canConnect ? "Up" : "Down", questionCount = count });
});

app.Run();
