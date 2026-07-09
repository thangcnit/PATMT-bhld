using System;
using System.Collections.Generic;
//using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace QLNT.Models
{
    public class PeriodicdetailsValidation
    {
        public int IDBHLDDK { get; set; }

        public int IDBHLDTK { get; set; }

        public int DBTKID { get; set; }

        public int DBDKID { get; set; }
        public string TenBHLDTVT { get; set; }
        public string TenPB { get; set; }




        public DateTime NgayXuat { get; set; }
        public int BHLDID { get; set; }
        public string TenBHLD { get; set; }
        public int NhanSuID { get; set; }
        public string MaNV { get; set; }
        public string TenNV { get; set; }


        public int Soluong { get; set; }
        public int SoLuong_TH { get; set; }
        public int Size { get; set; }
        public string TenSize { get; set; }

        public int SLCL { get; set; }
        public DateTime? Begind { get; set; }

        public DateTime? Endd { get; set; }

        public string Sum { get; set; }
        public string Tu { get; set; }
        public string Den { get; set; }

        public string GhiChu { get; set; }
        public int IDUpload { get; set; }
        public int PhongBanID { get; set; }
        public int IDLoai { get; set; }
        public int TinhTrangID { get; set; }
        public int TBID { get; set; }
    }
}