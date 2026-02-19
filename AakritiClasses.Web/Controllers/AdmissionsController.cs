using AakritiClasses.Core.Entities;
using Microsoft.AspNetCore.Mvc;

namespace AakritiClasses.Web.Controllers
{
    public class AdmissionsController : Controller
    {
        [HttpPost]
        public async Task<IActionResult> Apply(Admission model)
        {
            if (!ModelState.IsValid) return View(model);

            //await _repo.AddAsync(model);
            return RedirectToAction("Success");
        }
    }
}
