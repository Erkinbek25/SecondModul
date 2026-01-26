namespace Homewiork_2._5;

public abstract class BookAbstractService
{
    public void DeleteBook(Guid bookId)
    {
        Console.WriteLine("Deletebook method ishga tushdi");
    }
    public virtual void GetBooks()
    {
        Console.WriteLine("GetBooks metodi ishladi");
    }

    public abstract Guid AddBook(Book book);
}
