using Microsoft.AspNetCore.Mvc;
using PCM_Backend_569.Data;
using Microsoft.EntityFrameworkCore;

[Route("api/[controller]")]
[ApiController]
public class HomeController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    public HomeController(ApplicationDbContext context) => _context = context;

    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary()
    {
        // Lấy dữ liệu cho trang chủ
        var totalMembers = await _context.Members.CountAsync();
        var activeChallenges = await _context.Challenges.CountAsync(c => c.Status == "Open");

        return Ok(new
        {
            ClubName = "CLB Vợt Thủ Phố Núi", // Tiêu đề trong hình
            Description = "Hệ thống quản lý CLB Pickleball - Đánh kèo, Tính điểm, Đặt sân trực tuyến",
            Stats = new
            {
                Members = totalMembers,
                Challenges = activeChallenges
            },
            News = new[] {
                new { Title = "Giải đấu giao lưu tháng 2", Date = "2026-02-15" },
                new { Title = "Thông báo bảo trì sân số 1", Date = "2026-02-01" }
            }
        });
    }
}