using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace PrgCar.DataPrg.Repository
{
    public class VM_CarAccessories
    {
        //public int id_CarAccessories { get; set; }
        [Required(ErrorMessage = "لطفا فیلد را پر کنید")]
        public string title_CarAccessories { get; set; }
        [Required(ErrorMessage = "لطفا فیلد را پر کنید")]
        public int? count_CarAccessories { get; set; }
        [Required(ErrorMessage = "لطفا فیلد را پر کنید")]
        public int? price_CarAccessories { get; set; }
        [Required(ErrorMessage = "لطفا فیلد را پر کنید")]
        public string text_CarAccessories { get; set; }
        public string iduser_CarAccessories { get; set; }
        public bool? isshow_CarAccessories { get; set; }
        public int? monthshow_CarAccessories { get; set; }
        public int? idtypeCar_CarAccessories { get; set; }
        public IFormFile image_CarAccessories { get; set; }
        [Required(ErrorMessage = "لطفا فیلد را پر کنید")]
        public int? idCity_CarAccessories { get; set; }
        public int? idAdvertisement_CarAccessories { get; set; }
        [Required(ErrorMessage = "لطفا فیلد را پر کنید")]
        public string phone_CarAccessories { get; set; }
    }
}
