using PagedList;
using QLNT.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QLNT.Controllers.Protection
{
    public class AfterSigningController : Controller
    {
        QLNhaThauEntities db_context = new QLNhaThauEntities();
        // GET: AfterSigning
        public ActionResult Index(int? page, DateTime? begind, DateTime? endd, int? IDPhongBan)
        {
            List<PhongBan> pb1 = db_context.PhongBans.ToList();
            if (IDPhongBan == null) IDPhongBan = 0;
            ViewBag.PBList = new SelectList(pb1, "IDPhongBan", "TenPhongBan", IDPhongBan);


            DateTime Now = DateTime.Now;
            DateTime startDay = new DateTime(Now.Year, Now.Month, 1);
            DateTime endDay = startDay.AddMonths(1).AddDays(-1);

            var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).SingleOrDefault();
            var pbt = db_context.PhongBans.Where(x => x.IDPhongBan == nd.NhanVien.IDPhongBan).SingleOrDefault();

            var res = (from a in db_context.DinhBienTKs
                       join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                       join ns in db_context.NhanViens on a.NhanSuID equals ns.ID
                       join vt in db_context.ViTriTheoDinhBiens on a.VTLVID equals vt.IDVT into ulist4
                       from vt in ulist4.DefaultIfEmpty()
                       join to in db_context.ToTheoDinhBiens on a.ToID equals to.IDT into ulist2
                       from to in ulist2.DefaultIfEmpty()
                       join tt in db_context.TinhTrangNBHLDs on a.TinhTrangNĐ equals tt.IDNBHLD
                       select new Demarcation_WarehouseValidation()
                       {
                           IDDSTK = a.IDDSTK,
                           NhanSuID = (int)a.NhanSuID,
                           MaNV = ns.MaNV,
                           HoTen = ns.HoTen,
                           PhongBanID = (int)a.PhongBanID,
                           TenPhongBan = pb.TenPhongBan,
                           VTLVID = (int?)a.VTLVID ?? default,
                           TenVTLV = vt.TenViTri ?? default,
                           NgayXuat = (DateTime)a.NgayXuat,
                           TinhTrangID = (int)a.TinhTrangID,
                           TinhTrangNĐ = (int)a.TinhTrangNĐ,
                           TenTT = tt.TenTT,
                           ToID = (int?)a.ToID ?? default,
                           TenTo = to.TenTo ?? default
                       }).ToList();
            if (nd.IDQuyen == 15)
            {
                if (IDPhongBan == 0 && begind == null && endd == null)
                {
                    res = res.Where(x => x.PhongBanID == pbt.IDPhongBan && x.NgayXuat >= startDay && x.NgayXuat <= endDay).ToList();
                }
                else
                {
                    res = res.Where(x => x.PhongBanID == pbt.IDPhongBan && x.NgayXuat >= begind && x.NgayXuat <= endd).ToList();
                }
            }
            else
            {
                if (IDPhongBan == 0 && begind == null && endd == null)
                {
                    res = res.Where(x => x.PhongBanID == pbt.IDPhongBan && x.NgayXuat >= startDay && x.NgayXuat <= endDay).ToList();
                }
                else
                {
                    res = res.Where(x => x.PhongBanID == IDPhongBan && x.NgayXuat >= begind && x.NgayXuat <= endd).ToList();
                }
            }

            if (page == null) page = 1;
            int pageSize = 20;
            int pageNumber = ((int)(page ?? 1));
            return View(res.OrderBy(x => x.NhanSuID).ToList().ToPagedList(pageNumber, pageSize));
        }
        public ActionResult Delete(int id, DateTime? begind, DateTime? endd, int? IDPhongBan, int? page)
        {

            try
            {
                var idtk = db_context.DinhBienTKs.Where(x => x.IDDSTK == id).FirstOrDefault();
                var cttk = db_context.BHLDTKs.Where(x => x.DBTKID == id).ToList();
                foreach (var c in cttk)
                {
                    db_context.BHLDTK_delete(c.IDBHLDTK);
                }
                db_context.DinhBienTK_delete(id);


            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Xóa dữ liệu thất bại: Vui lòng xóa chi tiết trang bị BHLĐ');</script>";
            }
            return RedirectToAction("Index", "AfterSigning", new { page = page, begind = begind, endd = endd, IDPhongBan = IDPhongBan });
        }
        public ActionResult DeleteAll()
        {
            List<PhongBan> pb = db_context.PhongBans.ToList();
            ViewBag.PBList = new SelectList(pb, "IDPhongBan", "TenPhongBan");
            return PartialView();
        }
        [HttpPost]
        public ActionResult DeleteAll(DemarcationValidation _DO, DateTime NgayXuat, int? PhongBanID, int? IDDelete)
        {
            try
            {
                var Delete = db_context.DinhBienTKs.Where(x => x.NgayXuat == NgayXuat && x.PhongBanID == PhongBanID).ToList();

                foreach (var delte in Delete)
                {
                    var CT = db_context.BHLDTKs.Where(x => x.DBTKID == delte.IDDSTK).ToList();
                    foreach (var delte2 in CT)
                    {
                        db_context.BHLDTK_delete(delte2.IDBHLDTK);
                    }
                  
                    db_context.DinhBienTK_delete(delte.IDDSTK);

                }
                TempData["msgError"] = "<script>alert('Xóa thành công');</script>";
            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Có lỗi khi thêm mới: " + e.Message + "');</script>";
            }

            return RedirectToAction("Index", "AfterSigning");
        }
        public ActionResult UPDay()
        {
            List<PhongBan> pb = db_context.PhongBans.ToList();
            ViewBag.PBList = new SelectList(pb, "IDPhongBan", "TenPhongBan");
            return PartialView();
        }
        [HttpPost]
        public ActionResult UPDay(DemarcationValidation _DO, DateTime NgayXuat, int? PhongBanID, DateTime NgayTN)
        {
            try
            {
                var UpDate = db_context.DinhBienTKs.Where(x => x.NgayXuat == NgayXuat && x.PhongBanID == PhongBanID).ToList();

                foreach (var up in UpDate)
                {
                    db_context.DinhBienTK_UpDate(up.IDDSTK, NgayTN);

                }
                TempData["msgError"] = "<script>alert('Cập nhật thành công');</script>";
            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Có lỗi khi thêm mới: " + e.Message + "');</script>";
            }

            return RedirectToAction("Index", "AfterSigning");
        }
    }
}