using Microsoft.AspNetCore.Mvc;
using PCM_Backend_569.Data;
using PCM_Backend_569.Models;
using Microsoft.EntityFrameworkCore;

namespace PCM_Backend_569.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WalletController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public WalletController(ApplicationDbContext context) => _context = context;

        // 1. API Nạp tiền vào ví
        [HttpPost("deposit")]
        public async Task<IActionResult> Deposit(int memberId, decimal amount)
        {
            if (amount <= 0) return BadRequest("Số tiền nạp phải lớn hơn 0");

            var member = await _context.Members.FindAsync(memberId);
            if (member == null) return NotFound("Hội viên không tồn tại");

            // Cộng tiền vào số dư bảng 569_members
            member.WalletBalance += amount;

            // Lưu lịch sử vào bảng 569_wallettransactions
            var transaction = new WalletTransaction
            {
                MemberId = memberId,
                Amount = amount,
                Type = "Deposit",
                CreatedDate = DateTime.Now
            };

            _context.WalletTransactions.Add(transaction);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Nạp tiền thành công", Balance = member.WalletBalance });
        }

        // 2. API Lấy lịch sử giao dịch (Giúp hội viên theo dõi biến động số dư)
        [HttpGet("history/{memberId}")]
        public async Task<IActionResult> GetWalletHistory(int memberId)
        {
            var history = await _context.WalletTransactions
                .Where(t => t.MemberId == memberId)
                .OrderByDescending(t => t.CreatedDate)
                .Select(t => new {
                    Ngay = t.CreatedDate.ToString("dd/MM/yyyy HH:mm"),
                    SoTien = t.Amount > 0 ? $"+{t.Amount:N0}" : $"{t.Amount:N0}",
                    Loai = t.Type == "Deposit" ? "Nạp tiền" : "Thanh toán sân",
                    NoiDung = t.Type == "Deposit" ? "Bạn đã nạp tiền vào tài khoản" : "Trừ tiền dịch vụ đặt sân"
                })
                .ToListAsync();

            if (history == null || !history.Any()) return Ok(new { Message = "Chưa có giao dịch nào" });

            return Ok(history);
        }

        // 3. API Xem số dư hiện tại
        [HttpGet("balance/{memberId}")]
        public async Task<IActionResult> GetBalance(int memberId)
        {
            var member = await _context.Members.FindAsync(memberId);
            if (member == null) return NotFound("Hội viên không tồn tại");

            return Ok(new { FullName = member.FullName, Balance = member.WalletBalance });
        }
    }
}