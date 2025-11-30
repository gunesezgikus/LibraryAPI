using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryAPI.Data;
using LibraryAPI.Models;
using LibraryAPI.DTOs;

namespace LibraryAPI.Controllers
{
    [Route("books")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly LibraryContext _context;

        public BooksController(LibraryContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ShowBookDto>>> GetBooks([FromQuery] int? authorId)
        {
            var query = _context.Books.Include(b => b.Author).AsQueryable();

            if (authorId.HasValue)
            {
                query = query.Where(b => b.AuthorId == authorId.Value);
            }

            var books = await query.OrderBy(b => b.Id).ToListAsync();

            return books.Select(b => new ShowBookDto(
                b.Id,
                b.Title,
                b.Year,
                new ShowAuthorDto(b.Author.Id, b.Author.FirstName, b.Author.LastName)
            )).ToList();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ShowBookDto>> GetBook(string id)
        {
            if (!int.TryParse(id, out int bookId))
            {
                return NotFound();
            }

            var book = await _context.Books.Include(b => b.Author).FirstOrDefaultAsync(b => b.Id == bookId);

            if (book == null)
            {
                return NotFound();
            }

            return new ShowBookDto(
                book.Id,
                book.Title,
                book.Year,
                new ShowAuthorDto(book.Author.Id, book.Author.FirstName, book.Author.LastName)
            );
        }

        [HttpPost]
        public async Task<ActionResult<ShowBookDto>> PostBook(CreateBookDto input)
        {
            var author = await _context.Authors.FindAsync(input.AuthorId);
            if (author == null)
            {
                return BadRequest("Invalid AuthorId");
            }

            var book = new Book
            {
                Title = input.Title,
                Year = input.Year,
                AuthorId = input.AuthorId
            };

            _context.Books.Add(book);
            await _context.SaveChangesAsync();
            
            // Reload to get Author
            await _context.Entry(book).Reference(b => b.Author).LoadAsync();

            return CreatedAtAction(nameof(GetBook), new { id = book.Id }, new ShowBookDto(
                book.Id,
                book.Title,
                book.Year,
                new ShowAuthorDto(book.Author.Id, book.Author.FirstName, book.Author.LastName)
            ));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutBook(string id, CreateBookDto input)
        {
            if (!int.TryParse(id, out int bookId))
            {
                return NotFound();
            }

            var book = await _context.Books.FindAsync(bookId);
            if (book == null)
            {
                return NotFound();
            }

            var author = await _context.Authors.FindAsync(input.AuthorId);
            if (author == null)
            {
                return BadRequest("Invalid AuthorId");
            }

            book.Title = input.Title;
            book.Year = input.Year;
            book.AuthorId = input.AuthorId;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(string id)
        {
            if (!int.TryParse(id, out int bookId))
            {
                return NotFound();
            }

            var book = await _context.Books.FindAsync(bookId);
            if (book == null)
            {
                return NotFound();
            }

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
