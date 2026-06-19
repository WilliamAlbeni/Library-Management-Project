using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public class BorrowService : IBorrowService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public BorrowService(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<List<BorrowRecordDto>> GetAllAsync()
        {
            var records = await _context.BorrowRecords.ToListAsync();

            var recordsDto = _mapper.Map<List<BorrowRecordDto>>(records);

            return recordsDto;
        }
        public async Task<BorrowRecordDto> GetByIdAsync(int id)
        {
            var record = await _context.BorrowRecords.FindAsync(id);

            var recordDto = _mapper.Map<BorrowRecordDto>(record);

            return recordDto;
        }
        public async Task<List<BorrowRecordDto>> GetByMemberIdAsync(int memberId)
        {
            var records = await _context.BorrowRecords
                .Where(br => br.MemberId == memberId)
                .ToListAsync();

            var recordsDto = _mapper.Map<List<BorrowRecordDto>>(records);

            return recordsDto;
        }
        public async Task<List<BorrowRecordDto>> GetByBookIdAsync(int bookId)
        {
            var records = await _context.BorrowRecords
                .Where(br => br.BookId == bookId)
                .ToListAsync();

            var recordsDto = _mapper.Map<List<BorrowRecordDto>>(records);

            return recordsDto;
        }
        public async Task<bool> BorrowAsync(CreateBorrowRecordDto dto)
        {
            var record = _mapper.Map<BorrowRecord>(dto);
            record.BorrowDate = DateTime.UtcNow;
            record.Status = BorrowRecord.enStatus.BORROWED;

            var book = await _context.Books.FindAsync(record.BookId);

            if (book == null)
                return false;

            bool hasBookAlready = await _context.BorrowRecords
                .AnyAsync(br => br.MemberId == dto.MemberId && br.BookId == dto.BookId && br.Status == BorrowRecord.enStatus.BORROWED);

            if (hasBookAlready)
                return false;

            if (book.Quantity > 0)
            {
                book.Quantity--;
                await _context.BorrowRecords.AddAsync(record);
                await _context.SaveChangesAsync();
                return true;
            }

            return false;
        }
        public async Task<bool> ReturnAsync(int id)
        {
            var record = await _context.BorrowRecords.FindAsync(id);

            if (record == null || record.ReturnDate is not null)
                return false;

            record.ReturnDate = DateTime.UtcNow;
            record.Status = BorrowRecord.enStatus.RETURNED;

            var book = await _context.Books.FindAsync(record.BookId);

            if (book != null)
                book.Quantity++;

            await _context.SaveChangesAsync();
            return true;
        }
    }
}
