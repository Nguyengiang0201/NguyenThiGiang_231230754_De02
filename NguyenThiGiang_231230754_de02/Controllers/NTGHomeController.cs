using Microsoft.AspNetCore.Mvc;
using NguyenThiGiang_231230754_de02.Models;
using System.Diagnostics;

namespace NguyenThiGiang_231230754_de02.Controllers
{
    public class NTGHomeController : Controller
    {
        private readonly ILogger<NTGHomeController> _logger;

        public NTGHomeController(ILogger<NTGHomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult NTGIndex()
        {
            return View();
        }

        public IActionResult NTGPrivacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult NTGError()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
