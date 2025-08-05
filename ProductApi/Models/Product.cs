using System.ComponentModel;

namespace ProductApi.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public decimal Price { get; set; }
        public virtual List<Component> Components { get; set; } = new();
    }
}
