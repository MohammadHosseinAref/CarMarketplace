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

namespace PrgCar.Controllers
{

    public class CarsController : Controller
    {
        UserManager<ApplicationUser> userManager;
        public CarsController(UserManager<ApplicationUser> _userManager)
        {
            userManager = _userManager;
        }

        /// <summary>
        /// لیست کل آگهی ها را برمیگرداند
        /// </summary>
        /// <returns></returns>
        public IActionResult ShowCars()
        {
            using (ICar car = new Car())
            {
                var q = car.ListCar(0, 0);
                return View(q);
            }
        }
        /// <summary>
        /// لیست  آگهی ها را بر اساس نوع اگی  را برمیگرداند مثل آگهی درخواستی هاو...
        /// </summary>
        /// <returns></returns>
        /// 
        public IActionResult ShowCarRequest(int id)
        {
            using (ICar car = new Car())
            {
                var q = car.ListCar(id, 1);

                return View(q);
            }
        }
        public IActionResult ShowDetails(int id)
        {
            using (ICar car = new Car())
            {
                var q = car.ListCar(id, 2);
                ViewBag.propertyCar = car.lstProperty(id);
                using (ICarAccessories c = new CarAccessories())
                {
                    c.AddHistoryMoreShowProduct(null, id, 1);
                }
                return View(q);
            }
        }

        public IActionResult Addview()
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
            using (ITypeAdvertisement ta = new TypeAdvertisement())
            {
                ViewBag.LstTypeAdvertisement = ta.LstTypeAdvertisement();
            }
            return View();
        }

        public IActionResult getCity(int id)
        {
            using (ICity c = new City())
            {
                return View(c.getCity(id));
            }
        }
        public async Task<IActionResult> Add(VM_Car model)
        {
            using (ICar car = new Car())
            {
                var user = await userManager.FindByEmailAsync(User.Identity.Name);
                model.Id_user = user.Id;
                TempData["MessageData"] =  
                    car.Add(model)==true ? DataString.massegesData(10)
                    : DataString.massegesData(11);

                return RedirectToAction("Addview");
            }
        }


    }
}