using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PrgCar.DataPrg.AnonymousType
{
    public class ACar
    {
        public int id_car { get; set; }
        public string nameUser { get; set; }
        public string  phoneUser { get; set; }
        public string Type_Car { get; set; }
        public string Advertisement { get; set; }
        public string dateAdvertisement { get; set; }
        public string titleCar { get; set; }
        public string textCar { get; set; }
        public string cityCar { get; set; }
        public string ProviceCar { get; set; }
        public string yeasr_car { get; set; }
        public string cost_car { get; set; }
        public byte[] ImageCar { get; set; }
        public string Type_Advertisement { get; set; }
        public int MounthShowAdvertisement { get; set; }
        public bool IsShow { get; set; }
    }
    public class ApropertyCar
    {
        public string title { get; set; }
        public string value { get; set; }
    }
}
