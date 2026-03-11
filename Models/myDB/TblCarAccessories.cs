using System;
using System.Collections.Generic;

namespace PrgCar.Models.myDB
{
    public partial class TblCarAccessories
    {
        public TblCarAccessories()
        {
            TblHistoryClickAccessorUsers = new HashSet<TblHistoryClickAccessorUsers>();
            TblHistoryMoreShowProduct = new HashSet<TblHistoryMoreShowProduct>();
            TblPurchaseCartProduct = new HashSet<TblPurchaseCartProduct>();
        }

        public int Id { get; set; }
        public string Title { get; set; }
        public int? Count { get; set; }
        public int? Price { get; set; }
        public string Text { get; set; }
        public string IdUser { get; set; }
        public bool? IsShow { get; set; }
        public int? MonthShow { get; set; }
        public int? IdTypeCar { get; set; }
        public byte[] Image { get; set; }
        public int? IdCity { get; set; }
        public int? IdAdvertisement { get; set; }
        public string Phone { get; set; }

        public TblAdvertisement IdAdvertisementNavigation { get; set; }
        public TblCity IdCityNavigation { get; set; }
        public TblTypesCars IdTypeCarNavigation { get; set; }
        public AspNetUsers IdUserNavigation { get; set; }
        public ICollection<TblHistoryClickAccessorUsers> TblHistoryClickAccessorUsers { get; set; }
        public ICollection<TblHistoryMoreShowProduct> TblHistoryMoreShowProduct { get; set; }
        public ICollection<TblPurchaseCartProduct> TblPurchaseCartProduct { get; set; }
    }
}
