using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QLNT.Models.Protection
{
    public class NestValidation
    {
        public int IDT { get; set; }
        public int IDTo { get; set; }
        public string TenTo { get; set; }

        public int IDPX { get; set; }
        public string TenPhanXuong { get; set; }
    }
}