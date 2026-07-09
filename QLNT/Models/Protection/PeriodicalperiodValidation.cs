using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace QLNT.Models
{
    public class PeriodicalperiodValidation
    {
        public int IDTHDK { get; set; }
        [Required(ErrorMessage = "Nhập mã nhân viên và họ tên")]
        public int NhanSuID { get; set; }
        public string MaNV { get; set; }
        public string HoTen { get; set; }
        public DateTime NgayCapNhat { get; set; }
        public DateTime NgayVaoLam { get; set; }

        [Required(ErrorMessage = "Nhập trang bị BHLĐ theo vị trí")]
        public int DBID { get; set; }
        public string TenVTBHLD { get; set; }
        [Required(ErrorMessage = "Nhập phòng ban")]
        public int PhongBanID { get; set; }
        public string TenPhongBan { get; set; }
        public int PhanXuongID { get; set; }
        public string TenPhanXuong { get; set; }
        public int ToID { get; set; }
        public string TenTo { get; set; }

        [Required(ErrorMessage = "Nhập vị trí làm việc")]
        public int VTLVID { get; set; }
        public string TenVTLV { get; set; }
        [Required(ErrorMessage = "Nhập vị trí làm việc")]
        public DateTime NgayNV { get; set; }

        public DateTime THNTT { get; set; }
        public DateTime? Begind { get; set; }

        //Ngày kết thúc
        public DateTime? Endd { get; set; }


        public DateTime NgayTN { get; set; }

        public int PheDuyetID { get; set; }
       
        public int DBDKID { get; set; }

        public int LoaiImport { get; set; }
        public int LoạiCN { get; set; }
        public int LoạiTB { get; set; }
        public int IDSD { get; set; }

        public int IDTinhTrangLV { get; set; }
        public int ID_CapNhat { get; set; }
    }
}