using BLL.DTOs.ProductDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services.Abstracts
{
    public interface IProductService
    {
        IEnumerable<ProductDTO> GetAllProducts();
        IEnumerable<ProductDTO> GetActiveProducts();
        IEnumerable<ProductDTO> GetPassiveProducts();
        Task AddProduct(AddProductDTO addProductDTO);
        Task AddRangeAsync(List<AddProductDTO> addProductDTOs);
        Task<ProductDTO> GetProduct(int id);
        Task UpdateProduct(UpdateProductDTO updateProductDto);
        Task UpdateProductRangeAsync(List<UpdateProductDTO> updateProductDTOs);
        Task DeleteProduct(int ID);
        void DestroyProduct(int id);
        void DestroyProductRange(List<ProductDTO> items);


        //Sadece ürün bazlı işlemler
        IEnumerable<ProductDTO> GetProductsWithCategory();
    }
}
