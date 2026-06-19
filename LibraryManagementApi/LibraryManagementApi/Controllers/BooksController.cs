using BLL.DTOs;
using BLL.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _bookService;

        public BooksController(IBookService bookService)
        {
            _bookService = bookService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var books = await _bookService.GetAllAsync();
            return Ok(books);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var book = await _bookService.GetByIdAsync(id);
            return Ok(book);
        }

        [HttpGet("category/{categoryId}")]
        public async Task<IActionResult> GetByCategoryIdAsync(int categoryId)
        {
            var books = await _bookService.GetByCategoryIdAsync(categoryId);
            return Ok(books);
        }

        [HttpGet("author/{authorId}")]
        public async Task<IActionResult> GetByAuthorIdAsync(int authorId)
        {
            var books = await _bookService.GetByAuthorIdAsync(authorId);
            return Ok(books);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync(BookDto dto)
        {
            var isCreated = await _bookService.CreateAsync(dto);
            return isCreated ? Ok() : BadRequest();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] BookDto dto)
        {
            var isUpdated = await _bookService.UpdateAsync(id, dto);
            return isUpdated ? Ok() : BadRequest();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            var isDeleted = await _bookService.DeleteAsync(id);
            return isDeleted ? Ok() : BadRequest();
        }
    }
}
