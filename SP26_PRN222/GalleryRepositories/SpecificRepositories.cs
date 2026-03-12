using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using GalleryBusiness;

namespace GalleryRepositories
{
    public interface IUserRepository : IRepository<User>
    {
        Task<User> GetByEmailAsync(string email);
    }

    public class UserRepository : Repository<User>, IUserRepository
    {
        public UserRepository(LibraryDbContext context) : base(context) { }

        public async Task<User> GetByEmailAsync(string email)
        {
            return await _dbSet.FirstOrDefaultAsync(u => u.Email == email);
        }
    }

    public interface IBookRepository : IRepository<Book> { }
    public class BookRepository : Repository<Book>, IBookRepository
    {
        public BookRepository(LibraryDbContext context) : base(context) { }
    }

    public interface IBorrowRecordRepository : IRepository<BorrowRecord> 
    {
        Task<IEnumerable<BorrowRecord>> GetAllWithDetailsAsync();
    }

    public class BorrowRecordRepository : Repository<BorrowRecord>, IBorrowRecordRepository
    {
        public BorrowRecordRepository(LibraryDbContext context) : base(context) { }

        public async Task<IEnumerable<BorrowRecord>> GetAllWithDetailsAsync()
        {
            return await _dbSet.Include(r => r.User).Include(r => r.Book).ToListAsync();
        }
    }

    public interface ISessionRepository : IRepository<Session> { }
    public class SessionRepository : Repository<Session>, ISessionRepository
    {
        public SessionRepository(LibraryDbContext context) : base(context) { }
    }
}
