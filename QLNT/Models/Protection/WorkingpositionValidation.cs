using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace QLNT.Models.Protection
{
    public class WorkingpositionValidation
    {
        public int IDViTri { get; set; }

        public int IDVT { get; set; }
        public string TenViTri { get; set; }
    }
}