using System.ComponentModel.DataAnnotations.Schema;

namespace LaptopDSS.Models
{
    [Table("Laptops")] // Khai báo tên bảng dưới MySQL
    public class Laptop
    {
        public int Id { get; set; }

        [Column("brand_id")] // Khóa ngoại nối với bảng Brands
        public int BrandId { get; set; }

        [Column("category_id")] // Khóa ngoại nối với bảng Categories
        public int CategoryId { get; set; }

        [Column("model_name")]
        public string ModelName { get; set; } = string.Empty;

        [Column("price")]
        public decimal Price { get; set; }

        [Column("cpu")]
        public string Cpu { get; set; } = string.Empty;

        [Column("ram")]
        public int Ram { get; set; }

        [Column("storage")]
        public int Storage { get; set; }

        [Column("screen_size")]
        public decimal ScreenSize { get; set; }

        [Column("weight")]
        public double Weight { get; set; }

        [Column("battery_capacity")]
        public int BatteryCapacity { get; set; }

        [Column("image_url")]
        public string? ImageUrl { get; set; }

        // Mối quan hệ giữa các bảng
        public virtual ICollection<LaptopFeature> LaptopFeatures { get; set; } = new List<LaptopFeature>();
    }
}