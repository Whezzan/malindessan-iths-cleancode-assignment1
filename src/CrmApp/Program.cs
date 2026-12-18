using CrmApp;
using CrmApp.Components;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddSingleton<ICustomerRepository, InMemoryCustomerRepository>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<ICustomerQueries>(services => services.GetRequiredService<ICustomerService>());
builder.Services.AddSingleton<IWelcomeMailSender, ConsoleWelcomeMailSender>();
builder.Services.AddSingleton<IStatsLogger, ConsoleStatsLogger>();

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<INoteRepository, InMemoryNoteRepository>();
builder.Services.AddScoped<INoteService, NoteService>();
builder.Services.AddScoped<ICrmService, CrmService>();

builder.Services.AddSingleton<IPriceRule, StandardPriceRule>();
builder.Services.AddSingleton<IPriceRule, EducationPriceRule>();
builder.Services.AddSingleton<IPriceRule, PremiumPriceRule>();
builder.Services.AddSingleton<IPriceRule, VipPriceRule>();
builder.Services.AddSingleton<IPriceRule, PartnerPriceRule>();
builder.Services.AddSingleton<PriceCalculator>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
