using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PCM_Backend_569.Models
{
    [Table("569_Bookings")]
    public class Booking
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int MemberId { get; set; }

        // Tên sân: Ví dụ "Sân 1 - Sân chính"
        [Required]
        public string CourtName { get; set; }

        // Ngày đặt sân
        [Required]
        public DateTime BookingDate { get; set; }

        // Giờ bắt đầu và kết thúc (Dùng TimeSpan để quản lý giờ:phút)
        [Required]
        public TimeSpan StartTime { get; set; }

        [Required]
        public TimeSpan EndTime { get; set; }

        // Ghi chú tùy chọn
        public string? Notes { get; set; }

        public decimal TotalPrice { get; set; }

        public string Status { get; set; } = "Confirmed";

        // Liên kết với bảng Member để lấy tên người đặt
        [ForeignKey("MemberId")]
        public virtual Member? Member { get; set; }
    }
}