using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryAPI.Data;
using LibraryAPI.Models;
using LibraryAPI.DTOs;

namespace LibraryAPI.Controllers
{
    [Route("copies")]
    [ApiController]
    public class CopiesController : ControllerBase
    {
        private readonly LibraryContext _context;

        public CopiesController(LibraryContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ShowCopyDto>>> GetCopies()
        {
            var copies = await _context.Copies.Include(c => c.Book).ThenInclude(b => b.Author).OrderBy(c => c.Id).ToListAsync();

            return copies.Select(c => new ShowCopyDto(
                c.Id,
                c.BookId,
                new ShowBookDto(
                    c.Book.Id,
                    c.Book.Title,
                    c.Book.Year,
                    new ShowAuthorDto(c.Book.Author.Id, c.Book.Author.FirstName, c.Book.Author.LastName)
                )
            )).ToList();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ShowCopyDto>> GetCopy(string id)
        {
            if (!int.TryParse(id, out int copyId))
            {
                return NotFound();
            }

            var copy = await _context.Copies.Include(c => c.Book).ThenInclude(b => b.Author).FirstOrDefaultAsync(c => c.Id == copyId);

            if (copy == null)
            {
                return NotFound();
            }

            return new ShowCopyDto(
                copy.Id,
                copy.BookId,
                new ShowBookDto(
                    copy.Book.Id,
                    copy.Book.Title,
                    copy.Book.Year,
                    new ShowAuthorDto(copy.Book.Author.Id, copy.Book.Author.FirstName, copy.Book.Author.LastName)
                )
            );
        }

        [HttpPost]
        public async Task<ActionResult<ShowCopyDto>> PostCopy(CreateCopyDto input)
        {
            var book = await _context.Books.FindAsync(input.BookId);
            if (book == null)
            {
                return BadRequest("Invalid BookId");
            }

            var copy = new Copy
            {
                BookId = input.BookId
            };

            _context.Copies.Add(copy);
            await _context.SaveChangesAsync();

            // Reload to get Book and Author
            await _context.Entry(copy).Reference(c => c.Book).Query().Include(b => b.Author).LoadAsync();

            return CreatedAtAction(nameof(GetCopy), new { id = copy.Id }, new ShowCopyDto(
                copy.Id,
                copy.BookId,
                new ShowBookDto(
                    copy.Book.Id,
                    copy.Book.Title,
                    copy.Book.Year,
                    new ShowAuthorDto(copy.Book.Author.Id, copy.Book.Author.FirstName, copy.Book.Author.LastName)
                )
            ));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutCopy(string id, CreateCopyDto input)
        {
            if (!int.TryParse(id, out int copyId))
            {
                return NotFound();
            }

            var copy = await _context.Copies.FindAsync(copyId);
            if (copy == null)
            {
                return NotFound();
            }

            var book = await _context.Books.FindAsync(input.BookId);
            if (book == null)
            {
                return BadRequest("Invalid BookId");
            }

            copy.BookId = input.BookId;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCopy(string id)
        {
            if (!int.TryParse(id, out int copyId))
            {
                return NotFound();
            }

            var copy = await _context.Copies.FindAsync(copyId);
            if (copy == null)
            {
                return NotFound();
            }

            _context.Copies.Remove(copy);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
