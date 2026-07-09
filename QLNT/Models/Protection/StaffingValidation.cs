using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace QLNT.Models
{
    public class StaffingValidation
    {
        public int IDBDNV { get; set; }
        public string MaNV { get; set; }
        public string HoTen { get; set; }
        public DateTime NgaySinh { get; set; }
        public int PhongBanID { get; set; }
        public string TenPhongBan { get; set; }
        public string ToLV { get; set; }
        public string PhanXuong { get; set; }
        public int VTLVID { get; set; }
        public string TenVTLV { get; set; }
        public DateTime NgayXuat { get; set; }

        public int TinhTrangID { get; set; }
        public string TenTT { get; set; }

        public DateTime? Begind { get; set; }
     
        //Ngày kết thúc
        public DateTime? Endd { get; set; }

        public string TenBHLD { get; set; }

        public int Soluong { get; set; }

        public string Size { get; set; }

    }
}