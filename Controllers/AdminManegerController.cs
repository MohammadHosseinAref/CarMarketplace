using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using PrgCar.DataPrg.Abstract;
using PrgCar.DataPrg.Interface;

namespace PrgCar.Controllers
{
    public class AdminManegerController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult ConfirmationAccessories(int idCar)
        {
            using (ICar c = new Car())
            {
                var q = c.ConfirmAdvertisement(idCar, 1);
                return Json(q);
            }
        }
        public IActionResult ListAccessor()
        {
            ViewBag.ManagementTitle = " لیست وسایل ماشین تایید نشده";
            using (ICarAccessories a = new CarAccessories())
            {
                var q = a.LstCarAccessories(0, 3);
                return View(q);
            }
        }
        public IActionResult ListCars()
        {
            ViewBag.ManagementTitle = "لیست ماشین های تایید نشده";
            using (ICar car = new Car())
            {
                var q = car.ListCar(0, 3);
                return View(q);
            }

        }
        public IActionResult ConfirmCar(int idcar)
        {
            using (ICar c = new Car())
            {
                var q = c.ConfirmAdvertisement(idcar, 0);
                return Json(q);
            }
        }
        public JsonResult ConfirmationTitleProperty(int idcar)
        {
            using(IPropertyCar p=new PropertyCar()){
               return Json( p.ConfirmationTitleProperty(idcar));
            }
        }
        public IActionResult listPropertyNotConfirm()
        {
            using (IPropertyCar p = new PropertyCar())
            {
                ViewBag.ManagementTitle = " لیست عنوان مشخصصات تایید نشده";
                var q = p.listPropertyNotConfirm();
                return View(q);
            }
        }
    }
}