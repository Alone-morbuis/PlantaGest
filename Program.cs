// FICHIER D'EXEMPLE pour tester TOUS les modules (console + API) en local.
// Ne remplace pas le Program.cs du chef : copie ce contenu dans une branche de test
// ou reprends seulement les lignes d'enregistrement (AddSingleton) et de MapXxxEndpoints.

using System.Text;
using System.Text.Json.Serialization;
using PlantaGest.Api;
using PlantaGest.Controllers;
using PlantaGest.Data;
using PlantaGest.Repositories;
using PlantaGest.Services;
using PlantaGest.Views;

Console.OutputEncoding = Encoding.UTF8;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.ConfigureHttpJsonOptions(o =>
    o.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// Repositories
builder.Services.AddSingleton<IAgriculteurRepository, AgriculteurRepository>();
builder.Services.AddSingleton<IBailleurRepository, BailleurRepository>();
builder.Services.AddSingleton<IParcelleRepository, ParcelleRepository>();
builder.Services.AddSingleton<ICultureRepository, CultureRepository>();
builder.Services.AddSingleton<IDepenseRepository, DepenseRepository>();
builder.Services.AddSingleton<IRecolteRepository, RecolteRepository>();

// Services
builder.Services.AddSingleton<IAgriculteurService, AgriculteurService>();
builder.Services.AddSingleton<IBailleurService, BailleurService>();
builder.Services.AddSingleton<IParcelleService, ParcelleService>();
builder.Services.AddSingleton<ICultureService, CultureService>();
builder.Services.AddSingleton<IDepenseService, DepenseService>();
builder.Services.AddSingleton<IRecolteService, RecolteService>();
builder.Services.AddSingleton<IRendementService, RendementService>();

// Views
builder.Services.AddSingleton<AgriculteurView>();
builder.Services.AddSingleton<BailleurView>();
builder.Services.AddSingleton<ParcelleView>();
builder.Services.AddSingleton<CultureView>();
builder.Services.AddSingleton<DepenseView>();
builder.Services.AddSingleton<RecolteView>();
builder.Services.AddSingleton<RendementView>();

// Controllers
builder.Services.AddSingleton<AgriculteurController>();
builder.Services.AddSingleton<BailleurController>();
builder.Services.AddSingleton<ParcelleController>();
builder.Services.AddSingleton<CultureController>();
builder.Services.AddSingleton<DepenseController>();
builder.Services.AddSingleton<RecolteController>();
builder.Services.AddSingleton<RendementController>();

var app = builder.Build();

DataSeeder.Initialiser(app.Services);

app.MapParcelleEndpoints();
app.MapCultureEndpoints();
app.MapDepenseEndpoints();
app.MapRecolteEndpoints();
app.MapRendementEndpoints();

await app.StartAsync();
Console.WriteLine($"API disponible sur : {string.Join(", ", app.Urls)}");
Console.WriteLine("Données de démonstration chargées.");

var agriculteurController = app.Services.GetRequiredService<AgriculteurController>();
var bailleurController = app.Services.GetRequiredService<BailleurController>();
var parcelleController = app.Services.GetRequiredService<ParcelleController>();
var cultureController = app.Services.GetRequiredService<CultureController>();
var depenseController = app.Services.GetRequiredService<DepenseController>();
var recolteController = app.Services.GetRequiredService<RecolteController>();
var rendementController = app.Services.GetRequiredService<RendementController>();

int choix;
do
{
    Console.WriteLine();
    Console.WriteLine("===== PLANTAGEST =====");
    Console.WriteLine("1. Profil de l'exploitant");
    Console.WriteLine("2. Bailleurs");
    Console.WriteLine("3. Parcelles");
    Console.WriteLine("4. Cultures");
    Console.WriteLine("5. Dépenses");
    Console.WriteLine("6. Récoltes");
    Console.WriteLine("7. Rendements");
    Console.WriteLine("0. Quitter");
    choix = ConsoleHelper.LireChoix(7);

    switch (choix)
    {
        case 1: agriculteurController.Demarrer(); break;
        case 2: bailleurController.Demarrer(); break;
        case 3: parcelleController.Demarrer(); break;
        case 4: cultureController.Demarrer(); break;
        case 5: depenseController.Demarrer(); break;
        case 6: recolteController.Demarrer(); break;
        case 7: rendementController.Demarrer(); break;
    }
} while (choix != 0);

await app.StopAsync();