using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PCM_Backend_569.Models;

namespace PCM_Backend_569.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Member> Members { get; set; }
        public DbSet<WalletTransaction> WalletTransactions { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<MatchHistory> MatchHistories { get; set; }
        public DbSet<Challenge> Challenges { get; set; }

        // --- THÊM ĐOẠN NÀY ĐỂ TRÁNH LỖI TIỀN TỆ ---
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Cấu hình cho cột tiền trong bảng Member
            builder.Entity<Member>()
                .Property(m => m.WalletBalance)
                .HasPrecision(18, 2); // 18 số, 2 số lẻ sau dấu phẩy

            // Cấu hình cho cột tiền trong bảng Booking
            builder.Entity<Booking>()
                .Property(b => b.TotalPrice)
                .HasPrecision(18, 2);

            // Cấu hình cho cột tiền trong bảng giao dịch ví
            builder.Entity<WalletTransaction>()
                .Property(w => w.Amount)
                .HasPrecision(18, 2);
        }
    }
}