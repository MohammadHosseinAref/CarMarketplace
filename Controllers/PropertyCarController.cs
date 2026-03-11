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
    public class PropertyCarController : Controller
    {
        UserManager<ApplicationUser> userManager;
        public PropertyCarController(UserManager<ApplicationUser> _userManager)
        {
            userManager = _userManager;
        }
        public async Task<IActionResult> AddViewProperty()
        {
            using (ICar c = new Car())
            {
                var user = await userManager.FindByEmailAsync(User.Identity.Name);
                ViewBag.carName = c.GetNameCar(user.Id);
            }
                return View();
        }
        public IActionResult listProperty(int idCar)
        {
            using (IPropertyCar p = new PropertyCar())
            {
                var Q = p.listProperty(idCar);
                return View(p.listProperty(idCar));
            }
        }
        public IActionResult AddProperty(string value ,int id_property,int id_car)
        {
            using (IPropertyCar p = new PropertyCar())
            {
                return Json(p.Add(value, id_property, id_car));
            }
        }
        public IActionResult ListPropertyCar(int idcar)
        {
            using (ICar car = new Car())
            {
                var q = car.lstProperty(idcar);
                return View(q);
            }
        }
        public IActionResult AddPropertyValue(string valueTitle)
        {
            using (IPropertyCar p = new PropertyCar())
            {
                return Json(p.AddTiTitleValue(valueTitle));
            }
        }
        public IActionResult test(int idCar)
        {
            return Json(true);

        }
    }
}