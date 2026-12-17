using CrmApp;
using CrmApp.Components;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddSingleton<ICustomerRepository, InMemoryCustomerRepository>();
builder.Services.AddScoped<ICustomerQueries, CustomerService>();
builder.Services.AddScoped<CustomerService>();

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

// Configure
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
