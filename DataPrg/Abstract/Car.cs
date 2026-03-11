using Microsoft.EntityFrameworkCore;
using PrgCar.DataPrg.AnonymousType;
using PrgCar.DataPrg.Interface;
using PrgCar.DataPrg.Repository;
using PrgCar.Models.myDB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PrgCar.DataPrg.Abstract
{
    public class Car : ICar
    {
        DBCar db;
        public Car()
        {
            db = new DBCar();
        }

        public bool Add(VM_Car model)
        {
            try
            {
                TblCar newrows = new TblCar();
                if (model.Image_car != null)
                {
                    try
                    {
                        byte[] b = new byte[model.Image_car.Length];
                        model.Image_car.OpenReadStream().Read(b, 0, b.Length);
                        newrows.Image = b;

                    }
                    catch (Exception)
                    {
                        throw;
                    }

                }

                newrows.Cost = model.Cost_car;
                newrows.DateCreate = DateTime.Now;
                newrows.IdAdvertisement = model.Id_Advertisement;
                newrows.IdCity = model.id_City;
                newrows.IdTypeAdvertisement = model.Id_Type_Advertisement;
                newrows.IdTypeCar = model.Id_Type_Car;
                newrows.IdUser = model.Id_user;
                newrows.IsShow = false;
                newrows.MonthShow = 1;
                newrows.Pone = model.Pone_car;
                newrows.Text = model.text_car;
                newrows.Title = model.title_car;
                newrows.YersCar = model.Yers_Car;

                db.TblCar.Add(newrows);
                db.SaveChanges();
                
                
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public void Dispose()
        {
            db.Dispose();
        }
        /// <summary>
        /// برای ثبت مشخصات ماشین  این لیست در کمبوباکس نمایش داده میشود
        /// </summary>
        /// <param name="id_User"></param>
        /// <returns></returns>

        List<VM_Car_name_id> ICar.GetNameCar(string id_User)
        {
            return db.TblCar.Where(a => a.IdUser == id_User).Select(a => new VM_Car_name_id { idCar = a.Id, name_car = a.Title }).ToList();
        }

        /// <summary>
        /// این تابع لیست تابع رو برمیگرداند یا بر اساس نوع آگهی یا بر اساس کل اگهی های موجود
        /// </summary>
        /// <param name="IdTypeAdvertisement"></param>
        /// <param name="flag">
        /// اگر 0 باشد یعنی کل اگهی ها را برمیگرداند و اگر 1 باشد بر اساس نوع اگهی لیست را میدهد و اگر 2 باشد بر اساس ای دی ماشین
        /// </param>
        /// <returns></returns>
        public List<ACar> ListCar(int id, int flag)
        {
            var q = flag == 1 ?
            db.TblCar.Where(a => a.IdTypeAdvertisementNavigation.Id == id && a.IsShow == true).
                Include(a => a.IdUserNavigation).
                Include(a => a.IdTypeCarNavigation).
                Include(a => a.IdAdvertisementNavigation).
                Include(a => a.IdTypeAdvertisementNavigation).
                Include(a => a.IdCityNavigation).ThenInclude(x => x.IdProvinceNavigation).ToList()
                : flag == 2 ?
                db.TblCar.Where(a => a.Id == id && a.IsShow == true).
                Include(a => a.IdUserNavigation).
                Include(a => a.IdTypeCarNavigation).
                Include(a => a.IdAdvertisementNavigation).
                Include(a => a.IdTypeAdvertisementNavigation).
                Include(a => a.IdCityNavigation).ThenInclude(x => x.IdProvinceNavigation).ToList()
                :
                flag == 3 ?
                db.TblCar.Where(a => a.IsShow == false).
                Include(a => a.IdUserNavigation).
                Include(a => a.IdTypeCarNavigation).
                Include(a => a.IdAdvertisementNavigation).
                Include(a => a.IdTypeAdvertisementNavigation).
                Include(a => a.IdCityNavigation).ThenInclude(x => x.IdProvinceNavigation).ToList()
                :
                db.TblCar.Where(a => a.IsShow == true).
                Include(a => a.IdUserNavigation).
                Include(a => a.IdTypeCarNavigation).
                Include(a => a.IdAdvertisementNavigation).
                Include(a => a.IdTypeAdvertisementNavigation).
                Include(a => a.IdCityNavigation).ThenInclude(x => x.IdProvinceNavigation).ToList();

            System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("fa-ir");

            List<ACar> LstCar = new List<ACar>();
            foreach (var item in q)
            {
                ACar car = new ACar();
                car.id_car = item.Id;
                car.nameUser = item.IdUserNavigation.NameFamily;
                car.phoneUser = item.Pone;
                car.Type_Car = item.IdTypeCarNavigation.Name;
                car.Advertisement = item.IdAdvertisementNavigation.Name;
                car.dateAdvertisement = string.Format("{0} / {1} / {2}", item.DateCreate.Value.Year, item.DateCreate.Value.Month, item.DateCreate.Value.Day);
                car.titleCar = item.Title;
                car.textCar = item.Text;
                car.cityCar = item.IdCityNavigation.Name;
                car.ProviceCar = item.IdCityNavigation.IdProvinceNavigation.Name;
                car.yeasr_car = item.YersCar;
                car.cost_car = Convert.ToInt32(item.Cost).ToString("c").Replace("/00", "");
                car.ImageCar = item.Image;
                car.Type_Advertisement = item.IdTypeAdvertisementNavigation.Name;
                car.MounthShowAdvertisement = item.MonthShow.Value;
                car.IsShow = item.IsShow.Value;
                LstCar.Add(car);
            }

            return LstCar;
        }
        public List<ApropertyCar> lstProperty(int id)
        {
            List<ApropertyCar> lstaprpertyCar = new List<ApropertyCar>();
            var q = db.TblPropertyValue.Where(a => a.IdCar == id).
                Include(x => x.IdPropertyNavigation);

            foreach (var item in q)
            {
                ApropertyCar property = new ApropertyCar();
                property.title = item.IdPropertyNavigation.Property;
                property.value = item.Value;
                lstaprpertyCar.Add(property);
            }
            return lstaprpertyCar;
        }

        public bool ConfirmAdvertisement(int id, int flag)
        {

            try
            {

                if (flag == 0)
                    db.TblCar.Find(id).IsShow = true;
                else
                    db.TblCarAccessories.Find(id).IsShow = true;

                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
