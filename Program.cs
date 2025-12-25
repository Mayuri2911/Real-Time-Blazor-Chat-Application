using HubServer.ChatHub;
using HubServer.Components;

var builder = WebApplication.CreateBuilder(args);

// Razor / Blazor
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// ? Correct SignalR
builder.Services.AddSignalR();

// ? CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials()
            .SetIsOriginAllowed(_ => true);
    });
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseCors();

app.UseAntiforgery();

// ? SINGLE hub mapping
app.MapHub<ChatHub>("/chatHub");

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
