using System.Web.Mvc;
using GestionDepartement.Models;

namespace GestionDepartement.Controllers
{
    
    public abstract class BaseController : Controller
    {
        protected readonly DepartementContext db = new DepartementContext();

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
