using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QLNT.Models
{
    public class ProtectionmargindetailValidation
    {
        public int IDDBDKCT { get; set; }

        public int BHLDID { get; set; }
        public string TenBHLD { get; set; }
     
        public int DBDKID { get; set; }
        public string TenVTBHLD { get; set; }
    
        public string DVT { get; set; }
     
        public int SoLuong { get; set; }
     
        public int ThoiHan { get; set; }
        public string GhiChu { get; set; }
    }
}