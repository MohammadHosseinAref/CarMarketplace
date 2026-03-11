using System;
using System.Collections.Generic;

namespace PrgCar.Models.myDB
{
    public partial class TblTypeAdvertisement
    {
        public TblTypeAdvertisement()
        {
            TblCar = new HashSet<TblCar>();
        }

        public int Id { get; set; }
        public string Name { get; set; }

        public ICollection<TblCar> TblCar { get; set; }
    }
}
