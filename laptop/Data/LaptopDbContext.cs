using Microsoft.EntityFrameworkCore;
using LaptopDSS.Models;

namespace LaptopDSS.Data
{
    public class LaptopDbContext : DbContext
    {
        public LaptopDbContext(DbContextOptions<LaptopDbContext> options) : base(options) { }

        public DbSet<Laptop> Laptops { get; set; }
        public DbSet<LaptopFeature> LaptopFeatures { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 1. Ép EF Core ánh xạ đúng tên bảng "Laptop_Features" trong MySQL (Giải quyết lỗi của bạn)
            modelBuilder.Entity<LaptopFeature>()
                .ToTable("Laptop_Features");

            // 2. Cấu hình khóa chính phức hợp cho bảng trung gian
            modelBuilder.Entity<LaptopFeature>()
                .HasKey(lf => new { lf.LaptopId, lf.FeatureId });

            // 3. Ép EF Core ánh xạ đúng tên bảng "Laptops" viết hoa chữ đầu trong MySQL
            modelBuilder.Entity<Laptop>()
                .ToTable("Laptops");

            base.OnModelCreating(modelBuilder);
        }
    }
}