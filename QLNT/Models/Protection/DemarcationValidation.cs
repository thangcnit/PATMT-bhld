using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace QLNT.Models
{
    public class DemarcationValidation
    {
        public int IDDBTH { get; set; }
        public int IDDBDK { get; set; }
        [Required(ErrorMessage = "Nhập mã nhân viên và họ tên")]
        public int NhanSuID { get; set; }
        public string MaNV { get; set; }
        public string HoTen { get; set; }
        [Required(ErrorMessage = "Nhập phòng ban")]
        public int PhongBanID { get; set; }
        public string TenPhongBan { get; set; }
        [Required(ErrorMessage = "Nhập vị trí làm việc")]
        public int VTLVID { get; set; }
        public string TenVTLV { get; set; }
        [Required(ErrorMessage = "Nhập ngày")]
        public DateTime NgayXuat { get; set; }
        public DateTime NgayCapNhat { get; set; }
        public int TinhTrangID { get; set; }
        public string TenTT { get; set; }

        public int ToID { get; set; }
        public string TenTo { get; set; }

        public int SLCL { get; set; }

        public DateTime? Begind { get; set; }

        //Ngày kết thúc
        public DateTime? Endd { get; set; }

        public int PheDuyetID { get; set; }

        public DateTime NgayTN { get; set; }

        public HttpPostedFileBase FileUpload { get; set; }
        public string FilePath { get; set; }
        public int IDUpLoad { get; set; }
        public int LBHLDID { get; set; }
        public int Size { get; set; }
        public string TenLBHLD { get; set; }
        public string Tu { get; set; }
        public string Den { get; set; }

        public int IDDelete { get; set; }
    }
}