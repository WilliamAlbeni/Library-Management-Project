using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public class AuthorService : IAuthorService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public AuthorService(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<List<AuthorDto>> GetAllAsync()
        {
            var authors = await _context.Authors.ToListAsync();

            var authorsDto = _mapper.Map<List<AuthorDto>>(authors);

            return authorsDto;
        }
        public async Task<AuthorDto> GetByIdAsync(int id)
        {
            var author = await _context.Authors.FindAsync(id);

            var authorDto = _mapper.Map<AuthorDto>(author);

            return authorDto;
        }
        public async Task<bool> CreateAsync(AuthorDto dto)
        {
            var author = _mapper.Map<Author>(dto);

            await _context.Authors.AddAsync(author);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> UpdateAsync(int id, AuthorDto dto)
        {
            var author = await _context.Authors.FindAsync(id);

            if (author == null)
                return false;

            author.FullName = dto.FullName;
            author.Country = dto.Country;

            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var author = await _context.Authors.FindAsync(id);

            if(author == null)
                return false;

            _context.Authors.Remove(author);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}