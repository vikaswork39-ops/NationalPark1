using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using NationalParkWebApp.Models;
using NationalParkWebApp.Models.ViewModels;
using NationalParkWebApp.Repository.IRepository;

namespace NationalParkWebApp.Controllers;

public class HomeController : Controller
{
    private readonly INationalParkRepository _nationalkparkRepository;
    private readonly ITrailRepository _trailRepository;
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger, ITrailRepository trailRepository,INationalParkRepository nationalParkRepository)
    {
        _logger = logger;
        _trailRepository = trailRepository;
        _nationalkparkRepository = nationalParkRepository;
    }

    public async Task< IActionResult> Index()
    {
        IndexVM indexVM = new IndexVM()
        {
            NationalParkList = await _nationalkparkRepository.GetAllAsync(SD.NationalParkAPIPath),
            TrailList = await _trailRepository.GetAllAsync(SD.TrailAPIPath)
        };
        return View(indexVM);
    }


    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
    public IActionResult Booking()
    {
        return View();
    }
}
