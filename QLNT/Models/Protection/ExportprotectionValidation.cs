using System;
using System.Collections.Generic;
//using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace QLNT.Models
{
    public class ExportprotectionValidation
    {
        public int IDBHLDX { get; set; }

       
        public int BDNVID { get; set; }
        public string TenBHLDTVT { get; set; }

        public int PhongBanID { get; set; }
        public string TenPB { get; set; }

        public int BHLDID { get; set; }
        public string TenBHLD { get; set; }

        public int Soluong { get; set; }

        public int Size { get; set; }
        public string TenSize { get; set; }

        public string MaNV { get; set; }
        public string HoTen { get; set; }
        public string TenVTBHLD { get; set; }
        public string TenPhongBan { get; set; }
        public string TenVTLV { get; set; }
        public DateTime? Begind { get; set; }

        public DateTime? Endd { get; set; }
        public DateTime NgayXuat { get; set; }
        public int TinhTrangID { get; set; }
        public int SoLuongThuHoi { get; set; }

        public int ThuHoiTaiChe { get; set; }
        public int ThuHoiTieuHuy { get; set; }

        public int IDSize { get; set; }
        public string GhiChu { get; set; }

    }
}