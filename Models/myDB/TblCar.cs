using System;
using System.Collections.Generic;

namespace PrgCar.Models.myDB
{
    public partial class TblCar
    {
        public TblCar()
        {
            TblHistoryMoreShowProduct = new HashSet<TblHistoryMoreShowProduct>();
            TblPropertyValue = new HashSet<TblPropertyValue>();
        }

        public int Id { get; set; }
        public string IdUser { get; set; }
        public int? IdTypeCar { get; set; }
        public int? IdAdvertisement { get; set; }
        public DateTime? DateCreate { get; set; }
        public string Title { get; set; }
        public string Text { get; set; }
        public int? IdCity { get; set; }
        public string YersCar { get; set; }
        public int? Cost { get; set; }
        public byte[] Image { get; set; }
        public int? IdTypeAdvertisement { get; set; }
        public int? MonthShow { get; set; }
        public bool? IsShow { get; set; }
        public string Pone { get; set; }

        public TblAdvertisement IdAdvertisementNavigation { get; set; }
        public TblCity IdCityNavigation { get; set; }
        public TblTypeAdvertisement IdTypeAdvertisementNavigation { get; set; }
        public TblTypesCars IdTypeCarNavigation { get; set; }
        public AspNetUsers IdUserNavigation { get; set; }
        public ICollection<TblHistoryMoreShowProduct> TblHistoryMoreShowProduct { get; set; }
        public ICollection<TblPropertyValue> TblPropertyValue { get; set; }
    }
}
