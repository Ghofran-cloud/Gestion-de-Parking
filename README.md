# Gestion de Parking — Objectif 3 (EF Core + SQLite)

Application Windows Forms (.NET 8) reliée à une base **SQLite** avec **Entity Framework Core** (approche *Code First*).

## Lancer le projet
1. Ouvrir `GestionParking.sln` dans Visual Studio 2022.
2. Appuyer sur **F5**. Au démarrage, `Database.Migrate()` applique les migrations : la base est prête.

## La base de données
- Fichier : `parking.db` (versionné dans le dépôt).
- Classe de contexte : `Data/ParkingContext.cs`.
- Migrations : dossier `Migrations/`.
- Faire évoluer la base après un changement de classe (Console du Gestionnaire de package) :
  ```
  Add-Migration NomDuChangement
  Update-Database
  ```

## Connexion et rôles
Au lancement, `FormLogin` demande l'email et le mot de passe. La table `Utilisateurs` contient
les clients **et** les administrateurs (héritage TPH, colonne `Discriminator`) : EF renvoie directement
un objet `Client` ou `Administrateur`, et `Program.cs` ouvre l'écran correspondant.

| Rôle | Écran | Ce qu'il voit |
|---|---|---|
| Administrateur | `MainForm` -> `FormClients`, `FormParking`, `FormReservations` | **toutes** les données |
| Client | `FormEspaceClient` (profil, véhicules, réservations) | **uniquement ses données** (filtre sur son `Id`) |

`Session.cs` mémorise l'utilisateur connecté. Un client peut aussi créer son compte (`FormInscription`).

Seule donnée de départ : l'administrateur `admin@parking.fr / admin123` (seedé par la migration).
Au premier lancement, la base est vide : l'administrateur crée le parking (`➕ Parking`), ses tarifs et ses places
dans l'écran Parking, et les clients créent leur compte avec « Créer un compte client ».

## Relations SQL dans les classes
Chaque classe du dossier `Models` décrit sa table avec des annotations :
`[Table]`, `[Key]`, `[Required]`, `[Index]`, `[ForeignKey]`, `[InverseProperty]`, `[NotMapped]`.
`ParkingContext` ne garde que ce qu'une annotation ne peut pas exprimer (enums en texte,
`SET NULL` sur `Parking.AdministrateurId`, données de départ).

## Écrans
| Écran | Fichier | Opérations |
|---|---|---|
| Connexion / inscription | `Forms/FormLogin.cs`, `Forms/FormInscription.cs` | connexion, création d'un compte client |
| Espace client | `Forms/FormEspaceClient.cs` | profil, véhicules, réservations (les siens) |
| Accueil admin (tableau de bord) | `Forms/MainForm.cs` | statistiques lues dans la base |
| Administrateurs (admin) | `Forms/FormAdministrateurs.cs` | créer, modifier, supprimer |
| Clients + véhicules (admin) | `Forms/FormClients.cs` | créer, modifier, supprimer, rechercher |
| Parking : parking + places + tarifs (admin) | `Forms/FormParking.cs`, `Forms/FormEditionParking.cs` | créer, modifier, supprimer |
| Réservations | `Forms/FormReservations.cs` | réserver, modifier, payer, annuler, supprimer (toutes pour l'admin, les siennes pour un client) |

## Équipe
| Membre | Partie |
|---|---|
| Yasmine (Membre 1) | Utilisateurs : `Utilisateur`, `Client`, `Administrateur`, `Vehicule` + connexion (`Session`, `FormLogin`, `FormInscription`) + `FormClients` + `FormEspaceClient` + `FormAdministrateurs` |
| Ghofran (Membre 3) | Parking : `Parking`, `Place`, `Tarif` + `ParkingContext`, migration, base de départ + écrans `FormParking` et `FormEditionParking` |
| Mariem (Membre 2) | Réservation : `Reservation`, `Paiement` + `Program`, `Theme`, accueil admin (`MainForm`) + écran `FormReservations` |

### Historique Git
Pour l'objectif 3, le code des trois parties a été assemblé puis commité depuis un seul compte
(`yasminenajai-hue`). Le nom du membre responsable figure dans le message de chaque commit.
Le travail individuel de départ est visible dans les branches et pull requests de chacune :
`partie-mariem` (PR #3), `partie-GHOFRAN` (PR #4), `partie-yasmine` (PR #5).

