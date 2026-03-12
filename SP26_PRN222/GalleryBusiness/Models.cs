using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GalleryBusiness
{
    public class User
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; }

        [Required]
        [StringLength(100)]
        public string Email { get; set; }

        [Required]
        [StringLength(255)]
        public string Password { get; set; }

        [Required]
        [StringLength(20)]
        public string Role { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public virtual ICollection<BorrowRecord> BorrowRecords { get; set; }
        public virtual ICollection<Session> Sessions { get; set; }
    }

    public class Book
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; }

        [Required]
        [StringLength(100)]
        public string Author { get; set; }

        [StringLength(100)]
        public string Category { get; set; }

        [Required]
        [StringLength(20)]
        public string ISBN { get; set; }

        public int Quantity { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public virtual ICollection<BorrowRecord> BorrowRecords { get; set; }
    }

    public class BorrowRecord
    {
        [Key]
        public int ID { get; set; }

        public int UserID { get; set; }
        public virtual User User { get; set; }

        public int BookID { get; set; }
        public virtual Book Book { get; set; }

        public DateTime BorrowDate { get; set; } = DateTime.Now;
        public DateTime DueDate { get; set; } = DateTime.Now.AddDays(14);
        public bool Returned { get; set; } = false;
    }

    public class Session
    {
        [Key]
        [StringLength(50)]
        public string SessionID { get; set; }

        public int UserID { get; set; }
        public virtual User User { get; set; }

        [Required]
        [StringLength(20)]
        public string Role { get; set; }

        public DateTime ExpiresAt { get; set; }
    }
}
