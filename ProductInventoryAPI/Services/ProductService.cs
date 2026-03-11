using Microsoft.AspNetCore.Mvc;
using ProductInventoryAPI.Model;
using ProductInventoryAPI.Repository;

namespace ProductInventoryAPI.Services
{
    public class ProductService
    {



        private readonly ProductRepository _repository;

        public ProductService(ProductRepository repository)

        {

            _repository = repository;

        }

       public async Task<List<Product>>  Getproducts()

        {

            return await _repository.GetAllProducts();
        }


        public async Task<Product?> GetProduct(int id)

        {

             return await _repository.GetById(id);

             
        }


        public async Task AddProduct(Product product)

        {

            await _repository.Add(product);

        }

        public async Task Updateproduct(Product product)

        {

                 await _repository.Update(product);

        }


        public async Task DeleteProduct(int id)

        {

            await _repository.Delete(id);

        }



    }
}
