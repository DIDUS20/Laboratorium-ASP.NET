namespace laboratorium_5.Models
{
    public interface IPhotoService
    {
        void Add(Photo photo);
        bool Update(Photo photo);
        bool Delete(int id);
        List<Photo> FindAll();
        Photo? FindById(int id);
    }
}
