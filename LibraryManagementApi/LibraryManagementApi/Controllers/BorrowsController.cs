using BLL.DTOs;
using BLL.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BorrowsController : ControllerBase
    {
        private readonly IBorrowService _borrowService;

        public BorrowsController(IBorrowService borrowService)
        {
            _borrowService = borrowService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var records = await _borrowService.GetAllAsync();
            return Ok(records);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var record = await _borrowService.GetByIdAsync(id);

            if (record == null)
                return NotFound($"No Borrow Record was found with ID: {id}");

            return Ok(record);
        }

        [HttpGet("member/{memberId}")]
        public async Task<IActionResult> GetByMemberIdAsync(int memberId)
        {
            var records = await _borrowService.GetByMemberIdAsync(memberId);

            if (records == null)
                return NotFound($"No Borrow Records was found with MemberID: {memberId}");

            return Ok(records);
        }

        [HttpGet("book/{bookId}")]
        public async Task<IActionResult> GetByBookIdAsync(int bookId)
        {
            var records = await _borrowService.GetByBookIdAsync(bookId);

            if (records == null)
                return NotFound($"No Borrow Records was found with BookID: {bookId}");

            return Ok(records);
        }

        [HttpPost]
        public async Task<IActionResult> BorrowAsync([FromBody] CreateBorrowRecordDto dto)
        {
            var isCreated = await _borrowService.BorrowAsync(dto);
            return isCreated ? Ok("Book borrowed Successfully :-)") : BadRequest("Failed to borrow book :-(");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> ReturnAsync(int id)
        {
            var isUpdated = await _borrowService.ReturnAsync(id);
            return isUpdated ? Ok("Book returned Successfully :-)") : BadRequest("Failed to return book :-(");
        }
    }
}
