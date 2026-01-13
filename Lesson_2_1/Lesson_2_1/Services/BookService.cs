using Lesson_2_1.Models;

namespace Lesson_2_1.Services;

public class BookService
{
    public List<Book> Books { get; set; } = new List<Book>();

    public Guid AddBook(Book book)
    {
        book.BookId = Guid.NewGuid();
        Books.Add(book);
        return book.BookId;
    }

    public List<Book> GetAllBooks()
    {
        return Books; 
    }

    public bool DeleteBook(Guid bookId)
    {
        foreach (var book in Books)
        {
            if ( book.BookId == bookId)
            {
                Books.Remove(book);
                return true;
            }
        }
        return false;
    }


    public Book GetById(Guid bookId)
    {
        Book book = null;
        foreach ( var b in Books)
        {
            if(b.BookId == bookId)
            {
                book = b;
                break;
            }
        }
        return book;

    }

    public void UpdateBook(Book updatedBook)
    {
        foreach(var book in Books)
        {
            if ( book.BookId == updatedBook.BookId)
            {
                book.Title = updatedBook.Title;
                book.Author = updatedBook.Author;
                book.Price = updatedBook.Price;
                book.Description = updatedBook.Description;
                book.Genre = updatedBook.Genre;
                book.PageCount = updatedBook.PageCount;
               
            }
        }
    }

}
