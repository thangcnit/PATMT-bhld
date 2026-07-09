using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QLNT.Models
{
    public class AddnewstaffValidation
    {
        public int IDBS { get; set; }

        public int NhanSuID { get; set; }
        public string MaNV { get; set; }
        public string HoTen { get; set; }

        public int PhongBanID { get; set; }
        public string TenPhongBan { get; set; }
        public int ToID { get; set; }
        public string TenTo { get; set; }
        public int VTLVID { get; set; }
        public string TenVTLV { get; set; }

        public DateTime NgayXuat { get; set; }

        public int TinhTrangID { get; set; }
        public string TenTT { get; set; }

        public int SLCL { get; set; }

        public DateTime? Begind { get; set; }

        //Ngày kết thúc
        public DateTime? Endd { get; set; }

        public int PheDuyetID { get; set; }

        public DateTime NgayTN { get; set; }
        public int LoaiBSID { get; set; }
    }
}