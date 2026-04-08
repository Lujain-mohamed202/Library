using Library.Models;

namespace Library.Repo.Interfaces
{
    public interface IMemberRepo
    {
        public List<Member> GetAll();
        public void Add(Member member);
        public void Delete(int id);
        public void Update(Member member);
        public Member GetById(int id);
        public void Save();
    }
}
