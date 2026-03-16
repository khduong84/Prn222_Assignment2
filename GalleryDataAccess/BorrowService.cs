using GalleryBusiness;
using GalleryRepositories;

namespace GalleryDataAccess
{
    public class BorrowService
    {
        private readonly IBorrowRecordRepository _borrowRepository;
        private readonly IBookRepository _bookRepository;

        public BorrowService(IBorrowRecordRepository borrowRepository, IBookRepository bookRepository)
        {
            _borrowRepository = borrowRepository;
            _bookRepository = bookRepository;
        }

        public async Task<(bool success, string message)> BorrowBookAsync(int userId, int bookId)
        {
            var book = await _bookRepository.GetByIdAsync(bookId);
            if (book == null) return (false, "Book not found.");
            
            if (book.Quantity <= 0) return (false, "Book is out of stock.");

            var alreadyBorrowed = await _borrowRepository.HasUserBorrowedBookAsync(userId, bookId);
            if (alreadyBorrowed) return (false, "You have already borrowed this book and not returned it.");

            var record = new BorrowRecord
            {
                UserId = userId,
                BookId = bookId,
                BorrowDate = DateTime.Now,
                DueDate = DateTime.Now.AddDays(14),
                Returned = false
            };

            await _borrowRepository.AddAsync(record);

            // Update quantity
            book.Quantity--;
            await _bookRepository.UpdateAsync(book);

            return (true, "Book borrowed successfully.");
        }

        public async Task<(bool success, string message)> ReturnBookAsync(int borrowRecordId)
        {
            var record = await _borrowRepository.GetByIdAsync(borrowRecordId);
            if (record == null) return (false, "Borrow record not found.");
            if (record.Returned) return (false, "Book already returned.");

            record.Returned = true;
            await _borrowRepository.UpdateAsync(record);

            var book = await _bookRepository.GetByIdAsync(record.BookId);
            if (book != null)
            {
                book.Quantity++;
                await _bookRepository.UpdateAsync(book);
            }

            return (true, "Book returned successfully.");
        }

        public async Task<IEnumerable<BorrowRecord>> GetBorrowingStatusAsync()
        {
            return await _borrowRepository.GetAllAsync();
        }

        public async Task<IEnumerable<BorrowRecord>> GetUserBorrowingAsync(int userId)
        {
            return await _borrowRepository.GetByUserIdAsync(userId);
        }
    }
}
