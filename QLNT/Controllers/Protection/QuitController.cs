using PagedList;
using QLNT.Models;
using QLNT.Models.Protection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QLNT.Controllers.Protection
{
    public class QuitController : Controller
    {
        QLNhaThauEntities db_context = new QLNhaThauEntities();
        // GET: Quit
        public ActionResult Index(int? page, int? ID, int? IDPhongBan)
        {
            List<NhanVien> nv1 = db_context.NhanViens.ToList();
            if (ID == null) ID = 0;
            ViewBag.NVList = new SelectList(nv1, "ID", "MaNV", ID);


            List<PhongBan> pb1 = db_context.PhongBans.ToList();
            if (IDPhongBan == null) IDPhongBan = 0;
            ViewBag.PBList = new SelectList(pb1, "IDPhongBan", "TenPhongBan", IDPhongBan);

            var res = (from a in db_context.NhanViens
                      join pb in db_context.PhongBans on a.IDPhongBan equals pb.IDPhongBan
                      join lv in db_context.TinhTrangLVs on a.IDTinhTrangLV equals lv.ID
                      join vt in db_context.Vitris on a.IDViTri equals vt.IDViTri
                       select new QuitValidation()
                       {
                           ID = a.ID,
                           MaNV = a.MaNV,
                           HoTen = a.HoTen,
                           HoTenKhongDau = a.HoTenKhongDau,
                           NgayCapNhat = (DateTime?)a.NgayCapNhat??DateTime.Now,
                           DiaChi = a.DiaChi,
                           DienThoai = a.DienThoai,
                           NgayVaoLam = (DateTime)a.NgayVaoLam,
                           IDPhongBan = (int)a.IDPhongBan,
                           TenPB = pb.TenPhongBan,
                           IDTinhTrangLV =(int)a.IDTinhTrangLV,
                           TenTTLV = lv.TinhTrangLV1,
                           IDViTri = (int)a.IDViTri,
                           TenViTri = vt.TenViTri,
                           CMND = a.CMND
                       });
            if (ID != 0)
                res = res.Where(x => x.ID == ID);

            if (IDPhongBan != 0)
                res = res.Where(x => x.IDPhongBan == IDPhongBan);

            if (page == null) page = 1;
            int pageSize = 50;
            int pageNumber = ((int)(page ?? 1));
            return View(res.ToList().ToPagedList(pageNumber, pageSize));
        }
        public ActionResult Edit(int id)
        {
            var res = (from a in db_context.NhanVien_SearchByID(id)
                       select new QuitValidation
                       {
                           ID = a.ID,
                           MaNV = a.MaNV,
                           HoTen = a.HoTen,
                           HoTenKhongDau = a.HoTenKhongDau,
                           NgayCapNhat = (DateTime?)a.NgayCapNhat ?? DateTime.Now,
                           DiaChi = a.DiaChi,
                           DienThoai = a.DienThoai,
                           NgayVaoLam = (DateTime)a.NgayVaoLam,
                           IDPhongBan = (int)a.IDPhongBan,
                           IDTinhTrangLV = (int)a.IDTinhTrangLV,
                           IDViTri = (int)a.IDViTri,
                           CMND = a.CMND
                       }).ToList();
            QuitValidation DO = new QuitValidation();

            if (res.Count > 0)
            {
                foreach (var a in res)
                {
                    DO.ID = a.ID;
                    DO.MaNV = a.MaNV;
                    DO.HoTen = a.HoTen;
                    DO.HoTenKhongDau = a.HoTenKhongDau;
                    DO.NgayCapNhat =(DateTime?)a.NgayCapNhat??DateTime.Now;
                    DO.DiaChi = a.DiaChi;
                    DO.DienThoai = a.DienThoai;
                    DO.NgayVaoLam = (DateTime)a.NgayVaoLam;
                    DO.IDPhongBan =(int)a.IDPhongBan;
                    DO.IDTinhTrangLV = (int)a.IDTinhTrangLV;
                    DO.IDViTri = (int)a.IDViTri;
                    DO.CMND = a.CMND;
                }
                List<NhanVien> nv = db_context.NhanViens.ToList();
                ViewBag.NVList = new SelectList(nv, "ID", "HoTen", DO.ID);

                List<TinhTrangLV> lv = db_context.TinhTrangLVs.ToList();
                ViewBag.LVList = new SelectList(lv, "ID", "TinhTrangLV1", DO.IDTinhTrangLV);
            }
            else
            {
                return HttpNotFound();
            }
            return PartialView(DO);
        }
        [HttpPost]
        public ActionResult Edit(QuitValidation _DO)
        {
            var NgayCapNhat = DateTime.Now;
            try
            {
                db_context.NhanVien_updateTTLV(_DO.ID, NgayCapNhat , _DO.IDTinhTrangLV);

                TempData["msgSuccess"] = "<script>alert('Cập nhập thành công');</script>";
            }
            catch (Exception e)
            {

                TempData["msgSuccess"] = "<script>alert('Cập nhập thất bại " + e.Message + " ');</script>";
            }

            return RedirectToAction("Index", "Quit");
        }
    }
}