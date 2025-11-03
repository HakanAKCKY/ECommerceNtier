using BLL.DTOs.ProductDTOs;
using BLL.Services.Abstracts;
using DAL.Repositories;
using Model.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services.Concretes
{
    public class ProductService : IProductService
    {
        private readonly IBaseRepository<Product> _productRepository;

        public ProductService(IBaseRepository<Product> productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task AddProduct(AddProductDTO addProductDTO)
        {
            try
            {
                var product = new Product
                {
                    ProductName = addProductDTO.ProductName,
                    UnitPrice = addProductDTO.UnitPrice,
                    UnitsInStock = addProductDTO.UnitsInStock,
                    Description = addProductDTO.Description,
                    ImagePath = addProductDTO.ImagePath,
                    CategoryId = addProductDTO.CategoryId,
                    SupplierId = addProductDTO.SupplierId
                };
                await _productRepository.CreateAsync(product);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public IEnumerable<ProductDTO> GetAllProducts()
        {
            var products = _productRepository.GetAll();
            return products.Select(x => new ProductDTO
            {
                ID = x.ID,
                ProductName = x.ProductName,
                UnitPrice = x.UnitPrice,
                UnitsInStock = x.UnitsInStock,
                Description = x.Description,
                ImagePath = x.ImagePath,
                CategoryId = x.CategoryId,
                SupplierId = x.SupplierId
            }).ToList();
        }

        public IEnumerable<ProductDTO> GetActiveProducts()
        {
            var products = _productRepository.GetActives();
            return products.Select(x => new ProductDTO
            {
                ID = x.ID,
                ProductName = x.ProductName,
                UnitPrice = x.UnitPrice,
                UnitsInStock = x.UnitsInStock,
                Description = x.Description,
                ImagePath = x.ImagePath,
                CategoryId = x.CategoryId,
                SupplierId = x.SupplierId
            }).ToList();
        }

        public IEnumerable<ProductDTO> GetPassiveProducts()
        {
            var products = _productRepository.GetPassives();
            return products.Select(x => new ProductDTO
            {
                ID = x.ID,
                ProductName = x.ProductName,
                UnitPrice = x.UnitPrice,
                UnitsInStock = x.UnitsInStock,
                Description = x.Description,
                ImagePath = x.ImagePath,
                CategoryId = x.CategoryId,
                SupplierId = x.SupplierId
            }).ToList();
        }

        public async Task AddRangeAsync(List<AddProductDTO> addProductDTOs)
        {
            try
            {
                List<Product> products = addProductDTOs.Select(dto => new Product
                {
                    ProductName = dto.ProductName,
                    UnitPrice = dto.UnitPrice,
                    UnitsInStock = dto.UnitsInStock,
                    Description = dto.Description,
                    ImagePath = dto.ImagePath,
                    CategoryId = dto.CategoryId,
                    SupplierId = dto.SupplierId
                }).ToList();

                await _productRepository.CreateRangeAsync(products);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public async Task<ProductDTO> GetProduct(int id)
        {
            var product = await _productRepository.GetById(id);
            return new ProductDTO
            {
                ID = product.ID,
                ProductName = product.ProductName,
                UnitPrice = product.UnitPrice,
                UnitsInStock = product.UnitsInStock,
                Description = product.Description,
                ImagePath = product.ImagePath,
                CategoryId = product.CategoryId,
                SupplierId = product.SupplierId
            };
        }

        public async Task UpdateProduct(UpdateProductDTO updateProductDto)
        {
            try
            {
                var product = new Product
                {
                    ID = updateProductDto.ID,
                    ProductName = updateProductDto.ProductName,
                    UnitPrice = updateProductDto.UnitPrice,
                    UnitsInStock = updateProductDto.UnitsInStock,
                    Description = updateProductDto.Description,
                    ImagePath = updateProductDto.ImagePath,
                    CategoryId = updateProductDto.CategoryId,
                    SupplierId = updateProductDto.SupplierId,
                    IsActive = updateProductDto.IsActive
                };
                await _productRepository.UpdateAsync(product);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public async Task UpdateProductRangeAsync(List<UpdateProductDTO> updateProductDTOs)
        {
            try
            {
                List<Product> products = updateProductDTOs.Select(dto => new Product
                {
                    ID = dto.ID,
                    ProductName = dto.ProductName,
                    UnitPrice = dto.UnitPrice,
                    UnitsInStock = dto.UnitsInStock,
                    Description = dto.Description,
                    ImagePath = dto.ImagePath,
                    CategoryId = dto.CategoryId,
                    SupplierId = dto.SupplierId,
                    IsActive = dto.IsActive
                }).ToList();

                await _productRepository.UpdateRangeAsync(products);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public async Task DeleteProduct(int ID)
        {
            await _productRepository.DeleteAsync(ID);
        }

        public void DestroyProduct(int id)
        {
            try
            {
                _productRepository.Destroy(id);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void DestroyProductRange(List<ProductDTO> items)
        {
            try
            {
                List<Product> products = items.Select(dto => new Product
                {
                    ID = dto.ID,
                    ProductName = dto.ProductName,
                    UnitPrice = dto.UnitPrice,
                    UnitsInStock = dto.UnitsInStock,
                    Description = dto.Description,
                    ImagePath = dto.ImagePath,
                    CategoryId = dto.CategoryId,
                    SupplierId = dto.SupplierId
                }).ToList();

                _productRepository.DestroyRange(products);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public IEnumerable<ProductDTO> GetProductsWithCategory()
        {
            var products = _productRepository.GetAll()
       .Where(p => p.CategoryId != 0 && p.SupplierId != 0);

            return products.Select(x => new ProductDTO
            {
                ID = x.ID,
                ProductName = x.ProductName,
                UnitPrice = x.UnitPrice,
                UnitsInStock = x.UnitsInStock,
                Description = x.Description,
                ImagePath = x.ImagePath,
                CategoryId = x.CategoryId,
                SupplierId = x.SupplierId
            }).ToList();
        }
    }
}
