using System.ComponentModel.DataAnnotations;

namespace Library.Models
{
    public class Member
    {
        [Key]
        public int MemberId { get; set; }
        public string MemberName { get; set; }
        public int MemberEmail { get; set; }

        public List<Borrow>borrows=new List<Borrow>();
    }
}
