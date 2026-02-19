using Microsoft.AspNetCore.Mvc;

namespace AakritiClasses.Web.Areas.Admin.Controllers
{
    public class BlogsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
