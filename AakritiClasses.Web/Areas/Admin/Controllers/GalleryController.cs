using Microsoft.AspNetCore.Mvc;

namespace AakritiClasses.Web.Areas.Admin.Controllers
{
    public class GalleryController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
