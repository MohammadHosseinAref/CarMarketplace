using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrgCar.DataPrg.Abstract;
using PrgCar.DataPrg.AnonymousType;
using PrgCar.DataPrg.Interface;
using PrgCar.Models;

namespace PrgCar.Controllers
{
    public class purchaseCartController : Controller
    {
        UserManager<ApplicationUser> userManager;
        public purchaseCartController(UserManager<ApplicationUser> _userManager)
        {
            userManager = _userManager;
        }
        //    [Authorize]
        public async Task<IActionResult> AddorRemomePurchaseCart(int idProduct, int AddOrRemoveCart, int countProduct)
        {
            var user = await userManager.FindByEmailAsync(User.Identity.Name);
            using (IPurchaseCart rep = new PurchaseCart())
            {
                bool result = rep.Add_Remove_PurchaseCart(user.Id, idProduct, AddOrRemoveCart, countProduct);

                // TotalPriceProductInPurchaseUser(Convert.ToInt32(HttpContext.Session.GetString("_*_PurchaseCart_Id_*_")));
                return Json(result);
            }
        }
        public JsonResult GetTotalPrice()
        {
            return Json(Totalprice(Convert.ToInt32(HttpContext.Session.GetString("_*_PurchaseCart_Id_*_"))));
        }
        public async Task<IActionResult> CountPurchaseCart()
        {
            using (IPurchaseCart rep = new PurchaseCart())
            {
                if (User.Identity.Name != null)
                {
                    var user = await userManager.FindByEmailAsync(User.Identity.Name);
                    int count = rep.CountPurchaseCartUser(user.Id);
                    return Json(count);
                }
                else
                    return Json(0);

            }
        }
        public async Task<IActionResult> ListPurchaseCart()
        {
            using (IPurchaseCart p = new PurchaseCart())
            {
                var user = await userManager.FindByEmailAsync(User.Identity.Name);
                var q = p.LstPurchaseCartUser(user.Id);
                HttpContext.Session.SetString("_*_PurchaseCart_Id_*_", SessionValue.PurchaseCartId.ToString());
                TotalPriceInPurchaseUser(Convert.ToInt32(HttpContext.Session.GetString("_*_PurchaseCart_Id_*_")));
                return View(q);
            }
        }
        public JsonResult EditpurchaseCartCount(int idPurchaseCart, int CoundProduct)
        {
            using (IPurchaseCart purchase = new PurchaseCart())
            {
                var q = purchase.EditpurchaseCartCount(idPurchaseCart, CoundProduct);
                

                return Json(Totalprice(Convert.ToInt32(HttpContext.Session.GetString("_*_PurchaseCart_Id_*_"))));
            }
        }
        private string Totalprice(int PurchaseCartId)
        {
            using (IPurchaseCart purchase = new PurchaseCart())
            {
                return purchase.TotalPricePurchaseCart(PurchaseCartId);
            }
        }
        private void TotalPriceInPurchaseUser(int PurchaseCartId)
        {
            using (IPurchaseCart purchase = new PurchaseCart())
            {
                ViewBag.TotalPrice = purchase.TotalPricePurchaseCart(PurchaseCartId);
            }
        }
    }
}