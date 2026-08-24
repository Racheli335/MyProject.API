namespace MyProject.Core
{
    public interface IProductRepository
    {
        List<Product> GetProducts();
        Product GetById(int id);
        Product Add(Product product);
    }
}