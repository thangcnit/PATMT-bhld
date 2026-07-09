using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Wordprocessing;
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
    public class AfterSigning_DetailController : Controller
    {
        QLNhaThauEntities db_context = new QLNhaThauEntities();
        // GET: AfterSigning_Detail
        public ActionResult Index(int? page, int? id)
        {
            var res = (from a in db_context.BHLDTKs.Where(x => x.DBTKID == id)
                       join db in db_context.DinhBienTKs on a.DBTKID equals db.IDDSTK
                       join s in db_context.Sizes on a.Size equals s.IDSize into ulist1
                       from s in ulist1.DefaultIfEmpty()
                       join dk in db_context.TrangBiDKs on a.BHLDID equals dk.IDTBDK
                       select new PeriodicdetailsValidation()
                       {
                           IDBHLDTK = a.IDBHLDTK,
                           DBTKID = (int)a.DBTKID,
                           BHLDID = (int)a.BHLDID,
                           TenBHLD = dk.TenTrangBi,
                           Soluong = (int)a.Soluong,
                           Size = (int)a.Size,
                           TenSize = s.TenSize,
                           GhiChu = a.GhiChu
                       });

            if (page == null) page = 1;
            int pageSize = 10;
            int pageNumber = ((int)(page ?? 1));
            return View(res.ToList().ToPagedList(pageNumber, pageSize));
        }
        public ActionResult Delete(int? id, int? iddk)
        {
          
            try
            {
                db_context.BHLDTK_delete(id);
            }
            catch (Exception e)
            {
                TempData["msgSuccess"] = "<script>alert('Xóa dữ liệu thất bại: " + e.Message + "');</script>";
            }
            return RedirectToAction("Index", "AfterSigning_Detail", new { id = iddk });
        }
        public ActionResult Edit(int? id)
        {
            var res = (from a in db_context.BHLDTKs.Where(x=>x.IDBHLDTK == id)
                       select new PeriodicdetailsValidation
                       {
                           IDBHLDTK = a.IDBHLDTK,
                           DBTKID = (int)a.DBTKID,
                           BHLDID = (int)a.BHLDID,
                           Soluong = (int)a.Soluong,
                           Size = (int)a.Size,
                           GhiChu = a.GhiChu

                       }).ToList();
            PeriodicdetailsValidation DO = new PeriodicdetailsValidation();

            if (res.Count > 0)
            {
                foreach (var a in res)
                {
                    DO.IDBHLDTK = a.IDBHLDTK;
                    DO.DBTKID = (int)a.DBTKID;
                    DO.BHLDID = (int)a.BHLDID;
                    DO.Soluong = (int)a.Soluong;
                    DO.Size = (int)a.Size;

                }
                List<TrangBiDK> dk = db_context.TrangBiDKs.ToList();
                ViewBag.BHLDList = new SelectList(dk, "IDTBDK", "TenTrangBi");

                List<Size> s = db_context.Sizes.ToList();
                ViewBag.SList = new SelectList(s, "IDSize", "TenSize");
            }
            else
            {
                return HttpNotFound();
            }
            return PartialView(DO);
        }
        [HttpPost]
        public ActionResult Edit(PeriodicdetailsValidation _DO, int id, int? iddk)
        {
          
            try
            {
                db_context.BHLDTK_update(_DO.IDBHLDTK, _DO.Soluong, _DO.Size);

                TempData["msgSuccess"] = "<script>alert('Cập nhập thành công');</script>";

            }
            catch (Exception e)
            {
                TempData["msgSuccess"] = "<script>alert('Cập nhập thất bại " + e.Message + " ');</script>";
            }

            return RedirectToAction("Index", "AfterSigning_Detail", new { id = iddk });
        }
    }
}