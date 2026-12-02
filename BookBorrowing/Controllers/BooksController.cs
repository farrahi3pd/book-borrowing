using BookBorrowing.DTOs;
using BookBorrowing.Models;
using BookBorrowing.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BookBorrowing.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private BookService _bookService = new BookService();

        [HttpPost]
        public IActionResult Add([FromBody] CreateBookDto createBookDto)
        {
            Book book = new Book();
            book.Author = createBookDto.Author;
            book.Title = createBookDto.Title;
            book.Description = createBookDto.Description;
            book.Category = createBookDto.Category;
            book.ISBN = createBookDto.ISBN;
            book.Price = createBookDto.Price;
            book.PublishYear = createBookDto.PublishYear;
            book.Publisher = createBookDto.Publisher;
            book.Id = createBookDto.Id;
            book.IsAvailable = createBookDto.IsAvailable;

            _bookService.AddBook(book);
            return Ok();

        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_bookService.GetBooks());
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id) 
        {
            var book = _bookService.GetBookById(id);
            if (book == null)
            {
                return NotFound();
            }
            return Ok(book);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, CreateBookDto createBookDto) 
        {
            Book book = new Book();
            book.Author = createBookDto.Author;
            book.Title = createBookDto.Title;
            book.Description = createBookDto.Description;
            book.Category = createBookDto.Category;
            book.ISBN= createBookDto.ISBN;
            book.Price = createBookDto.Price;
            book.Publisher= createBookDto.Publisher;
            book.Id = createBookDto.Id;
            book.PublishYear = createBookDto.PublishYear;

            bool updateResult = _bookService.UpdateBook(id, createBookDto);
            if (!updateResult)
            {
                return NotFound("کتاب مورد نظر موجود نیست");
            }
            return Ok(" کتاب موردنظر با موفقیت ویرایش شد");
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            return Ok(_bookService.DeleteBook(id));
        }
    }
}
