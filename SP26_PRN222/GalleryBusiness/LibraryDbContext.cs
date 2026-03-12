using Microsoft.EntityFrameworkCore;

namespace GalleryBusiness
{
    public class LibraryDbContext : DbContext
    {
        public LibraryDbContext()
        {
        }

        public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options)
        {
        }

        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<Book> Books { get; set; }
        public virtual DbSet<BorrowRecord> BorrowRecords { get; set; }
        public virtual DbSet<Session> Sessions { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Default connection string if not provided via DI
                optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=LibraryDb;Trusted_Connection=True;MultipleActiveResultSets=true");
            }
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<User>(entity =>
            {
                entity.HasIndex(u => u.Email).IsUnique();
            });

            builder.Entity<Book>(entity =>
            {
                entity.HasIndex(b => b.ISBN).IsUnique();
            });

            builder.Entity<BorrowRecord>(entity =>
            {
                entity.HasOne(d => d.User)
                    .WithMany(p => p.BorrowRecords)
                    .HasForeignKey(d => d.UserID);

                entity.HasOne(d => d.Book)
                    .WithMany(p => p.BorrowRecords)
                    .HasForeignKey(d => d.BookID);
            });

            builder.Entity<Session>(entity =>
            {
                entity.HasOne(d => d.User)
                    .WithMany(p => p.Sessions)
                    .HasForeignKey(d => d.UserID);
            });

            // Seed Data
            builder.Entity<User>().HasData(
                new User { ID = 1, FullName = "Admin User", Email = "admin@library.com", Password = "123", Role = "Admin", CreatedAt = DateTime.Now },
                new User { ID = 2, FullName = "Student User", Email = "student@library.com", Password = "123", Role = "Student", CreatedAt = DateTime.Now }
            );

            builder.Entity<Book>().HasData(
                new Book { ID = 1, Title = "C# Programming", Author = "John Smith", Category = "IT", ISBN = "B001", Quantity = 10, CreatedAt = DateTime.Now },
                new Book { ID = 2, Title = "ASP.NET Core in Action", Author = "Andrew Lock", Category = "IT", ISBN = "B002", Quantity = 5, CreatedAt = DateTime.Now },
                new Book { ID = 3, Title = "Clean Code", Author = "Robert C. Martin", Category = "Software Engineering", ISBN = "B003", Quantity = 3, CreatedAt = DateTime.Now }
            );
        }
    }
}
