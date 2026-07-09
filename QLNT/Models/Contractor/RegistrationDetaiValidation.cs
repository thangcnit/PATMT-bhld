using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QLNT.Models
{
    public class RegistrationDetaiValidation
    {
        public int IDDKKCT { get; set; }

        public int DangKyKHID { get; set; }

        public string HoTen { get; set; }

        public string CMNN { get; set; }

        public int IDDangKyKH { get; set; }

        public int NhaThauID { get; set; }
        public string TenNhaThau { get; set; }

        public int LoaiKhachID { get; set; }
        public string TenKhach { get; set; }

        public int CongID { get; set; }
        public string TenCong { get; set; }

        public string NguoiDaiDien { get; set; }

        public string BienSo { get; set; }

        public string PhuongTien { get; set; }

        public DateTime NgayBL { get; set; }

        public int TinhTrang { get; set; }
        public string TenTinhTrang { get; set; }

        public string HKTT { get; set; }
    }
}