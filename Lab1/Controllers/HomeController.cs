using Lab1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Lab1.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            ViewData["LabNum"] = "Лабораторная работа №2";

            var items = new List<ListDemo>
            {
                new ListDemo { Id = 1, Name = "Элемент 1" },
                new ListDemo { Id = 2, Name = "Элемент 2" },
                new ListDemo { Id = 3, Name = "Элемент 3" },
                new ListDemo { Id = 4, Name = "Элемент 4" },
                new ListDemo { Id = 5, Name = "Элемент 5" }
            };

            ViewBag.DemoList = new SelectList(items, "Id", "Name");

            ViewBag.Items = items;

            return View();
        }
    }
}
