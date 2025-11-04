using Microsoft.AspNetCore.Mvc;
using MyMvcLab.Models;

namespace MyMvcLab.Controllers
{
    public class LabController : Controller
    {
        [HttpGet("/info")]
        public IActionResult Info()
        {
            var labData = new LabInfoViewModel
            {
                LabNumber = 1,
                Topic = "Основи ASP.NET MVC",
                Goal = "Опанувати механізм передачі даних з контролера у View.",
                Author = "Круковський Данило Сергійович"
            };

            return View(labData);
        }
    }
}