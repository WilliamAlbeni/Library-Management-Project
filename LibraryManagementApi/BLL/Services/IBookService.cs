using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public interface IBookService
    {
        Task<List<BookDto>> GetAllAsync();
        Task<BookDto> GetByIdAsync(int id);
        Task<List<BookDto>> GetByCategoryIdAsync(int categoryId);
        Task<List<BookDto>> GetByAuthorIdAsync(int authorId);
        Task<bool> CreateAsync(BookDto dto);
        Task<bool> UpdateAsync(int id, BookDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
