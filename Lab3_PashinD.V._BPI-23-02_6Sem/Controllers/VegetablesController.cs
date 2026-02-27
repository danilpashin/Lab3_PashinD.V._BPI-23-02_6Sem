using Microsoft.AspNetCore.Mvc;
using Lab3_PashinD.V._BPI_23_02_6Sem.Models;

namespace Lab3_PashinD.V._BPI_23_02_6Sem.Controllers
{
    public class VegetablesController : Controller
    {
        public ActionResult FirstViewMethod()
        {
            List<Vegetable> veggies = new List<Vegetable>
            {
                new Vegetable { Id = 1, Name = "Картофель" },
                new Vegetable { Id = 2, Name = "Морковь" },
                new Vegetable { Id = 3, Name = "Лук" },
                new Vegetable { Id = 4, Name = "Капуста" },
                new Vegetable { Id = 5, Name = "Свекла" }
            };
            return View(veggies);
        }
        public ActionResult SecondViewMethod()
        {
            List<Vegetable> veggies = new List<Vegetable>
            {
                new Vegetable { Id = 1, Name = "Картофель" },
                new Vegetable { Id = 2, Name = "Морковь" },
                new Vegetable { Id = 3, Name = "Лук" },
                new Vegetable { Id = 4, Name = "Капуста" },
                new Vegetable { Id = 5, Name = "Свекла" }
            };
            var sorted = veggies.OrderBy(v => v.Name).ToList();
            return View(sorted);
        }
    }
}
