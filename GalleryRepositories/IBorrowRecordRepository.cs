using GalleryBusiness;

namespace GalleryRepositories
{
    public interface IBorrowRecordRepository
    {
        Task<BorrowRecord?> GetByIdAsync(int id);
        Task<IEnumerable<BorrowRecord>> GetByUserIdAsync(int userId);
        Task<IEnumerable<BorrowRecord>> GetAllAsync();
        Task<bool> HasUserBorrowedBookAsync(int userId, int bookId);
        Task AddAsync(BorrowRecord record);
        Task UpdateAsync(BorrowRecord record);
    }
}
