using System.ComponentModel.DataAnnotations;

namespace Lab07.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên loại")]
        public string Name { get; set; } = string.Empty;

        public List<Product>? Products { get; set; }
    }
}
