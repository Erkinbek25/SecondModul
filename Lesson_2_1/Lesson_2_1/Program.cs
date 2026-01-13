using Lesson_2_1.Models;
using Lesson_2_1.Services;

namespace Lesson_2_1
{
    internal class Program
    {

        static List<Book> Books = new List<Book>();

        static void Main(string[] args)
        {

            Book book1 = new Book()
            {
                BookId = Guid.NewGuid(),
                Title = "The Great Gatsby",
                Author = "F. Scott Fitzgerald",
                Price = 10.99m,
                Description = "A novel set in the Jazz Age that tells the story of Jay Gatsby's unrequited love for Daisy Buchanan.",
                Created = DateTime.Now,
                Genre = "Classic",
                PageCount = 180

            };
            Book book2 = new Book()
            {
                BookId = Guid.NewGuid(),
                Title = "Sariq Devni Minib",
                Author = "Xudoyberdi To'xtaboyev",
                Price = 5.99m,
                Description = "Legenda",
                Created = DateTime.Now,
                Genre = "Fantasy",
                PageCount = 270,



            };

            BookService bookService = new BookService();

            var book1Id = bookService.AddBook(book1);
            var book2Id = bookService.AddBook(book2);
            
            bookService.DeleteBook(book1Id);

            var allBooks = bookService.GetAllBooks();















            //DateOnly dateOnly = DateOnly.FromDateTime(DateTime.Now);
            //DateTime dataTime = DateTime.Now;
            //var UtsDatatime = DateTime.UtcNow;
            //Console.WriteLine(dataTime);
            //Console.WriteLine(UtsDatatime );


            //Console.WriteLine(dataTime.Minute);
            //Console.WriteLine(dataTime.Hour);
            //Console.WriteLine(dataTime.Day);
            //Console.WriteLine(dataTime.Year);

            //DateTime yy = DateTime.Now.AddHours(5);
            //DateTime yyy = new DateTime(2025, 12, 25, 12, 59, 48);
            //Console.WriteLine(yyy);












            //var bookWithMaxPageCount = GetMaxPageCountBook();
            //Console.WriteLine(bookWithMaxPageCount.PageCount);
            //// var books = GetExpensiveBooksThenMinPrice(5);

            //var secondMaxPageCountBook = GetTwoMaxPageCountBook();
            //Console.WriteLine(secondMaxPageCountBook.Last().PageCount);


            //var book = GetMaxPricedBook();
            //Console.WriteLine(book.Price);

        }

        static List<Book> GetTwoMaxPageCountBook()
        {
            Book firstMaxBook = null;
            Book secondMaxBook = null;
            foreach (var book in Books)
            {
                if (firstMaxBook == null || book.PageCount > firstMaxBook.PageCount)
                {
                    secondMaxBook = firstMaxBook;
                    firstMaxBook = book;
                }
                else if (secondMaxBook == null || book.PageCount > secondMaxBook.PageCount)
                {
                    secondMaxBook = book;
                }
            }
            return new List<Book> { firstMaxBook, secondMaxBook };

        }

        static Book GetMaxPageCountBook()
        {
            Book book = Books[0];
            foreach (var b in Books)
            {
                if (book.PageCount < b.PageCount)
                {
                    book = b;
                }
            }
            return book;

        }



        static List<Book> GetExpensiveBooksThenMinPrice(decimal minPrice)
        {
            var expensiveBooks = new List<Book>();

            foreach (var book in Books)
            {
                if (book.Price > minPrice)
                {
                    expensiveBooks.Add(book);
                }
            }

            return expensiveBooks;
        }

        static Book GetMaxPricedBook()
        {
            Book book = Books[0];

            foreach (var b in Books)
            {
                if (book.Price < b.Price)
                {
                    book = b;
                }
            }

            return book;
        }


        static void DataSeed()
        {
            Books.Add(new Book()
            {
                BookId = Guid.NewGuid(),
                Title = "The Great Gatsby",
                Author = "F. Scott Fitzgerald",
                Price = 10.99m,
                Description = "A novel set in the Jazz Age that tells the story of Jay Gatsby's unrequited love for Daisy Buchanan.",
                Created = DateTime.Now,
                Genre = "Classic",
                PageCount = 180
            });

            Books.Add(new Book()
            {
                BookId = Guid.NewGuid(),
                Title = "Sariq Devni Minib",
                Author = "Xudoyberdi To'xtaboyev",
                Price = 5.99m,
                Description = "Legenda",
                Created = DateTime.Now,
                Genre = "Fantasy",
                PageCount = 270
            });

            Books.Add(new Book()
            {
                BookId = Guid.NewGuid(),
                Title = "Harry Poter",
                Author = "Opa",
                Price = 15.99m,
                Description = "Legenda 2",
                Created = DateTime.Now,
                Genre = "Fantasy",
                PageCount = 870
            });
        }
    }
}
