using PagedList;
using QLNT.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QLNT.Controllers.Protection
{
    public class AddnewstaffDetailsController : Controller
    {
        QLNhaThauEntities db_context = new QLNhaThauEntities();
        // GET: AddnewstaffDetails
        public ActionResult Index(int? page, int? id)
        {

            var res = (from a in db_context.BHLDBS.Where(x => x.BSID == id)
                       join db in db_context.DinhBienBS on a.BSID equals db.IDBS
                       join s in db_context.Sizes on a.Size equals s.IDSize into ulist1
                       from s in ulist1.DefaultIfEmpty()
                       join dk in db_context.TrangBiDKs on a.BHLDID equals dk.IDTBDK
                       select new AddnewstaffDetailsValidation()
                       {
                           IDBHLDBS = a.IDBHLDBS,
                           BSID = (int)a.BSID,
                           BHLDID = (int)a.BHLDID,
                           TenBHLD = dk.TenTrangBi,
                           Soluong = (int)a.Soluong,
                           Size = (int)a.Size,
                           TenSize = s.TenSize
                       });
            if (page == null) page = 1;
            int pageSize = 10;
            int pageNumber = ((int)(page ?? 1));
            return View(res.ToList().ToPagedList(pageNumber, pageSize));
        }
        public ActionResult Create(int? id)
        {
            List<TrangBiDK> dk = db_context.TrangBiDKs.ToList();
            ViewBag.BHLDList = new SelectList(dk, "IDTBDK", "TenTrangBi");

            List<Size> s = db_context.Sizes.ToList();
            ViewBag.SList = new SelectList(s, "IDSize", "TenSize");

            return PartialView();
        }
        [HttpPost]
        public ActionResult Create(AddnewstaffDetailsValidation _DO, int id)
        {

            var BSID = id;
            try
            {

                db_context.BHLDBS_insert(BSID, _DO.BHLDID, _DO.Soluong, _DO.Size);

                TempData["msgSuccess"] = "<script>alert('Thêm mới thành công');</script>";
            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Có lỗi khi thêm mới: " + e.Message + "');</script>";
            }

            return RedirectToAction("Index", "AddnewstaffDetails", new { id = id });
        }
        public ActionResult Delete(int? id)
        {
            var idbhldbs = db_context.BHLDBS.Where(x => x.IDBHLDBS == id).Select(g => g.BSID).FirstOrDefault();
            try
            {
                db_context.BHLDBS_delete(id);
            }
            catch (Exception e)
            {
                TempData["msgSuccess"] = "<script>alert('Xóa dữ liệu thất bại: " + e.Message + "');</script>";
            }
            return RedirectToAction("Index", "AddnewstaffDetails", new { id = idbhldbs });
        }
        public ActionResult Edit(int? id)
        {
            var res = (from a in db_context.BHLDBS_searchByID(id)
                       select new AddnewstaffDetailsValidation
                       {
                           IDBHLDBS = a.IDBHLDBS,
                           BSID = (int)a.BSID,
                           BHLDID = (int)a.BHLDID,
                           Soluong = (int)a.Soluong,
                           Size = (int)a.Size

                       }).ToList();
            AddnewstaffDetailsValidation DO = new AddnewstaffDetailsValidation();

            if (res.Count > 0)
            {
                foreach (var a in res)
                {
                    DO.IDBHLDBS = a.IDBHLDBS;
                    DO.BSID = (int)a.BSID;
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
        public ActionResult Edit(AddnewstaffDetailsValidation _DO, int id)
        {
            var idbhldedit = db_context.BHLDBS.Where(x => x.IDBHLDBS == id).Select(g => g.BSID).FirstOrDefault();
            try
            {
                var ID = db_context.BHLDBS.Where(x => x.IDBHLDBS == _DO.IDBHLDBS).FirstOrDefault();
                if(_DO.BHLDID == 0)
                {
                    db_context.BHLDBS_update(_DO.IDBHLDBS, ID.BHLDID, ID.Soluong, _DO.Size);
                }    
               else
                {
                    db_context.BHLDBS_update(_DO.IDBHLDBS, _DO.BHLDID, _DO.Soluong, _DO.Size);
                }    

                TempData["msgSuccess"] = "<script>alert('Cập nhập thành công');</script>";
            }
            catch (Exception e)
            {
                TempData["msgSuccess"] = "<script>alert('Cập nhập thất bại " + e.Message + " ');</script>";
            }

            return RedirectToAction("Index", "AddnewstaffDetails", new { id = idbhldedit });
        }
    }
}