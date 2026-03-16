using GalleryBusiness;
using Microsoft.EntityFrameworkCore;

namespace GalleryRepositories
{
    public class BorrowRecordRepository : IBorrowRecordRepository
    {
        private readonly LibraryDbContext _context;

        public BorrowRecordRepository(LibraryDbContext context)
        {
            _context = context;
        }

        public async Task<BorrowRecord?> GetByIdAsync(int id)
        {
            return await _context.BorrowRecords
                .Include(r => r.User)
                .Include(r => r.Book)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<IEnumerable<BorrowRecord>> GetByUserIdAsync(int userId)
        {
            return await _context.BorrowRecords
                .Include(r => r.Book)
                .Where(r => r.UserId == userId)
                .ToListAsync();
        }

        public async Task<IEnumerable<BorrowRecord>> GetAllAsync()
        {
            return await _context.BorrowRecords
                .Include(r => r.User)
                .Include(r => r.Book)
                .ToListAsync();
        }

        public async Task<bool> HasUserBorrowedBookAsync(int userId, int bookId)
        {
            return await _context.BorrowRecords
                .AnyAsync(r => r.UserId == userId && r.BookId == bookId && !r.Returned);
        }

        public async Task AddAsync(BorrowRecord record)
        {
            await _context.BorrowRecords.AddAsync(record);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(BorrowRecord record)
        {
            _context.BorrowRecords.Update(record);
            await _context.SaveChangesAsync();
        }
    }
}
