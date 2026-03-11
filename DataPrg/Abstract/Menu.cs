using PrgCar.DataPrg.Interface;
using PrgCar.DataPrg.Repository;
using PrgCar.Models.myDB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PrgCar.DataPrg.Abstract
{
    public class Menu : IMenu
    {
        DBCar db = new DBCar();
        public void Dispose()
        {
            db.Dispose();
        }

        public List<vm_Menu> listMenue()
        {   
           var q= db.TblTypeAdvertisement.Select(a => new { a.Name, a.Id }).ToList();
            List<vm_Menu> vm_Menus = new List<vm_Menu>();
            foreach (var item in q)
            {
                vm_Menu vm_Menu = new vm_Menu();

                vm_Menu.ID_menu = item.Id;
                vm_Menu.title_menu = item.Name;

                vm_Menus.Add(vm_Menu);
            }
            return vm_Menus;
        }
    }
}
