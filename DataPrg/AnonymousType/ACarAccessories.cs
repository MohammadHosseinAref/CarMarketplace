using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PrgCar.DataPrg.AnonymousType
{
    public class ACarAccessories
    {
        public int ID_CarAccessories { get; set; }
        public string NameUser { get; set; }
        public string Title_CarAccessories { get; set; }
        public int count_CarAccessories { get; set; }
        public string price { get; set; }
        public string text_CarAccessories { get; set; }
        public int month_show_CarAccessories { get; set; }
        public string type_Car { get; set; }
        public string city_CarAccessories { get; set; }
        public string Provice_CarAccessories { get; set; }
        public string Advertisement { get; set; }
        public string phoneNumber { get; set; }
        public byte[] Img { get; set; }
    }
}
