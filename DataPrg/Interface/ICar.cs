using PrgCar.DataPrg.AnonymousType;
using PrgCar.DataPrg.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PrgCar.DataPrg.Interface
{
    interface ICar : IDisposable
    {
        /// <summary>
        /// این تابع لیست تابع رو برمیگرداند یا بر اساس نوع آگهی یا بر اساس کل اگهی های موجود
        /// </summary>
        /// <param name="IdTypeAdvertisement"></param>
        /// <param name="flag">
        /// اگر 0 باشد یعنی کل اگهی ها را برمیگرداند و اگر 1 باشد بر اساس نوع اگهی لیست را میدهد و اگر 2 باشد بر اساس ای دی ماشین
        /// </param>
        /// <returns></returns>
        List<ACar> ListCar(int id, int flag);
        List<ApropertyCar> lstProperty(int id);
        bool Add(VM_Car model);
        List<VM_Car_name_id> GetNameCar(string id_User);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="flag">
        /// صفر برای ماشین و یک برای وسایل ماشین</param>
        /// <returns></returns>
        bool ConfirmAdvertisement(int id, int flag);
    }
}
