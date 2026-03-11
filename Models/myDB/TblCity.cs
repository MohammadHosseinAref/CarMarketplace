using System;
using System.Collections.Generic;

namespace PrgCar.Models.myDB
{
    public partial class TblCity
    {
        public TblCity()
        {
            TblCar = new HashSet<TblCar>();
            TblCarAccessories = new HashSet<TblCarAccessories>();
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public int? IdProvince { get; set; }

        public TblProvince IdProvinceNavigation { get; set; }
        public ICollection<TblCar> TblCar { get; set; }
        public ICollection<TblCarAccessories> TblCarAccessories { get; set; }
    }
}
