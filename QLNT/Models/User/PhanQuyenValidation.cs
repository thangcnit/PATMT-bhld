using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using QLNT.Models;

namespace QLNT.Models
{
    public partial class PhanQuyenValidation
    {
        public int IDPhanQuyen { get; set; }
        public Nullable<int> NguoiDungID { get; set; }
        public Nullable<int> QuyenID { get; set; }
    }
}
