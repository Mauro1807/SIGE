using SIGE.Services;
using SIGE.Components;



var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpClient("SIGEApi", client =>
{
    client.BaseAddress = new Uri("https://localhost:7069/");
});

builder.Services.AddScoped<UsuarioApiService>();
builder.Services.AddScoped<ResumenApiService>();
builder.Services.AddScoped<UnidadApiService>();

// Servicios de Blazor
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// Configuración del pipeline HTTP
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();
app.UseAntiforgery();

app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
