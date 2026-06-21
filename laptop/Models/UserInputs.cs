namespace LaptopDSS.Models
{
    public class UserInputs
    {
        public decimal MaxBudget { get; set; } = 100000000;
        public int SelectedBrandId { get; set; }

        // Các bộ lọc nâng cao mới bổ sung cho trang Tìm Kiếm
        public int? RequiredRam { get; set; }
        public string? CardType { get; set; } // "Onboard" hoặc "Discrete" (Card rời)
        public int? RequiredStorage { get; set; } // 256, 512, 1024
        public double? MaxWeight { get; set; } // Trọng lượng tối đa mong muốn

        // Phục vụ luồng Hệ Luật (Trợ lý thông minh)
        public string? Job { get; set; }
        public string? MoveFrequency { get; set; }
    }
}