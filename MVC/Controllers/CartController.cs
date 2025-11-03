using BLL.DTOs.CartDTOs;
using BLL.DTOs.ProductDTOs;
using BLL.Services.Abstracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MVC.SessionHelpers;
using System.Threading.Tasks;

namespace MVC.Controllers
{
    public class CartController : Controller
    {
        private readonly IProductService _productService;

        public CartController(IProductService productService)
        {
            _productService = productService;
        }
        [Authorize(Roles ="user")]
        public IActionResult Index()
        {
            if(SessionHelper.GetProductFromJson<CartDTO>(HttpContext.Session,"sepet") == null)
            {
                TempData["Error"] = "Sepetinizde Ürün Bulunmamaktadır";
                return RedirectToAction("Index");
            }
            else
            {
                var sepet = SessionHelper.GetProductFromJson<CartDTO>(HttpContext.Session, "sepet");
                return View(sepet);
            }
        }

        public async Task<IActionResult> AddToCard(int id)
        {
            var product = await _productService.GetProduct(id);
            if (product != null)
            {
                CartDTO sessionCart;
                if(SessionHelper.GetProductFromJson<CartDTO>(HttpContext.Session,"sepet") == null)
                {
                    sessionCart = new CartDTO();
                }
                else
                {
                    sessionCart = SessionHelper.GetProductFromJson<CartDTO>(HttpContext.Session, "sepet");
                }

                CartItemDTO cartItemDTO = new CartItemDTO
                {
                    ProductId = product.ID,
                    ProductName = product.ProductName,
                    UnitPrice = product.UnitPrice
                };

                sessionCart.AddItem(cartItemDTO);

                SessionHelper.SetJsonProduct(HttpContext.Session, "sepet", sessionCart);
                TempData["Success"] = "Ürün Sepete Eklendi";
                return RedirectToAction("Index","Home");
            }
            else
            {
                TempData["Error"] = "Ürün Bulunamadı";
                return RedirectToAction("Index");
            }
        }

        public async Task<IActionResult> UpdateQuantity(int id)
        {
            return View();
        }
    }
}

