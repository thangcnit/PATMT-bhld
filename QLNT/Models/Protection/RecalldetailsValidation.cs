using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QLNT.Models
{
    public class RecalldetailsValidation
    {
        public int IDTHCT { get; set; }

        public int ThuHoiID { get; set; }
        public string MaNV { get; set; }
        public string TenNV { get; set; }
        public string TenPB { get; set; }

        public DateTime NgayTH { get; set; }
        public int BHLDID { get; set; }
        public string TenBHLD { get; set; }

        public int SoLuong { get; set; }
        public int Size { get; set; }
        public string TenSize { get; set; }

        public int TinhTrangID { get; set; }
        public string TenTinhTrang { get; set; }
    }
}