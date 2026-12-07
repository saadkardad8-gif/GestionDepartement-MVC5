using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using GestionDepartement.Models;

namespace GestionDepartement.Controllers
{
    public class EnseignantsController : BaseController
    {
    .
        public ActionResult Index(string q)
        {
            var requete = db.Enseignants.Include(e => e.Modules).AsQueryable();
            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.Trim();
                requete = requete.Where(e => e.Nom.Contains(q) || e.Prenom.Contains(q));
            }
            ViewBag.Q = q;
            return View(requete.OrderBy(e => e.Nom).ThenBy(e => e.Prenom).ToList());
        }

       
        public ActionResult Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var enseignant = db.Enseignants.Include(e => e.Modules).FirstOrDefault(e => e.IdEnseignant == id);
            if (enseignant == null) return HttpNotFound();
            return View(enseignant);
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Nom,Prenom,Email")] Enseignant enseignant)
        {
            if (ModelState.IsValid)
            {
                db.Enseignants.Add(enseignant);
                db.SaveChanges();
                TempData["Message"] = "L'enseignant a été ajouté.";
                return RedirectToAction("Index");
            }
            return View(enseignant);
        }

        public ActionResult Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var enseignant = db.Enseignants.Find(id);
            if (enseignant == null) return HttpNotFound();
            return View(enseignant);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "IdEnseignant,Nom,Prenom,Email")] Enseignant enseignant)
        {
            if (ModelState.IsValid)
            {
                db.Entry(enseignant).State = EntityState.Modified;
                db.SaveChanges();
                TempData["Message"] = "L'enseignant a été modifié.";
                return RedirectToAction("Index");
            }
            return View(enseignant);
        }

        // Un enseignant responsable d'au moins un module ne peut pas être supprimé.
        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var enseignant = db.Enseignants.Include(e => e.Modules).FirstOrDefault(e => e.IdEnseignant == id);
            if (enseignant == null) return HttpNotFound();
            return View(enseignant);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var enseignant = db.Enseignants.Include(e => e.Modules).FirstOrDefault(e => e.IdEnseignant == id);
            if (enseignant == null) return HttpNotFound();

            if (enseignant.Modules.Any())
            {
                ModelState.AddModelError("", "Suppression impossible : cet enseignant est responsable de " + enseignant.Modules.Count + " module(s). Changez d'abord le responsable de ces modules.");
                return View(enseignant);
            }

            db.Enseignants.Remove(enseignant);
            db.SaveChanges();
            TempData["Message"] = "L'enseignant a été supprimé.";
            return RedirectToAction("Index");
        }
    }
}
