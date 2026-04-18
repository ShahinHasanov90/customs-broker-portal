using BrokerPortal.Core;
using BrokerPortal.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// Domain services are stateless, so singletons are fine.
builder.Services.AddSingleton<DeclarationWorkflow>();
builder.Services.AddSingleton<PowerOfAttorneyService>();

// In-memory repositories hold state for the lifetime of the process.
builder.Services.AddSingleton<IBrokerRepository, InMemoryBrokerRepository>();
builder.Services.AddSingleton<IClientRepository, InMemoryClientRepository>();
builder.Services.AddSingleton<IDeclarationRepository, InMemoryDeclarationRepository>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Declarations}/{action=Index}/{id?}");

await DemoDataSeeder.SeedAsync(app.Services);

app.Run();
