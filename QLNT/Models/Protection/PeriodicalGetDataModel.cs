using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Text;

namespace QLNT.Models.Protection
{
    internal class PeriodicalGetDataModel
    {
        public int IDTHDK { get; set; }
        public int NhanSuID { get; set; }
        public string MaNV { get; set; }
        public string HoTen { get; set; }
        public string NgayVaoLam { get; set; }
        public int PhongBanID { get; set; }
        public string TenPhongBan { get; set; }
        public int PhanXuongID { get; set; }
        public string TenPhanXuong { get; set; }
        public int ToID { get; set; }
        public string TenTo { get; set; }
        public int VTLVID { get; set; }
        public string TenVTLV { get; set; }

        public List<PeriodicalDetailGetData> DanhSachBHLD { get; set; }
    }
}