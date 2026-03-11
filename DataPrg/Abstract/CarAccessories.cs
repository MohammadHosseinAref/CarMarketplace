using PrgCar.DataPrg.AnonymousType;
using PrgCar.DataPrg.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PrgCar.Models.myDB;
using Microsoft.EntityFrameworkCore;
using PrgCar.DataPrg.Repository;

namespace PrgCar.DataPrg.Abstract
{
    public class CarAccessories : ICarAccessories
    {
        DBCar db;
        public CarAccessories()
        {
            db = new DBCar();
        }

        public bool Add(VM_CarAccessories model)
        {
            try
            {
                TblCarAccessories newrow = new TblCarAccessories();

                byte[] b = new byte[model.image_CarAccessories.Length];
                model.image_CarAccessories.OpenReadStream().Read(b, 0, b.Length);
                newrow.Image = b;

                newrow.Count = model.count_CarAccessories;
                newrow.IdAdvertisement = model.idAdvertisement_CarAccessories;
                newrow.IdCity = model.idCity_CarAccessories;
                newrow.IdTypeCar = model.idtypeCar_CarAccessories;
                newrow.IdUser = model.iduser_CarAccessories;
                newrow.IsShow = false;
                newrow.MonthShow = 1;
                newrow.Phone = model.phone_CarAccessories;
                newrow.Price = model.price_CarAccessories;
                newrow.Text = model.text_CarAccessories;
                newrow.Title = model.title_CarAccessories;


                db.TblCarAccessories.Add(newrow);

                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool AddHistoryCarAccessories(int idCarAccessor, string UserId)
        {
            try
            {
                //اگر قبلا ذخیره نشده بو ذخیره میکند
                if (db.TblHistoryClickAccessorUsers.Where(a => a.IdUser == UserId && a.IdCarAccessori == idCarAccessor).Count() == 0)
                {
                    TblHistoryClickAccessorUsers h = new TblHistoryClickAccessorUsers();
                    h.IdCarAccessori = idCarAccessor;
                    h.IdUser = UserId;
                    db.TblHistoryClickAccessorUsers.Add(h);
                    db.SaveChanges();
                    return true;
                }
                else
                    return false;
            }
            catch
            {

                return false;
            }
        }
        public bool AddHistoryMoreShowProduct(int? idCarAccessor, int? idCar, int flag)
        {
            try
            {
                TblHistoryMoreShowProduct h = new TblHistoryMoreShowProduct();
                switch (flag)
                {
                    case 1:
                        if (db.TblHistoryMoreShowProduct.Where(a => a.IdCar == idCar).Count() == 0)
                        {
                            h.IdCar = idCar;
                            h.CountShowCar = 1;
                            db.TblHistoryMoreShowProduct.Add(h);
                        }
                        else
                            db.TblHistoryMoreShowProduct.Where(a => a.IdCar == idCar).FirstOrDefault().CountShowCar += 1;

                        break;
                    case 2:
                        if (db.TblHistoryMoreShowProduct.Where(a => a.IdCarAccessor == idCarAccessor).Count() == 0)
                        {

                            h.IdCarAccessor = idCarAccessor;
                            h.CountShowCarAccssesor = 1;
                            db.TblHistoryMoreShowProduct.Add(h);
                        }
                        else
                            db.TblHistoryMoreShowProduct.Where(a => a.IdCarAccessor == idCarAccessor).FirstOrDefault().CountShowCarAccssesor += 1;
                        break;
                    default:
                        break;
                }
                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public void Dispose()
        {
            db.Dispose();
        }

        public List<VM_CarCarAccessories> HistoryMoreShowProduct(int flag)
        {
            List<VM_CarCarAccessories> lst = new List<VM_CarCarAccessories>();
            switch (flag)
            {
                case 1:
                    var q =
                        db.TblHistoryMoreShowProduct.Where(a => a.IdCar != null).
                        Include(a => a.IdCarNavigation).OrderByDescending(a => a.CountShowCar);
                    foreach (var item in q)
                    {
                        VM_CarCarAccessories vm = new VM_CarCarAccessories();
                        vm.idCar = item.IdCarNavigation.Id;
                        vm.Title = item.IdCarNavigation.Title;
                        vm.Price = item.IdCarNavigation.Cost.ToString();
                        vm.Img = item.IdCarNavigation.Image;

                        lst.Add(vm);
                    }
                    break;
                case 2:
                    var q2 = db.TblHistoryMoreShowProduct.Where(a => a.IdCarAccessor != null).
                        Include(a => a.IdCarAccessorNavigation);
                    foreach (var item in q2)
                    {
                        VM_CarCarAccessories vm = new VM_CarCarAccessories();
                        vm.idCarAccessor = item.IdCarAccessorNavigation.Id;
                        vm.Title = item.IdCarAccessorNavigation.Title;
                        vm.Price = item.IdCarAccessorNavigation.Price.ToString();
                        vm.Img = item.IdCarAccessorNavigation.Image;
                        lst.Add(vm);
                    }

                    break;
            }
            return lst;
        }

        public List<ACarAccessories> LstCarAccessories(int id, int flag)
        {
            List<ACarAccessories> lstCarAccessories = new List<ACarAccessories>();

            var q =
                flag == 1 ?
                db.TblCarAccessories.Where(a => a.IsShow == true).
                                Include(a => a.IdUserNavigation).
                Include(a => a.IdAdvertisementNavigation).
                Include(a => a.IdTypeCarNavigation).
                Include(a => a.IdCityNavigation).ThenInclude(x => x.IdProvinceNavigation)
                : flag == 3 ?
                db.TblCarAccessories.Where(a => a.IsShow == false).
                Include(a => a.IdUserNavigation).
                Include(a => a.IdAdvertisementNavigation).
                Include(a => a.IdTypeCarNavigation).
                Include(a => a.IdCityNavigation).ThenInclude(x => x.IdProvinceNavigation)
                :
                   db.TblCarAccessories.Where(a => a.Id == id).
                Include(a => a.IdUserNavigation).
                Include(a => a.IdAdvertisementNavigation).
                Include(a => a.IdTypeCarNavigation).
                Include(a => a.IdCityNavigation).ThenInclude(x => x.IdProvinceNavigation);
            System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("fa-ir");

            foreach (var item in q)
            {
                ACarAccessories carAccessories = new ACarAccessories();

                carAccessories.ID_CarAccessories = item.Id;
                carAccessories.count_CarAccessories = item.Count.Value;
                carAccessories.NameUser = item.IdUserNavigation.NameFamily;
                carAccessories.month_show_CarAccessories = item.MonthShow.Value;
                carAccessories.price = Convert.ToInt32(item.Price).ToString("c").Replace("/00", "");
                carAccessories.text_CarAccessories = item.Text;
                carAccessories.Title_CarAccessories = item.Title;
                carAccessories.type_Car = item.IdTypeCarNavigation.Name;
                carAccessories.city_CarAccessories = item.IdCityNavigation.Name;
                carAccessories.Provice_CarAccessories = item.IdCityNavigation.IdProvinceNavigation.Name;
                carAccessories.Advertisement = item.IdAdvertisementNavigation.Name;
                carAccessories.phoneNumber = item.Phone;
                carAccessories.Img = item.Image;
                lstCarAccessories.Add(carAccessories);
            }
            return lstCarAccessories;
        }

        public List<ACarAccessories> LstHistoryCarAccessories(int idCarAccessor, string UserId)
        {
            List<ACarAccessories> lstCarAccessories = new List<ACarAccessories>();


            var q1 = db.TblHistoryClickAccessorUsers.Where(z => z.IdCarAccessori != idCarAccessor && z.IdUser == UserId)
                .Include(a => a.IdCarAccessoriNavigation);

            foreach (var item in q1)
            {
                ACarAccessories carAccessories = new ACarAccessories();

                carAccessories.ID_CarAccessories = item.IdCarAccessoriNavigation.Id;
                carAccessories.text_CarAccessories = item.IdCarAccessoriNavigation.Text;
                carAccessories.Title_CarAccessories = item.IdCarAccessoriNavigation.Title;
                carAccessories.price = item.IdCarAccessoriNavigation.Price.Value.ToString();
                carAccessories.Img = item.IdCarAccessoriNavigation.Image;
                lstCarAccessories.Add(carAccessories);
            }
            return lstCarAccessories;
        }
    }
}
