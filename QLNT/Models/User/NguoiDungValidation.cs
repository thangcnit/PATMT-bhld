using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QLNT.Models.User
{
    public class NguoiDungValidation
    {
        public int IDNguoiDung { get; set; }
        public string TenDangNhap { get; set; }
        public string MatKhau { get; set; }
        public int NhanVienID { get; set; }
        public string MaNV { get; set; }
        public string HoTen { get; set; }
        public string TenViTri { get; set; }
        public int PhongBanID { get; set; }
        public int PhongBanDAID { get; set; }
        public string TenPhongBan { get; set; }
        public int IDQuyen { get; set; }
        public string TenQuyen { get; set; }
        public int IsLock { get; set; }
        public int IDChucVu { get; set; }
        public string TenCV { get; set; }
        public int BDAID { get; set; }
        public string ChuKy { get; set; }
        public HttpPostedFileBase ImgChuky { get; set; }
    }
}