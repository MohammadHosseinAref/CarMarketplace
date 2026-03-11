using PrgCar.DataPrg.Interface;
using PrgCar.DataPrg.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PrgCar.Models.myDB;
namespace PrgCar.DataPrg.Abstract
{
    public class Advertisement : IAdvertisement
    {
        DBCar db;
        public Advertisement()
        {
            db = new DBCar();
        }
        public void Dispose()
        {
            db.Dispose();
        }

        public List<VM_Advertisement> LstAdvertisement()
        {
            return db.TblAdvertisement.Select(a => new VM_Advertisement { id_Advertisement = a.Id, name_Advertisement = a.Name }).ToList();
        }
    }
}
