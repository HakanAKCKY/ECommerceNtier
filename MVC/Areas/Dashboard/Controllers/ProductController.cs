
using BLL.DTOs.ProductDTOs;
using BLL.Services.Abstracts;
using BLL.Services.Concretes;
using Microsoft.AspNetCore.Mvc;

namespace MVC.Areas.Dashboard.Controllers
{
    [Area("Dashboard")]
    public class ProductController : Controller
    {
        private readonly IProductService productService;
        private readonly ICategoryService categoryService;
        private readonly ISupplierService supplierService;

        public ProductController(IProductService productService, ICategoryService categoryService, ISupplierService supplierService)
        {
            this.productService = productService;
            this.categoryService = categoryService;
            this.supplierService = supplierService;
        }

        public IActionResult Index()
        {
            var products = productService.GetAllProducts().ToList();
            return View(products);
        }

        // GET: Product/Create
        // GET: Product/Create
        public async Task<IActionResult> Create()
        {
            var categories = categoryService.GetAllCategories()
                .Select(c => new { c.ID, c.CategoryName })
                .ToList();

            var suppliers = await supplierService.GetSupplierAsync();
            suppliers.Select(s => new { s.SupplierId, s.CompanyName })
                .ToList();


            ViewBag.Categories = categories;
            ViewBag.Suppliers = suppliers;
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AddProductDTO addProductDTO)
        {
            if (ModelState.IsValid)
            {
                await productService.AddProduct(addProductDTO);
                return RedirectToAction(nameof(Index));
            }
            // Repopulate categories if model state is invalid
            var categories = categoryService.GetAllCategories()
                .Select(c => new { c.ID, c.CategoryName })
                .ToList();
            ViewBag.Categories = categories;
            return View(addProductDTO);
        }

        // GET: Product/Edit/{id}
        public async Task<IActionResult> Edit(int id)
        {
            var product = await productService.GetProduct(id);
            if (product == null)
            {
                return NotFound();
            }
            var updateDto = new UpdateProductDTO
            {
                ProductName = product.ProductName,
                Description = product.Description,
                UnitPrice = product.UnitPrice,
                IsActive = true // or product.IsActive if available
            };
            ViewBag.ProductId = product.ID;
            return View(updateDto);
        }

        // POST: Product/Edit/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateProductDTO updateProductDTO)
        {
            if (ModelState.IsValid)
            {
                await productService.UpdateProduct(updateProductDTO);
                return RedirectToAction(nameof(Index));
            }
            ViewBag.ProductId = id;
            return View(updateProductDTO);
        }

        // GET: Product/Delete/{id}
        public async Task<IActionResult> Delete(int id)
        {
            var product = await productService.GetProduct(id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }

        // POST: Product/Delete/{id}
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await productService.DeleteProduct(id);
            return RedirectToAction(nameof(Index));
        }

        // GET: Product/Details/{id}
        public async Task<IActionResult> Details(int id)
        {
            var product = await productService.GetProduct(id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }
    }
}
