using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using GestionDepartement.Helpers;
using GestionDepartement.Models;

namespace GestionDepartement.Controllers
{
    public class ModulesController : BaseController
    {
        // Liste avec recherche par intitulé.
        public ActionResult Index(string q)
        {
            var requete = db.Modules.Include(m => m.Enseignant).AsQueryable();
            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.Trim();
                requete = requete.Where(m => m.Intitule.Contains(q));
            }
            ViewBag.Q = q;
            return View(requete.OrderBy(m => m.Intitule).ToList());
        }

        // Un module, son enseignant responsable et les étudiants inscrits.
        public ActionResult Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var module = db.Modules
                .Include(m => m.Enseignant)
                .Include(m => m.Inscriptions.Select(i => i.Etudiant))
                .FirstOrDefault(m => m.IdModule == id);
            if (module == null) return HttpNotFound();
            return View(module);
        }

        private void ChargerListes()
        {
            ViewBag.ListeEnseignants = Listes.Enseignants(db, "-- Choisir un enseignant --");
        }

        public ActionResult Create()
        {
            ChargerListes();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Intitule,VolumeHoraire,IdEnseignant")] Module module)
        {
            if (ModelState.IsValid)
            {
                db.Modules.Add(module);
                db.SaveChanges();
                TempData["Message"] = "Le module a été ajouté.";
                return RedirectToAction("Index");
            }
            ChargerListes();
            return View(module);
        }

        public ActionResult Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var module = db.Modules.Find(id);
            if (module == null) return HttpNotFound();
            ChargerListes();
            return View(module);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "IdModule,Intitule,VolumeHoraire,IdEnseignant")] Module module)
        {
            if (ModelState.IsValid)
            {
                db.Entry(module).State = EntityState.Modified;
                db.SaveChanges();
                TempData["Message"] = "Le module a été modifié.";
                return RedirectToAction("Index");
            }
            ChargerListes();
            return View(module);
        }

        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var module = db.Modules.Include(m => m.Enseignant).Include(m => m.Inscriptions).FirstOrDefault(m => m.IdModule == id);
            if (module == null) return HttpNotFound();
            return View(module);
        }

        // On supprime d'abord les inscriptions au module : aucune référence orpheline ne reste en base.
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var module = db.Modules.Find(id);
            if (module == null) return HttpNotFound();

            db.Inscriptions.RemoveRange(db.Inscriptions.Where(i => i.IdModule == id));
            db.Modules.Remove(module);
            db.SaveChanges();
            TempData["Message"] = "Le module et ses inscriptions ont été supprimés.";
            return RedirectToAction("Index");
        }
    }
}
