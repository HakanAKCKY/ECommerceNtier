using BLL.DTOs.CategoryDtos;
using BLL.Services.Abstracts;
using Microsoft.AspNetCore.Mvc;

namespace MVC.Areas.Dashboard.Controllers
{
    [Area("Dashboard")]
    public class CategoryController : Controller
    {
        private readonly ICategoryService categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            this.categoryService = categoryService;
        }

        public IActionResult Index()
        {
            var categories = categoryService.GetAllCategories().ToList();
            return View(categories);
        }

        // GET: Category/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Category/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AddCategoryDTO addCategoryDTO)
        {
            if (ModelState.IsValid)
            {
                await categoryService.AddCategory(addCategoryDTO);
                return RedirectToAction(nameof(Index));
            }
            return View(addCategoryDTO);
        }

        // GET: Category/Edit/{id}
        public async Task<IActionResult> Edit(int id)
        {
            var category = await categoryService.GetCategory(id);
            if (category == null)
            {
                return NotFound();
            }
            var updateDto = new UpdateCategoryDTO
            {
                CategoryName = category.CategoryName,
                Description = category.Description,
                IsActive = true // or category.IsActive if available
            };
            ViewBag.CategoryId = category.ID;
            return View(updateDto);
        }

        // POST: Category/Edit/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateCategoryDTO updateCategoryDTO)
        {
            if (ModelState.IsValid)
            {
                await categoryService.UpdateCategory(updateCategoryDTO);
                return RedirectToAction(nameof(Index));
            }
            ViewBag.CategoryId = id;
            return View(updateCategoryDTO);
        }

        // GET: Category/Delete/{id}
        public async Task<IActionResult> Delete(int id)
        {
            var category = await categoryService.GetCategory(id);
            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }

        // POST: Category/Delete/{id}
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await categoryService.DeleteCategory(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
