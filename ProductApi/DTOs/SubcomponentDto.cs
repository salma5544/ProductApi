using ProductApi.Models;

namespace ProductApi.DTOs
{
    public class SubcomponentDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Material { get; set; } = null!;
        public string CustomNotes { get; set; } = null!;
        public int Count { get; set; }
        public int TotalQuantity { get; set; }

        public SizeDetail DetailSize { get; set; } = null!;
        public SizeDetail CuttingSize { get; set; } = null!;
        public SizeDetail FinalSize { get; set; } = null!;
        public VeneerLayer VeneerLayer { get; set; } = null!;
        public int ComponentId { get; set; }
    }
}
