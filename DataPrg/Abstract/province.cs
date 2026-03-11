using PrgCar.DataPrg.Interface;
using PrgCar.DataPrg.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PrgCar.Models.myDB;
namespace PrgCar.DataPrg.Abstract
{
    public class province : Iprovince
    {
        DBCar db;
        public province()
        {
            db = new DBCar();
        }
        public void Dispose()
        {
            db.Dispose();
        }

        public List<VM_province> Lstprovince()
        {
            return db.TblProvince.Select(a => new VM_province { id_province = a.Id, name_province = a.Name }).ToList();
        }
    }
}
