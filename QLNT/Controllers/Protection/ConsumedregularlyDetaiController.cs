using DocumentFormat.OpenXml.Office2010.Excel;
using PagedList;
using QLNT.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QLNT.Controllers
{
    public class ConsumedregularlyDetaiController : Controller
    {
        QLNhaThauEntities db_context = new QLNhaThauEntities();
        // GET: ConsumedregularlyDetai
        public ActionResult Index(int? page, int? id, int? idt)
        {

            var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).SingleOrDefault();
            var pbt = db_context.PhongBans.Where(x => x.IDPhongBan == nd.NhanVien.IDPhongBan).SingleOrDefault();

            var res = (from a in db_context.BHLD_T.Where(x => x.DB_T_ID == id)
                       join s in db_context.Sizes on a.SizeID equals s.IDSize into ulist1
                       from s in ulist1.DefaultIfEmpty()
                       join dk in db_context.TrangBiDKs on a.BHLDID equals dk.IDTBDK
                       join db in db_context.DinhBien_T on a.DB_T_ID equals db.IDDB_T
                       select new ConsumedregularlyDetaiValidation()
                       {
                           IDDBT_CT = a.IDDBT_CT,
                           PheDuyetID = (int?)db.PheDuyetID??default,
                           BHLDID = (int)a.BHLDID,
                           TenBHLD = dk.TenTrangBi,
                           DB_T_ID = (int)a.DB_T_ID,
                           SizeID = (int?)a.SizeID??default,
                           TenSize = s.TenSize??default,
                           SoLuong = (int)a.Soluong,
                           GhiChu = a.GhiChu
                       });
            ViewBag.IDTo = idt;
            if (page == null) page = 1;
            int pageSize = 10;
            int pageNumber = (int)(page ?? 1);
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
        public ActionResult Create(ConsumedregularlyDetaiValidation _DO, int? id)
        {

            var DB_T_ID = id;
            var ID = db_context.DinhBien_T.Where(x=>x.IDDB_T == id).FirstOrDefault();
            try
            {
                db_context.BHLD_T_insert(DB_T_ID,_DO.BHLDID,_DO.SoLuong, null,_DO.GhiChu);

                TempData["msgSuccess"] = "<script>alert('Thêm mới thành công');</script>";

            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Có lỗi khi thêm mới: " + e.Message + "');</script>";
            }

            return RedirectToAction("Index", "ConsumedregularlyDetai", new { id = id, idt = ID.ToID });
        }


        public ActionResult Delete(int? id)
        {
            var idbhldth = db_context.BHLD_T.Where(x => x.IDDBT_CT == id).Select(g => g.DB_T_ID).FirstOrDefault();
            var IDT = db_context.DinhBien_T.Where(x => x.IDDB_T == idbhldth).FirstOrDefault();
            try
            {
                db_context.BHLD_T_delete(id);
            }
            catch (Exception e)
            {
                TempData["msgSuccess"] = "<script>alert('Xóa dữ liệu thất bại: " + e.Message + "');</script>";
            }
            return RedirectToAction("Index", "ConsumedregularlyDetai", new { id = idbhldth, idt = IDT.ToID });
        }
        public ActionResult Edit(int? id)
        {
            var res = (from a in db_context.BHLD_T.Where(x => x.IDDBT_CT == id)
                       join s in db_context.Sizes on a.SizeID equals s.IDSize into ulist1
                       from s in ulist1.DefaultIfEmpty()
                       join dk in db_context.TrangBiDKs on a.BHLDID equals dk.IDTBDK
                       join db in db_context.DinhBien_T on a.DB_T_ID equals db.IDDB_T
                       select new ConsumedregularlyDetaiValidation()
                       {
                           IDDBT_CT = a.IDDBT_CT,
                           BHLDID = (int)a.BHLDID,
                           TenBHLD = dk.TenTrangBi,
                           DB_T_ID = (int)a.DB_T_ID,
                           SizeID = (int?)a.SizeID ?? default,
                           TenSize = s.TenSize ?? default,
                           SoLuong = (int)a.Soluong,
                           GhiChu = a.GhiChu
                       }).ToList();
            ConsumedregularlyDetaiValidation DO = new ConsumedregularlyDetaiValidation();

            if (res.Count > 0)
            {
                foreach (var a in res)
                {
                    DO.IDDBT_CT = a.IDDBT_CT;
                    DO.BHLDID = (int)a.BHLDID;
                    DO.DB_T_ID = (int)a.DB_T_ID;
                    DO.SizeID = (int?)a.SizeID ?? default;
                    DO.SoLuong = (int)a.SoLuong;
                    DO.GhiChu = a.GhiChu;

                }

                db_context.Configuration.ProxyCreationEnabled = false;
                List<Size> s = db_context.Sizes.ToList();
                ViewBag.SList = new SelectList(s, "IDSize", "TenSize");

                List<TrangBiDK> bh = db_context.TrangBiDKs.ToList();
                ViewBag.BHLDList = new SelectList(bh, "IDTBDK", "TenTrangBi");
            }
            else
            {
                return HttpNotFound();
            }
            return PartialView(DO);
        }
        [HttpPost]
        public ActionResult Edit(ConsumedregularlyDetaiValidation _DO, int id)
        {
            var idbhldthedit = db_context.BHLD_T.Where(x => x.IDDBT_CT == id).Select(g => g.DB_T_ID).FirstOrDefault();
            var IDT = db_context.DinhBien_T.Where(x => x.IDDB_T == idbhldthedit).FirstOrDefault();
            try
            {

                db_context.BHLD_T_update(_DO.IDDBT_CT,_DO.BHLDID,_DO.SoLuong,_DO. SizeID,_DO.GhiChu);

                TempData["msgSuccess"] = "<script>alert('Cập nhập thành công');</script>";
            }
            catch (Exception e)
            {
                TempData["msgSuccess"] = "<script>alert('Cập nhập thất bại " + e.Message + " ');</script>";
            }

            return RedirectToAction("Index", "ConsumedregularlyDetai", new { id = idbhldthedit, idt = IDT.ToID });
        }
    }
}