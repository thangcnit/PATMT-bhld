using PagedList;
using QLNT.Models;
using QLNT.Models.Protection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QLNHATHAU.Controllers
{
    public class ApproveTHController : Controller
    {
        QLNhaThauEntities db_context = new QLNhaThauEntities();
        // GET: ApproveTH
        public ActionResult Index(int? page, string search)
        {

            var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).SingleOrDefault();

            var pbt = db_context.PhongBans.Where(x => x.IDPhongBan == nd.NhanVien.IDPhongBan).SingleOrDefault();

            var res = (from a in db_context.NhanViens.Where(x => x.IDTinhTrangLV == 0)
                       join pb in db_context.PhongBans on a.IDPhongBan equals pb.IDPhongBan
                       join lv in db_context.TinhTrangLVs on a.IDTinhTrangLV equals lv.ID
                       select new QuitValidation()
                       {
                           ID = a.ID,
                           MaNV = a.MaNV,
                           HoTen = a.HoTen,
                           HoTenKhongDau = a.HoTenKhongDau,
                           NgayCapNhat = (DateTime?)a.NgayCapNhat??default,
                           DiaChi = a.DiaChi,
                           DienThoai = a.DienThoai,
                           NgayVaoLam = (DateTime)a.NgayVaoLam,
                           NgayNghiViec = (DateTime?)a.NgayNghiViec??default,
                           IDPhongBan = (int)a.IDPhongBan,
                           TenPB = pb.TenPhongBan,
                           IDTinhTrangLV = (int)a.IDTinhTrangLV,
                           TenTTLV = lv.TinhTrangLV1,
                           IDViTri = (int?)a.IDViTri ?? default,
                           //TenViTri = vt.TenViTri,
                           CMND = a.CMND
                       }).ToList();
            if (nd.IDQuyen == 1 || nd.IDQuyen == 8)
            {
                if (search != null)
                {
                    res = res.Where(x => x.MaNV.Contains(search) || x.HoTen.Contains(search)).ToList();
                }
            }
            else
            {
                if (search != null)
                {
                    res = res.Where(x => x.MaNV.Contains(search) && x.IDPhongBan == pbt.IDPhongBan || x.HoTen.Contains(search) && x.IDPhongBan == pbt.IDPhongBan ||
                                        x.MaNV.Contains(search) && x.IDPhongBan == nd.BDAID || x.HoTen.Contains(search) && x.IDPhongBan == nd.BDAID).ToList();
                }
                else
                {
                    res = res.Where(x => x.IDPhongBan == pbt.IDPhongBan || x.IDPhongBan == nd.BDAID).ToList();
                }
            }
            if (page == null) page = 1;
            int pageSize = 50;
            int pageNumber = ((int)(page ?? 1));

            return View(res.ToList().ToPagedList(pageNumber, pageSize));
        }
        public ActionResult Edit(int id)
        {
            var res = (from a in db_context.NhanViens.Where(x => x.IDTinhTrangLV == 1)
                       join pb in db_context.PhongBans on a.IDPhongBan equals pb.IDPhongBan
                       join vt in db_context.Vitris on a.IDViTri equals vt.IDViTri
                       join lv in db_context.TinhTrangLVs on a.IDTinhTrangLV equals lv.ID
                       join q in db_context.Quyens on a.IDQuyen equals q.IDQuyen into ulist1
                       from q in ulist1.DefaultIfEmpty()
                       select new NhanVienValidation()
                       {
                           ID = a.ID,
                           MaNV = a.MaNV,
                           HoTen = a.HoTen,
                           IDPhongBan = (int)a.IDPhongBan,
                           TenPB = pb.TenPhongBan,
                           IDViTri = (int)a.IDViTri,
                           TenVT = vt.TenViTri,
                           IDTinhTrangLV = (int)a.IDTinhTrangLV,
                           TenTT = lv.TinhTrangLV1
                       }).ToList();

            NhanVienValidation DO = new NhanVienValidation();
            if (res.Count > 0)
            {
                foreach (var a in res)
                {
                    DO.ID = a.ID;
                    DO.IDPhongBan = (int)a.IDPhongBan;
                    DO.IDViTri = (int)a.IDViTri;
                    DO.IDTinhTrangLV = (int)a.IDTinhTrangLV;

                }

                List<TinhTrangLV> tt = db_context.TinhTrangLVs.ToList();
                ViewBag.IDTinhTrangLV = new SelectList(tt, "ID", "TinhTrangLV1", DO.IDTinhTrangLV);

            }
            else
            {
                return HttpNotFound();
            }
            return PartialView(DO);
        }
        [HttpPost]
        public ActionResult Edit(NhanVienValidation _DO)
        {
            var NgayCN = DateTime.Now;
            try
            {
                db_context.NhanVien_updateTTLV(_DO.ID, null, _DO.IDTinhTrangLV);

                TempData["msgSuccess"] = "<script>alert('Cập nhập thành công');</script>";
            }
            catch (Exception e)
            {

                TempData["msgSuccess"] = "<script>alert('Cập nhập thất bại " + e.Message + " ');</script>";
            }

            return RedirectToAction("Index", "ApproveTH");
        }
    }
}