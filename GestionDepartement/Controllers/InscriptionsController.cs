using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using GestionDepartement.Helpers;
using GestionDepartement.Models;

namespace GestionDepartement.Controllers
{
    public class InscriptionsController : BaseController
    {
        // Liste des inscriptions, filtrable par année universitaire, module et étudiant.
        public ActionResult Index(string annee, int? idModule, int? idEtudiant)
        {
            var requete = db.Inscriptions.Include(i => i.Etudiant).Include(i => i.Module).AsQueryable();

            if (!string.IsNullOrWhiteSpace(annee))
            {
                requete = requete.Where(i => i.AnneeUniversitaire == annee);
            }
            if (idModule.HasValue && idModule.Value > 0)
            {
                requete = requete.Where(i => i.IdModule == idModule.Value);
            }
            if (idEtudiant.HasValue && idEtudiant.Value > 0)
            {
                requete = requete.Where(i => i.IdEtudiant == idEtudiant.Value);
            }

            var annees = db.Inscriptions.Select(i => i.AnneeUniversitaire).Distinct().OrderByDescending(a => a).ToList();
            var listeAnnees = new List<SelectListItem> { new SelectListItem { Value = "", Text = "Toutes les années" } };
            listeAnnees.AddRange(annees.Select(a => new SelectListItem { Value = a, Text = a }));

            ViewBag.ListeAnnees = listeAnnees;
            ViewBag.ListeModules = Listes.Modules(db, "Tous les modules", "");
            ViewBag.ListeEtudiants = Listes.Etudiants(db, "Tous les étudiants", "");

            return View(requete.OrderByDescending(i => i.AnneeUniversitaire).ThenBy(i => i.Etudiant.Nom).ThenBy(i => i.Etudiant.Prenom).ToList());
        }

        private void ChargerListes()
        {
            ViewBag.ListeEtudiants = Listes.Etudiants(db, "-- Choisir un étudiant --");
            ViewBag.ListeModules = Listes.Modules(db, "-- Choisir un module --");
        }

        // Année universitaire en cours : de septembre à décembre on est dans N-N+1, sinon dans N-1-N.
        private static string AnneeCourante()
        {
            var aujourdhui = DateTime.Today;
            int debut = aujourdhui.Month >= 9 ? aujourdhui.Year : aujourdhui.Year - 1;
            return debut + "-" + (debut + 1);
        }

        // Deux années consécutives : 2025-2026 est valide, 2025-2027 ne l'est pas.
        private static bool AnneesConsecutives(string annee)
        {
            int debut, fin;
            if (annee == null || annee.Length != 9) return false;
            if (!int.TryParse(annee.Substring(0, 4), out debut)) return false;
            if (!int.TryParse(annee.Substring(5, 4), out fin)) return false;
            return fin == debut + 1;
        }

        // Les paramètres permettent de préremplir le formulaire depuis la fiche d'un étudiant ou d'un module.
        public ActionResult Create(int? idEtudiant, int? idModule)
        {
            ChargerListes();
            var inscription = new Inscription
            {
                IdEtudiant = idEtudiant ?? 0,
                IdModule = idModule ?? 0,
                AnneeUniversitaire = AnneeCourante()
            };
            return View(inscription);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "IdEtudiant,IdModule,AnneeUniversitaire")] Inscription inscription)
        {
            if (ModelState.IsValid)
            {
                if (!AnneesConsecutives(inscription.AnneeUniversitaire))
                {
                    ModelState.AddModelError("AnneeUniversitaire", "Les deux années doivent se suivre, par exemple 2025-2026.");
                }
                else if (db.Inscriptions.Any(i => i.IdEtudiant == inscription.IdEtudiant
                                               && i.IdModule == inscription.IdModule
                                               && i.AnneeUniversitaire == inscription.AnneeUniversitaire))
                {
                    // Règle de gestion : pas de doublon étudiant + module + année.
                    ModelState.AddModelError("", "Cet étudiant est déjà inscrit à ce module pour cette année universitaire.");
                }
                else
                {
                    try
                    {
                        db.Inscriptions.Add(inscription);
                        db.SaveChanges();
                        TempData["Message"] = "L'inscription a été enregistrée.";
                        return RedirectToAction("Index", new { annee = inscription.AnneeUniversitaire });
                    }
                    catch (DbUpdateException)
                    {
                        // Dernier filet de sécurité : l'index unique de la base a refusé l'enregistrement.
                        ModelState.AddModelError("", "L'inscription n'a pas pu être enregistrée : elle existe déjà ou l'étudiant ou le module n'existe plus.");
                    }
                }
            }
            ChargerListes();
            return View(inscription);
        }

        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var inscription = db.Inscriptions.Include(i => i.Etudiant).Include(i => i.Module).FirstOrDefault(i => i.IdInscription == id);
            if (inscription == null) return HttpNotFound();
            return View(inscription);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var inscription = db.Inscriptions.Find(id);
            if (inscription == null) return HttpNotFound();

            db.Inscriptions.Remove(inscription);
            db.SaveChanges();
            TempData["Message"] = "L'inscription a été supprimée.";
            return RedirectToAction("Index");
        }
    }
}
