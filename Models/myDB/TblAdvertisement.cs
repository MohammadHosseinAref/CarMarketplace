using System;
using System.Collections.Generic;

namespace PrgCar.Models.myDB
{
    public partial class TblAdvertisement
    {
        public TblAdvertisement()
        {
            TblCar = new HashSet<TblCar>();
            TblCarAccessories = new HashSet<TblCarAccessories>();
        }

        public int Id { get; set; }
        public string Name { get; set; }

        public ICollection<TblCar> TblCar { get; set; }
        public ICollection<TblCarAccessories> TblCarAccessories { get; set; }
    }
}
