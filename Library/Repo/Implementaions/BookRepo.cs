using Library.Data;
using Library.Models;
using Library.Repo.Interfaces;

namespace Library.Repo.Implementaions
{
    public class BookRepo : IBookRepo
    {
        readonly AppDbContext db;
        public BookRepo(AppDbContext db)
        {
            this.db = db;
        }

        public void Add(Book book)
        {
            db.Books.Add(book);
        }

        public void Delete(int id)
        {
            var g = db.Books.Find(id);
            db.Books.Remove(g);
        }

        public List<Book> GetAll()
        {
           return db.Books.ToList();
        }

        public Book GetById(int id)
        {
            return db.Books.Find(id);
        }

        public void Save()
        {
            db.SaveChanges();
        }

        public void Update(Book book)
        {
           db.Books.Update(book);
        }
    }
}
