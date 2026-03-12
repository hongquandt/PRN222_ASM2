using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GalleryBusiness;
using GalleryRepositories;

namespace GalleryDataAccess
{
    public class BookService
    {
        private readonly IBookRepository _bookRepository;

        public BookService(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }

        public Task<IEnumerable<Book>> GetAllBooksAsync() => _bookRepository.GetAllAsync();
        
        public Task<Book> GetBookByIdAsync(int id) => _bookRepository.GetByIdAsync(id);
        
        public Task<IEnumerable<Book>> SearchBooksAsync(string query)
        {
            if (string.IsNullOrWhiteSpace(query)) return _bookRepository.GetAllAsync();
            return _bookRepository.FindAsync(b => 
                b.Title.Contains(query) || 
                b.Author.Contains(query) || 
                b.Category.Contains(query));
        }

        public async Task AddBookAsync(Book book)
        {
            await _bookRepository.AddAsync(book);
            await _bookRepository.SaveChangesAsync();
        }

        public async Task UpdateBookAsync(Book book)
        {
            _bookRepository.Update(book);
            await _bookRepository.SaveChangesAsync();
        }

        public async Task DeleteBookAsync(int id)
        {
            var book = await _bookRepository.GetByIdAsync(id);
            if (book != null)
            {
                _bookRepository.Delete(book);
                await _bookRepository.SaveChangesAsync();
            }
        }
    }

    public class UserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<User> LoginAsync(string email, string password)
        {
            var user = await _userRepository.GetByEmailAsync(email);
            if (user != null && user.Password == password) // In real app, use hashing
            {
                return user;
            }
            return null;
        }
    }

    public class BorrowService
    {
        private readonly IBorrowRecordRepository _borrowRepository;
        private readonly IBookRepository _bookRepository;

        public BorrowService(IBorrowRecordRepository borrowRepository, IBookRepository bookRepository)
        {
            _borrowRepository = borrowRepository;
            _bookRepository = bookRepository;
        }

        public Task<IEnumerable<BorrowRecord>> GetAllRecordsAsync() => _borrowRepository.GetAllWithDetailsAsync();

        public async Task<string> BorrowBookAsync(int userId, int bookId)
        {
            var book = await _bookRepository.GetByIdAsync(bookId);
            if (book == null || book.Quantity <= 0) return "Book not available.";

            var existing = await _borrowRepository.FindAsync(r => r.UserID == userId && r.BookID == bookId && !r.Returned);
            if (System.Linq.Enumerable.Any(existing)) return "You have already borrowed this book.";

            var record = new BorrowRecord
            {
                UserID = userId,
                BookID = bookId,
                BorrowDate = DateTime.Now,
                DueDate = DateTime.Now.AddDays(14),
                Returned = false
            };

            book.Quantity--;
            _bookRepository.Update(book);
            await _borrowRepository.AddAsync(record);
            await _borrowRepository.SaveChangesAsync();

            return "Success";
        }
    }
}
