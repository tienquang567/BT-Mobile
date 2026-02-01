using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using PCM_Backend_569.Data;
using PCM_Backend_569.Models;

var builder = WebApplication.CreateBuilder(args);

// --- L?ng nghe trên m?i IP (Ð? ði?n tho?i k?t n?i ðý?c máy tính) ---
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(5026); // Swagger s? ch?y trên http://[IP_MAY_TINH]:5026/swagger
});

// 1. C?u h?nh DbContext (MySQL)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// 2. C?u h?nh Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options => {
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// 3. C?u h?nh CORS (M? toàn b? c?a cho Flutter)
builder.Services.AddCors(options => {
    options.AddPolicy("AllowAll", policy => {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// --- TH? T? MIDDLEWARE (QUAN TR?NG) ---

// 1. Dùng CORS ð?u tiên
app.UseCors("AllowAll");

// 2. Ðýa Swagger ra ngoài 'if' ð? luôn luôn truy c?p ðý?c
app.UseSwagger();
app.UseSwaggerUI(c => {
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "PCM API V1");
    // N?u mu?n vào th?ng swagger khi m? link g?c, b có th? thêm: c.RoutePrefix = string.Empty;
});

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseRouting();

// 3. Authentication & Authorization ph?i n?m sau Routing
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();