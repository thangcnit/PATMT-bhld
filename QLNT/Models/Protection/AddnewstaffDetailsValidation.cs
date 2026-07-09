using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QLNT.Models
{
    public class AddnewstaffDetailsValidation
    {
        public int IDBHLDBS { get; set; }

        public int BSID { get; set; }


        public int IDBHLDX { get; set; }

        public int BDNVID { get; set; }


        public string TenBHLDTVT { get; set; }
        public string TenPB { get; set; }

        public DateTime NgayXuat { get; set; }
        public int BHLDID { get; set; }
        public string TenBHLD { get; set; }
        public string MaNV { get; set; }
        public string TenNV { get; set; }


        public int Soluong { get; set; }

        public int Size { get; set; }
        public string TenSize { get; set; }

        public int SLCL { get; set; }
        public DateTime? Begind { get; set; }

        public DateTime? Endd { get; set; }

        public string Sum { get; set; }
    }
}