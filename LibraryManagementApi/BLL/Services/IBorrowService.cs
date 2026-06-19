using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public interface IBorrowService
    {
        Task<List<BorrowRecordDto>> GetAllAsync();
        Task<BorrowRecordDto> GetByIdAsync(int id);
        Task<List<BorrowRecordDto>> GetByMemberIdAsync(int memberId);
        Task<List<BorrowRecordDto>> GetByBookIdAsync(int bookId);
        Task<bool> BorrowAsync(CreateBorrowRecordDto dto);
        Task<bool> ReturnAsync(int id);
    }
}
