
using WarehouseClient.Components;
using WarehouseClient.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpClient("WarehouseApi", client =>
{
    client.BaseAddress = new Uri(
    builder.Configuration["ApiBaseUrl"] ?? "http://localhost:5092/");
});

builder.Services.AddScoped<ProductApiService>();
builder.Services.AddScoped<AuthApiService>();

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
