using AakritiClasses.Core.Entities;
using AakritiClasses.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class VideoTutorialsController : Controller
{
    private readonly IRepository<VideoTutorial> _repo;

    public VideoTutorialsController(IRepository<VideoTutorial> repo)
    {
        _repo = repo;
    }

    public async Task<IActionResult> Index()
        => View(await _repo.GetAllAsync());

    public IActionResult Create() => View();

    [HttpPost]
    public async Task<IActionResult> Create(VideoTutorial model)
    {
        await _repo.AddAsync(model);
        return RedirectToAction(nameof(Index));
    }
}
