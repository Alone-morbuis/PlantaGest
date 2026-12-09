// FICHIER D'EXEMPLE pour tester TES 4 modules (console + API) en local.
// Ne remplace pas le Program.cs du chef : copie ce contenu dans une branche de test
// ou reprends seulement les lignes d'enregistrement (AddSingleton) et de MapXxxEndpoints.

using System.Text;
using System.Text.Json.Serialization;
using PlantaGest.Api;
using PlantaGest.Controllers;
using PlantaGest.Repositories;
using PlantaGest.Services;
using PlantaGest.Views;
using PlantaGest.Data;



Console.OutputEncoding = Encoding.UTF8; // pour afficher correctement é, è, à...

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders(); // évite de mélanger les logs du serveur avec le menu console
builder.Services.ConfigureHttpJsonOptions(o =>
    o.SerializerOptions.Converters.Add(new JsonStringEnumConverter())); // enums en texte dans le JSON

// Repositories : UN SEUL exemplaire (singleton) partagé par la console et l'API
builder.Services.AddSingleton<IAgriculteurRepository, AgriculteurRepository>();
builder.Services.AddSingleton<IBailleurRepository, BailleurRepository>();
builder.Services.AddSingleton<IParcelleRepository, ParcelleRepository>();
builder.Services.AddSingleton<ICultureRepository, CultureRepository>();

// Services
builder.Services.AddSingleton<IAgriculteurService, AgriculteurService>();
builder.Services.AddSingleton<IBailleurService, BailleurService>();
builder.Services.AddSingleton<IParcelleService, ParcelleService>();
builder.Services.AddSingleton<ICultureService, CultureService>();

// Views et Controllers de la console
builder.Services.AddSingleton<AgriculteurView>();
builder.Services.AddSingleton<BailleurView>();
builder.Services.AddSingleton<ParcelleView>();
builder.Services.AddSingleton<CultureView>();
builder.Services.AddSingleton<AgriculteurController>();
builder.Services.AddSingleton<BailleurController>();
builder.Services.AddSingleton<ParcelleController>();
builder.Services.AddSingleton<CultureController>();

var app = builder.Build();

// Initialisation des données fictives
DataSeeder.Initialiser(app.Services);


// API REST
app.MapParcelleEndpoints();
app.MapCultureEndpoints();

await app.StartAsync(); // l'API tourne en arrière-plan pendant que le menu console s'affiche
Console.WriteLine($"API disponible sur : {string.Join(", ", app.Urls)}");

var agriculteurController = app.Services.GetRequiredService<AgriculteurController>();
var bailleurController = app.Services.GetRequiredService<BailleurController>();
var parcelleController = app.Services.GetRequiredService<ParcelleController>();
var cultureController = app.Services.GetRequiredService<CultureController>();

int choix;
do
{
    Console.WriteLine();
    Console.WriteLine("===== PLANTAGEST =====");
    Console.WriteLine("1. Profil de l'exploitant");
    Console.WriteLine("2. Bailleurs");
    Console.WriteLine("3. Parcelles");
    Console.WriteLine("4. Cultures");
    Console.WriteLine("0. Quitter");
    choix = ConsoleHelper.LireChoix(4);

    switch (choix)
    {
        case 1: agriculteurController.Demarrer(); break;
        case 2: bailleurController.Demarrer(); break;
        case 3: parcelleController.Demarrer(); break;
        case 4: cultureController.Demarrer(); break;
    }
} while (choix != 0);

await app.StopAsync();
