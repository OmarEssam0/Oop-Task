using System.Runtime.CompilerServices;

namespace Task
{
    class Book
    {
        public string Title;
        public string Authour;
        public int ISBN;
        public bool isAvailable = true;

        public Book(string title, string authour, int iSBN, bool isAvailable)
        {
            Title = title;
            Authour = authour;
            ISBN = iSBN;
            this.isAvailable = isAvailable;
        }
    }

    class Library
    {
        List<Book> books = new List<Book>();

        public void AddBook(Book book)
        {
            books.Add(book);
        }

        public void getBooks()
        {
            for (int i = 0; i < books.Count(); i++)
            {
                Console.WriteLine(books[i].Title);
                Console.WriteLine(books[i].Authour);
                Console.WriteLine(books[i].ISBN);
                Console.WriteLine(books[i].isAvailable);
                Console.WriteLine("========================================");
            }
        }

        public void SearchBook(string SearchInput)
        {
            bool isfound = false;
            for (int i = 0; i < books.Count(); i++)
            {
                if (books[i].Title == SearchInput || books[i].Authour == SearchInput)
                {
                    isfound = true;
                    Console.WriteLine("This is  Book found: ");
                    Console.WriteLine(books[i].Title);
                    Console.WriteLine(books[i].Authour);
                    Console.WriteLine(books[i].ISBN);
                    Console.WriteLine(books[i].isAvailable);
                    Console.WriteLine("========================================");
                    break;
                }
            }

            if (!isfound)
            {
                Console.WriteLine("Book not found");
            }

        }

        public void borrowBook(string titleOfBook)
        {
            bool isAvaiable = false;
            for (int i = 0; i < books.Count; i++)
            {
                if (books[i].Title == titleOfBook && books[i].isAvailable)
                {
                    isAvaiable = true;
                    books[i].isAvailable = false;
                    Console.WriteLine("You have borrowed: " + books[i].Title);
                    break;
                }
            }

            if (!isAvaiable)
            {
                Console.WriteLine("Sorry, this book is not available for borrowing.");
            }
        }
        public void returnwBook(string titleOfBook)
        {
            for (int i = 0; i < books.Count; i++)
            {
                if (books[i].Title == titleOfBook && !books[i].isAvailable)
                {
                    books[i].isAvailable = true;
                    Console.WriteLine("You have Returned: " + books[i].Title);
                    break;
                }
            }

        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("================= Welcome to Book Store ======================= ");
            Book b1 = new Book("The Great Gatsby", "F. Scott Fitzgerald", 123456789, true);
            Book b2 = new Book("To Kill a Mockingbird", "Harper Lee", 987654321, false);

            Library l = new Library();
            l.AddBook(b1);
            l.AddBook(b2);


            //l.getBooks();

            //Console.WriteLine("Enter the title or authour of the book you want to search for: ");
            //string search = Console.ReadLine();
            //l.SearchBook(search);

       

            do
            {
                Console.WriteLine("Select What you want to do ?");
                Console.WriteLine("Press (A) to Add a book");
                Console.WriteLine("Press (G) to Show all books");
                Console.WriteLine("Press (S) to search a book");
                Console.WriteLine("Press (B) to borrow a book");
                Console.WriteLine("Press (R) to Return a book");
                Char userInput = Convert.ToChar(Console.ReadLine());
                switch (userInput)
                {
                    case 'A':
                        Console.WriteLine("Enter the title of the book: ");
                        string title = Console.ReadLine();
                        Console.WriteLine("Enter the authour of the book: ");
                        string authour = Console.ReadLine();
                        Console.WriteLine("Enter the ISBN of the book: ");
                        int isbn = Convert.ToInt32(Console.ReadLine());
                        Book newBook = new Book(title, authour, isbn, true);
                        l.AddBook(newBook);
                        break;
                    case 'G':
                        l.getBooks();
                        break;
                    case 'S':
                        Console.WriteLine("Enter the title or authour of the book you want to search for: ");
                        string searchInput = Console.ReadLine();
                        l.SearchBook(searchInput);
                        break;
                        case 'B':
                        Console.WriteLine("Enter the title of the book you want to borrow: ");
                        string borrowBookTitle = Console.ReadLine();
                        l.borrowBook(borrowBookTitle);
                        break;
                        case 'R':
                        Console.WriteLine("Enter the title of the book you want to return: ");
                        l.returnwBook(Console.ReadLine());
                        break;

                }

            } while (true);

        }
    }
}
