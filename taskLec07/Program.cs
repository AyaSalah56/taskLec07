using System.Linq;
using static System.Reflection.Metadata.BlobBuilder;

namespace taskLec07
{

    class Book
    {
        public string title;
        public string author;
        public int ISBN;
        public bool available = true;

        public Book(string title, string author, int iSBN, bool available)
        {
            this.title = title;
            this.author = author;
            ISBN = iSBN;
            this.available = available;
        }
    }

    class Library
    {
        public List<Book> books = new List<Book>();

        public void addBook(Book book)
        {
            books.Add(book);
        }
        public List<Book> getBooks()
        {
            // avaliable = false;

            for (int i = 0; i < books.Count; i++)
            {
                Console.WriteLine(books[i].title);
                Console.WriteLine(books[i].author);
                Console.WriteLine(books[i].ISBN);
                Console.WriteLine(books[i].available);
                Console.WriteLine("  ");
            }
            return books;
        }
        public Book SearchBook(string input)
        {
            bool flag = false;
            for (int i = 0; i < books.Count; i++)
            {
                if (books[i].title == input || (books[i].author == input))
                {
                    flag = true;
                    // Console.WriteLine("book is found");
                    //Console.WriteLine("book title = " + books[i].title);
                    //Console.WriteLine("book author = " + books[i].author);
                    //Console.WriteLine("book ISBN = " + books[i].ISBN);

                    return books[i];
                }
            }
            if (flag == false)
            {
                Console.WriteLine("not found");
            }
            return null;
        }
        public void borrowBook(string input)
        {
            Book b = SearchBook(input);
            if (b == null)
            {
                Console.WriteLine("book not found");
            }
            else if (b.available == false)
            {
                Console.WriteLine("book is already taken");
            }
            else
            {
                for (int i = 0; i < books.Count; i++)
                {
                    if (books[i].title == input || (books[i].author == input))
                    {
                        books[i].available = false;
                        Console.WriteLine("you borrow this book");
                    }
                }
            }
        }

        public void ReturnBook(string input)
        {
            Book b = SearchBook(input);
            if (b == null)
            {
                Console.WriteLine("book not found");
            }
            else if (b.available == true)
            {
                Console.WriteLine("this book is already in the library ");
            }
            else 
            {
                Console.WriteLine("you return this book");
                for (int i = 0; i < books.Count; i++)
                {
                    if (books[i].title == input || (books[i].author == input))
                    {
                        books[i].available = true;
                    }
                }
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {

            Book book1 = new Book("c#", "aya", 1, true);
            Book book2 = new Book("c++", "sara", 2, true);
            Book book3 = new Book("oop", "alaa", 3, true);
            Library l1 = new Library();
            l1.addBook(book1);
            l1.addBook(book2);
            l1.addBook(book3);
            l1.getBooks();
            char button;
            do
            {
                Console.WriteLine("press A to Add book");
                Console.WriteLine("press S to search for a book ");
                Console.WriteLine("press g to get book ");
                Console.WriteLine("press B to borrow a book");
                Console.WriteLine("press R to return a book");
                Console.WriteLine("press E to exit");
                 button = Convert.ToChar(Console.ReadLine());
                switch (button)
                {
                    case 'A':
                    case 'a':
                        Console.WriteLine("enter the title , the author , the ISBN");
                        string title = Console.ReadLine();
                        string author = Console.ReadLine();
                        int ISBN = Convert.ToInt16(Console.ReadLine());
                        Book newBook = new Book(title, author, ISBN, true);
                        l1.addBook(newBook);
                        break;
                    case 'G':
                    case 'g':
                        l1.getBooks();
                        break;
                    case 's':
                    case 'S':
                        Console.WriteLine("search abook by title or author ");

                        string label = Console.ReadLine();

                        if (l1.SearchBook(label) != null)
                        {
                            Console.WriteLine("book is found");
                        }
                        else
                        {
                            Console.WriteLine("book not found");
                        }
                        break;
                    case 'B':
                    case 'b':
                        Console.WriteLine("enter the book that you want to borrow ");
                        string takeBook = Console.ReadLine();
                        l1.borrowBook(takeBook);
                        break;
                    case 'R':
                    case 'r':
                        Console.WriteLine("enter the book that you want to return ");
                        string giveBook = Console.ReadLine();
                        l1.ReturnBook(giveBook);
                        break;
                }
            } while (button != 'E' && button != 'e');
        }
    }
}