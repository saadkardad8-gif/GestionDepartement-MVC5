# Gestion des activités pédagogiques — ASP.NET MVC 5 / Entity Framework 6 / SQL Server

Ce dossier contient les fichiers à ajouter à un projet Visual Studio. Il ne contient pas le fichier `.csproj` : vous le créez vous-même avec Visual Studio (étape 2), puis vous y ajoutez ces fichiers.

## Contenu

| Dossier / fichier | Rôle |
|---|---|
| `BaseDeDonnees/01-creation-et-donnees.sql` | Crée la base `GestionDepartement`, les 5 tables (PK, FK, contraintes) et un jeu de données de démonstration |
| `Models/` | Les 5 classes métier + `DepartementContext` (le contexte Entity Framework) |
| `Helpers/Listes.cs` | Construit les listes déroulantes |
| `Controllers/` | Un contrôleur par entité + `HomeController` et `BaseController` |
| `Views/` | Les pages (liste, détails, formulaires, confirmation de suppression) et la mise en page |
| `Web.config-a-ajouter.txt` | La chaîne de connexion à copier dans `Web.config` |
| `CONCEPTION.md` | Entités, relations, schéma de la base, règles de gestion |

## Étape 1 — Vérifier Visual Studio

Dans le Visual Studio Installer, les charges de travail suivantes doivent être cochées :
- **ASP.NET et développement web** ;
- **Stockage et traitement des données** (elle contient SQL Server LocalDB).

## Étape 2 — Créer le projet MVC 5

1. Fichier > Nouveau > Projet.
2. Choisissez **Application web ASP.NET (.NET Framework)** en **C#**. Ne choisissez pas « ASP.NET Core » : le sujet l'interdit.
3. Nom du projet : **GestionDepartement** (important : c'est le nom utilisé dans les `namespace` des fichiers).
4. Framework : .NET Framework 4.8 (ou 4.7.2). Modèle : **MVC**. Authentification : **Aucune authentification**.

## Étape 3 — Installer Entity Framework 6

Outils > Gestionnaire de package NuGet > Console du gestionnaire de package, puis :

```
Install-Package EntityFramework -Version 6.4.4
```

Ne prenez pas `Microsoft.EntityFrameworkCore` : c'est Entity Framework Core, interdit par le sujet.

## Étape 4 — Créer la base de données

1. Affichage > **Explorateur d'objets SQL Server**.
2. Ouvrez `(localdb)\MSSQLLocalDB`, clic droit sur la connexion > **Nouvelle requête**.
3. Ouvrez `BaseDeDonnees/01-creation-et-donnees.sql`, collez le contenu, cliquez sur **Exécuter**.
4. En bas, le résultat doit afficher : 4 filières, 14 étudiants, 5 enseignants, 8 modules, 25 inscriptions.

Le script peut être relancé sans danger : il ne recrée pas ce qui existe déjà.

## Étape 5 — Ajouter les fichiers au projet

1. Copiez les dossiers `Models`, `Helpers`, `Controllers` et `Views` de ce dossier dans le dossier du projet (là où se trouve `GestionDepartement.csproj`). Acceptez de **remplacer** `HomeController.cs`, `Views/Home/Index.cshtml` et `Views/Shared/_Layout.cshtml`.
2. Dans l'Explorateur de solutions, cliquez sur l'icône **Afficher tous les fichiers**.
3. Faites un clic droit sur chaque nouveau dossier (`Models`, `Helpers`, `Controllers`, `Views`) > **Inclure dans le projet**.
4. Supprimez `Views/Home/About.cshtml` et `Views/Home/Contact.cshtml` : le nouveau `HomeController` n'a plus ces pages.
5. Ouvrez `Web.config-a-ajouter.txt` et copiez le bloc `<connectionStrings>` dans le `Web.config` **racine** du projet, avant `<appSettings>`.

## Étape 6 — Lancer

Appuyez sur **F5**. La page d'accueil affiche les compteurs, et le menu donne accès aux 5 rubriques.

Si Visual Studio signale une erreur : régénérez la solution (Ctrl + Maj + B), puis lisez la liste d'erreurs. Les problèmes les plus fréquents sont dans le tableau en bas de ce guide.

## Tests à faire avant la démonstration

| Test | Résultat attendu |
|---|---|
| Ajouter une filière nommée comme une filière existante | Message « Une filière portant ce nom existe déjà » |
| Supprimer une filière qui a des étudiants | Suppression refusée avec le nombre d'étudiants |
| Ajouter un étudiant sans nom, avec un e-mail invalide, sans filière | Trois messages d'erreur sous les champs |
| Rechercher « ben » dans les étudiants, puis filtrer par filière | La liste se réduit |
| Ajouter un module avec 0 heure | Message « volume horaire strictement positif » |
| Supprimer un enseignant responsable d'un module | Suppression refusée |
| Inscrire un étudiant deux fois au même module la même année | Message « déjà inscrit » |
| Inscrire avec l'année 2025-2027 | Message « les deux années doivent se suivre » |
| Supprimer un étudiant qui a des inscriptions | Ses inscriptions disparaissent aussi, rien d'orphelin |
| Ouvrir la fiche d'un module | Enseignant responsable et étudiants inscrits |

## Pour expliquer le code à l'oral

Le sujet demande que chaque membre sache expliquer le projet. Voici les points à retenir.

- **ORM** : un outil qui traduit les objets C# en lignes de tables SQL. Ici, Entity Framework 6 : on écrit `db.Etudiants.Add(e)` et il génère le `INSERT`.
- **DbContext** (`DepartementContext`) : la « porte d'entrée » vers la base. Chaque `DbSet<T>` représente une table. Les modifications sont envoyées à la base au moment du `SaveChanges()`.
- **Code First sur base existante** : les classes décrivent les tables ; `Database.SetInitializer(null)` dit à EF de ne pas créer ni modifier la base, car c'est le script SQL qui s'en charge.
- **Clé étrangère** : `IdFiliere` (l'entier) et `Filiere` (l'objet lié) vont ensemble grâce à `[ForeignKey("IdFiliere")]`. La propriété `virtual` permet à EF de charger l'objet lié.
- **`Include(...)`** : charge les données liées dans la même requête (par exemple l'étudiant avec sa filière), pour les afficher dans la vue.
- **MVC** : le *modèle* représente les données, la *vue* (fichier `.cshtml`) affiche, le *contrôleur* reçoit la requête, interroge le contexte et choisit la vue.
- **Validation** : les attributs `[Required]`, `[Range]`, `[EmailAddress]` des modèles sont vérifiés par `ModelState.IsValid` côté serveur, et côté navigateur par jQuery Validation.
- **`[Bind(Include = ...)]`** : liste des champs acceptés depuis le formulaire, pour éviter qu'un utilisateur modifie d'autres champs.
- **`[ValidateAntiForgeryToken]`** : protège les formulaires contre les requêtes falsifiées (CSRF).
- **Suppression** : GET affiche la page de confirmation, POST (`DeleteConfirmed`) supprime. Les règles de gestion sont vérifiées avant (filière avec étudiants, enseignant avec modules) ou en supprimant les inscriptions d'abord (étudiant, module).
- **Doublon d'inscription** : vérifié dans le contrôleur (message clair), et garanti par l'index unique de la base (dernier filet de sécurité).

## Problèmes fréquents

| Symptôme | Cause probable | Solution |
|---|---|---|
| `Le type ou nom d'espace de noms 'GestionDepartement' est introuvable` | Le projet n'a pas ce nom | Renommez les `namespace` dans les fichiers, ou recréez le projet avec le bon nom |
| `Le type 'DbContext' est introuvable` | EF6 non installé | Étape 3 |
| `Le nom de la chaîne de connexion 'DepartementContext' est introuvable` | Bloc `connectionStrings` absent ou mal placé | Étape 5, point 5 |
| `Cannot open database "GestionDepartement"` | Script SQL non exécuté, ou autre instance SQL | Étape 4, puis vérifiez `Data Source` dans la chaîne de connexion |
| `Invalid object name 'dbo.ETUDIANTS'` | Un modèle n'a pas `[Table("ETUDIANT")]` | Vérifiez l'attribut `[Table]` du modèle |
| Page introuvable pour `Filieres/Index` | Les fichiers ne sont pas inclus dans le projet | Étape 5, points 2 et 3, puis régénérez |
| Le texte accentué s'affiche mal | Fichier enregistré en ANSI | Enregistrez en UTF-8 (Fichier > Enregistrer sous > Enregistrer avec encodage) |

## À remettre

Voir la section 9 du sujet : code source, script SQL, document de conception (`CONCEPTION.md`, à compléter avec votre schéma), ce guide d'utilisation, jeu de données (inclus dans le script SQL), présentation. N'incluez pas les dossiers `bin`, `obj`, `packages` ni `.vs`.
