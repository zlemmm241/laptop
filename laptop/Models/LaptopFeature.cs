using System.ComponentModel.DataAnnotations.Schema;

namespace LaptopDSS.Models
{
    [Table("Laptop_Features")] // Khai báo tên bảng dưới MySQL
    public class LaptopFeature
    {
        [Column("laptop_id")] // Ánh xạ đúng cột dưới MySQL
        public int LaptopId { get; set; }

        [Column("feature_id")] // Ánh xạ đúng cột dưới MySQL
        public int FeatureId { get; set; }

        public virtual Laptop Laptop { get; set; } = null!;
    }
}