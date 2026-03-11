using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace PrgCar.DataPrg.Repository
{
    public class VM_Car
    {
        public int Id_car { get; set; }
        public string Id_user { get; set; }
        public int? Id_Type_Car { get; set; }
        public int? Id_Advertisement { get; set; }
        public DateTime? Date_Create_Advertisement { get; set; }
        [Required(ErrorMessage = "لطفا فیلد را پر کنید")]
        public string title_car { get; set; }
        [Required(ErrorMessage = "لطفا فیلد را پر کنید")]
        public string text_car { get; set; }
        [Required(ErrorMessage = "لطفا فیلد را پر کنید")]
        public int? id_City { get; set; }
        [Required(ErrorMessage = "لطفا فیلد را پر کنید")]
        public string Yers_Car { get; set; }
        [Required(ErrorMessage = "لطفا فیلد را پر کنید")]
        public int? Cost_car { get; set; }
        public IFormFile Image_car { get; set; }
        public int? Id_Type_Advertisement { get; set; }
        public int? monthShow_Advertisment { get; set; }
        public bool? isShow_car { get; set; }
        [Required(ErrorMessage = "لطفا فیلد را پر کنید")]
        public string Pone_car { get; set; }
    }
    public class VM_Car_name_id
    {
        public int idCar { get; set; }
        public string name_car { get; set; }
    }
}
