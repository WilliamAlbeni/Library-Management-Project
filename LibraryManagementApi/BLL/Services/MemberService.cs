using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public class MemberService : IMemberService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public MemberService(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<List<MemberDto>> GetAllAsync()
        {
            var members = await _context.Members.ToListAsync();

            var membersDto = _mapper.Map<List<MemberDto>>(members);

            return membersDto;
        }
        public async Task<MemberDto> GetByIdAsync(int id)
        {
            var member = await _context.Members.FindAsync(id);

            var memberDto = _mapper.Map<MemberDto>(member);

            return memberDto;
        }
        public async Task<bool> CreateAsync(MemberDto dto)
        {
            var member = _mapper.Map<Member>(dto);

            await _context.Members.AddAsync(member);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> UpdateAsync(int id, MemberDto dto)
        {
            var member = await _context.Members.FindAsync(id);

            if (member == null)
                return false;

            member.FullName = dto.FullName;
            member.Email = dto.Email;
            member.Phone = dto.Phone;

            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var member = await _context.Members.FindAsync(id);

            if (member == null)
                return false;

            _context.Members.Remove(member);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
