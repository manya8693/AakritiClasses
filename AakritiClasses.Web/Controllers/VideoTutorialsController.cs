using AakritiClasses.Core.Entities;
using AakritiClasses.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AakritiClasses.Web.Controllers
{
    public class VideoTutorialsController : Controller
    {
        private readonly IRepository<VideoTutorial> _repo;

        public VideoTutorialsController(IRepository<VideoTutorial> repo)
        {
            _repo = repo;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _repo.GetAllAsync());
        }
    }
}
