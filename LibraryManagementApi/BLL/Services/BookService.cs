using AutoMapper;
using LibraryManagementApi.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public class BookService : IBookService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public BookService(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<List<BookDto>> GetAllAsync()
        {
            var books = await _context.Books.ToListAsync();

            var booksDto = _mapper.Map<List<BookDto>>(books);

            return booksDto;
        }
        public async Task<BookDto> GetByIdAsync(int id)
        {
            var book = await _context.Books.FindAsync(id);
            
            var bookDto = _mapper.Map<BookDto>(book);

            return bookDto;
        }
        public async Task<List<BookDto>> GetByCategoryIdAsync(int categoryId)
        {
            var books = await _context.Books.Where(b => b.CategoryId == categoryId).ToListAsync();

            var booksDto = _mapper.Map<List<BookDto>>(books);

            return booksDto;
        }
        public async Task<List<BookDto>> GetByAuthorIdAsync(int authorId)
        {
            var books = await _context.Books.Where(b => b.AuthorId == authorId).ToListAsync();

            var booksDto = _mapper.Map<List<BookDto>>(books);

            return booksDto;
        }
        public async Task<bool> CreateAsync(BookDto dto)
        {
            var book = _mapper.Map<Book>(dto);

            await _context.Books.AddAsync(book);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> UpdateAsync(int id, BookDto dto)
        {
            var book = await _context.Books.FindAsync(id);

            if (book == null)
                return false;

            book.Title = dto.Title;
            book.PublishYear = dto.PublishYear;
            book.Price = dto.Price;
            book.CategoryId = dto.CategoryId;
            book.AuthorId = dto.AuthorId;
            book.Quantity = dto.Quantity;

            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var book = await _context.Books.FindAsync(id);

            if (book == null)
                return false;

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
