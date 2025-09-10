using Biblioteca.Services;
using Biblioteca_cp4.Models;
using Biblioteca_cp4.Service;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca_cp4.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly BookService _service;

        public BooksController(BookService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<Book>>> Get()
        {
            var list = await _service.GetAsync();
            return Ok(list);
        }

        [HttpGet("{id:length(24)}", Name = "GetBook")]
        public async Task<ActionResult<Book>> GetById(string id)
        {
            var book = await _service.GetAsync(id);
            if (book == null) return NotFound();
            return Ok(book);
        }

        [HttpPost]
        public async Task<ActionResult<Book>> Create(Book book)
        {
            await _service.CreateAsync(book);
            return CreatedAtRoute("GetBook", new { id = book.Id }, book);
        }

        [HttpPut("{id:length(24)}")]
        public async Task<IActionResult> Update(string id, Book updated)
        {
            var existing = await _service.GetAsync(id);
            if (existing == null) return NotFound();
            updated.Id = existing.Id;
            await _service.UpdateAsync(id, updated);
            return NoContent();
        }

        [HttpDelete("{id:length(24)}")]
        public async Task<IActionResult> Delete(string id)
        {
            var existing = await _service.GetAsync(id);
            if (existing == null) return NotFound();
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
