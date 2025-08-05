using System.ComponentModel.DataAnnotations.Schema;

namespace ProductApi.Models
{
    public class Component
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int Quantity { get; set; }
        public int ProductId { get; set; }
        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; } = null!;
        public virtual List<SubComponent> SubComponents { get; set; } = new();
    }
}
