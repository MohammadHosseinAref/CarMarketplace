using PrgCar.DataPrg.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PrgCar.Models.myDB;
using Microsoft.EntityFrameworkCore;
using PrgCar.DataPrg.AnonymousType;

namespace PrgCar.DataPrg.Abstract
{
    public class PurchaseCart : IPurchaseCart
    {
        DBCar db;
        public PurchaseCart()
        {
            db = new DBCar();
        }
        public bool Add_Remove_PurchaseCart(string idUser, int idProduct, int AddOrRemoveCart, int countProduct)
        {
            try
            {
                var PurchaseCart = db.TblPurchaseCarta.
                    Where(a => a.IdUser == idUser && a.IsPaid == false).FirstOrDefault();
                if (AddOrRemoveCart == 1)//add to cart
                {
                    if (PurchaseCart == null)
                    {
                        PurchaseCart = new TblPurchaseCarta()
                        { IsPaid = false, IdUser = idUser, CreateDate = DateTime.Now };
                        db.TblPurchaseCarta.Add(PurchaseCart);
                        db.SaveChanges();
                    }
                    TblPurchaseCartProduct newRowPurchaseCartProduct = new TblPurchaseCartProduct()
                    {
                        Count = countProduct,
                        IdCarAccessories = idProduct,
                        IdPurchaseCart = PurchaseCart.Id
                    };
                    db.TblPurchaseCartProduct.Add(newRowPurchaseCartProduct);
                    db.SaveChanges();
                    return true;
                }
                else if (AddOrRemoveCart == 2)//remove from Cart
                {
                    var pcp = db.TblPurchaseCartProduct.Where(a => a.IdCarAccessories == idProduct &&
                     a.IdPurchaseCart == PurchaseCart.Id).FirstOrDefault();
                    db.Remove(pcp);
                    db.SaveChanges();
                    return true;
                }
                else if (AddOrRemoveCart == 3)
                {
                    var q = db.TblPurchaseCartProduct.Find(idProduct);
                    db.Remove(q);
                    db.SaveChanges();
                    return true;
                }
                    return false;
            }
            catch
            {
                return false;
            }
        }

        public int CountPurchaseCartUser(string idUser)
        {
            var q=db.TblPurchaseCartProduct.
                 Include(a => a.IdPurchaseCartNavigation);
             return q.Where(a=>a.IdPurchaseCartNavigation.IdUser==idUser).Select(a=>a.Id).Count();

//                Where(a => a.IdUser == idUser).Count();

        }

        public void Dispose()
        {
            db.Dispose();
        }

        public bool EditpurchaseCartCount(int idPurchaseCart, int count)
        {
            try
            {
                db.TblPurchaseCartProduct.Find(idPurchaseCart).Count = count;
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }

        }

        public List<int> GetPurchaseCartId(string idUser)
        {
            var q = db.TblPurchaseCarta
         .Where(a => a.IdUser == idUser && a.IsPaid == false);
            // اگر سبد خرید خالی بود اررور ندهد و اگر سبد خالی بود یک لیست خالی پاس بدهد
            if (q.Count() > 0)
            {
                var id_PurchaseCart = q.FirstOrDefault().Id;

                return
                    db.TblPurchaseCartProduct.
                    Where(a => a.IdPurchaseCart == id_PurchaseCart)
                    .Select(a => a.IdCarAccessories.Value).ToList<int>();
            }
            else
            {
                return new List<int>();
            }

        }

        public List<APurchaseCart> LstPurchaseCartUser(string idUser)
        {
            var qPurchaseCart = db.TblPurchaseCarta.Where(a => a.IdUser == idUser && a.IsPaid == false);

            if (qPurchaseCart.Count() > 0)
            {
                List<APurchaseCart> lstPurchaseCartUser = new List<APurchaseCart>();
                var product = db.TblPurchaseCartProduct;
                SessionValue.PurchaseCartId = qPurchaseCart.First().Id;

                var q = db.TblPurchaseCartProduct.
                    Where(x => x.IdPurchaseCart == qPurchaseCart.First().Id)
                    .Include(x => x.IdCarAccessoriesNavigation).ToList(); //Lazy Loading

                foreach (var item in q)
                {
                    APurchaseCart P_CartUser = new APurchaseCart();
                    P_CartUser.id_CarAccessories= item.Id;
                    P_CartUser.id_PurchaseCart = item.IdCarAccessoriesNavigation.Id;
                    P_CartUser.count_CarAccessoriesRequestUser = item.Count.Value;
                    P_CartUser.countAll_CarAccessories = item.IdCarAccessoriesNavigation.Count.Value;
                    P_CartUser.price_CarAccessories = item.IdCarAccessoriesNavigation.Price.Value;
                    P_CartUser.img = item.IdCarAccessoriesNavigation.Image;
                    P_CartUser.title_CarAccessories = item.IdCarAccessoriesNavigation.Title;
                   
                    lstPurchaseCartUser.Add(P_CartUser);
                }

                return lstPurchaseCartUser;
            }
            else
            {
                return new List<APurchaseCart>();
            }
        }

        public string TotalPricePurchaseCart(int PurchaseCartId)
        {
            var p = db.TblPurchaseCartProduct.Where(a => a.IdPurchaseCart == PurchaseCartId)
               .Include(a => a.IdCarAccessoriesNavigation);
            int Total = 0;
            foreach (var item in p)
            {
                Total += Convert.ToInt32(item.IdCarAccessoriesNavigation.Price) * Convert.ToInt32(item.Count);
            }
            System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("fa-ir");
            Total.ToString("c").Replace("/00", "");
            return Total.ToString("c").Replace("/00", "");
        }
    }
}
