using System.ComponentModel.DataAnnotations;

namespace BlazorServer.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Название обязательно")]
        [StringLength(200, MinimumLength = 2, ErrorMessage = "Название: от 2 до 200 символов")]
        public string Name { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Описание не более 1000 символов")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Цена обязательна")]
        [Range(0.01, 9_999_999, ErrorMessage = "Цена должна быть больше 0")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Количество обязательно")]
        [Range(0, int.MaxValue, ErrorMessage = "Количество не может быть отрицательным")]
        public int Stock { get; set; }

        [StringLength(100, ErrorMessage = "Категория: до 100 символов")]
        public string? Category { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
