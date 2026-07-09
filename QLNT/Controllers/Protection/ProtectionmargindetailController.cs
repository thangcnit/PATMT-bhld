using PagedList;
using QLNT.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QLNT.Controllers
{
    public class ProtectionmargindetailController : Controller
    {
        QLNhaThauEntities db_context = new QLNhaThauEntities();

        // GET: Protectionmargindetail
        public ActionResult Index(int? page, int? id)
        {

            var res = (from a in db_context.DinhBienBHLDDKCTs.Where(x => x.DBDKID == id)
                       join dk in db_context.TrangBiDKs on a.BHLDID equals dk.IDTBDK
                       join db in db_context.DinhBienBHLDDKs on a.DBDKID equals db.IDDBDK
                       select new ProtectionmargindetailValidation()
                       {
                           IDDBDKCT = a.IDDBDKCT,
                           BHLDID = (int)a.BHLDID,
                           TenBHLD = dk.TenTrangBi,
                           DBDKID = (int)a.DBDKID,
                           DVT = a.DVT,
                           SoLuong = (int)a.SoLuong,
                           ThoiHan = (int)a.ThoiHan,
                           GhiChu = a.GhiChu
                       });

            if (page == null) page = 1;
            int pageSize = 50;
            int pageNumber = (int)(page ?? 1);
            return View(res.ToList().ToPagedList(pageNumber, pageSize));
        }
        public ActionResult Create(int? id)
        {
            List<TrangBiDK> dk = db_context.TrangBiDKs.ToList();
            ViewBag.BHLDList = new SelectList(dk, "IDTBDK", "TenTrangBi");
            List<Size> s = db_context.Sizes.ToList();
            ViewBag.IDSize = new SelectList(s, "IDSize", "TenSize");

            return PartialView();
        }
        [HttpPost]
        public ActionResult Create(ProtectionmargindetailValidation _DO, int? id)
        {
            try
            {

              db_context.DinhBienBHLDDKCT_Insert_BP_NM(_DO.BHLDID, id,_DO.DVT,_DO.SoLuong, _DO.ThoiHan,_DO.GhiChu);

                TempData["msgSuccess"] = "<script>alert('Thêm mới thành công');</script>";
            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Thêm dữ liệu thất bại');</script>";
            }


            return RedirectToAction("Index", "Protectionmargindetail", new { id= id});
        }
        public ActionResult Delete(int? id)
        {
            var idbhldx = db_context.DinhBienBHLDDKCTs.Where(x => x.IDDBDKCT == id).Select(g => g.DBDKID).FirstOrDefault();
            try
            {
                db_context.DinhBienBHLDDKCT_delete(id);
            }
            catch (Exception e)
            {
                TempData["msgSuccess"] = "<script>alert('Xóa dữ liệu thất bại: " + e.Message + "');</script>";
            }
            return RedirectToAction("Index", "Protectionmargindetail", new { id = idbhldx });
        }
        public ActionResult Edit(int? id)
        {
            var res = (from a in db_context.DinhBienBHLDDKCTs.Where(x=>x.IDDBDKCT == id)
                       select new ProtectionmargindetailValidation
                       {
                           IDDBDKCT = a.IDDBDKCT,
                           BHLDID = (int)a.BHLDID,
                           DBDKID = (int)a.DBDKID,
                           DVT = a.DVT,
                           SoLuong = (int)a.SoLuong,
                           ThoiHan = (int)a.ThoiHan,
                           GhiChu = a.GhiChu

                       }).ToList();
            ProtectionmargindetailValidation DO = new ProtectionmargindetailValidation();

            if (res.Count > 0)
            {
                foreach (var a in res)
                {
                    DO.IDDBDKCT = a.IDDBDKCT;
                    DO.BHLDID = (int)a.BHLDID;
                    DO.DBDKID = (int)a.DBDKID;
                    DO.DVT = a.DVT;
                    DO.SoLuong = (int)a.SoLuong;
                    DO.ThoiHan = (int)a.ThoiHan;
                    DO.GhiChu = a.GhiChu;

                }
                List<TrangBiDK> dk = db_context.TrangBiDKs.ToList();
                ViewBag.BHLDList = new SelectList(dk, "IDTBDK", "TenTrangBi");
            }
            else
            {
                return HttpNotFound();
            }
            return PartialView(DO);
        }
        [HttpPost]
        public ActionResult Edit(ProtectionmargindetailValidation _DO, int id)
        {
            var idbhldxedit = db_context.DinhBienBHLDDKCTs.Where(x => x.IDDBDKCT == id).Select(g => g.DBDKID).FirstOrDefault();
            try
            {

                db_context.DinhBienBHLDDKCT_update(_DO.IDDBDKCT, _DO.BHLDID, _DO.DVT, _DO.SoLuong, _DO.ThoiHan, _DO.GhiChu);

                TempData["msgSuccess"] = "<script>alert('Cập nhập thành công');</script>";
            }
            catch (Exception e)
            {
                TempData["msgSuccess"] = "<script>alert('Cập nhập thất bại " + e.Message + " ');</script>";
            }

            return RedirectToAction("Index", "Protectionmargindetail", new { id = idbhldxedit });
        }
    }
}