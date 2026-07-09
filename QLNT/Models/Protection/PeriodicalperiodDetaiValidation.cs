using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace QLNT.Models
{
    public class PeriodicalperiodDetaiValidation
    {
        public int IDTHDDKCT { get; set; }

        public int THDKID { get; set; }
       
        public int BHLDID { get; set; }
        public string TenBHLD { get; set; }
      
        public int ThoiHan { get; set; }

        public DateTime NgayNV { get; set; }

        public DateTime ThoiHanNTT { get; set; }

        public int SoLuong { get; set; }
        public int Size { get; set; }
        public int IDSize { get; set; }
        public string TenSize { get; set; }
        public int VatTuID { get; set; }
        public string GhiChu { get; set; }
         public int IDSD { get; set; }
        public string Tentinhtrang { get; set; }
        public string TenVatTu { get; set; }
        public int SoLuongThuHoi { get; set; }

        public int ThuHoiTaiChe { get; set; }
        public int ThuHoiTieuHuy { get; set; }
        public string MaVatTu { get; set; }

        public DateTime NgayCN { get; set; }
        public DateTime? Begind { get; set; }

        //Ngày kết thúc
        public DateTime? Endd { get; set; }
        public HttpPostedFileBase FileUpload { get; set; }
        public string FilePath { get; set; }

        public int PhongBanID { get; set; }
        public int LoaiTB { get; set; }
        public int Loai_ThuHoi { get; set; }
        public string TenPhongBan { get; set; }

        public int GiaTien { get; set; }
    }
}