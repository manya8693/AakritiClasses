using AakritiClasses.Core.Entities;
using AakritiClasses.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AakritiClasses.Web.Areas.Admin.Controllers
{
        [Area("Admin")]
        [Authorize(Roles = "Admin")]
        public class CoursesController : Controller
        {
            private readonly IRepository<Course> _repo;

            public CoursesController(IRepository<Course> repo)
            {
                _repo = repo;
            }

            public async Task<IActionResult> Index()
                => View(await _repo.GetAllAsync());

            public IActionResult Create() => View();

            [HttpPost]
            public async Task<IActionResult> Create(Course model)
            {
                if (!ModelState.IsValid) return View(model);
                await _repo.AddAsync(model);
                return RedirectToAction(nameof(Index));
            }

            public async Task<IActionResult> Edit(int id)
                => View(await _repo.GetByIdAsync(id));

            [HttpPost]
            public async Task<IActionResult> Edit(Course model)
            {
                await _repo.UpdateAsync(model);
                return RedirectToAction(nameof(Index));
            }

            public async Task<IActionResult> Delete(int id)
            {
                await _repo.DeleteAsync(id);
                return RedirectToAction(nameof(Index));
            }
        }
}
