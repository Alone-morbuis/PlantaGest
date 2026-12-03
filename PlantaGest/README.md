# PlantaGest

Application console C# de suivi des plantations, dépenses et récoltes, avec API REST Minimal API.

## Prérequis

- SDK .NET 11
- Visual Studio Code avec C# Dev Kit

## Lancer l'application

```powershell
cd PlantaGest
dotnet run
```

Le menu console démarre et l'API est disponible sur `http://localhost:5080`.

## Architecture

- `Models` : classes métier
- `Repositories` : stockage `List<T>` en mémoire
- `Services` : interfaces, règles métier et calculs
- `Controllers` : gestion des choix console
- `Views` : saisie et affichage console
- `Exceptions` : exceptions personnalisées
- `Api` : endpoints Minimal API dans `Program.cs`

## Données

Les données sont partagées entre la console et l'API. Elles sont perdues à la fermeture de l'application.

## Endpoints principaux

- `GET /api/parcelles`
- `GET /api/cultures`
- `GET /api/cultures/pretes`
- `GET /api/depenses`
- `POST /api/depenses`
- `GET /api/recoltes`
- `POST /api/recoltes`
- `GET /api/rendements/cultures/{id}`
- `GET /api/rendements/parcelles/{id}`
- `GET /api/rendements/types`
- `GET /api/rendements/classement-cultures`
- `GET /api/rendements/classement-parcelles`
