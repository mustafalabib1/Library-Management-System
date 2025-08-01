using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Management_System
{
    [Flags]
    enum Genre
    {
        None = 0,
        Fiction = 1 << 0, // 1
        NonFiction = 1 << 1, // 2
        Science = 1 << 2, // 4
        History = 1 << 3, // 8
        Fantasy = 1 << 4, // 16
        Mystery = 1 << 5, // 32
        Romance = 1 << 6, // 64
        SelfHelp = 1 << 7, // 128
        Thriller = 1 << 8,  // 256
        Childrens = 1 << 9, // 512
        Psychological = 1 << 10, // 1024
        Literary = 1 << 11, // 2048
        Dystopian= 1 << 12, // 4096
    }

    class book
    {
        public string  Title { get; set; }
        public string Author { get; set; }
        public string ISBN { get; set; }
        public Genre BookGenre { get; set; }
        public int availableCopies { get; set; }

        public List<member> BorrowedBy { get; set; }

        public override string? ToString()
        {
            return $"{Title}, {Author}, {ISBN}, {BookGenre}, {availableCopies} ";
        }
    }
}
