using BlazorServer.Models;

namespace BlazorServer.Data
{
    public static class DbInitializer
    {
        public static void Seed(AppDbContext context)
        {
            context.Database.EnsureCreated();
            if (context.Products.Any()) return;

            context.Products.AddRange(
                new Product { Name = "iPhone 15 Pro",        Description = "Смартфон Apple, 256 ГБ, чип A17 Pro",          Price = 89_990, Stock = 15, Category = "Смартфоны" },
                new Product { Name = "Samsung Galaxy S24",   Description = "Флагман Samsung с AI-функциями",                 Price = 79_990, Stock = 20, Category = "Смартфоны" },
                new Product { Name = "MacBook Air M3 15\"",  Description = "Ноутбук Apple, 8 ГБ RAM, 256 ГБ SSD",           Price = 149_990, Stock = 8, Category = "Ноутбуки" },
                new Product { Name = "Sony WH-1000XM5",      Description = "Наушники с активным шумоподавлением",            Price = 29_990, Stock = 30, Category = "Аксессуары" },
                new Product { Name = "iPad Pro 13\" M4",     Description = "Планшет Apple с OLED, чип M4",                  Price = 119_990, Stock = 12, Category = "Планшеты" },
                new Product { Name = "AirPods Pro 2",        Description = "Беспроводные наушники Apple с ANC",              Price = 19_990, Stock = 0,  Category = "Аксессуары" },
                new Product { Name = "Xiaomi 14 Ultra",      Description = "Камерофон с объективом Leica",                   Price = 99_990, Stock = 6,  Category = "Смартфоны" }
            );
            context.SaveChanges();
        }
    }
}
