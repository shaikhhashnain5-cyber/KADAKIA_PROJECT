using Interface_Program.ApplicationContext;
using Interface_Program.Interfaces;
using Interface_Program.Model;
using Microsoft.EntityFrameworkCore;

namespace Interface_Program.Repositories
{
    public class ProductRepositories : IProduct
    {
        private readonly ApplicationDBContext _dbContext;

        public ProductRepositories(ApplicationDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        public Task<ResponseResult> deleteProduct(int Id)
        {
            throw new NotImplementedException();
        }

        public async Task<ResponseResult> detailProduct(int id)
        {
            try
            {
                var Data = await _dbContext.tbl_Product.FirstOrDefaultAsync(x => x.Id == id);
                if (Data  == null)
                {
                    return new ResponseResult("Fail", "Not Found");
                }

                return new ResponseResult("OK", Data);
            }
            catch (Exception ex)
            {
                return new ResponseResult("Fail", ex.Message);
            }
        }

        public async Task<ResponseResult> listProduct()
        {
            try
            {
                var Data = await _dbContext.tbl_Product.ToListAsync();
                return new ResponseResult("OK", Data);
            }
            catch (Exception ex)
            {
                return new ResponseResult("Fail", ex.Message);
            }
        }

        public async Task<ResponseResult> saveProduct(Product product)
        {
            try
            {
                _dbContext.tbl_Product.Add(product);
                await _dbContext.SaveChangesAsync();
                return new ResponseResult("OK", "Successfully Saved");
            }
            catch (Exception ex)
            {
                return new ResponseResult("Fail", ex.Message);
            }
        }
    }
}
