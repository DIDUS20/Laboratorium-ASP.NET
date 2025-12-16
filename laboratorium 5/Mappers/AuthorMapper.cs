using Data.Entities;
using laboratorium_5.Models;

namespace laboratorium_5.Mappers
{
    public static class AuthorMapper
    {
        public static AuthorEntity ToEntity(Author model)
        {
            return new AuthorEntity
            {
                Id = model.Id,
                Name = model.Name
            };
        }

        public static Author FromEntity(AuthorEntity entity)
        {
            return new Author
            {
                Id = entity.Id,
                Name = entity.Name
            };
        }
    }
}
