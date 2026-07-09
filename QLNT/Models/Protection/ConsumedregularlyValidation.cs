using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace QLNT.Models
{
    public class ConsumedregularlyValidation
    {
        public int IDDB_T { get; set; }
        public int ToID { get; set; }
        public string TenTo { get; set; }
        public int PhongBanID { get; set; }
        public string TenPhongBan { get; set; }
        public int PheDuyetID { get; set; }
        public int PhanXuongID { get; set; }
        public string TenPhanXuong{ get; set; }
        public int TinhTrangID { get; set; }
        public DateTime NgayXuat { get; set; }
        public DateTime NgayThucNhan { get; set; }
        public DateTime? Begind { get; set; }

        //Ngày kết thúc
        public DateTime? Endd { get; set; }
        public int STT { get; set; }
    }
}