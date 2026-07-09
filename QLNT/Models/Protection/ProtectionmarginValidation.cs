using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace QLNT.Models
{
    public class ProtectionmarginValidation
    {
        public int IDDBDK { get; set; }
        public int PhongBanID { get; set; }
        public string TenPhongBan { get; set; }
        public int ToLV { get; set; }
        public string TenTo { get; set; }
        public int PhanXuong { get; set; }
        public string TenPhanXuong { get; set; }
        public int ViTriLamViec { get; set; }
        public string TenVT { get; set; }

        public int LoaiDBID { get; set; }
        public int PheDuyet_ID { get; set; }
        public int IDPhongBan { get; set; }

        public int IDVT { get; set; }
        public int IDT { get; set; }
        public int IDPX { get; set; }
        public int IDTB { get; set; }
        public int IDSD { get; set; }
    }
}