namespace MyProject.Core
{
    public class Category
    {
        public int Id { get; set; } //נוצר לבד לא ברור שצריך
        public string Name { get; set; } = string.Empty;// דוג' מוצרי חשמל,ביגוד

        // קשר אחד-לרבים: לקטגוריה יש רשימה של מוצרים
        public List<Product> Products { get; set; } = new List<Product>();

        
    }
}
