using PrgCar.DataPrg.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PrgCar.DataPrg.Interface
{
    interface ICity:IDisposable
    {
        /// <summary>
        /// این تابع لیست شهر ها را بر اساس ای دی استان برمیگرداند
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        List<VM_City> getCity(int id);
    }
}
