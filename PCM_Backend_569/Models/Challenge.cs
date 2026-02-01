using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PCM_Backend_569.Models
{
    [Table("569_Challenges")]
    public class Challenge
    {
        [Key]
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Level { get; set; } = "Trung bình";
        public string Time { get; set; } = string.Empty;
        public string Location { get; set; } = "Sân PCM";
        public int CurrentPlayers { get; set; } = 1;
        public int MaxPlayers { get; set; } = 4;
        public double Rating { get; set; }
        public string Status { get; set; } = "Open";

        // Người tạo kèo
        [Required]
        public string CreatorId { get; set; } = string.Empty;
        [ForeignKey("CreatorId")]
        public virtual ApplicationUser? Creator { get; set; }

        // --- THÊM DÒNG NÀY ĐỂ HẾT LỖI ---
        public string? AcceptorId { get; set; } // Có thể null nếu chưa ai nhận
        [ForeignKey("AcceptorId")]
        public virtual ApplicationUser? Acceptor { get; set; }
        // -------------------------------

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}