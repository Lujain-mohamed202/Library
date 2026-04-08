using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Library.Models
{
    public class Borrow
    {
        [Key]
        public int BorrowId { get; set; }
        public DateOnly BorrowDate { get; set; }
        public DateOnly ReturnDate { get; set; }
        public string? Status { get; set; }

        [ForeignKey("BookId")]
        public int BookId { get; set; }
        public Book book { get; set; }=new Book();

        [ForeignKey("MemberId")]
        public int MemberId { get; set; }
        public Member member { get; set; }=new Member();
    }
}
