namespace laboratorium_4.Models
{
    public interface IPhotoService
    {
        void Add(Photo photo);
        bool Update(Photo photo);
        bool Delete(int id);
        List<Photo> GetAll();
        Photo? GetById(int id);
    }
}
