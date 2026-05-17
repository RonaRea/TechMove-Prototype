using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Localization;
using TechMove.Web.Data;
using TechMove.Web.Services;
using TechMove.Web.Services.ContractStates;
using TechMove.Web.Services.CurrencyStrategies;
using TechMove.Web.Services.Observers;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<TechMoveDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("TechMoveConnection")));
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

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
