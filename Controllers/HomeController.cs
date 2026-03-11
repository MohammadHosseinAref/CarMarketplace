using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PrgCar.DataPrg.Abstract;
using PrgCar.DataPrg.Interface;
using PrgCar.Models;
using PrgCar.Models.myDB;

namespace PrgCar.Controllers
{
    public class HomeController : Controller
    {

        UserManager<ApplicationUser> userManager;
        public HomeController(UserManager<ApplicationUser> _userManager)
        {
            userManager = _userManager;
        }
        int PageSize = 4;
        int Page = 0;
        public async Task<IActionResult> Index()
        {
            string nameUser = HttpContext.Session.GetString("_*nameUser*_");
            if (User.Identity.Name != null && nameUser == null)
            {
                var user = await userManager.FindByNameAsync(User.Identity.Name);
                HttpContext.Session.SetString("_*nameUser*_", user.Name_Family);
            }
            if (User.Identity.Name != null)
            {
                var user = await userManager.FindByEmailAsync(User.Identity.Name);
                using (IPurchaseCart rep = new PurchaseCart())
                {
                    ViewBag.PurchaseCartId = rep.GetPurchaseCartId(user.Id);
                    // ViewBag.PurchaseCartId = rep.GetPurchaseCartId(user.Id);
                }
            }
            using (ICarAccessories car = new CarAccessories())
            {
                ViewBag.LstCarAccessories = car.LstCarAccessories(0, 1).Take(3).ToList();
                ViewBag.MoreShowCar = car.HistoryMoreShowProduct(1).Take(4).ToList();
                ViewBag.MoreShowCarAccessor = car.HistoryMoreShowProduct(2).Take(4).ToList();   
            }
            using (ICar car = new Car())
            {

                var q = car.ListCar(0, 0).Take(4).ToList();
             
                return View(q);
            }
        }

        public IActionResult Menue()
        {
            using (IMenu m = new Menu())
            {
                var q = m.listMenue();
                return View(q);
            }
        }
        public IActionResult ModalRegister()
        {
            return View();
        }
    }
}
