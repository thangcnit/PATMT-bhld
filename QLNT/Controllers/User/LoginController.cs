using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using QLNT.Common;
using QLNT.Models;
using QLNT.Models.Protection;

namespace QLNT.Controllers
{
    public class LoginController : Controller
    {
        QLNhaThauEntities db_context = new QLNhaThauEntities();
        // GET: Login
        public ActionResult Index()
        {
            return View();
        }
        [HttpPost]
        [AllowAnonymous]
        public ActionResult Index(UserLogin u)
        {
            string mk = Encryptor.MD5Hash(u.Password);
            NguoiDung user = db_context.NguoiDungs.Where(x => x.TenDangNhap == u.Username && x.MatKhau == mk && x.IsLock == 0).FirstOrDefault();
            if (user != null)
            {
               
                string Cookie = string.Format("{0};{1};{2};{3};{4};{5}", user.IDNguoiDung, user.TenDangNhap, user.NhanVienID, user.IsLock, true, "");

                FormsAuthentication.SetAuthCookie(Cookie, u.RememberMe);

                Session["TK"] = user;
                Session["HoTen"] = user.NhanVien.HoTen;
                Session["MaNV"] = user.NhanVien.MaNV;
                Session["TenDangNhap"] = user.TenDangNhap;
         
                return RedirectToAction("Index", "Home");

            }
            else
            {
                return View();
            }


        }
        public ActionResult Logout()
        { 
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Index", "Login");

        }
        public ActionResult ChangePassword()
        {
            return View();
        }
        [HttpPost]
        public ActionResult ChangePassword(UserLogin model)
        {
            if (Session["TK"] != null)
            {
                string mk = Encryptor.MD5Hash(model.MatKhauCu);
                NguoiDung Suser = (NguoiDung)Session["TK"];
                NguoiDung user = db_context.NguoiDungs.SingleOrDefault(x => x.TenDangNhap == Suser.TenDangNhap && x.MatKhau == mk);
                if (user != null)
                {
                    if (model.Password != model.NhapLaiMatKhau)
                    {
                        TempData["msgSuccess"] = "<script>alert('Nhập lại mật khẩu mới không đúng');</script>";
                    }
                    else
                    {
                        //user.MatKhau = model.MatKhau;
                        mk = Encryptor.MD5Hash(model.Password);
                        user.MatKhau = mk;
                        db_context.SaveChanges();
                        Session.Clear();
                        Session.Abandon();
                        TempData["msgSuccess"] = "<script>alert('Thay đổi mật khẩu thành công');</script>";

                    }
                    return RedirectToAction("ChangePassword", "Login");
                }
                else
                {
                    TempData["msgSuccess"] = "<script>alert('Mật khẩu cũ không đúng, vui lòng nhập lại');</script>";
                    return RedirectToAction("ChangePassword", "Login");
                }
            }
            else
            {
                TempData["msgSuccess"] = "<script>alert('Lỗi thay đổi mật khẩu');</script>";
                return RedirectToAction("Index", "Home");
            }

        }
    }
}