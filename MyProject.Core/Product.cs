namespace MyProject.Core
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public double Price { get; set; }

        // מפתח זר לקטגוריה (Foreign Key)
        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;
    }
}