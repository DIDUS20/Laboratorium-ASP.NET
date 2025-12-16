using laboratorium_3.Models;
using Microsoft.AspNetCore.Mvc;

namespace laboratorium_3.Controllers;

public class PhotoController : Controller
{
    static Dictionary<int, Photo> _photos = new Dictionary<int, Photo>();


    public IActionResult Index()
    {
        return View(_photos);
    }


    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }


    [HttpPost]
    public IActionResult Create(Photo model)
    {
        if (ModelState.IsValid)
        {
            int id = _photos.Keys.Count > 0 ? _photos.Keys.Max() : 0;
            model.Id = id + 1;
            _photos.Add(model.Id, model);
            return RedirectToAction("Index");
        }
        return View(model);
    }


    [HttpGet]
    public IActionResult Details(int id)
    {
        if (_photos.ContainsKey(id))
            return View(_photos[id]);
        return NotFound();
    }


    [HttpGet]
    public IActionResult Edit(int id)
    {
        if (_photos.ContainsKey(id))
            return View(_photos[id]);
        return NotFound();
    }


    [HttpPost]
    public IActionResult Edit(Photo model)
    {
        if (ModelState.IsValid)
        {
            _photos[model.Id] = model;
            return RedirectToAction("Index");
        }
        return View(model);
    }


    [HttpGet]
    public IActionResult Delete(int id)
    {
        if (_photos.ContainsKey(id))
            return View(_photos[id]);
        return NotFound();
    }


    [HttpPost]
    public IActionResult DeleteConfirmed(int id)
    {
        _photos.Remove(id);
        return RedirectToAction("Index");
    }
}