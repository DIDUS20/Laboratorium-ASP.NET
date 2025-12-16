namespace laboratorium_5.Controllers
{
    using global::laboratorium_5.Models;
    using global::laboratorium_5.Services;
    using Microsoft.AspNetCore.Mvc;

    namespace laboratorium_5.Controllers
    {
        public class AuthorController : Controller
        {
            private readonly IAuthorService _authorService;

            public AuthorController(IAuthorService authorService)
            {
                _authorService = authorService;
            }

            public IActionResult Index()
            {
                var authors = _authorService.FindAll();
                return View(authors);
            }

            [HttpGet]
            public IActionResult Create()
            {
                return View();
            }

            [HttpPost]
            public IActionResult Create(Author model)
            {
                if (!ModelState.IsValid)
                    return View(model);

                _authorService.Add(model);
                return RedirectToAction(nameof(Index));
            }
        }
    }

}
