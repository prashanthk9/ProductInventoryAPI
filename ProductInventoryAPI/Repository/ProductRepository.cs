using Microsoft.EntityFrameworkCore;
using ProductInventoryAPI.Model;


namespace ProductInventoryAPI.Repository
{
    public class ProductRepository
    {

        private readonly AppDbContext _context;

        public ProductRepository(AppDbContext context)
        {

            _context = context;

        }


        public async Task<List<Product>> GetAllProducts()

        {
           return  await _context.Products.ToListAsync();
           

        }


        public async Task<Product?> GetById(int id)

        {

            return await _context.Products.FirstOrDefaultAsync(p => p.Id == id);



        }


        public async Task Add(Product product)

        {

              await _context.Products.AddAsync(product);
              await _context.SaveChangesAsync();

        }

        public async Task Update(Product product)


        {

            _context.Products.Update(product);
            await _context.SaveChangesAsync();

        }


        public async Task Delete(int id)

        {

            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }

        }



    }
}
