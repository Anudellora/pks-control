using System.ComponentModel.DataAnnotations;

namespace ProductionManagement.Models
{
    public class ProductMaterial
    {
        [Required]
        public int ProductId { get; set; }
        public Product? Product { get; set; }

        [Required]
        public int MaterialId { get; set; }
        public Material? Material { get; set; }

        [Required(ErrorMessage = "Необходимое количество обязательно")]
        [Range(0.001, double.MaxValue, ErrorMessage = "Необходимое количество должно быть больше 0")]
        [Display(Name = "Необходимое количество")]
        public decimal QuantityNeeded { get; set; }
    }
}
