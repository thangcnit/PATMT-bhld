using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace QLNT.Models
{
    public class ConsumabledetailsValidation
    {
        public int ID_KH { get; set; }

        public int THDDKCT_ID { get; set; }

        public int IDBHLDTH { get; set; }
        public int TinhTrangID { get; set; }
        public int DBTHID { get; set; }
        public DateTime Lan1 { get; set; }
        public DateTime Lan2 { get; set;}
        public DateTime Lan3 { get; set;}
        public DateTime Lan4 { get; set;}
        public DateTime Lan5 { get; set;}
        public DateTime Lan6 { get; set;}
        public DateTime Lan7 { get; set;}
        public DateTime Lan8 { get; set;}    
        public DateTime Lan9 { get; set;}         
        public DateTime Lan10 { get; set;}
        public DateTime Lan11 { get; set;}
        public DateTime Lan12 { get; set;}
        public int BHLDID { get; set; }
        public string TenBHLD { get; set; }
        public int ThoiHan { get; set; }
        public DateTime NgayNV { get; set; }
        public DateTime ThoiHanNTT { get; set; }
        //public int SoLuong { get; set; }
        public int IDSize { get; set; }
        public string TenSize { get; set; }
        public int PhongBanID { get; set; }
        public string TenPhongBan { get; set; }
        public int NhanVienID { get; set; }
        public string MaNV { get; set; }
        public int Soluong { get; set; }
        public DateTime NgayXuat { get; set; }
        public int IDUpload { get; set; }

        public string GhiChu { get; set; }
    }
}