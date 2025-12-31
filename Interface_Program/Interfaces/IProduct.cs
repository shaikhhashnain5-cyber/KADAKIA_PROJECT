using Interface_Program.Model;

namespace Interface_Program.Interfaces
{
    public interface IProduct
    {
        public Task<ResponseResult> saveProduct(Product product);
        public Task<ResponseResult> listProduct();
        public Task<ResponseResult> deleteProduct(int Id);
        public Task<ResponseResult> detailProduct(int id);
    }
}
