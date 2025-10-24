using System.Diagnostics;
using cnkt_231220914_de02.Models;
using Microsoft.AspNetCore.Mvc;

namespace cnkt_231220914_de02.Controllers
{
    public class cnktHomeController : Controller
    {
        private readonly ILogger<cnktHomeController> _logger;

        public cnktHomeController(ILogger<cnktHomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult cnktIndex()
        {
            return View();
        }

        public IActionResult cnktPrivacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult cnktError()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public IActionResult cnktAbout()
        {
            return View();
        }

    }
}
