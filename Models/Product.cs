using System.ComponentModel.DataAnnotations;

namespace Lab07.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Không được để trống tên sản phẩm")]
        public string Name { get; set; } = string.Empty;

        [Range(0.01, double.MaxValue, ErrorMessage = "Giá sản phẩm phải lớn hơn 0")]
        public double Price { get; set; }

        [Required(ErrorMessage = "Phải chọn loại sản phẩm")]
        public int CategoryId { get; set; }

        public Category? Category { get; set; }

        public string? Image { get; set; }
    }
}
