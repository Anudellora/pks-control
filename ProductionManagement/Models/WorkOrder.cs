using System.ComponentModel.DataAnnotations;

namespace ProductionManagement.Models
{
    public class WorkOrder
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Продукт обязателен")]
        [Display(Name = "Продукт")]
        public int ProductId { get; set; }
        public Product? Product { get; set; }

        [Display(Name = "Производственная линия")]
        public int? ProductionLineId { get; set; }
        public ProductionLine? ProductionLine { get; set; }

        [Required(ErrorMessage = "Количество обязательно")]
        [Range(1, int.MaxValue, ErrorMessage = "Количество должно быть не менее 1")]
        [Display(Name = "Количество единиц")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "Дата начала обязательна")]
        [Display(Name = "Дата начала")]
        public DateTime StartDate { get; set; } = DateTime.UtcNow;

        [Display(Name = "Расчётная дата завершения")]
        public DateTime EstimatedEndDate { get; set; }

        [Required(ErrorMessage = "Статус обязателен")]
        [RegularExpression("^(Pending|InProgress|Completed|Cancelled)$",
            ErrorMessage = "Недопустимый статус заказа")]
        [Display(Name = "Статус")]
        public string Status { get; set; } = "Pending";

        [Range(0, 100, ErrorMessage = "Прогресс должен быть от 0 до 100")]
        [Display(Name = "Прогресс (%)")]
        public int ProgressPercent { get; set; } = 0;

        public static string StatusDisplayName(string status) => status switch
        {
            "Pending"    => "Ожидание",
            "InProgress" => "В производстве",
            "Completed"  => "Завершён",
            "Cancelled"  => "Отменён",
            _            => status
        };

        public static string StatusBadgeClass(string status) => status switch
        {
            "Pending"    => "bg-secondary",
            "InProgress" => "bg-primary",
            "Completed"  => "bg-success",
            "Cancelled"  => "bg-danger",
            _            => "bg-secondary"
        };
    }
}
