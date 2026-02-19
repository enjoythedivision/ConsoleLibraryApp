// See https://aka.ms/new-console-template for more information
using System.Dynamic;
using System.Security.Cryptography;

Library myLibrary = new Library();

Book book1 = new Book("The Great Gatsby", "F. Scott Fitzgerald");
Book book2 = new Book("To Kill a Mockingbird", "Harper Lee");
Book book3 = new Book("1984", "George Orwell");

myLibrary.AddBook(book1);
myLibrary.AddBook(book2);
myLibrary.AddBook(book3);

Console.WriteLine("\n--- ΔΟΚΙΜΕΣ ---");
myLibrary.DisplayBooks();

myLibrary.BorrowBook("1984"); // Δανεισμός
myLibrary.DisplayBooks();    // Έλεγχος αν άλλαξε το status

myLibrary.ReturnBook("1984"); // Επιστροφή
myLibrary.DisplayBooks();


public class Book
{
    public string Title { get; set; }
    public string Author { get; set; }
    public bool IsAvailable { get; set; }

    public Book(string title, string author)
        {
            Title = title; 
            Author = author;
            IsAvailable = true;
        }
}

public class Library
{
    public List<Book> Books { get; set; } = new List<Book>();

    public void AddBook(Book newBook)
    {
        Books.Add(newBook);
        Console.WriteLine($"Το βιβλίο '{newBook.Title}' προστέθηκε στη βιβλιοθήκη!");
    }

    public void BorrowBook(string title)
    {
        foreach (var book in Books)
        {
            if (book.Title.ToLower() == title.ToLower())
            {
                if (book.IsAvailable)
                {
                    book.IsAvailable = false;
                    Console.WriteLine($"Το βιβλίο '{book.Title}' δανείστηκε!");
                }
                else
                {
                    Console.WriteLine($"Το βιβλίο '{book.Title}' δεν είναι διαθέσιμο αυτή τη στιγμή.");
                }
            }
        }
    }

    public void ReturnBook (string title)
    {
        foreach (var book in Books)
        {
            if (book.Title.ToLower() == title.ToLower())
            {
                if (!book.IsAvailable)
                {
                    book.IsAvailable = true;
                    Console.WriteLine($"Το βιβλίο '{book.Title}' επιστράφηκε!");
                }
                else
                {
                    Console.WriteLine($"Το βιβλίο '{book.Title}' δεν ήταν δανεισμένο.");
                }
            }
        }
    }

    public void DisplayBooks()
    {
        foreach (var book in Books)
        {
            if (book.IsAvailable) {
            Console.WriteLine($"Title: {book.Title}, status: Available");}
            else {
                Console.WriteLine($"Title: {book.Title}, status: Not Available");
            }
        }
    }
}