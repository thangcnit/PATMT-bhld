using PagedList;
using QLNT.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QLNT.Controllers.Protection
{
    public class Detail_ShowPeriodController : Controller
    {
        QLNhaThauEntities db_context = new QLNhaThauEntities();
        // GET: Detail_ShowPeriod
        public ActionResult Index(int? page, int? id, int? idnv)
        {

            var res = (from a in db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == id)
                       join dk in db_context.ThoiHanBHLDDKs on a.THDKID equals dk.IDTHDK
                       join bh in db_context.TrangBiDKs on a.BHLDID equals bh.IDTBDK
                       join s in db_context.Sizes on a.Size equals s.IDSize into ulist1
                       from s in ulist1.DefaultIfEmpty()
                       join sd in db_context.TinhTrangSDs on a.IDSD equals sd.IDSD into ulist2
                       from sd in ulist2.DefaultIfEmpty()
                       select new PeriodicalperiodDetaiValidation()
                       {
                           IDTHDDKCT = a.IDTHDDKCT,
                           THDKID = (int)a.THDKID,
                           BHLDID = (int)a.BHLDID,
                           TenBHLD = bh.TenTrangBi,
                           ThoiHan = (int)a.ThoiHan,
                           NgayNV = (DateTime?)a.NgayNV ?? default,
                           ThoiHanNTT = (DateTime?)a.ThoiHanNTT ?? default,
                           SoLuong = (int)a.SoLuong,
                           Size = (int?)a.Size ?? default,
                           TenSize = s.TenSize,
                           IDSD = (int?)a.IDSD??default,
                           Tentinhtrang = sd.Tentinhtrang,
                           GhiChu = a.GhiChu
                       });
            ViewBag.IDNV = idnv;
            if (page == null) page = 1;
            int pageSize = 50;
            int pageNumber = ((int)(page ?? 1));
            return View(res.ToList().ToPagedList(pageNumber, pageSize));
        }
        public JsonResult GetSize(int IDTBDK)
        {
            db_context.Configuration.ProxyCreationEnabled = false;
            var tbdk = db_context.TrangBiDKs.Where(x => x.IDTBDK == IDTBDK).SingleOrDefault();
            List<Size> Size = db_context.Sizes.Where(x => x.TBID == tbdk.TBID).ToList();
            Size h = new Size();
            h.IDSize = 0;
            h.TenSize = "--Chọn Tên Size--";
            h.TBID = tbdk.TBID;
            Size.Add(h);

            return Json(Size.OrderBy(x => x.IDSize).ToList(), JsonRequestBehavior.AllowGet);
        }
        public ActionResult Create()
        {
            db_context.Configuration.ProxyCreationEnabled = false;
            List<TrangBiDK> bh = db_context.TrangBiDKs.ToList();
            ViewBag.IDTBDK = new SelectList(bh, "IDTBDK", "TenTrangBi");

            List<Size> s = db_context.Sizes.ToList();
            ViewBag.IDSize = new SelectList(s, "IDSize", "TenSize");

            return PartialView();
        }
        [HttpPost]
        public ActionResult Create(PeriodicalperiodDetaiValidation _DO, int id, int? IDTBDK, int? IDSize)
        {
            if (ModelState.IsValid)
            {
                var THDKID = id;
                DateTime NgayNV = _DO.NgayNV;
                DateTime ThoiHanNTT = NgayNV.AddMonths(_DO.ThoiHan);
                try
                {

                    db_context.ThoiHanBHLDDKCT_insert(THDKID, IDTBDK, _DO.ThoiHan, _DO.NgayNV, ThoiHanNTT, _DO.SoLuong, IDSize,1, _DO.GhiChu);

                    TempData["msgSuccess"] = "<script>alert('Thêm mới thành công');</script>";
                }
                catch (Exception e)
                {
                    TempData["msgError"] = "<script>alert('Có lỗi khi thêm mới: " + e.Message + "');</script>";
                }
            }
            return RedirectToAction("Index", "Detail_ShowPeriod", new { id = id });
        }
        public ActionResult Delete(int? id)
        {
            var idbhldx = db_context.ThoiHanBHLDDKCTs.Where(x => x.IDTHDDKCT == id).Select(g => g.THDKID).FirstOrDefault();
            var check_ = db_context.ThoiHanBHLDDKs.Where(x => x.IDTHDK == idbhldx).FirstOrDefault();
            try
            {
                db_context.ThoiHanBHLDDKCT_delete(id);
            }
            catch (Exception e)
            {
                TempData["msgSuccess"] = "<script>alert('Xóa dữ liệu thất bại: " + e.Message + "');</script>";
            }
            return RedirectToAction("Index", "Detail_ShowPeriod", new { id = idbhldx, idnv = check_.NhanSuID });
        }
        public JsonResult GetSizeEdit(int IDTBDK, int? IDSize, int? IDTHDDKCT)
        {
            db_context.Configuration.ProxyCreationEnabled = false;
            var tbdk = db_context.TrangBiDKs.Where(x => x.IDTBDK == IDTBDK).SingleOrDefault();
            var ct = db_context.ThoiHanBHLDDKCTs.Where(x => x.IDTHDDKCT == IDTHDDKCT).SingleOrDefault();
            if (ct.Size == IDSize)
            {
                List<Size> Size = db_context.Sizes.Where(x => x.TBID == tbdk.TBID && x.IDSize == ct.Size).ToList();
                return Json(Size.OrderBy(x => x.IDSize).ToList(), JsonRequestBehavior.AllowGet);
            }
            else
            {
                List<Size> Size = db_context.Sizes.Where(x => x.TBID == tbdk.TBID).ToList();
                Size h = new Size();
                h.IDSize = 0;
                h.TenSize = "--Chọn Tên Size--";
                h.TBID = tbdk.TBID;
                Size.Add(h);
                return Json(Size.OrderBy(x => x.IDSize).ToList(), JsonRequestBehavior.AllowGet);
            }

        }
        public ActionResult Edit(int? id)
        {
            var res = (from a in db_context.ThoiHanBHLDDKCTs.Where(x=>x.IDTHDDKCT == id)
                       select new PeriodicalperiodDetaiValidation
                       {
                           IDTHDDKCT = a.IDTHDDKCT,
                           THDKID = (int)a.THDKID,
                           BHLDID = (int)a.BHLDID,
                           ThoiHan = (int)a.ThoiHan,
                           NgayNV = (DateTime?)a.NgayNV ?? default,
                           ThoiHanNTT = (DateTime?)a.ThoiHanNTT ?? default,
                           SoLuong = (int)a.SoLuong,
                           Size = (int?)a.Size ?? default,
                           IDSD = (int?)a.IDSD ?? default,
                           GhiChu = a.GhiChu

                       }).ToList();
            PeriodicalperiodDetaiValidation DO = new PeriodicalperiodDetaiValidation();

            if (res.Count > 0)
            {
                foreach (var a in res)
                {
                    DO.IDTHDDKCT = a.IDTHDDKCT;
                    DO.THDKID = (int)a.THDKID;
                    DO.BHLDID = (int)a.BHLDID;
                    DO.ThoiHan = (int)a.ThoiHan;
                    DO.NgayNV = (DateTime?)a.NgayNV ?? default;
                    DO.ThoiHanNTT = (DateTime?)a.ThoiHanNTT ?? default;
                    DO.SoLuong = (int)a.SoLuong;
                    DO.Size = (int?)a.Size ?? default;
                    DO.IDSD = (int?)a.IDSD ?? default;
                    DO.GhiChu = a.GhiChu;

                }
                db_context.Configuration.ProxyCreationEnabled = false;
                List<TrangBiDK> bh = db_context.TrangBiDKs.ToList();
                ViewBag.IDTBDK = new SelectList(bh, "IDTBDK", "TenTrangBi", DO.BHLDID);

                List<Size> s = db_context.Sizes.ToList();
                ViewBag.IDSize = new SelectList(s, "IDSize", "TenSize", DO.Size);

                List<TinhTrangSD> sd = db_context.TinhTrangSDs.ToList();
                ViewBag.IDSD = new SelectList(sd, "IDSD", "Tentinhtrang", DO.IDSD);

                ViewBag.THNT = DO.NgayNV.ToString("yyyy-MM-dd");
                ViewBag.THNTT = DO.ThoiHanNTT.ToString("yyyy-MM-dd");
            }
            else
            {
                return HttpNotFound();
            }
            return PartialView(DO);
        }
        [HttpPost]
        public ActionResult Edit(PeriodicalperiodDetaiValidation _DO, int id, int? IDTBDK, int? IDSize)
        {
            var idbhldxedit = db_context.ThoiHanBHLDDKCTs.Where(x => x.IDTHDDKCT == id).Select(g => g.THDKID).FirstOrDefault();
            var chek_ = db_context.ThoiHanBHLDDKs.Where(x=>x.IDTHDK == idbhldxedit).FirstOrDefault();
            var IDTHDDKCT = db_context.ThoiHanBHLDDKCTs.Where(x => x.IDTHDDKCT == _DO.IDTHDDKCT).FirstOrDefault();

           
            try
            {
                if(Session["TK"] != null)
                {
                    QLNT.Models.NguoiDung user = ((QLNT.Models.NguoiDung)Session["TK"]);
                    if (user.IDQuyen == 1 || user.IDQuyen == 8 || user.IDQuyen == 16)
                    {
                        if (_DO.ThoiHanNTT == null || _DO.ThoiHanNTT == DateTime.Parse("1/1/0001"))
                        {


                            db_context.ThoiHanBHLDDKCT_update(_DO.IDTHDDKCT, IDTBDK, _DO.ThoiHan, null, null, _DO.SoLuong, IDSize, _DO.IDSD, _DO.GhiChu);
                        }
                        else
                        {
                            DateTime NgayNV = _DO.ThoiHanNTT.AddMonths(-Convert.ToInt32(IDTHDDKCT.ThoiHan));
                            DateTime ThoiHanNTT = NgayNV.AddMonths(_DO.ThoiHan);

                            db_context.ThoiHanBHLDDKCT_update(_DO.IDTHDDKCT, IDTBDK, _DO.ThoiHan, NgayNV, ThoiHanNTT, _DO.SoLuong, IDSize, _DO.IDSD, _DO.GhiChu);
                        }

                    }
                    else
                    {
                        db_context.ThoiHanBHLDDKCT_Size(_DO.IDTHDDKCT, IDSize);
                    }
                }    
                TempData["msgSuccess"] = "<script>alert('Cập nhập thành công');</script>";
            }
            catch (Exception e)
            {
                TempData["msgSuccess"] = "<script>alert('Cập nhập thất bại " + e.Message + " ');</script>";
            }

            return RedirectToAction("Index", "Detail_ShowPeriod", new { id = idbhldxedit, idnv = chek_.NhanSuID});
        }

    }
}