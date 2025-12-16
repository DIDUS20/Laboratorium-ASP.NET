using laboratorium_5.Models;
using laboratorium_5.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace laboratorium_5.Controllers
{
    public class PhotoController : Controller
    {
        private readonly IPhotoService _photoService;
        private readonly IAuthorService _authorService;

        public PhotoController(IPhotoService photoService, IAuthorService authorService)
        {
            _photoService = photoService;
            _authorService = authorService;
        }

        public IActionResult Index(int page = 1, int pageSize = 10)
        {
            var allPhotos = _photoService.FindAll();

            // Obliczamy ile stron
            int totalPhotos = allPhotos.Count;
            int totalPages = (int)Math.Ceiling(totalPhotos / (double)pageSize);

            // Pobieramy dane tylko dla bieżącej strony
            var photos = allPhotos
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;

            return View(photos);
        }


        [HttpGet]
        public IActionResult Details(int id)
        {
            var photo = _photoService.FindById(id);
            if (photo == null) return NotFound();
            return View(photo);
        }

        [HttpGet]
        public IActionResult Create()
        {
            // Pobierz autorów i przekaż do widoku
            ViewBag.Authors = new SelectList(
                _authorService.FindAll(),
                "Id",
                "Name"
            );

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Photo model)
        {
            // Ignorujemy pole Created, bo ustawi je serwis
            ModelState.Remove(nameof(Photo.Created));

            // Dodajemy zdjęcie przez serwis
            _photoService.Add(model);

            return RedirectToAction(nameof(Index));
        }


        // Formularz edycji zdjęcia
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var photo = _photoService.FindById(id);
            if (photo == null) return NotFound();

            PopulateAuthorsSelectList(photo.AuthorId);
            return View(photo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Photo model)
        {
            ModelState.Remove(nameof(Photo.Created));

            /*if (!ModelState.IsValid)
            {
                PopulateAuthorsSelectList(model.AuthorId);
                return View(model);
            }*/

            var success = _photoService.Update(model);
            if (!success) return NotFound();

            return RedirectToAction(nameof(Index));
        }

        // Formularz usunięcia zdjęcia
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var photo = _photoService.FindById(id);
            if (photo == null) return NotFound();
            return View(photo);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var success = _photoService.Delete(id);
            if (!success) return NotFound();
            return RedirectToAction(nameof(Index));
        }

        // --- Metoda pomocnicza do listy autorów ---
        private void PopulateAuthorsSelectList(int? selectedId = null)
        {
            ViewBag.Authors = new SelectList(
                _authorService.FindAll(),
                "Id",
                "Name",
                selectedId
            );
        }

    }
}

