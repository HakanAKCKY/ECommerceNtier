using BLL.DTOs.SupplierDTOs;
using BLL.Services.Abstracts;
using Microsoft.AspNetCore.Mvc;

namespace MVC.Areas.Dashboard.Controllers
{
    [Area("Dashboard")]
    public class SupplierController : Controller
    {
        private readonly ISupplierService _supplierService;

        public SupplierController(ISupplierService supplierService)
        {
            _supplierService = supplierService;
        }

        // List all suppliers
        public async Task<IActionResult> Index()
        {
            var suppliers = await _supplierService.GetSupplierAsync();
            return View(suppliers);
        }

        // Show details of a supplier
        public async Task<IActionResult> Details(int id)
        {
            var supplier = await _supplierService.GetSupplier(id);
            if (supplier == null)
            {
                return NotFound();
            }
            return View(supplier);
        }

        // Show create form
        public IActionResult Create()
        {
            return View();
        }

        // Handle create form POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AddSupplierDTO model)
        {
            if (!ModelState.IsValid)
            {
                
                if (string.IsNullOrWhiteSpace(model.CompanyName))
                {
                    ModelState.AddModelError(nameof(model.CompanyName), "Şirket adı zorunludur ve boş olamaz.");
                }
                if (!string.IsNullOrWhiteSpace(model.PhoneNumber) && !model.PhoneNumber.All(char.IsDigit))
                {
                    ModelState.AddModelError(nameof(model.PhoneNumber), "Telefon numarası sadece rakamlardan oluşmalıdır.");
                }
                return View(model);
            }

            await _supplierService.AddSupplierAsync(model);
            return RedirectToAction("Index");
        }

        // Show edit form
        public async Task<IActionResult> Edit(int id)
        {
            var supplier = await _supplierService.GetSupplier(id);
            if (supplier == null)
            {
                return NotFound();
            }

            var updateDto = new UpdateSupplierDTO
            {
                SupplierId = supplier.SupplierId,
                CompanyName = supplier.CompanyName,
                ContactName = supplier.ContactName,
                // Address and PhoneNumber are not in SupplierDTO, so you may need to fetch them separately if needed
                IsActive = true // Default value, adjust as needed
            };
            return View(updateDto);
        }

        // Handle edit form POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UpdateSupplierDTO model)
        {
            if (!ModelState.IsValid)
            {
                if (string.IsNullOrWhiteSpace(model.CompanyName))
                {
                    ModelState.AddModelError(nameof(model.CompanyName), "Şirket adı zorunludur ve boş olamaz.");
                }
                if (!string.IsNullOrWhiteSpace(model.PhoneNumber) && !model.PhoneNumber.All(char.IsDigit))
                {
                    ModelState.AddModelError(nameof(model.PhoneNumber), "Telefon numarası sadece rakamlardan oluşmalıdır.");
                }
                return View(model);
            }

            await _supplierService.UpdateSupplierAsync(model);
            return RedirectToAction("Index");
        }

        // Show delete confirmation
        public async Task<IActionResult> Delete(int id)
        {
            var supplier = await _supplierService.GetSupplier(id);
            if (supplier == null)
            {
                return NotFound();
            }
            return View(supplier);
        }

        // Handle delete POST
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _supplierService.DeleteSupplierAsync(id);
            return RedirectToAction("Index");
        }
    }
}
