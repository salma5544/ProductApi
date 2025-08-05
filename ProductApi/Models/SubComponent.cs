using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductApi.Models
{
    public class SubComponent
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;
        public string Material { get; set; } = null!;
        public string CustomNotes { get; set; } = string.Empty; 

        public int Count { get; set; }
        public int TotalQuantity { get; set; } // This should be calculated (Count * Component.Quantity)
        public SizeDetail DetailSize { get; set; } = null!;
        public SizeDetail? CuttingSize { get; set; } 
        public SizeDetail? FinalSize { get; set; } 

        public VeneerLayer VeneerLayer { get; set; } = null!;

        [ForeignKey("ComponentId")]
        public int ComponentId { get; set; }
        public virtual Component Component { get; set; } = null!;
    }
    [Owned]
    public class SizeDetail
    {
        public decimal Length { get; set; }
        public decimal Width { get; set; }
        public decimal Thickness { get; set; }
    }

    [Owned]
    public class VeneerLayer
    {
        public string Inner { get; set; }
        public string Outer { get; set; }
    }
}
