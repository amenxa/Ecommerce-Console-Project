
using Ecommerce.Models;

namespace Ecommerce.Services
{
    internal class ProductService
    {
        public List<Product> products;

        public ProductService()
        {
            products = new List<Product>();

        }
        public void AddProduct(Product product)
        {
            if (product.quantity != 0)
            {
                products.Add(product);
                product.CreatAt = DateTime.Now;
                Console.WriteLine($"The Product {product.Name} is Added in List");
            }
            else
            {
                Console.WriteLine("This Product is out Stack");
                return;
            }
        }
        public bool UpdateProduct(Product newProduct)
        {
           
            Product oldProduct = products.SingleOrDefault(p => p.Id == newProduct.Id);
               int index = products.IndexOf(oldProduct);
                products[index] = newProduct;
                oldProduct = newProduct;
            return index != -1;
        }
        public void RemoveProduct(int id)
        {
            products = products.Where(p => p.Id != id).ToList();

        }
        public List<Product> GetProducts(Func<Product, bool> fillter)
        {
            return products.Where(fillter).ToList();
        }

        public Product getProductById(int id)
        {
            return products.SingleOrDefault(p => p.Id == id,null);

        }

    }
}
