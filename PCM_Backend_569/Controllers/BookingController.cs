using Microsoft.AspNetCore.Mvc;
using PCM_Backend_569.Data;
using PCM_Backend_569.Models;
using Microsoft.EntityFrameworkCore;

namespace PCM_Backend_569.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public BookingController(ApplicationDbContext context) => _context = context;

        // 1. Lấy danh sách để hiển thị bảng Đặt sân
        [HttpGet("list")]
        public async Task<IActionResult> GetBookings()
        {
            var now = DateTime.Now;
            var bookings = await _context.Bookings
                .Include(b => b.Member)
                .OrderByDescending(b => b.BookingDate)
                .ThenByDescending(b => b.StartTime)
                .Select(b => new {
                    Ngay = b.BookingDate.ToString("dd/MM/yyyy"),
                    ThoiGian = $"{b.StartTime:hh\\:mm} - {b.EndTime:hh\\:mm}",
                    NguoiDat = b.Member != null ? b.Member.FullName : "Admin",
                    GhiChu = b.Notes,
                    HanhDong = (b.BookingDate.Date < now.Date || (b.BookingDate.Date == now.Date && b.EndTime < now.TimeOfDay))
                               ? "Đã qua" : "Sắp tới"
                })
                .ToListAsync();
            return Ok(bookings);
        }

        // 2. Đặt sân mới + Trừ tiền + Ghi log ví
        [HttpPost("create")]
        public async Task<IActionResult> CreateBooking([FromBody] BookingRequest request)
        {
            if (request == null) return BadRequest("Dữ liệu không hợp lệ");

            // Kiểm tra trùng lịch
            bool isOverlapping = await _context.Bookings.AnyAsync(b =>
                b.CourtName == request.CourtName &&
                b.BookingDate.Date == request.BookingDate.Date &&
                ((request.StartTime >= b.StartTime && request.StartTime < b.EndTime) ||
                 (request.EndTime > b.StartTime && request.EndTime <= b.EndTime)));

            if (isOverlapping) return BadRequest("Khung giờ này đã có người đặt!");

            // Kiểm tra Member và Ví
            var member = await _context.Members.FindAsync(request.MemberId);
            if (member == null) return NotFound("Hội viên không tồn tại");

            decimal price = 100000; // Giá mặc định 1 ca
            if (member.WalletBalance < price) return BadRequest("Số dư ví không đủ (Cần 100,000đ)");

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Trừ tiền Member
                member.WalletBalance -= price;

                // Tạo record Đặt sân
                var newBooking = new Booking
                {
                    MemberId = request.MemberId,
                    CourtName = request.CourtName,
                    BookingDate = request.BookingDate,
                    StartTime = request.StartTime,
                    EndTime = request.EndTime,
                    Notes = request.Notes,
                    TotalPrice = price,
                    Status = "Confirmed"
                };

                // Ghi lịch sử giao dịch ví (Để minh bạch tiền bạc)
                var walletLog = new WalletTransaction
                {
                    MemberId = request.MemberId,
                    Amount = -price,
                    Type = $"Đặt sân {request.CourtName}",
                    CreatedDate = DateTime.Now
                };

                _context.Bookings.Add(newBooking);
                _context.WalletTransactions.Add(walletLog);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new { message = "Đặt sân thành công!", balance = member.WalletBalance });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return BadRequest("Lỗi hệ thống: " + ex.Message);
            }
        }

        // 3. API MỚI: Xem lịch sử giao dịch ví của từng Member
        [HttpGet("wallet-history/{memberId}")]
        public async Task<IActionResult> GetWalletHistory(int memberId)
        {
            var history = await _context.WalletTransactions
                .Where(w => w.MemberId == memberId)
                .OrderByDescending(w => w.CreatedDate)
                .Select(w => new {
                    NgayGD = w.CreatedDate.ToString("dd/MM/yyyy HH:mm"),
                    NoiDung = w.Type,
                    SoTien = w.Amount,
                    Dau = w.Amount < 0 ? "-" : "+"
                })
                .ToListAsync();

            return Ok(history);
        }
    }

    public class BookingRequest
    {
        public int MemberId { get; set; }
        public string CourtName { get; set; }
        public DateTime BookingDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string? Notes { get; set; }
    }
}