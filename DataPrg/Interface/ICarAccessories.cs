using PrgCar.DataPrg.AnonymousType;
using PrgCar.DataPrg.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PrgCar.DataPrg.Interface
{
    interface ICarAccessories:IDisposable
    {
        List<ACarAccessories> LstCarAccessories(int id , int flag);
        bool Add(VM_CarAccessories model);
        bool AddHistoryCarAccessories(int idCarAccessor, string UserId);
        /// <summary>
        /// این متود برای ذخیره کردن هیتوری است 
        /// </summary>
        /// <param name="idCarAccessor"></param>
        /// <param name="idCar"></param>
        /// <param name="flag">
        /// 2 به معنی وسایل ماشین
        /// 1برای ماشین
        /// </param>
        /// <returns></returns>

        bool AddHistoryMoreShowProduct(int? idCarAccessor, int? idCar , int flag);
        
        List<ACarAccessories> LstHistoryCarAccessories(int idCarAccessor, string UserId);
        /// <summary>
        /// برای گرفتن لیست پر بازدید ترین ها
        /// </summary>
        /// <param name="flag">
        /// 2 به معنی وسایل ماشین
        /// 1برای ماشین
        /// </param>
        /// <returns></returns>
        List<VM_CarCarAccessories> HistoryMoreShowProduct(int flag);
    }
}
