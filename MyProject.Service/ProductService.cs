using MyProject.Core;

namespace MyProject.Service
{
    // המחלקה מממשת את הממשק IProductService
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;

        // הזרקת תלויות (Dependency Injection) - ה-Service מקבל את ה-Repository
        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public List<Product> GetAll()
        {
            // כאן אפשר להוסיף לוגיקה עסקית במידת הצורך (למשל סינון מוצרים)
            return _productRepository.GetProducts();
        }

        public Product GetById(int id)
        {
            return _productRepository.GetById(id);
        }

        public Product Create(Product product)
        {
            // דוגמה ללוגיקה עסקית: בדיקה שהמחיר אינו שלילי
            if (product.Price < 0)
            {
                throw new ArgumentException("מחיר מוצר אינו יכול להיות שלילי");
            }

            return _productRepository.Add(product);
        }
    }
}