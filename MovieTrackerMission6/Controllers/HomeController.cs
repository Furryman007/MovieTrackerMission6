using Microsoft.AspNetCore.Mvc;

namespace MovieTrackerMission6.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index() => View();

        public IActionResult Privacy() => View();

        public IActionResult GetToKnowJoel() => View();
    }
}

