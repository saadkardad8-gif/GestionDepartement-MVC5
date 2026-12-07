

IF DB_ID(N'GestionDepartement') IS NULL
    CREATE DATABASE GestionDepartement;
GO

USE GestionDepartement;
GO



IF OBJECT_ID(N'dbo.FILIERE', N'U') IS NULL
CREATE TABLE dbo.FILIERE (
    IdFiliere   INT IDENTITY(1,1) NOT NULL,
    NomFiliere  NVARCHAR(100)     NOT NULL,
    CONSTRAINT PK_FILIERE PRIMARY KEY (IdFiliere),
    CONSTRAINT UQ_FILIERE_Nom UNIQUE (NomFiliere)
);
GO

IF OBJECT_ID(N'dbo.ETUDIANT', N'U') IS NULL
CREATE TABLE dbo.ETUDIANT (
    IdEtudiant  INT IDENTITY(1,1) NOT NULL,
    Nom         NVARCHAR(80)      NOT NULL,
    Prenom      NVARCHAR(80)      NOT NULL,
    Email       NVARCHAR(120)     NOT NULL,
    IdFiliere   INT               NOT NULL,
    CONSTRAINT PK_ETUDIANT PRIMARY KEY (IdEtudiant),
   
    CONSTRAINT FK_ETUDIANT_FILIERE FOREIGN KEY (IdFiliere) REFERENCES dbo.FILIERE (IdFiliere)
);
GO

IF OBJECT_ID(N'dbo.ENSEIGNANT', N'U') IS NULL
CREATE TABLE dbo.ENSEIGNANT (
    IdEnseignant INT IDENTITY(1,1) NOT NULL,
    Nom          NVARCHAR(80)      NOT NULL,
    Prenom       NVARCHAR(80)      NOT NULL,
    Email        NVARCHAR(120)     NOT NULL,
    CONSTRAINT PK_ENSEIGNANT PRIMARY KEY (IdEnseignant)
);
GO

IF OBJECT_ID(N'dbo.MODULE', N'U') IS NULL
CREATE TABLE dbo.MODULE (
    IdModule      INT IDENTITY(1,1) NOT NULL,
    Intitule      NVARCHAR(120)     NOT NULL,
    VolumeHoraire INT               NOT NULL,
    IdEnseignant  INT               NOT NULL,
    CONSTRAINT PK_MODULE PRIMARY KEY (IdModule),
  
    CONSTRAINT CK_MODULE_VolumeHoraire CHECK (VolumeHoraire > 0),
  
    CONSTRAINT FK_MODULE_ENSEIGNANT FOREIGN KEY (IdEnseignant) REFERENCES dbo.ENSEIGNANT (IdEnseignant)
);
GO

IF OBJECT_ID(N'dbo.INSCRIPTION', N'U') IS NULL
CREATE TABLE dbo.INSCRIPTION (
    IdInscription      INT IDENTITY(1,1) NOT NULL,
    IdEtudiant         INT               NOT NULL,
    IdModule           INT               NOT NULL,
    AnneeUniversitaire NVARCHAR(9)       NOT NULL,   
    CONSTRAINT PK_INSCRIPTION PRIMARY KEY (IdInscription),
   
    CONSTRAINT IX_Inscription_Unique UNIQUE (IdEtudiant, IdModule, AnneeUniversitaire),

    CONSTRAINT FK_INSCRIPTION_ETUDIANT FOREIGN KEY (IdEtudiant) REFERENCES dbo.ETUDIANT (IdEtudiant) ON DELETE CASCADE,
    CONSTRAINT FK_INSCRIPTION_MODULE   FOREIGN KEY (IdModule)   REFERENCES dbo.MODULE (IdModule)     ON DELETE CASCADE
);
GO



IF NOT EXISTS (SELECT 1 FROM dbo.FILIERE)
INSERT INTO dbo.FILIERE (NomFiliere) VALUES
    (N'Génie Informatique'),
    (N'Génie Civil'),
    (N'Gestion et Management'),
    (N'Réseaux et Télécommunications');
GO

IF NOT EXISTS (SELECT 1 FROM dbo.ENSEIGNANT)
INSERT INTO dbo.ENSEIGNANT (Nom, Prenom, Email) VALUES
    (N'Alaoui',    N'Karim',  N'karim.alaoui@demo-univ.ma'),
    (N'Bennani',   N'Salma',  N'salma.bennani@demo-univ.ma'),
    (N'El Idrissi',N'Youssef',N'youssef.elidrissi@demo-univ.ma'),
    (N'Tazi',      N'Nadia',  N'nadia.tazi@demo-univ.ma'),
    (N'Chraibi',   N'Omar',   N'omar.chraibi@demo-univ.ma');
GO

IF NOT EXISTS (SELECT 1 FROM dbo.MODULE)
INSERT INTO dbo.MODULE (Intitule, VolumeHoraire, IdEnseignant)
SELECT v.Intitule, v.Volume, e.IdEnseignant
FROM (VALUES
    (N'Programmation C# et .NET',                45, N'karim.alaoui@demo-univ.ma'),
    (N'Algorithmique et structures de données',  45, N'karim.alaoui@demo-univ.ma'),
    (N'Bases de données SQL Server',             40, N'salma.bennani@demo-univ.ma'),
    (N'Résistance des matériaux',                40, N'youssef.elidrissi@demo-univ.ma'),
    (N'Comptabilité générale',                   30, N'nadia.tazi@demo-univ.ma'),
    (N'Management de projet',                    30, N'nadia.tazi@demo-univ.ma'),
    (N'Réseaux informatiques',                   35, N'omar.chraibi@demo-univ.ma'),
    (N'Cybersécurité fondamentale',              35, N'omar.chraibi@demo-univ.ma')
) AS v(Intitule, Volume, EmailEns)
JOIN dbo.ENSEIGNANT e ON e.Email = v.EmailEns;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.ETUDIANT)
INSERT INTO dbo.ETUDIANT (Nom, Prenom, Email, IdFiliere)
SELECT v.Nom, v.Prenom, v.Email, f.IdFiliere
FROM (VALUES
    (N'Benali',   N'Sara',    N'sara.benali@etu-demo.ma',    N'Génie Informatique'),
    (N'Amrani',   N'Yassine', N'yassine.amrani@etu-demo.ma', N'Génie Informatique'),
    (N'Lahlou',   N'Imane',   N'imane.lahlou@etu-demo.ma',   N'Génie Informatique'),
    (N'Fassi',    N'Mehdi',   N'mehdi.fassi@etu-demo.ma',    N'Génie Informatique'),
    (N'Berrada',  N'Hajar',   N'hajar.berrada@etu-demo.ma',  N'Génie Civil'),
    (N'Ouazzani', N'Anas',    N'anas.ouazzani@etu-demo.ma',  N'Génie Civil'),
    (N'Kettani',  N'Lina',    N'lina.kettani@etu-demo.ma',   N'Génie Civil'),
    (N'Sebti',    N'Reda',    N'reda.sebti@etu-demo.ma',     N'Gestion et Management'),
    (N'Zniber',   N'Ghita',   N'ghita.zniber@etu-demo.ma',   N'Gestion et Management'),
    (N'Mansouri', N'Adam',    N'adam.mansouri@etu-demo.ma',  N'Gestion et Management'),
    (N'Hajji',    N'Salma',   N'salma.hajji@etu-demo.ma',    N'Réseaux et Télécommunications'),
    (N'Idrissi',  N'Ilyas',   N'ilyas.idrissi@etu-demo.ma',  N'Réseaux et Télécommunications'),
    (N'Naciri',   N'Meryem',  N'meryem.naciri@etu-demo.ma',  N'Réseaux et Télécommunications'),
    (N'Skalli',   N'Hamza',   N'hamza.skalli@etu-demo.ma',   N'Réseaux et Télécommunications')
) AS v(Nom, Prenom, Email, NomFiliere)
JOIN dbo.FILIERE f ON f.NomFiliere = v.NomFiliere;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.INSCRIPTION)
INSERT INTO dbo.INSCRIPTION (IdEtudiant, IdModule, AnneeUniversitaire)
SELECT e.IdEtudiant, m.IdModule, v.Annee
FROM (VALUES
    (N'sara.benali@etu-demo.ma',    N'Programmation C# et .NET',               N'2025-2026'),
    (N'sara.benali@etu-demo.ma',    N'Bases de données SQL Server',            N'2025-2026'),
    (N'sara.benali@etu-demo.ma',    N'Algorithmique et structures de données', N'2024-2025'),
    (N'yassine.amrani@etu-demo.ma', N'Programmation C# et .NET',               N'2025-2026'),
    (N'yassine.amrani@etu-demo.ma', N'Algorithmique et structures de données', N'2025-2026'),
    (N'imane.lahlou@etu-demo.ma',   N'Programmation C# et .NET',               N'2025-2026'),
    (N'imane.lahlou@etu-demo.ma',   N'Bases de données SQL Server',            N'2025-2026'),
    (N'mehdi.fassi@etu-demo.ma',    N'Bases de données SQL Server',            N'2025-2026'),
    (N'mehdi.fassi@etu-demo.ma',    N'Cybersécurité fondamentale',             N'2025-2026'),
    (N'hajar.berrada@etu-demo.ma',  N'Résistance des matériaux',               N'2025-2026'),
    (N'anas.ouazzani@etu-demo.ma',  N'Résistance des matériaux',               N'2025-2026'),
    (N'anas.ouazzani@etu-demo.ma',  N'Management de projet',                   N'2024-2025'),
    (N'lina.kettani@etu-demo.ma',   N'Résistance des matériaux',               N'2025-2026'),
    (N'lina.kettani@etu-demo.ma',   N'Management de projet',                   N'2025-2026'),
    (N'reda.sebti@etu-demo.ma',     N'Comptabilité générale',                  N'2025-2026'),
    (N'reda.sebti@etu-demo.ma',     N'Management de projet',                   N'2025-2026'),
    (N'ghita.zniber@etu-demo.ma',   N'Comptabilité générale',                  N'2025-2026'),
    (N'adam.mansouri@etu-demo.ma',  N'Comptabilité générale',                  N'2024-2025'),
    (N'adam.mansouri@etu-demo.ma',  N'Management de projet',                   N'2025-2026'),
    (N'salma.hajji@etu-demo.ma',    N'Réseaux informatiques',                  N'2025-2026'),
    (N'salma.hajji@etu-demo.ma',    N'Cybersécurité fondamentale',             N'2025-2026'),
    (N'ilyas.idrissi@etu-demo.ma',  N'Réseaux informatiques',                  N'2025-2026'),
    (N'meryem.naciri@etu-demo.ma',  N'Réseaux informatiques',                  N'2025-2026'),
    (N'hamza.skalli@etu-demo.ma',   N'Cybersécurité fondamentale',             N'2025-2026'),
    (N'hamza.skalli@etu-demo.ma',   N'Bases de données SQL Server',            N'2024-2025')
) AS v(EmailEtu, Intitule, Annee)
JOIN dbo.ETUDIANT e ON e.Email = v.EmailEtu
JOIN dbo.MODULE   m ON m.Intitule = v.Intitule;
GO

SELECT (SELECT COUNT(*) FROM dbo.FILIERE)     AS Filieres,
       (SELECT COUNT(*) FROM dbo.ETUDIANT)    AS Etudiants,
       (SELECT COUNT(*) FROM dbo.ENSEIGNANT)  AS Enseignants,
       (SELECT COUNT(*) FROM dbo.MODULE)      AS Modules,
       (SELECT COUNT(*) FROM dbo.INSCRIPTION) AS Inscriptions;
GO
