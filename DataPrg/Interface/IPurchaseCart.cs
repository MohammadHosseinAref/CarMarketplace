using PrgCar.DataPrg.AnonymousType;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PrgCar.DataPrg.Interface
{
    interface IPurchaseCart:IDisposable
    {
        bool Add_Remove_PurchaseCart(string idUser, int idProduct, int AddOrRemoveCart, int countProduct);
        List<int> GetPurchaseCartId(string idUser);
        int CountPurchaseCartUser(string idUser);
        List<APurchaseCart> LstPurchaseCartUser(string idUser);
        bool EditpurchaseCartCount(int idPurchaseCart, int count);
        string TotalPricePurchaseCart(int PurchaseCartId);
    }
}
