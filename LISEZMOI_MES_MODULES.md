# Mes 4 fonctionnalités : Profil (Agriculteur), Bailleurs, Parcelles, Cultures

Organisation demandée par le chef : dossiers du cahier des charges, et à l'intérieur
des fichiers dédiés à chaque fonctionnalité.

| Fonctionnalité | Fichiers |
|---|---|
| Agriculteur (profil) | Models/Agriculteur.cs, Repositories/IAgriculteurRepository.cs + AgriculteurRepository.cs, Services/IAgriculteurService.cs + AgriculteurService.cs, Controllers/AgriculteurController.cs, Views/AgriculteurView.cs, Exceptions/AgriculteurExceptions.cs |
| Bailleurs | Models/Bailleur.cs, Repositories/IBailleurRepository.cs + BailleurRepository.cs, Services/IBailleurService.cs + BailleurService.cs, Controllers/BailleurController.cs, Views/BailleurView.cs, Exceptions/BailleurExceptions.cs |
| Parcelles | Models/Parcelle.cs + StatutParcelle.cs, Repositories/IParcelleRepository.cs + ParcelleRepository.cs, Services/IParcelleService.cs + ParcelleService.cs, Controllers/ParcelleController.cs, Views/ParcelleView.cs, Exceptions/ParcelleExceptions.cs, Api/ParcelleEndpoints.cs |
| Cultures | Models/Culture.cs + StatutCulture.cs, Repositories/ICultureRepository.cs + CultureRepository.cs, Services/ICultureService.cs + CultureService.cs, Controllers/CultureController.cs, Views/CultureView.cs, Api/CultureEndpoints.cs |

## Fichiers COMMUNS (à valider avec le chef avant de pousser)
- Models/IEntite.cs
- Repositories/IRepository.cs et Repositories/RepositoryBase.cs
- Exceptions/CommunExceptions.cs (PlantaGestException, EntiteIntrouvable, SuppressionImpossible, MontantInvalide)
- Views/ConsoleHelper.cs

## À compléter par les autres fonctionnalités
- RG6 dans CultureService.Supprimer : refuser si la culture a des dépenses ou des récoltes.
- Calculs de rendement : fonctionnalité Rendements.
- QuantiteInvalideException et DateInvalideException : fonctionnalité Récoltes.

## Tester
Program.cs.exemple : enregistrement des services (injection de dépendances), API et menu console.
