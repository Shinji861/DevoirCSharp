using DevoirCSharp.Components;
using DevoirCSharp.Services; // Ajoute cette ligne pour utiliser le service

var builder = WebApplication.CreateBuilder(args);

// Ajouter les services au conteneur.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Ajoute cette ligne pour enregistrer ApprovisionnementService
builder.Services.AddSingleton<ApprovisionnementService>();

var app = builder.Build();

// Configurer le pipeline de requêtes HTTP.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();
app.UseAntiforgery();
app.UseStaticFiles(); // Assure-toi que cette ligne est présente pour servir les fichiers statiques (CSS, JS, etc.)
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
