namespace ProductApi.DTOs
{
    public class ComponentDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int Quantity { get; set; }
        public List<SubcomponentDto> Subcomponents { get; set; } = new();
    }
}
