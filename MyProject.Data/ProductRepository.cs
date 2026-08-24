using MyProject.Core;

namespace MyProject.Data
{
    //  המחלקה מממשת את הממשק IProductRepository
    public class ProductRepository : IProductRepository
    {
        private readonly DataContext _context;

        public ProductRepository(DataContext context)
        {
            _context = context;
        }

        public List<Product> GetProducts()
        {
            return _context.Products.ToList();
        }

        public Product GetById(int id)
        {
            return _context.Products.FirstOrDefault(p => p.Id == id);
        }

        public Product Add(Product product)
        {
            _context.Products.Add(product);
            _context.SaveChanges(); // שומר את השינוי בתוך מסד הנתונים
            return product;
        }
    }
}
