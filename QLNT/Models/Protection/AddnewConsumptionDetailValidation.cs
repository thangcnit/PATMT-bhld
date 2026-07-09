using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QLNT.Models.Protection
{
    public class AddnewConsumptionDetailValidation
    {
        public int IDBSTHCT { get; set; }

        public int BSTHID { get; set; }
        public string TenBHLDTVT { get; set; }
        public string TenPB { get; set; }

        public DateTime NgayXuat { get; set; }
        public int BHLDID { get; set; }
        public string TenBHLD { get; set; }
        public string MaNV { get; set; }
        public string TenNV { get; set; }


        public int Soluong { get; set; }

        public int SLCL { get; set; }
        public DateTime? Begind { get; set; }

        public DateTime? Endd { get; set; }

        public string Sum { get; set; }
    }
}