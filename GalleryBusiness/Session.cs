using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GalleryBusiness
{
    public class Session
    {
        [Key]
        [StringLength(50)]
        public string SessionId { get; set; } = string.Empty;

        [Required]
        public int UserId { get; set; }

        [Required]
        [StringLength(20)]
        public string Role { get; set; } = string.Empty; // "Admin" or "Student"

        public DateTime ExpiresAt { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; } = null!;
    }
}
