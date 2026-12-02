
using BookBorrowing.DTOs;
using BookBorrowing.Models;

namespace BookBorrowing.Services
{
    public class BookService
    {
        private static List<Book> books = new List<Book>();

        public void AddBook(Book book)
        {
            if (book.Title == null)
            {
                throw new Exception("لطفا نام کتاب را وارد کنید");
            }
            else if (book.ISBN == null)
            {
                throw new Exception("لطفا شماره استاندارد بین المللی کتاب را وارد کنید");
            }
            books.Add(book);
        }

        public List<Book> GetBooks()
        {
            return books;
        }
        public Book GetBookById(int id)
        {
            return books.FirstOrDefault(b => b.Id == id);
        }

        public bool DeleteBook(int id)
        {
            var book = GetBookById(id);
            if (book == null)
            {
                return false;
            }
            books.Remove(book);
            return true;
        }
        public bool UpdateBook(int id, CreateBookDto createBookDto)
        {
            var book = GetBookById(id);

            if (book == null)
            {
                return false;
            }
            book.Author = createBookDto.Author;
            book.Title = createBookDto.Title;
            book.ISBN = createBookDto.ISBN;
            book.Description = createBookDto.Description;
            book.Category = createBookDto.Category;
            book.IsAvailable = createBookDto.IsAvailable;
            book.Publisher = createBookDto.Publisher;
            book.PublishYear = createBookDto.PublishYear;
            book.Price = createBookDto.Price;


            return true;
        }
    }
}


