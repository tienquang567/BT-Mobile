using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PCM_Backend_569.Data;
using PCM_Backend_569.Models;

namespace PCM_Backend_569.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager; // Thêm để xử lý đăng nhập hệ thống
        private readonly ApplicationDbContext _context;

        public AuthController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
        }

        // 1. API ĐĂNG KÝ (Tương ứng nút "Đăng ký ngay")
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterModel model)
        {
            var userExists = await _userManager.FindByEmailAsync(model.Email);
            if (userExists != null) return BadRequest("Email đã được sử dụng!");

            var user = new ApplicationUser { UserName = model.Email, Email = model.Email };
            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                var member = new Member
                {
                    UserId = user.Id,
                    FullName = model.FullName,
                    WalletBalance = 0,
                    Tier = "Standard"
                };

                _context.Members.Add(member);
                await _context.SaveChangesAsync();

                return Ok(new { Message = "Đăng ký tài khoản hội viên thành công!" });
            }
            return BadRequest(result.Errors);
        }

        // 2. API ĐĂNG NHẬP (Tương ứng giao diện hình)
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginModel model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user != null)
            {
                // Sử dụng PasswordSignInAsync để hỗ trợ "Ghi nhớ đăng nhập"
                var result = await _signInManager.PasswordSignInAsync(
                    user,
                    model.Password,
                    model.RememberMe, // Xử lý checkbox
                    lockoutOnFailure: false);

                if (result.Succeeded)
                {
                    var member = await _context.Members.FirstOrDefaultAsync(m => m.UserId == user.Id);

                    return Ok(new
                    {
                        Status = "Success",
                        MemberId = member?.Id,
                        FullName = member?.FullName,
                        Email = user.Email
                    });
                }
            }
            return Unauthorized("Email hoặc mật khẩu không chính xác!");
        }

        // 3. API ĐĂNG XUẤT (Tương ứng nút "Đăng xuất" trên menu)
        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return Ok(new { Message = "Đã đăng xuất thành công" });
        }
    }

    // Class hứng dữ liệu cập nhật theo giao diện
    public class RegisterModel
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
    }

    public class LoginModel
    {
        public string Email { get; set; } //
        public string Password { get; set; } //
        public bool RememberMe { get; set; } // Khớp với "Ghi nhớ đăng nhập"
    }
}