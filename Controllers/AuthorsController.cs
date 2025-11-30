using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryAPI.Data;
using LibraryAPI.Models;
using LibraryAPI.DTOs;

namespace LibraryAPI.Controllers
{
    [Route("authors")]
    [ApiController]
    public class AuthorsController : ControllerBase
    {
        private readonly LibraryContext _context;

        public AuthorsController(LibraryContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ShowAuthorDto>>> GetAuthors()
        {
            return await _context.Authors
                .OrderBy(a => a.Id)
                .Select(a => new ShowAuthorDto(a.Id, a.FirstName, a.LastName))
                .ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ShowAuthorDto>> GetAuthor(string id)
        {
            if (!int.TryParse(id, out int authorId))
            {
                return NotFound();
            }

            var author = await _context.Authors.FindAsync(authorId);

            if (author == null)
            {
                return NotFound();
            }

            return new ShowAuthorDto(author.Id, author.FirstName, author.LastName);
        }

        [HttpPost]
        public async Task<ActionResult<ShowAuthorDto>> PostAuthor(CreateAuthorDto input)
        {
            var author = new Author
            {
                FirstName = input.FirstName,
                LastName = input.LastName
            };

            _context.Authors.Add(author);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAuthor), new { id = author.Id }, new ShowAuthorDto(author.Id, author.FirstName, author.LastName));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutAuthor(string id, CreateAuthorDto input)
        {
            if (!int.TryParse(id, out int authorId))
            {
                return NotFound();
            }

            var author = await _context.Authors.FindAsync(authorId);
            if (author == null)
            {
                return NotFound();
            }

            author.FirstName = input.FirstName;
            author.LastName = input.LastName;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAuthor(string id)
        {
            if (!int.TryParse(id, out int authorId))
            {
                return NotFound();
            }

            var author = await _context.Authors.FindAsync(authorId);
            if (author == null)
            {
                return NotFound();
            }

            _context.Authors.Remove(author);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}