using AakritiClasses.Core.Entities;
using AakritiClasses.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AakritiClasses.Web.Controllers
{
    public class CoursesController : Controller
    {
        private readonly IRepository<Course> _repo;

        public CoursesController(IRepository<Course> repo)
        {
            _repo = repo;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _repo.GetAllAsync());
        }
    }
}
