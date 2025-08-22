using System.Reflection.Metadata.Ecma335;

namespace D03_Task_2
{

    class Book
    {
        public string title;
        public string author;
        public string ISBN;
        public bool availability = true;
        public Book(string title, string author, string ISBN)
        {
            this.title = title;
            this.author = author;
            this.ISBN = ISBN;
        }

    }

    class Library
    {
        List<Book> books = new List<Book>();



        public void AddBook(Book book)
        {
            books.Add(book);
        }

        public void SearchBook(string title)
        {
            foreach (var book in books)
            {
                if (book.title == title)
                {
                    Console.WriteLine($"Book found: {book.title} by {book.author}");
                }
            }
            Console.WriteLine("Book not found.");
        }
        public void BorrowBook(string searching )
        {
            foreach (var book in books)
            {
                if (book.title == searching  ||
                    book.author == searching || 
                    book.ISBN == searching   
                    )
                {
                    if (book.availability)
                    {
                        book.availability = false;
                        Console.WriteLine($"You have borrowed: {book.title} written by {book.author}");
                    }
                    else
                    {
                        Console.WriteLine("Sorry the book is not available ");
                    }
                }
                    
            }

        }

        public void ReturnBook(string searching)
        {
            foreach (var book in books)
            {
                if (book.title == searching ||
                    book.author == searching ||
                    book.ISBN == searching
                    )
                {
                    if (!book.availability)
                    {
                        book.availability = true;
                        Console.WriteLine($"You have returned: {book.title} written by {book.author}");
                    }
                    else
                    {
                        Console.WriteLine("Sorry  ");
                    }
                }

            }
        }
    }

        internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("Hello, World!");
            Book book1 = new Book("book1", "ahmed ali", "123");
            Book book2 = new Book("book2", "ahmed hassan", "1234");
            Book book3 = new Book("book3", "ahmed mohamed", "12345");

            Library library = new Library();
            library.AddBook(book1);
            library.AddBook(book2);
            library.AddBook(book3);

            library.BorrowBook("book1");
            library.BorrowBook("ahmed hassan");
            library.BorrowBook("12345");
            library.BorrowBook("12346");


            library.ReturnBook("book1");



        }
    }
}
