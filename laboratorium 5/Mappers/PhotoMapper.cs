using laboratorium_5.Models;
using Data.Entities;
using Data;

namespace laboratorium_5.Mappers
{
    public class PhotoMapper
    {
        public static Photo FromEntity(PhotoEntity entity)
        {
            return new Photo
            {
                Id = entity.Id,
                Description = entity.Description,
                Camera = entity.Camera,
                Resolution = entity.Resolution,
                Format = entity.Format,
                AuthorId = entity.AuthorId,
                AuthorName = entity.Author != null ? entity.Author.Name : null,
                Created = entity.Created
            };
        }

        public static PhotoEntity ToEntity(Photo photo)
        {
            return new PhotoEntity
            {
                Id = photo.Id,
                Description = photo.Description,
                Camera = photo.Camera,
                Resolution = photo.Resolution,
                Format = photo.Format,
                AuthorId = photo.AuthorId,
                Created = photo.Created
            };
        }

    }
}
