using LearnMVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace LearnMVC.Controllers
{
    public class HomeController : Controller // MVC Controller
    {

        // Master Action
        // View Home
        // Views ==> Home ==> Index.cshtml
        public IActionResult Index()
        {
            return View(); // View --> is Helper Method 
            // will return view with the name of the action [View ==> Index.cshtml ]

            //return View("Hamada"); // will return view with name of (Hamada) [View ==> Hamada.cshtml ]

            //return View(new Movie()); // take a model then return View(new Movie())

            //return View("Hamada", new Movie()); // take a View Name and model 
        }
        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult AboutUs()
        {
            return View();
        }
        public IActionResult ContactUs()
        {
            return View();
        }
    }
}
