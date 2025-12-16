using Microsoft.AspNetCore.Mvc;
using Laboratorium_1.Models;

namespace Laboratorium_1.Controllers
{
    public class BirthController : Controller
    {
        public IActionResult Form()
        {
            return View();
        }


        [HttpPost]
        public IActionResult Result([FromForm] Birth model)
        {
            if (!model.IsValid())
            {
                return View("Error");
            }
            return View(model);
        }
        
    }
}
