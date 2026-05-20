using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebApplication1.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Analyze(string choice)
        {
            string resultTitle = "";
            string resultDescription = "";

            if (choice == "Ocean")
            {
                resultTitle = "The Deep Thinker (Ocean)";
                resultDescription = "You value clarity, inner peace, and emotional depth. Like the ocean, you prefer stillness and discipline over chaotic environments.";
            }
            else if (choice == "Forest")
            {
                resultTitle = "The Grounded Explorer (Forest)";
                resultDescription = "You are resilient, deeply connected to your roots, and find focus in nature and open-air environments. You prefer structured growth and solitude.";
            }

            else if (choice == "Mountains")
            {
                resultTitle = "The High Achiever (Mountains)";
                resultDescription = "You thrive on challenges, setting monumental goals, and maintaining a high vantage point of discipline and long-term authority.";
            }

            ViewBag.ResultTitle = resultTitle;
            ViewBag.ResultDescription = resultDescription;
            return View("Result");
        }
    }
}