using Library.Models;
using Microsoft.EntityFrameworkCore;

namespace Library.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options) { }

        public DbSet<Book> Books { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Borrow> Borrows { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Borrow>().
                HasOne(a=>a.book).
                WithMany(c=>c.borrows).HasForeignKey(x=>x.BookId);
    
            modelBuilder.Entity<Borrow>().
                HasOne(a => a.member).
                WithMany(b => b.borrows).HasForeignKey(x => x.MemberId);
        }


    }
}
