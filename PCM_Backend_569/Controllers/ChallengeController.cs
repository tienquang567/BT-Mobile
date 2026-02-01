using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PCM_Backend_569.Data;
using PCM_Backend_569.Models;

namespace PCM_Backend_569.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChallengeController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public ChallengeController(ApplicationDbContext context) => _context = context;

        // 1. Lấy danh sách kèo
        [HttpGet("list")]
        public async Task<IActionResult> GetChallenges()
        {
            var challenges = await _context.Challenges
                .Include(c => c.Creator)
                .OrderByDescending(c => c.CreatedAt)
                .Select(c => new {
                    id = c.Id,
                    title = c.Title,
                    description = c.Description,
                    status = c.Status,
                    creatorName = c.Creator != null ? c.Creator.UserName : "Admin",
                    rating = 5.0 // Thêm trường này nếu Flutter Model của bạn yêu cầu
                })
                .ToListAsync();
            return Ok(challenges);
        }

        // 2. Tạo kèo mới
        [HttpPost("create")]
        public async Task<IActionResult> CreateChallenge([FromBody] ChallengeCreateDto request)
        {
            // Kiểm tra dữ liệu đầu vào
            if (request == null || string.IsNullOrEmpty(request.Title))
                return BadRequest(new { message = "Tiêu đề không được để trống" });

            try
            {
                var challenge = new Challenge
                {
                    Title = request.Title,
                    Description = request.Description ?? "", // Tránh null lỗi DB
                    CreatorId = request.MemberId, // request.MemberId đã là string rồi
                    Status = "Open",
                    CreatedAt = DateTime.Now
                };

                _context.Challenges.Add(challenge);
                await _context.SaveChangesAsync();

                return Ok(new { success = true, message = "Tạo kèo thành công" });
            }
            catch (Exception ex)
            {
                // Nếu lỗi DB, nó sẽ báo ở đây
                return BadRequest(new { message = ex.Message });
            }
        }
    }

    // Class DTO để nhận dữ liệu JSON
    public class ChallengeCreateDto
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string MemberId { get; set; }
    }
}