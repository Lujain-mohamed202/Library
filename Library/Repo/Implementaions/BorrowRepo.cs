using Library.Data;
using Library.Models;
using Library.Repo.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Library.Repo.Implementaions
{
    public class BorrowRepo:IBorrowRepo
    {
        readonly AppDbContext db;
        public BorrowRepo(AppDbContext db)
        {
            this.db = db;
        }

        public void Add(Borrow borrow)
        {
            db.Borrows.Add(borrow);
        }

        public void Delete(int id)
        {
            var g = db.Borrows.Find(id);
            db.Borrows.Remove(g);
        }

        public List<Borrow> GetAll(string?status)
        {
            var x = db.Borrows.Include(m => m.member).
                Include(b => b.book).
                Where(x => x.Status != null ? x.Status == status : true).
                ToList();
            return x;
        }

        public Borrow GetById(int id)
        {
            return db.Borrows.Find(id);
        }

        public void Save()
        {
            db.SaveChanges();
        }

        public void Update(Borrow borrow)
        {
            db.Borrows.Update(borrow);
        }
    }
}
