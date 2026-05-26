using ProductionManagement.Models;

namespace ProductionManagement.Data
{
    public static class DbInitializer
    {
        public static void Seed(AppDbContext context)
        {
            context.Database.EnsureCreated();

            if (context.Materials.Any()) return;

            var materials = new[]
            {
                new Material { Name = "Сталь листовая", Quantity = 500, UnitOfMeasure = "кг", MinimalStock = 100 },
                new Material { Name = "Алюминий", Quantity = 80, UnitOfMeasure = "кг", MinimalStock = 150 },
                new Material { Name = "Пластик ABS", Quantity = 200, UnitOfMeasure = "кг", MinimalStock = 50 },
                new Material { Name = "Болты М8", Quantity = 1000, UnitOfMeasure = "шт", MinimalStock = 500 },
                new Material { Name = "Масло техническое", Quantity = 30, UnitOfMeasure = "литр", MinimalStock = 50 },
            };
            context.Materials.AddRange(materials);

            var products = new[]
            {
                new Product
                {
                    Name = "Корпус станка A1",
                    Description = "Стальной корпус для промышленного станка",
                    Category = "Корпуса",
                    MinimalStock = 5,
                    ProductionTimePerUnit = 120,
                    Specifications = "{\"weight\":\"50кг\",\"material\":\"сталь\",\"grade\":\"A1\"}"
                },
                new Product
                {
                    Name = "Крышка редуктора",
                    Description = "Алюминиевая крышка редуктора",
                    Category = "Детали редуктора",
                    MinimalStock = 10,
                    ProductionTimePerUnit = 45
                },
                new Product
                {
                    Name = "Панель управления P2",
                    Description = "Пластиковая панель управления",
                    Category = "Панели",
                    MinimalStock = 3,
                    ProductionTimePerUnit = 30
                },
            };
            context.Products.AddRange(products);

            var lines = new[]
            {
                new ProductionLine { Name = "Линия №1 (основная)", Status = "Active", EfficiencyFactor = 1.0f },
                new ProductionLine { Name = "Линия №2 (резервная)", Status = "Stopped", EfficiencyFactor = 0.8f },
                new ProductionLine { Name = "Линия №3 (высокоскоростная)", Status = "Active", EfficiencyFactor = 1.5f },
            };
            context.ProductionLines.AddRange(lines);
            context.SaveChanges();

            var productMaterials = new[]
            {
                new ProductMaterial { ProductId = products[0].Id, MaterialId = materials[0].Id, QuantityNeeded = 10m },
                new ProductMaterial { ProductId = products[0].Id, MaterialId = materials[3].Id, QuantityNeeded = 20m },
                new ProductMaterial { ProductId = products[1].Id, MaterialId = materials[1].Id, QuantityNeeded = 5m },
                new ProductMaterial { ProductId = products[1].Id, MaterialId = materials[3].Id, QuantityNeeded = 8m },
                new ProductMaterial { ProductId = products[2].Id, MaterialId = materials[2].Id, QuantityNeeded = 2m },
            };
            context.ProductMaterials.AddRange(productMaterials);

            var now = DateTime.UtcNow;
            var orders = new[]
            {
                new WorkOrder
                {
                    ProductId = products[0].Id,
                    ProductionLineId = lines[0].Id,
                    Quantity = 3,
                    StartDate = now.AddDays(-2),
                    EstimatedEndDate = now.AddHours(6),
                    Status = "InProgress",
                    ProgressPercent = 60
                },
                new WorkOrder
                {
                    ProductId = products[1].Id,
                    Quantity = 10,
                    StartDate = now.AddDays(1),
                    EstimatedEndDate = now.AddDays(1).AddHours(8),
                    Status = "Pending",
                    ProgressPercent = 0
                },
            };
            context.WorkOrders.AddRange(orders);
            context.SaveChanges();

            lines[0].CurrentWorkOrderId = orders[0].Id;
            context.SaveChanges();
        }
    }
}
