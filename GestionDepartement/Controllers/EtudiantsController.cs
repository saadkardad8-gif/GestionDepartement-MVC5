using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using GestionDepartement.Helpers;
using GestionDepartement.Models;

namespace GestionDepartement.Controllers
{
    public class EtudiantsController : BaseController
    {
       
        public ActionResult Index(string q, int? idFiliere)
        {
            var requete = db.Etudiants.Include(e => e.Filiere).AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.Trim();
                requete = requete.Where(e => e.Nom.Contains(q) || e.Prenom.Contains(q));
            }
            if (idFiliere.HasValue && idFiliere.Value > 0)
            {
                requete = requete.Where(e => e.IdFiliere == idFiliere.Value);
            }

            ViewBag.ListeFilieres = Listes.Filieres(db, "Toutes les filières", "");
            ViewBag.Q = q;
            return View(requete.OrderBy(e => e.Nom).ThenBy(e => e.Prenom).ToList());
        }

        // Fiche d'un étudiant : filière et modules auxquels il est inscrit.
        public ActionResult Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var etudiant = db.Etudiants
                .Include(e => e.Filiere)
                .Include(e => e.Inscriptions.Select(i => i.Module))
                .FirstOrDefault(e => e.IdEtudiant == id);
            if (etudiant == null) return HttpNotFound();
            return View(etudiant);
        }

        private void ChargerListes()
        {
            ViewBag.ListeFilieres = Listes.Filieres(db, "-- Choisir une filière --");
        }

        public ActionResult Create()
        {
            ChargerListes();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Nom,Prenom,Email,IdFiliere")] Etudiant etudiant)
        {
            if (ModelState.IsValid)
            {
                db.Etudiants.Add(etudiant);
                db.SaveChanges();
                TempData["Message"] = "L'étudiant a été ajouté.";
                return RedirectToAction("Index");
            }
            ChargerListes();
            return View(etudiant);
        }

        public ActionResult Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var etudiant = db.Etudiants.Find(id);
            if (etudiant == null) return HttpNotFound();
            ChargerListes();
            return View(etudiant);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "IdEtudiant,Nom,Prenom,Email,IdFiliere")] Etudiant etudiant)
        {
            if (ModelState.IsValid)
            {
                db.Entry(etudiant).State = EntityState.Modified;
                db.SaveChanges();
                TempData["Message"] = "L'étudiant a été modifié.";
                return RedirectToAction("Index");
            }
            ChargerListes();
            return View(etudiant);
        }

        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var etudiant = db.Etudiants.Include(e => e.Filiere).Include(e => e.Inscriptions).FirstOrDefault(e => e.IdEtudiant == id);
            if (etudiant == null) return HttpNotFound();
            return View(etudiant);
        }

        // On supprime d'abord les inscriptions de l'étudiant : aucune référence orpheline ne reste en base.
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var etudiant = db.Etudiants.Find(id);
            if (etudiant == null) return HttpNotFound();

            db.Inscriptions.RemoveRange(db.Inscriptions.Where(i => i.IdEtudiant == id));
            db.Etudiants.Remove(etudiant);
            db.SaveChanges();
            TempData["Message"] = "L'étudiant et ses inscriptions ont été supprimés.";
            return RedirectToAction("Index");
        }
    }
}
