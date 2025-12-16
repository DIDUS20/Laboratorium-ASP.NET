using laboratorium_4.Models;
using Microsoft.AspNetCore.Mvc;
using laboratorium_4.Models;

namespace laboratorium_4.Controllers
{
    public class PhotoController : Controller
    {
        private readonly IPhotoService _photoService;

        public PhotoController(IPhotoService photoService)
        {
            _photoService = photoService;
        }

        // =======================
        // INDEX – lista zdjęć
        // =======================
        public IActionResult Index()
        {
            var photos = _photoService.GetAll();
            return View(photos);
        }

        // =======================
        // CREATE – GET
        // =======================
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // =======================
        // CREATE – POST
        // =======================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Photo model)
        {
            if (ModelState.IsValid)
            {
                _photoService.Add(model);
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        // =======================
        // DETAILS – GET
        // =======================
        [HttpGet]
        public IActionResult Details(int id)
        {
            var photo = _photoService.GetById(id);
            if (photo == null)
                return NotFound();

            return View(photo);
        }

        // =======================
        // EDIT – GET
        // =======================
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var photo = _photoService.GetById(id);
            if (photo == null)
                return NotFound();

            return View(photo);
        }

        // =======================
        // EDIT – POST
        // =======================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Photo model)
        {
            if (ModelState.IsValid)
            {
                var success = _photoService.Update(model);
                if (!success)
                    return NotFound();

                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        // =======================
        // DELETE – GET (potwierdzenie)
        // =======================
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var photo = _photoService.GetById(id);
            if (photo == null)
                return NotFound();

            return View(photo);
        }

        // =======================
        // DELETE – POST (faktyczne usunięcie)
        // =======================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var success = _photoService.Delete(id);
            if (!success)
                return NotFound();

            return RedirectToAction(nameof(Index));
        }
    }
}
