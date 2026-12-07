# Document de conception

## Entités et attributs

| Table | Attributs | Clés et contraintes |
|---|---|---|
| FILIERE | IdFiliere, NomFiliere | PK IdFiliere ; NomFiliere obligatoire et unique |
| ETUDIANT | IdEtudiant, Nom, Prenom, Email, IdFiliere | PK IdEtudiant ; FK IdFiliere vers FILIERE ; tous les champs obligatoires |
| ENSEIGNANT | IdEnseignant, Nom, Prenom, Email | PK IdEnseignant ; tous les champs obligatoires |
| MODULE | IdModule, Intitule, VolumeHoraire, IdEnseignant | PK IdModule ; FK IdEnseignant vers ENSEIGNANT ; VolumeHoraire > 0 |
| INSCRIPTION | IdInscription, IdEtudiant, IdModule, AnneeUniversitaire | PK IdInscription ; FK vers ETUDIANT et MODULE ; unicité de (IdEtudiant, IdModule, AnneeUniversitaire) |

## Relations

- Une filière a plusieurs étudiants ; un étudiant appartient à une seule filière (1-N).
- Un enseignant est responsable de plusieurs modules ; un module a un seul enseignant responsable (1-N).
- Un étudiant suit plusieurs modules et un module accueille plusieurs étudiants (N-N), matérialisé par INSCRIPTION.

## Schéma

```mermaid
erDiagram
    FILIERE ||--o{ ETUDIANT : regroupe
    ENSEIGNANT ||--o{ MODULE : "est responsable de"
    ETUDIANT ||--o{ INSCRIPTION : possede
    MODULE ||--o{ INSCRIPTION : concerne

    FILIERE {
        int IdFiliere PK
        string NomFiliere
    }
    ETUDIANT {
        int IdEtudiant PK
        string Nom
        string Prenom
        string Email
        int IdFiliere FK
    }
    ENSEIGNANT {
        int IdEnseignant PK
        string Nom
        string Prenom
        string Email
    }
    MODULE {
        int IdModule PK
        string Intitule
        int VolumeHoraire
        int IdEnseignant FK
    }
    INSCRIPTION {
        int IdInscription PK
        int IdEtudiant FK
        int IdModule FK
        string AnneeUniversitaire
    }
```

## Règles de gestion et où elles sont appliquées

| Règle du sujet | Base de données | Application |
|---|---|---|
| 1. Un étudiant a une seule filière | `IdFiliere` NOT NULL + FK | Liste déroulante obligatoire (`Range` dans `Etudiant.cs`) |
| 2. Un module a un enseignant responsable | `IdEnseignant` NOT NULL + FK | Liste déroulante obligatoire (`Module.cs`) |
| 3. Une inscription = un étudiant, un module, une année | 3 colonnes NOT NULL + 2 FK | Formulaire d'inscription (`InscriptionsController`) |
| 4. Pas de doublon d'inscription | `UNIQUE (IdEtudiant, IdModule, AnneeUniversitaire)` | Vérification avant l'ajout + message clair |
| 5. Volume horaire strictement positif | `CHECK (VolumeHoraire > 0)` | `[Range(1, 1000)]` dans `Module.cs` |
| 6. Champs obligatoires non vides | `NOT NULL` | `[Required]` dans les modèles |
| 7. Pas de références orphelines | FK sans cascade (filière, enseignant) ; cascade pour INSCRIPTION | Refus avec message pour filière et enseignant ; suppression des inscriptions avec l'étudiant ou le module |

## Architecture

- **Modèles** (`Models/`) : classes C# des entités + `DepartementContext` (Entity Framework 6).
- **Contrôleurs** (`Controllers/`) : une classe par entité, avec les actions Index, Details, Create, Edit, Delete.
- **Vues** (`Views/`) : pages Razor avec Bootstrap 3.
- **Base** : SQL Server (LocalDB), créée par le script `BaseDeDonnees/01-creation-et-donnees.sql`.

## Décisions de conception

- Les noms des tables et des colonnes du sujet sont conservés. Les classes C# utilisent `[Table("FILIERE")]` pour faire le lien avec ces noms.
- Les clés primaires s'appellent `IdFiliere`, `IdEtudiant`, etc. et non `Id` : l'attribut `[Key]` le déclare explicitement.
- Entity Framework ne crée pas la base (initialiseur désactivé) : le script SQL est la référence.
- L'année universitaire est une chaîne `AAAA-AAAA`, contrôlée par expression régulière et par la règle « deux années consécutives ».

## Répartition des tâches (à compléter)

| Membre | Tâches |
|---|---|
| | |
| | |
| | |

## Difficultés rencontrées (à compléter)

-
