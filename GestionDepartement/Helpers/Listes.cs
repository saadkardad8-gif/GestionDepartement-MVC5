using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using GestionDepartement.Models;

namespace GestionDepartement.Helpers
{
    /// <summary>Construit les listes déroulantes (filière, enseignant, étudiant, module).</summary>
    public static class Listes
    {
        private static List<SelectListItem> AvecPremiereLigne(string texte, string valeur, IEnumerable<SelectListItem> lignes)
        {
            var liste = new List<SelectListItem> { new SelectListItem { Value = valeur, Text = texte } };
            liste.AddRange(lignes);
            return liste;
        }

        /// <param name="premiereLigne">Texte de la première ligne (« Choisir… » ou « Toutes… »).</param>
        /// <param name="valeurVide">"0" pour un formulaire (valeur refusée par la validation), "" pour un filtre.</param>
        public static List<SelectListItem> Filieres(DepartementContext db, string premiereLigne, string valeurVide = "0")
        {
            var lignes = db.Filieres.OrderBy(f => f.NomFiliere).ToList()
                .Select(f => new SelectListItem { Value = f.IdFiliere.ToString(), Text = f.NomFiliere });
            return AvecPremiereLigne(premiereLigne, valeurVide, lignes);
        }

        public static List<SelectListItem> Enseignants(DepartementContext db, string premiereLigne, string valeurVide = "0")
        {
            var lignes = db.Enseignants.OrderBy(e => e.Nom).ThenBy(e => e.Prenom).ToList()
                .Select(e => new SelectListItem { Value = e.IdEnseignant.ToString(), Text = e.Nom + " " + e.Prenom });
            return AvecPremiereLigne(premiereLigne, valeurVide, lignes);
        }

        public static List<SelectListItem> Etudiants(DepartementContext db, string premiereLigne, string valeurVide = "0")
        {
            var lignes = db.Etudiants.OrderBy(e => e.Nom).ThenBy(e => e.Prenom).ToList()
                .Select(e => new SelectListItem { Value = e.IdEtudiant.ToString(), Text = e.Nom + " " + e.Prenom });
            return AvecPremiereLigne(premiereLigne, valeurVide, lignes);
        }

        public static List<SelectListItem> Modules(DepartementContext db, string premiereLigne, string valeurVide = "0")
        {
            var lignes = db.Modules.OrderBy(m => m.Intitule).ToList()
                .Select(m => new SelectListItem { Value = m.IdModule.ToString(), Text = m.Intitule });
            return AvecPremiereLigne(premiereLigne, valeurVide, lignes);
        }
    }
}
