using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using TechMove.Api.Services;
using TechMove.Core.Application;
using TechMove.Core.Auth;
using TechMove.Web.Data;
using TechMove.Web.Services;
using TechMove.Web.Services.ContractStates;
using TechMove.Web.Services.CurrencyStrategies;
using TechMove.Web.Services.Observers;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<JwtAuthOptions>(builder.Configuration.GetSection(JwtAuthOptions.SectionName));
builder.Services.Configure<ServiceAuthenticationOptions>(builder.Configuration.GetSection(ServiceAuthenticationOptions.SectionName));
builder.Services.AddControllers();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        var jwtOptions = builder.Configuration.GetSection(JwtAuthOptions.SectionName).Get<JwtAuthOptions>() ?? new JwtAuthOptions();
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidAudience = jwtOptions.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SigningKey)),
            ClockSkew = TimeSpan.FromMinutes(1)
        };
    });
builder.Services.AddAuthorization();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "TechMove GLMS Backend API",
        Version = "v1",
        Description = "Service layer for clients, contracts, service requests, file agreements, and currency conversion."
    });
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Paste a JWT bearer token.",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

builder.Services.AddDbContext<TechMoveDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("TechMoveConnection")));
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();
builder.Services.AddScoped<IClientApplicationService, ClientApplicationService>();
builder.Services.AddScoped<IContractApplicationService, ContractApplicationService>();
builder.Services.AddScoped<IServiceRequestApplicationService, ServiceRequestApplicationService>();
builder.Services.AddScoped<ICurrencyCalculator, CurrencyCalculator>();
builder.Services.AddScoped<IFileValidationService, FileValidationService>();
builder.Services.AddScoped<IContractWorkflowService, ContractWorkflowService>();
builder.Services.AddScoped<IAgreementStorageService, AgreementStorageService>();
builder.Services.AddScoped<IContractState, DraftContractState>();
builder.Services.AddScoped<IContractState, ActiveContractState>();
builder.Services.AddScoped<IContractState, ExpiredContractState>();
builder.Services.AddScoped<IContractState, OnHoldContractState>();
builder.Services.AddScoped<IContractStateFactory, ContractStateFactory>();
builder.Services.AddHttpClient<OpenExchangeRateProvider>(client =>
{
    client.BaseAddress = new Uri("https://open.er-api.com/");
    client.Timeout = TimeSpan.FromSeconds(8);
});
builder.Services.AddScoped<IExchangeRateProvider>(provider => provider.GetRequiredService<OpenExchangeRateProvider>());
builder.Services.AddScoped<IExchangeRateProvider, FallbackExchangeRateProvider>();
builder.Services.AddScoped<ICurrencyExchangeService, CurrencyExchangeService>();
builder.Services.AddScoped<IContractObserver, AuditLogContractObserver>();
builder.Services.AddScoped<IContractObserver, ComplianceNotificationObserver>();
builder.Services.AddScoped<IContractEventPublisher, ContractEventPublisher>();

var app = builder.Build();

var appCulture = new CultureInfo("en-US");
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(appCulture),
    SupportedCultures = [appCulture],
    SupportedUICultures = [appCulture]
});

app.UseSwagger();
app.UseSwaggerUI();

app.MapGet("/health", () => Results.Ok(new { status = "healthy", service = "glms-backend-api" }));

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

if (app.Configuration.GetValue("ApplyMigrations", true))
{
    await ApplyDatabaseMigrationsAsync(app);
}

app.Run();

static async Task ApplyDatabaseMigrationsAsync(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DatabaseMigration");
    var context = scope.ServiceProvider.GetRequiredService<TechMoveDbContext>();

    for (var attempt = 1; attempt <= 10; attempt++)
    {
        try
        {
            await context.Database.MigrateAsync();
            return;
        }
        catch (Exception ex) when (attempt < 10)
        {
            logger.LogWarning(ex, "Database migration attempt {Attempt} failed. Retrying...", attempt);
            await Task.Delay(TimeSpan.FromSeconds(5));
        }
    }

    await context.Database.MigrateAsync();
}

public partial class Program;
