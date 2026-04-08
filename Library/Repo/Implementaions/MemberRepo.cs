using Library.Data;
using Library.Models;
using Library.Repo.Interfaces;

namespace Library.Repo.Implementaions
{
    public class MemberRepo:IMemberRepo
    {
        readonly AppDbContext db;
        public MemberRepo(AppDbContext db)
        {
            this.db = db;
        }

        public void Add(Member member)
        {
            db.Members.Add(member);
        }

        public void Delete(int id)
        {
            var g = db.Members.Find(id);
            db.Members.Remove(g);
        }

        public List<Member> GetAll()
        {
            return db.Members.ToList();
        }

        public Member GetById(int id)
        {
            return db.Members.Find(id);
        }

        public void Save()
        {
            db.SaveChanges();
        }

        public void Update(Member member)
        {
            db.Members.Update(member);
        }
    }
}
