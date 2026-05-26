using System.ComponentModel.DataAnnotations;

namespace ProductionManagement.Models
{
    public class ProductionLine
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Название линии обязательно")]
        [StringLength(200, MinimumLength = 2, ErrorMessage = "Название должно быть от 2 до 200 символов")]
        [Display(Name = "Название линии")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Статус обязателен")]
        [RegularExpression("^(Active|Stopped)$", ErrorMessage = "Статус должен быть 'Active' или 'Stopped'")]
        [Display(Name = "Статус")]
        public string Status { get; set; } = "Stopped";

        [Required(ErrorMessage = "Коэффициент эффективности обязателен")]
        [Range(0.5, 2.0, ErrorMessage = "Коэффициент эффективности должен быть от 0.5 до 2.0")]
        [Display(Name = "Коэффициент эффективности")]
        public float EfficiencyFactor { get; set; } = 1.0f;

        [Display(Name = "Текущий заказ")]
        public int? CurrentWorkOrderId { get; set; }

        public WorkOrder? CurrentWorkOrder { get; set; }
        public List<WorkOrder> WorkOrders { get; set; } = new();
    }
}
