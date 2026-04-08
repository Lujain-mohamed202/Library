using Library.Models;

namespace Library.Repo.Interfaces
{
    public interface IBookRepo
    {
        public List<Book> GetAll();
        public void Add (Book book);
        public void Delete(int id);
        public void Update (Book book);
        public Book GetById (int id);
        public void Save();

    }
}
