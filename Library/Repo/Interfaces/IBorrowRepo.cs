using Library.Models;

namespace Library.Repo.Interfaces
{
    public interface IBorrowRepo
    {
        public List<Borrow> GetAll(string?status);
        public void Add(Borrow borrow);
        public void Delete(int id);
        public void Update(Borrow borrow);
        public Borrow GetById(int id);
        public void Save();
    }
}
