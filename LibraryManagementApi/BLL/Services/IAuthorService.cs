using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public interface IAuthorService
    {
        Task<List<AuthorDto>> GetAllAsync();
        Task<AuthorDto> GetByIdAsync(int id);
        Task<bool> CreateAsync(AuthorDto dto);
        Task<bool> UpdateAsync(int id, AuthorDto dto);
        Task<bool> DeleteAsync(int id);
    }
}