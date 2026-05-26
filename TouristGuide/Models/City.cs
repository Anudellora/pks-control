namespace TouristGuide.Models
{
    public class City
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Region { get; set; } = string.Empty;
        public int Population { get; set; }
        public string History { get; set; } = string.Empty;
        public string CoatOfArmsUrl { get; set; } = string.Empty;
        public string PhotoUrl { get; set; } = string.Empty;

        // Связь один-ко-многим: у одного города много достопримечательностей
        public List<Attraction> Attractions { get; set; } = new();
    }
}