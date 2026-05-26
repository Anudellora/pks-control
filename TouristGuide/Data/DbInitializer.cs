using TouristGuide.Models;

namespace TouristGuide.Data
{
    public static class DbInitializer
    {
        public static void Seed(AppDbContext context)
        {
            context.Database.EnsureCreated();

            if (context.Cities.Any())
            {
                MigrateExternalUrlsToLocal(context);
                return;
            }

            var moscow = new City
            {
                Name = "Москва",
                Region = "Москва",
                Population = 13104177,
                History = "Москва основана в 1147 году. Является столицей Российской Федерации, " +
                          "крупнейшим политическим, экономическим, культурным и научным центром страны. " +
                          "Город расположен на берегах Москвы-реки в центре Восточно-Европейской равнины.",
                CoatOfArmsUrl = "/images/moscow_coat.png",
                PhotoUrl = "/images/moscow.jpg",
                Attractions = new List<Attraction>
                {
                    new Attraction
                    {
                        Name = "Красная площадь",
                        ShortDescription = "Главная площадь Москвы и одна из самых известных площадей мира.",
                        History = "Красная площадь сформировалась в конце XV века. На протяжении веков являлась " +
                                  "торговым и общественным центром города. Включена в список Всемирного наследия ЮНЕСКО.",
                        PhotoUrl = "/images/red_square.jpg",
                        WorkingHours = "Круглосуточно",
                        TicketPrice = null
                    },
                    new Attraction
                    {
                        Name = "Третьяковская галерея",
                        ShortDescription = "Художественный музей с крупнейшей коллекцией русского изобразительного искусства.",
                        History = "Основана в 1856 году купцом Павлом Третьяковым. В 1892 году коллекция была передана " +
                                  "в дар городу Москве. Сегодня собрание насчитывает более 180 000 произведений.",
                        PhotoUrl = "/images/tretyakov.jpg",
                        WorkingHours = "Вт–Вс: 10:00–18:00, Пн — выходной",
                        TicketPrice = 700m
                    }
                }
            };

            var spb = new City
            {
                Name = "Санкт-Петербург",
                Region = "Санкт-Петербург",
                Population = 5601911,
                History = "Санкт-Петербург основан Петром I в 1703 году. С 1712 по 1918 год был столицей Российской " +
                          "империи. Город известен своими дворцами, музеями, разводными мостами и белыми ночами. " +
                          "Исторический центр включён в список Всемирного наследия ЮНЕСКО.",
                CoatOfArmsUrl = "/images/spb_coat.png",
                PhotoUrl = "/images/spb.jpg",
                Attractions = new List<Attraction>
                {
                    new Attraction
                    {
                        Name = "Эрмитаж",
                        ShortDescription = "Один из крупнейших и старейших художественных музеев мира.",
                        History = "Государственный Эрмитаж берёт своё начало с коллекций Екатерины II, приобретённых " +
                                  "в 1764 году. Сегодня собрание музея насчитывает более трёх миллионов произведений.",
                        PhotoUrl = "/images/hermitage.jpg",
                        WorkingHours = "Вт, Чт, Сб, Вс: 11:00–18:00; Ср, Пт: 11:00–20:00; Пн — выходной",
                        TicketPrice = 500m
                    },
                    new Attraction
                    {
                        Name = "Петропавловская крепость",
                        ShortDescription = "Историческое ядро города, место его основания в 1703 году.",
                        History = "Заложена Петром I 27 мая 1703 года на Заячьем острове. Никогда не использовалась " +
                                  "по прямому военному назначению; в её стенах находилась тюрьма для политических заключённых.",
                        PhotoUrl = "/images/peter_paul.jpg",
                        WorkingHours = "Ежедневно: 10:00–18:00",
                        TicketPrice = 600m
                    }
                }
            };

            var kazan = new City
            {
                Name = "Казань",
                Region = "Республика Татарстан",
                Population = 1318604,
                History = "Казань — один из древнейших городов России, основан в начале XI века. Столица Республики " +
                          "Татарстан. Известна уникальным сочетанием восточной и европейской культур, " +
                          "а Казанский Кремль включён в список Всемирного наследия ЮНЕСКО.",
                CoatOfArmsUrl = "/images/kazan_coat.png",
                PhotoUrl = "/images/kazan.jpg",
                Attractions = new List<Attraction>
                {
                    new Attraction
                    {
                        Name = "Казанский Кремль",
                        ShortDescription = "Древняя крепость в центре Казани, объект Всемирного наследия ЮНЕСКО.",
                        History = "Построен в X–XVI веках. После взятия Казани Иваном Грозным в 1552 году был перестроен " +
                                  "в камне. На территории расположены мечеть Кул-Шариф и Благовещенский собор.",
                        PhotoUrl = "/images/kazan_kremlin.jpg",
                        WorkingHours = "Ежедневно: 08:00–22:00",
                        TicketPrice = null
                    }
                }
            };

            context.Cities.AddRange(moscow, spb, kazan);
            context.SaveChanges();
        }

        private static void MigrateExternalUrlsToLocal(AppDbContext context)
        {
            var cityMap = new Dictionary<string, (string photo, string coat)>
            {
                ["Москва"]          = ("/images/moscow.jpg", "/images/moscow_coat.png"),
                ["Санкт-Петербург"] = ("/images/spb.jpg",    "/images/spb_coat.png"),
                ["Казань"]          = ("/images/kazan.jpg",  "/images/kazan_coat.png"),
            };

            var attractionMap = new Dictionary<string, string>
            {
                ["Красная площадь"]         = "/images/red_square.jpg",
                ["Третьяковская галерея"]   = "/images/tretyakov.jpg",
                ["Эрмитаж"]                 = "/images/hermitage.jpg",
                ["Петропавловская крепость"] = "/images/peter_paul.jpg",
                ["Казанский Кремль"]        = "/images/kazan_kremlin.jpg",
            };

            var changed = false;

            foreach (var city in context.Cities)
            {
                if (!cityMap.TryGetValue(city.Name, out var local)) continue;
                if (city.PhotoUrl.StartsWith("http"))      { city.PhotoUrl = local.photo; changed = true; }
                if (city.CoatOfArmsUrl.StartsWith("http")) { city.CoatOfArmsUrl = local.coat;  changed = true; }
            }

            foreach (var attraction in context.Attractions)
            {
                if (!attractionMap.TryGetValue(attraction.Name, out var local)) continue;
                if (attraction.PhotoUrl.StartsWith("http")) { attraction.PhotoUrl = local; changed = true; }
            }

            if (changed) context.SaveChanges();
        }
    }
}
