namespace laboratorium_5.Models
{
    public interface IAuthorService
    {
        void Add(Author author);
        List<Author> FindAll();
    }
}
