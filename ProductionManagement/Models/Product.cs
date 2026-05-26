using System.ComponentModel.DataAnnotations;

namespace ProductionManagement.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Наименование продукта обязательно")]
        [StringLength(200, MinimumLength = 2, ErrorMessage = "Название должно быть от 2 до 200 символов")]
        [Display(Name = "Название")]
        public string Name { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Описание не более 1000 символов")]
        [Display(Name = "Описание")]
        public string? Description { get; set; }

        [Display(Name = "Характеристики (JSON)")]
        public string? Specifications { get; set; }

        [StringLength(100, ErrorMessage = "Категория не более 100 символов")]
        [Display(Name = "Категория")]
        public string? Category { get; set; }

        [Required(ErrorMessage = "Минимальный запас обязателен")]
        [Range(0, int.MaxValue, ErrorMessage = "Минимальный запас не может быть отрицательным")]
        [Display(Name = "Минимальный запас")]
        public int MinimalStock { get; set; }

        [Required(ErrorMessage = "Время производства обязательно")]
        [Range(1, 100000, ErrorMessage = "Время производства должно быть от 1 до 100000 минут")]
        [Display(Name = "Время производства (мин/шт)")]
        public int ProductionTimePerUnit { get; set; }

        public List<ProductMaterial> ProductMaterials { get; set; } = new();
        public List<WorkOrder> WorkOrders { get; set; } = new();
    }
}
