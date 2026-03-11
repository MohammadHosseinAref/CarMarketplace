using PrgCar.DataPrg.Interface;
using PrgCar.DataPrg.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PrgCar.Models.myDB;
namespace PrgCar.DataPrg.Abstract
{
    public class TypeCar : ITypeCar
    {
        DBCar db;
        public TypeCar()
        {
            db = new DBCar();
        }
        public void Dispose()
        {
            db.Dispose();
        }

        public List<VM_TypeCar> LstTypeCar()
        {
            var q = db.TblTypesCars.Select(a=>new VM_TypeCar { name_typeCar = a.Name, id_typeCar = a.Id }).ToList();

            return q;
        }
    }
}
