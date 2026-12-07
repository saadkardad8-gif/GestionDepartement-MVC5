using System.Linq;
using System.Web.Mvc;

namespace GestionDepartement.Controllers
{
    public class HomeController : BaseController
    {
        // Page d'accueil : présentation de l'application et quelques chiffres.
        public ActionResult Index()
        {
            ViewBag.NbFilieres = db.Filieres.Count();
            ViewBag.NbEtudiants = db.Etudiants.Count();
            ViewBag.NbEnseignants = db.Enseignants.Count();
            ViewBag.NbModules = db.Modules.Count();
            ViewBag.NbInscriptions = db.Inscriptions.Count();
            return View();
        }
    }
}
