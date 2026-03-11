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
    public class PropertyCar : IPropertyCar
    {
        DBCar db;
        public PropertyCar()
        {
            db = new DBCar();
        }

        public bool Add(string value, int id_property, int id_car)
        {
            try
            {
                TblPropertyValue newrow = new TblPropertyValue();

                newrow.Value = value;
                newrow.IdProperty = id_property;
                newrow.IdCar = id_car;

                db.Add(newrow);
                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool AddTiTitleValue(string name)
        {
            try
            {
                TblPropertyTitle p = new TblPropertyTitle();
                p.Property = name;
                p.IsShow = false;
                db.TblPropertyTitle.Add(p);
                db.SaveChanges();
                return true;
            }
            catch
            {

                throw;
            }
        }

        public bool ConfirmationTitleProperty(int id)
        {
            try
            {

                db.TblPropertyTitle.Find(id).IsShow = true;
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

        public List<VM_property> listProperty(int idCar)
        {
            var q = db.TblPropertyValue.Where(a => a.IdCar == idCar).ToList();

            if (q.Count() == 0)
            {
                var q2 = db.TblPropertyTitle.Where(a => a.IsShow == true).Select(a => new VM_property { id_propery = a.Id, name_property = a.Property }).ToList();
                return q2;
            }
            else
            {
                var qIdPropertyTitle = db.TblPropertyValue.Where(a => a.IdCar == idCar).
                    Select(a => a.IdProperty).ToList();
                List<int> IdPropertyTitle = new List<int>();
                foreach (var item in qIdPropertyTitle)
                {
                    IdPropertyTitle.Add(item.Value);
                }
                var idtitle = db.TblPropertyTitle.Where(a => a.IsShow == true).ToList();
                if (IdPropertyTitle.Count() != idtitle.Count())
                {
                    for (int i = IdPropertyTitle.Count(); i < idtitle.Count; i++)
                    {
                        IdPropertyTitle.Add(0);
                    }
                    List<VM_property> l = new List<VM_property>();

                    for (int i = 0; i < idtitle.Count(); i++)
                    {
                        if (IdPropertyTitle[i] != idtitle[i].Id)
                        {
                            VM_property p = new VM_property();
                            p.id_propery = idtitle[i].Id;
                            p.name_property = idtitle[i].Property;

                            l.Add(p);
                        }
                    }
                    return l;
                }
                else
                    return new List<VM_property>();
            }


        }

        public List<VM_property> listPropertyNotConfirm()
        {
            var q2 = db.TblPropertyTitle.Where(a => a.IsShow == false).Select(a => new VM_property { id_propery = a.Id, name_property = a.Property }).ToList();
            return q2;
        }
    }
}
