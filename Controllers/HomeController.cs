using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PortfolioApp2.Models;

namespace PortfolioApp2.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(
            new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier }
        );
    }

    [HttpGet]
    [Route("bio")]
    public IActionResult Bio()
    {
        return View();
    }

    [HttpGet]
    [Route("about")]
    public IActionResult About()
    {
        return View();
    }

    [HttpGet]
    [Route("contact")]
    public IActionResult Contact()
    {
        return View();
    }

    [HttpGet]
    [Route("blog")]
    public IActionResult Blog()
    {
        return View();
    }

    [HttpGet]
    [Route("blog/post/1")]
    public IActionResult BlogPost1()
    {
        return View();
    }

    [HttpGet]
    [Route("blog/post/2")]
    public IActionResult BlogPost2()
    {
        return View();
    }

    [HttpGet]
    [Route("blog/post/3")]
    public IActionResult BlogPost3()
    {
        return View();
    }

    [HttpGet]
    [Route("blog/post/topsecret")]
    public IActionResult TopSecret()
    {
        return View();
    }
}
