namespace Ritualka.Models
{
    public enum ProductCategory
    {
        Grob,
        Venok,
        Pamyatnik,
        Odezhda
    }
    public class Product
    {
        public int Id { get; set; }
        public ProductCategory Category { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string? ImagePath { get; set; }


        public string? Material { get; set; }
        public string? Upholstery { get; set; }

        public string? FlowerComposition { get; set; }
        public string? RibbonText { get; set; }

        public string? StoneType { get; set; }
    }
}
