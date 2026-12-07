using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using GestionDepartement.Models;

namespace GestionDepartement.Controllers
{
    public class FilieresController : BaseController
    {
        // Liste des filières avec le nombre d'étudiants.
        public ActionResult Index()
        {
            var filieres = db.Filieres.Include(f => f.Etudiants).OrderBy(f => f.NomFiliere).ToList();
            return View(filieres);
        }

        // Une filière et les étudiants qui lui sont associés.
        public ActionResult Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var filiere = db.Filieres.Include(f => f.Etudiants).FirstOrDefault(f => f.IdFiliere == id);
            if (filiere == null) return HttpNotFound();
            return View(filiere);
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "NomFiliere")] Filiere filiere)
        {
            if (ModelState.IsValid)
            {
                if (db.Filieres.Any(f => f.NomFiliere == filiere.NomFiliere))
                {
                    ModelState.AddModelError("NomFiliere", "Une filière portant ce nom existe déjà.");
                }
                else
                {
                    db.Filieres.Add(filiere);
                    db.SaveChanges();
                    TempData["Message"] = "La filière a été ajoutée.";
                    return RedirectToAction("Index");
                }
            }
            return View(filiere);
        }

        public ActionResult Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var filiere = db.Filieres.Find(id);
            if (filiere == null) return HttpNotFound();
            return View(filiere);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "IdFiliere,NomFiliere")] Filiere filiere)
        {
            if (ModelState.IsValid)
            {
                if (db.Filieres.Any(f => f.NomFiliere == filiere.NomFiliere && f.IdFiliere != filiere.IdFiliere))
                {
                    ModelState.AddModelError("NomFiliere", "Une filière portant ce nom existe déjà.");
                }
                else
                {
                    db.Entry(filiere).State = EntityState.Modified;
                    db.SaveChanges();
                    TempData["Message"] = "La filière a été modifiée.";
                    return RedirectToAction("Index");
                }
            }
            return View(filiere);
        }

        // Page de confirmation. Une filière utilisée par des étudiants ne peut pas être supprimée.
        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var filiere = db.Filieres.Include(f => f.Etudiants).FirstOrDefault(f => f.IdFiliere == id);
            if (filiere == null) return HttpNotFound();
            return View(filiere);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var filiere = db.Filieres.Include(f => f.Etudiants).FirstOrDefault(f => f.IdFiliere == id);
            if (filiere == null) return HttpNotFound();

            if (filiere.Etudiants.Any())
            {
                ModelState.AddModelError("", "Suppression impossible : " + filiere.Etudiants.Count + " étudiant(s) sont rattachés à cette filière.");
                return View(filiere);
            }

            db.Filieres.Remove(filiere);
            db.SaveChanges();
            TempData["Message"] = "La filière a été supprimée.";
            return RedirectToAction("Index");
        }
    }
}
