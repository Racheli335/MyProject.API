namespace MyProject.Core
{
    public interface IProductService
    {
        List<Product> GetAll();
        Product GetById(int id);
        Product Create(Product product);
    }
}