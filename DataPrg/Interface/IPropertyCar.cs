using PrgCar.DataPrg.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PrgCar.DataPrg.Interface
{
    interface IPropertyCar:IDisposable
    {
        List<VM_property> listProperty(int idCar);
        List<VM_property> listPropertyNotConfirm();
        bool Add(string value, int id_property, int id_car);
        bool AddTiTitleValue(string name);
        bool ConfirmationTitleProperty(int id);
    }
}
