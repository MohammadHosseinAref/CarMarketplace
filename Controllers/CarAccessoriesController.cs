using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PrgCar.DataPrg.Abstract;
using PrgCar.DataPrg.Interface;
using PrgCar.DataPrg.Repository;
using PrgCar.Models;
using PrgCar.Models.myDB;

namespace PrgCar.Controllers
{
    public class CarAccessoriesController : Controller
    {
        UserManager<ApplicationUser> userManager;
        public CarAccessoriesController(UserManager<ApplicationUser> _userManager)
        {
            userManager = _userManager;
        }

        public async Task<IActionResult> showAll()
        {
            if (User.Identity.Name != null)
            {
                var user = await userManager.FindByEmailAsync(User.Identity.Name);
                using (IPurchaseCart rep = new PurchaseCart())
                {
                    ViewBag.PurchaseCartId = rep.GetPurchaseCartId(user.Id);
                }
            }
            using (ICarAccessories car = new CarAccessories())
            {
                var q = car.LstCarAccessories(0, 1);
                return View(q);
            }
        }
        public async Task<IActionResult> ShowDetailsAccessories(int id)
        {
            using (ICarAccessories car = new CarAccessories())
            {
                if (User.Identity.Name != null)
                {
                    var user = await userManager.FindByEmailAsync(User.Identity.Name);
                    car.AddHistoryCarAccessories(id, user.Id);
                    var q2 = car.LstHistoryCarAccessories(id, user.Id);
                    ViewBag.ListHistoryAccessories = q2;
                    using (IPurchaseCart rep = new PurchaseCart())
                    {
                        ViewBag.PurchaseCartId = rep.GetPurchaseCartId(user.Id);
                    }
                }
                var q = car.LstCarAccessories(id, 2);

                car.AddHistoryMoreShowProduct(id, null, 2);
                
                return View(q);
            }
        }
        public IActionResult AddView()
        {
            using (ITypeCar tc = new TypeCar())
            {
                ViewBag.TypeCar = tc.LstTypeCar();
            }
            using (IAdvertisement ad = new Advertisement())
            {
                ViewBag.Advertisement = ad.LstAdvertisement();
            }
            using (Iprovince p = new province())
            {
                ViewBag.Lstprovince = p.Lstprovince();
            }
            return View();
        }
        public async Task<IActionResult> Add(VM_CarAccessories model)
        {
            using (ICarAccessories ca = new CarAccessories())
            {
                var user = await userManager.FindByEmailAsync(User.Identity.Name);
                model.iduser_CarAccessories = user.Id;

                TempData["MessageData"] =
                    ca.Add(model) == true ? DataString.massegesData(10)
                    : DataString.massegesData(11);
                return RedirectToAction("AddView");
            }
        }
    }
}