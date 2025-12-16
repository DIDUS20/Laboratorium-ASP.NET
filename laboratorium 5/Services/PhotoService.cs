using Data;
using laboratorium_5.Mappers;
using laboratorium_5.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace laboratorium_5.Services
{
    public class PhotoService : IPhotoService
    {
        private readonly AppDbContext _context;

        public PhotoService(AppDbContext context)
        {
            _context = context;
        }

        // Dodaje zdjęcie
        public void Add(Photo photo)
        {
            photo.Created = DateTime.Now; // ustawienie daty utworzenia
            var entity = PhotoMapper.ToEntity(photo); // mapowanie do encji
            _context.Photos.Add(entity); // dodanie do bazy
            _context.SaveChanges(); // zapis zmian
        }


        // Usuwa zdjęcie
        public bool Delete(int id)
        {
            var entity = _context.Photos.Find(id);
            if (entity != null)
            {
                _context.Photos.Remove(entity);
                _context.SaveChanges();
                return true;
            }
            return false;
        }

        // Aktualizuje zdjęcie
        public bool Update(Photo photo)
        {
            // Pobranie encji wraz z autorem
            var entity = _context.Photos.Include(p => p.Author).FirstOrDefault(p => p.Id == photo.Id);
            if (entity == null) return false;

            entity.Description = photo.Description;
            entity.Camera = photo.Camera;
            entity.Resolution = photo.Resolution;
            entity.Format = photo.Format;
            entity.AuthorId = photo.AuthorId;

            _context.SaveChanges();
            return true;
        }

        // Pobiera wszystkie zdjęcia wraz z nazwą autora
        public List<Photo> FindAll()
        {
            return _context.Photos
                .Include(p => p.Author)           // ważne, żeby AuthorName był wypełniony
                .Select(PhotoMapper.FromEntity)
                .ToList();
        }

        // Pobiera zdjęcie po Id
        public Photo? FindById(int id)
        {
            var entity = _context.Photos
                .Include(p => p.Author)          // ważne, żeby AuthorName był wypełniony
                .FirstOrDefault(p => p.Id == id);

            return entity == null ? null : PhotoMapper.FromEntity(entity);
        }
    }
}
