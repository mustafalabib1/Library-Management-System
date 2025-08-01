using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Management_System
{
    class member
    {
        public string Name { get; set; }
        public string MemberID { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public List<book> BorrowedBooks { get; set; }

        public override string? ToString()
        {
            return $"{Name}, {MemberID}, {Email}, {PhoneNumber}";
        }
    }
}
