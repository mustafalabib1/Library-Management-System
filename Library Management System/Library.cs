using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Management_System
{
    public enum options
    {
        AddMember = 1,
        AddBook,
        SearchMember,
        SearchBook,
        BorrowBook,
        ReturnBook,
        ViewBooks,
        ViewMembers,
        EditeBook,
        EditeMember,
        DeleteBook,
        DeleteMember,
        SaveChanges,
        Exit
    }
    public enum SearchMemberOption
    {
        ById = 1,
        ByName 
    }

    public enum SearchBookOption
    {
        ByISBN = 1,
        ByTitle,
        ByAuthor
    }
class Library
    {
        public List<book> Books { get; set; }
        public List<member> Members { get; set; }

        private string MemberFilePath = "Member_data.txt";
        private string BookFilePath = "Book_data.txt";
        private string MemberBookFilePath = "Member_Book_data.txt";
        public Library()
        {
            Books = new List<book>();
            Members = new List<member>();
            LoadData();
            Console.WriteLine("welcome for our library system");
        }
        private void DisplayMenu()
        {
            Console.WriteLine("Library Management System");
            foreach(var option in Enum.GetValues(typeof(options)))
            {
                Console.WriteLine($"{(int)option}. {option}");
            }
        }
        public void Start()
        {
            while (true)
            {
                DisplayMenu();
                Console.Write("Select an option: ");
                if (Enum.TryParse<options>(Console.ReadLine(), out var choice))
                {
                    switch (choice)
                    {
                        case options.AddMember:
                            AddMemberFlow();
                            break;
                        case options.AddBook:
                            AddBookFlow();
                            break;
                        case options.SearchMember:
                            SearchMemberFlow();
                            break;
                        case options.SearchBook:
                            SearchBookFlow();
                            break;
                        case options.BorrowBook:
                            BorrowBookFlow();
                            break;
                        case options.ReturnBook:
                            ReturnBookFlow();
                            break;
                        case options.ViewBooks:
                            ViewBooks();
                            break;
                        case options.ViewMembers:
                            ViewMembers();
                            break;
                        case options.EditeBook:
                            EditBookFlow();
                            break;
                        case options.EditeMember:
                            EditMemberFlow();
                            break;
                        case options.DeleteBook:
                            DeleteBookFlow();
                            break;
                        case options.DeleteMember:
                        DeleteMemberFlow();
                            break;
                        case options.SaveChanges:
                            SaveChanges();
                            break;
                        case options.Exit:
                            Console.WriteLine("Exiting the system.");
                            return;
                        default:
                            Console.WriteLine("Invalid option. Please try again.");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a number corresponding to the menu option.");
                }
            }
        }
        #region Add 
        private void AddMemberFlow()
        {
            Console.Write("Enter Member Name: ");
            string name = Console.ReadLine();
            Console.Write("Enter Member ID: ");
            string memberID = Console.ReadLine();
            Console.Write("Enter Email: ");
            string email = Console.ReadLine();
            Console.Write("Enter Phone Number: ");
            string phoneNumber = Console.ReadLine();
            var newMember = new member
            {
                Name = name,
                MemberID = memberID,
                Email = email,
                PhoneNumber = phoneNumber,
                BorrowedBooks = new List<book>()
            };
            AddMember(newMember);
        }
        private void AddBookFlow()
        {
            book newBook = new book();
            Console.Write("Enter Book Title: ");
            newBook.Title = Console.ReadLine();
            Console.Write("Enter Book Author: ");
            newBook.Author = Console.ReadLine();
            Console.Write("Enter Book ISBN: ");
            newBook.ISBN = Console.ReadLine();
            Console.Write("Enter Book Genre (Fiction, NonFiction, Science, History, Fantasy, Mystery, Romance, Thriller): ");
            string genreInput = Console.ReadLine();
            if (Enum.TryParse<Genre>(genreInput, true, out Genre genre))
            {
                newBook.BookGenre = genre;
            }
            else
            {
                Console.WriteLine("Invalid genre. Defaulting to Fiction.");
                newBook.BookGenre = Genre.Fiction;
            }
            Console.Write("Enter Available Copies: ");
            if (int.TryParse(Console.ReadLine(), out int availableCopies) && availableCopies >= 0)
            {
                newBook.availableCopies = availableCopies;
            }
            else
            {
                Console.WriteLine("Invalid number of copies. Defaulting to 1.");
                newBook.availableCopies = 1;
            }
            newBook.BorrowedBy = new List<member>();
            AddBook(newBook);
        }
        #endregion
        #region search
        private void SearchMemberFlow()
        {
            foreach (var option in Enum.GetValues(typeof(SearchMemberOption)))
            {
                Console.WriteLine($"{(int)option}. {option}");
            }
            Console.Write("Select an option: ");
            string input = Console.ReadLine();
            SearchMemberOption searchOption = (SearchMemberOption)Enum.Parse(typeof(SearchMemberOption), input, true);
            switch (searchOption)
            {
                case SearchMemberOption.ByName:
                    Console.Write("Enter Member Name: ");
                    string name = Console.ReadLine();
                    var membersByName = SearchMemberByName(name);
                    if (membersByName.Count > 0)
                    {
                        Console.WriteLine("Members found:");
                        foreach (var member in membersByName)
                        {
                            Console.WriteLine(member);
                        }
                    }
                    else
                    {
                        Console.WriteLine("No members found with that name.");
                    }
                    break;
                case SearchMemberOption.ById:
                    Console.Write("Enter Member ID: ");
                    string memberID = Console.ReadLine();
                    var memberById = SearchMemberById(memberID);
                    if (memberById != null)
                    {
                        Console.WriteLine("Member found:");
                        Console.WriteLine(memberById);
                    }
                    else
                    {
                        Console.WriteLine("No member found with that ID.");
                    }
                    break;
                default:
                    Console.WriteLine("Invalid option selected.");
                    break;
            }
        }
        private void SearchBookFlow()
        {
            foreach (var option in Enum.GetValues(typeof(SearchBookOption)))
            {
                Console.WriteLine($"{(int)option}. {option}");
            }
            Console.Write("Select an option: ");
            string input = Console.ReadLine();
            SearchBookOption searchOption = (SearchBookOption)Enum.Parse(typeof(SearchBookOption), input, true);
            switch (searchOption)
            {
                case SearchBookOption.ByISBN:
                    Console.Write("Enter Book ISBN: ");
                    string isbn = Console.ReadLine();
                    var bookByISBN = SearchBookByISBN(isbn);
                    if (bookByISBN != null)
                    {
                        Console.WriteLine("Book found:");
                        Console.WriteLine(bookByISBN);
                    }
                    else
                    {
                        Console.WriteLine("No book found with that ISBN.");
                    }
                    break;
                case SearchBookOption.ByTitle:
                    Console.Write("Enter Book Title: ");
                    string title = Console.ReadLine();
                    var booksByTitle = SearchBookByTitle(title);
                    if (booksByTitle.Count > 0)
                    {
                        Console.WriteLine("Books found:");
                        foreach (var book in booksByTitle)
                        {
                            Console.WriteLine(book);
                        }
                    }
                    else
                    {
                        Console.WriteLine("No books found with that title.");
                    }
                    break;
                case SearchBookOption.ByAuthor:
                    Console.Write("Enter Book Author: ");
                    string author = Console.ReadLine();
                    var booksByAuthor = SearchBookByAuthor(author);
                    if (booksByAuthor.Count > 0)
                    {
                        Console.WriteLine("Books found:");
                        foreach (var book in booksByAuthor)
                        {
                            Console.WriteLine(book);
                        }
                    }
                    else
                    {
                        Console.WriteLine("No books found by that author.");
                    }
                    break;
                default:
                    Console.WriteLine("Invalid option selected.");
                    break;
            }
        }
        #endregion
        #region Borrow and Return
        private void BorrowBookFlow()
        {
            Console.WriteLine("Enter the Member ID:");
            string memberID = Console.ReadLine();
            var member = SearchMemberById(memberID);
            if (member == null)
            {
                Console.WriteLine("Member not found.");
                return;
            }
            Console.WriteLine("Enter the book ISBN");
            string isbn = Console.ReadLine();
            var book = SearchBookByISBN(isbn);
            if (book == null)
            {
                Console.WriteLine("Book not found.");
                return;
            }
            BorrowBook(book, memberID);
            Console.WriteLine("Book borrow done successfuly");
        }
        private void ReturnBookFlow()
        {
            Console.WriteLine("Enter the Member ID:");
            string memberID = Console.ReadLine();
            var member = SearchMemberById(memberID);
            if (member == null)
            {
                Console.WriteLine("Member not found.");
                return;
            }
            Console.WriteLine("Enter the book ISBN");
            string isbn = Console.ReadLine();
            var book = SearchBookByISBN(isbn);
            if (book == null)
            {
                Console.WriteLine("Book not found.");
                return;
            }
            ReturnBook(book, memberID);
            Console.WriteLine("Book return done successfuly");
        } 
        #endregion
        #region View
        private void ViewBooks()
        {
            if (Books.Count == 0)
            {
                Console.WriteLine("No books available.");
                return;
            }
            Console.WriteLine("Available Books:");
            foreach (var book in Books)
            {
                Console.WriteLine(book);
            }
        }
        private void ViewMembers()
        {
            if (Members.Count == 0)
            {
                Console.WriteLine("No members available.");
                return;
            }
            Console.WriteLine("Registered Members:");
            foreach (var member in Members)
            {
                Console.WriteLine(member);
            }
        }
        #endregion
        #region Edit
        private void EditBookFlow()
        {
            Console.Write("Enter Book ISBN to edit: ");
            string isbn = Console.ReadLine();
            var book = SearchBookByISBN(isbn);
            if (book == null)
            {
                Console.WriteLine("Book not found.");
                return;
            }
            Console.Write("Enter new Title (leave blank to keep current): ");
            string newTitle = Console.ReadLine();
            if (!string.IsNullOrEmpty(newTitle)) book.Title = newTitle;
            Console.Write("Enter new Author (leave blank to keep current): ");
            string newAuthor = Console.ReadLine();
            if (!string.IsNullOrEmpty(newAuthor)) book.Author = newAuthor;
            Console.Write("Enter new Genre (leave blank to keep current): ");
            string genreInput = Console.ReadLine();
            if (!string.IsNullOrEmpty(genreInput) && Enum.TryParse<Genre>(genreInput, true, out Genre genre))
            {
                book.BookGenre = genre;
            }
            Console.Write("Enter new Available Copies (leave blank to keep current): ");
            string copiesInput = Console.ReadLine();
            if (int.TryParse(copiesInput, out int availableCopies) && availableCopies >= 0)
            {
                book.availableCopies = availableCopies;
            }
            Console.WriteLine("Book updated successfully.");
        }
        private void EditMemberFlow()
        {
            Console.Write("Enter Member ID to edit: ");
            string memberID = Console.ReadLine();
            var member = SearchMemberById(memberID);
            if (member == null)
            {
                Console.WriteLine("Member not found.");
                return;
            }
            Console.Write("Enter new Name (leave blank to keep current): ");
            string newName = Console.ReadLine();
            if (!string.IsNullOrEmpty(newName)) member.Name = newName;
            Console.Write("Enter new Email (leave blank to keep current): ");
            string newEmail = Console.ReadLine();
            if (!string.IsNullOrEmpty(newEmail)) member.Email = newEmail;
            Console.Write("Enter new Phone Number (leave blank to keep current): ");
            string newPhoneNumber = Console.ReadLine();
            if (!string.IsNullOrEmpty(newPhoneNumber)) member.PhoneNumber = newPhoneNumber;
            Console.WriteLine("Member updated successfully.");
        }
        #endregion
        #region Delete
        private void DeleteBookFlow()
        {
            Console.Write("Enter Book ISBN to delete: ");
            string isbn = Console.ReadLine();
            var book = SearchBookByISBN(isbn);
            if (book == null)
            {
                Console.WriteLine("Book not found.");
                return;
            }
            Books.Remove(book);
            Console.WriteLine("Book deleted successfully.");
        }
        private void DeleteMemberFlow()
        {
            Console.Write("Enter Member ID to delete: ");
            string memberID = Console.ReadLine();
            var member = SearchMemberById(memberID);
            if (member == null)
            {
                Console.WriteLine("Member not found.");
                return;
            }
            Members.Remove(member);
            // Also remove the member's borrowed books
            foreach (var book in member.BorrowedBooks.ToList())
            {
                ReturnBook(book, memberID);
            }
            Console.WriteLine("Member deleted successfully.");
        }
        #endregion
        public void LoadData()
        {
            if (File.Exists(MemberFilePath))
            {
                string[] memberLines = File.ReadAllLines(MemberFilePath);
                foreach (var line in memberLines)
                {
                    var parts = line.Split(',');
                    if (parts.Length == 4)
                    {
                        Members.Add(new member
                        {
                            Name = parts[0],
                            MemberID = parts[1],
                            Email = parts[2],
                            PhoneNumber = parts[3],
                            BorrowedBooks = new List<book>()
                        });
                    }
                }
            }
            if (File.Exists(BookFilePath))
            {
                string[] bookLines = File.ReadAllLines(BookFilePath);
                foreach (var line in bookLines)
                {
                    var parts = line.Split(',');
                    if (parts.Length == 5)
                    {
                        Books.Add(new book
                        {
                            Title = parts[0].Trim(),
                            Author = parts[1].Trim(),
                            ISBN = parts[2].Trim(),
                            BookGenre = (Genre)Enum.Parse(typeof(Genre), parts[3].TrimStart().TrimEnd().Replace(" ", ",")),
                            availableCopies = int.Parse(parts[4].Trim()),
                            BorrowedBy = new List<member>()
                        });
                    }
                }
            }
            if (File.Exists(MemberBookFilePath))
            {
                string[] memberBookLines = File.ReadAllLines(MemberBookFilePath);
                foreach (var line in memberBookLines)
                {
                    var parts = line.Split(',');
                    if (parts.Length == 2)
                    {
                        var member = Members.FirstOrDefault(m => m.MemberID == parts[0]);
                        var book = Books.FirstOrDefault(b => b.ISBN == parts[1]);
                        if (member != null && book != null)
                        {
                            member.BorrowedBooks.Add(book);
                            book.BorrowedBy.Add(member);
                        }
                    }
                }
            }
        }

        #region Create Moths
        public void AddMember(member newMember)
        {
            if (Members.Any(m => m.MemberID == newMember.MemberID))
            {
                Console.WriteLine("Member with this ID already exists.");
                return;
            }
            Members.Add(newMember);
            Console.WriteLine("Member added successfully.");
        }
        public void AddBook(book newBook)
        {
            if (Books.Any(b => b.ISBN == newBook.ISBN))
            {
                Console.WriteLine("Book with this ISBN already exists.");
                return;
            }
            Books.Add(newBook);
            Console.WriteLine("Book added successfully.");
        } 
        #endregion
        #region SearchMoths
        public member SearchMemberById(string memberID)
        {
            return Members.FirstOrDefault(m => m.MemberID.Equals(memberID, StringComparison.OrdinalIgnoreCase));
        }
        public List<member> SearchMemberByName(string name)
        {
            return Members.Where(m => m.Name.Contains(name, StringComparison.OrdinalIgnoreCase)).ToList();
        }
        public book SearchBookByISBN(string isbn)
        {
            return Books.FirstOrDefault(b => b.ISBN.Equals(isbn, StringComparison.OrdinalIgnoreCase));
        }
        public List<book> SearchBookByTitle(string title)
        {
            return Books.Where(b => b.Title.Contains(title, StringComparison.OrdinalIgnoreCase)).ToList();
        }
        public List<book> SearchBookByAuthor(string author)
        {
            return Books.Where(b => b.Author.Contains(author, StringComparison.OrdinalIgnoreCase)).ToList();
        }
        #endregion
        #region Borrow and Return
        public void ReturnBook(book book,string MemberID)
        {
            var member = Members.FirstOrDefault(m => m.MemberID.Equals(MemberID, StringComparison.OrdinalIgnoreCase));
            if (member == null)
            {
                Console.WriteLine("Member not found.");
                return;
            }
            if (!member.BorrowedBooks.Contains(book))
            {
                Console.WriteLine("This book was not borrowed by this member.");
                return;
            }
            member.BorrowedBooks.Remove(book);
            book.BorrowedBy.Remove(member);
            book.availableCopies++;
            Console.WriteLine("Book returned successfully.");
        }
        public void BorrowBook(book book, string MemberID)
        {
            var member = Members.FirstOrDefault(m => m.MemberID.Equals(MemberID, StringComparison.OrdinalIgnoreCase));
            if (member == null)
            {
                Console.WriteLine("Member not found.");
                return;
            }
            if (book.availableCopies <= 0)
            {
                Console.WriteLine("No copies available for this book.");
                return;
            }
            if (member.BorrowedBooks.Contains(book))
            {
                Console.WriteLine("This book is already borrowed by this member.");
                return;
            }
            member.BorrowedBooks.Add(book);
            book.BorrowedBy.Add(member);
            book.availableCopies--;
            Console.WriteLine("Book borrowed successfully.");
        }
        #endregion
        public void SaveChanges()
        {
            if(Members.Count==0 )
            {
                Console.WriteLine("No members to save.");
                return;
            }
            if (Books.Count == 0)
            {
                Console.WriteLine("No books to save.");
                return;
            }
            File.WriteAllText(BookFilePath, ""); // Clear existing data
            File.WriteAllText(MemberFilePath, ""); // Clear existing data
            File.WriteAllText(MemberBookFilePath, ""); // Clear existing data
            foreach (var book in Books)
            {
                File.AppendAllText(BookFilePath, $"{book.Title},{book.Author},{book.ISBN},{book.BookGenre.ToString().Replace(","," ")},{book.availableCopies}"+Environment.NewLine);
            }
            foreach (var member in Members)
            {
                File.AppendAllText(MemberFilePath, $"{member.Name},{member.MemberID},{member.Email},{member.PhoneNumber}" + Environment.NewLine);
            }
            foreach (var member in Members)
            {
                foreach (var book in member.BorrowedBooks)
                {
                    File.AppendAllText(MemberBookFilePath, $"{member.MemberID},{book.ISBN}" + Environment.NewLine);
                }
            }
        }
    }
}
