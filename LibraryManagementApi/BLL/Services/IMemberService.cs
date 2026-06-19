using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public interface IMemberService
    {
        Task<List<MemberDto>> GetAllAsync();
        Task<MemberDto> GetByIdAsync(int id);
        Task<bool> CreateAsync(MemberDto dto);
        Task<bool> UpdateAsync(int id, MemberDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
