using PrgCar.DataPrg.Interface;
using PrgCar.DataPrg.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PrgCar.Models.myDB;
namespace PrgCar.DataPrg.Abstract
{
    public class TypeAdvertisement : ITypeAdvertisement
    {
        DBCar db;
        public TypeAdvertisement()
        {
            db = new DBCar();
        }
        public void Dispose()
        {
            db.Dispose();
        }

        public List<VM_TypeAdvertisement> LstTypeAdvertisement()
        {
            return db.TblTypeAdvertisement.Select(a => new VM_TypeAdvertisement { id_TypeAdvertisement = a.Id, name_TypeAdvertisement = a.Name }).ToList();
        }
    }
}
