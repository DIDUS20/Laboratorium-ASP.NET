namespace laboratorium_5.Models
{
    public class MemoryPhotoService : IPhotoService
    {
        private readonly IDateTimeProvider _timeProvider;
        private Dictionary<int, Photo> _items = new();
        private int _id = 0;


        public MemoryPhotoService(IDateTimeProvider timeProvider)
        {
            _timeProvider = timeProvider;
        }


        public void Add(Photo photo)
        {
            photo.Id = ++_id;
            photo.Created = _timeProvider.Now();
            _items.Add(photo.Id, photo);
        }


        public bool Update(Photo photo)
        {
            _items[photo.Id] = photo;
            return true;
        }


        public bool Delete(int id)
        {
            _items.Remove(id);
            return true;
        }


        public List<Photo> FindAll() => _items.Values.ToList();


        public Photo? FindById(int id) => _items.ContainsKey(id) ? _items[id] : null;
    }
}
