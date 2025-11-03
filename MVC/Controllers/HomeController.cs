using BLL.DTOs.CategoryDtos;
using BLL.Services.Abstracts;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Model.Entities.AppUsers;
using MVC.Models;
using MVC.Views.ViewModels.UserViewModel;
using System.Diagnostics;

namespace MVC.Controllers
{
    public class HomeController : Controller
    {

        private readonly ICategoryService _categoryService;
        private readonly ISupplierService _supplierService;

        private readonly IProductService _productService;
     


        public HomeController(ICategoryService categoryService, ISupplierService supplierService, IProductService productService)
        {
            _categoryService = categoryService;
            _supplierService = supplierService;
            _productService = productService;

        }

        public IActionResult Index()
        {
            // Tüm ürünleri al
            var products = _productService.GetProductsWithCategory().ToList();

            // View'e model olarak gönder
            return View(products);
        }
        

        public IActionResult GetCategories()
        {
            var category = _categoryService.GetAllCategories();
           

            return View(category);
        }
        public async Task<IActionResult> GetSuppliers()
        {
            var list = await _supplierService.GetSupplierAsync();
            return View(list);
        }
        public IActionResult Privacy()
        {
            return View();
        }
        


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        
        }
        
       


}
     }
