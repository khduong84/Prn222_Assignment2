using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GalleryBusiness
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string Password { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Role { get; set; } = string.Empty; // "Admin" or "Student"

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public virtual ICollection<BorrowRecord> BorrowRecords { get; set; } = new List<BorrowRecord>();
        public virtual ICollection<Session> Sessions { get; set; } = new List<Session>();
    }
}
