using Library.Models;

namespace Library.View_Models
{
    public class BorrowVM
    {
        public int BorrowId { get; set; }
        public DateOnly BorrowDate { get; set; }
        public DateOnly ReturnDate { get; set; }
        public string? Status { get; set; }
        
        public int MemberId { get; set; }
        public int BookId { get; set; }
        public List<Book>books { get; set; }=new List<Book>();
        public List<Member> members { get; set; }=new List<Member>();
    }
}
