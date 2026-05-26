using System.ComponentModel.DataAnnotations;

namespace ProductionManagement.Models
{
    public class Material
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Наименование материала обязательно")]
        [StringLength(200, MinimumLength = 2, ErrorMessage = "Название должно быть от 2 до 200 символов")]
        [Display(Name = "Название")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Количество обязательно")]
        [Range(0, double.MaxValue, ErrorMessage = "Количество не может быть отрицательным")]
        [Display(Name = "Количество на складе")]
        public decimal Quantity { get; set; }

        [Required(ErrorMessage = "Единица измерения обязательна")]
        [StringLength(20, ErrorMessage = "Единица измерения не более 20 символов")]
        [Display(Name = "Единица измерения")]
        public string UnitOfMeasure { get; set; } = string.Empty;

        [Required(ErrorMessage = "Минимальный запас обязателен")]
        [Range(0, double.MaxValue, ErrorMessage = "Минимальный запас не может быть отрицательным")]
        [Display(Name = "Минимальный запас")]
        public decimal MinimalStock { get; set; }

        public bool IsLowStock => Quantity <= MinimalStock;

        public List<ProductMaterial> ProductMaterials { get; set; } = new();
    }
}
