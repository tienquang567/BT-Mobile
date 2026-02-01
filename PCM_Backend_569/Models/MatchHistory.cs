using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PCM_Backend_569.Models
{
    [Table("569_MatchHistories")]
    public class MatchHistory
    {
        [Key]
        public int Id { get; set; }

        public int ChallengeId { get; set; }
        [ForeignKey("ChallengeId")]
        public virtual Challenge? Challenge { get; set; }

        // Lưu thông tin 2 người đấu để truy vấn nhanh
        public int Player1Id { get; set; }
        public int Player2Id { get; set; }

        public string Score { get; set; } = "0-0"; // Tỉ số trận đấu
        public DateTime MatchDate { get; set; } = DateTime.Now;
        public string Result { get; set; } // Ví dụ: "Player 1 Win" hoặc "Draw"
    }
}