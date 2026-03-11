using PrgCar.DataPrg.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PrgCar.DataPrg.Interface
{
    interface IMenu :IDisposable
    {
        List<vm_Menu> listMenue();
    }
}
