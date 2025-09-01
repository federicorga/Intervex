using InterLogis.Components;
using InterLogis.Helpers.API;
using InterLogis.Helpers.Offices;
using InterLogis.Interfaces.Helpers;
using InterLogis.Interfaces.Offices;

using MudBlazor.Services;

var builder = WebApplication.CreateBuilder(args);

// Add MudBlazor services
builder.Services.AddHttpClient();
builder.Services.AddMudServices();



var supportedCultures = new[] { "es", "en" };
builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    options.SetDefaultCulture("es")
           .AddSupportedCultures(supportedCultures)
           .AddSupportedUICultures(supportedCultures);
});

builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("http://localhost:5064/") });
builder.Services.AddScoped<IHttpClientResultDTO, HttpClientResultDTO>();
builder.Services.AddScoped<IExcelTool, ExcelTool>();
//builder.Services.AddScoped<HttpClient>();
// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();



// Configure the HTTP request pipeline.
//if (!app.Environment.IsDevelopment())
//{
//    app.UseExceptionHandler("/Error", createScopeForErrors: true);
//    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
//    app.UseHsts();
//}

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection(); // ← Mover aquí
}

app.UseHttpsRedirection();


app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

AppDomain.CurrentDomain.UnhandledException += (sender, e) =>
{
    var ex = e.ExceptionObject as Exception;
    Console.WriteLine($"Unhandled exception: {ex?.Message}");
    // Aquí loguear a archivo o sistema de logs
};

app.Run();
