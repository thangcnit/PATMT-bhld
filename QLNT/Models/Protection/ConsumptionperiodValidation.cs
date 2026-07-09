using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace QLNT.Models
{
    public class ConsumptionperiodValidation
    {
        public int IDTHT { get; set; }
        [Required(ErrorMessage = "Nhập mã nhân viên và họ tên")]

        public int PhongBanID { get; set; }
        public string TenPhongBan { get; set; }
        [Required(ErrorMessage = "Nhập vị trí làm việc")]

        public int PhanXuongID { get; set; }
        public string TenPhanXuong { get; set; }
        public int ToID { get; set; }
        public string TenTo { get; set; }

        public DateTime ThoiHanNT { get; set; }

        public DateTime ThoiHanNTT { get; set; }
        public DateTime? Begin { get; set; }
        public DateTime? Endd { get; set; }

        public int PheDuyetID { get; set; }
        public DateTime THNTT { get; set; }
        public DateTime THNT { get; set; }
        public string FullName { get; set; }
    }
}