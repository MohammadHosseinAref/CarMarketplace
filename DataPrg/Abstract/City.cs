using PrgCar.DataPrg.Interface;
using PrgCar.DataPrg.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PrgCar.Models.myDB;
using Microsoft.EntityFrameworkCore;

namespace PrgCar.DataPrg.Abstract
{
    public class City : ICity
    {
        DBCar db;
        public City()
        {
            db = new DBCar();
        }
        public void Dispose()
        {
            db.Dispose();
        }

        public List<VM_City> getCity(int id)
        {
            return db.TblCity.Where(a => a.IdProvince == id).Select(a => new VM_City { id_City = a.Id, name_City = a.Name }).ToList();
        }
    }
}
