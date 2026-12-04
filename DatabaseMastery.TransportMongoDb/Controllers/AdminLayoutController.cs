using Microsoft.AspNetCore.Mvc;

namespace DatabaseMastery.TransportMongoDb.Controllers
{
    public class AdminLayoutController : Controller
    {
        
        public ActionResult Index()
        {
            return View();
        }

    }
}
