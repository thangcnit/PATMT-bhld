using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Wordprocessing;
using PagedList;
using QLNT.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QLNT.Controllers.Protection
{
    public class Detail_ShowConsumController : Controller
    {
        QLNhaThauEntities db_context = new QLNhaThauEntities();
        // GET: Detail_ShowConsum
        public ActionResult Index(int? page, int? id)
        {
            var res = (from a in db_context.ThoiHanBHLĐ_T_CT.Where(x => x.THTID == id)
                       join th in db_context.ThoiHanBHLĐ_T on a.THTID equals th.IDTHT
                       join bh in db_context.TrangBiDKs on a.BHLDID equals bh.IDTBDK
                       select new ConsumptionperiodDetaiValidation()
                       {
                           IDTHT_CT = a.IDTHT_CT,
                           THTID = (int)th.IDTHT,
                           PheDuyetID = (int)th.PheDuyetID,
                           BHLDID = (int)a.BHLDID,
                           TenBHLD = bh.TenTrangBi,
                           ThoiHan = (int)a.ThoiHan,
                           ThoiHanNT = (DateTime?)a.ThoiHanNT ?? default,
                           ThoiHanNTT = (DateTime?)a.ThoiHanNTT ?? default,
                           SoLuong = (int)a.SoLuong,
                           SizeID = (int?)a.SizeID?? default,
                           GhiChu = a.GhiChu,
                           
                       });
            if (page == null) page = 1;
            int pageSize = 20;
            int pageNumber = ((int)(page ?? 1));
            return View(res.ToList().ToPagedList(pageNumber, pageSize));
        }
        public ActionResult Delete(int? id)
        {
            var idbhldx = db_context.ThoiHanBHLĐ_T_CT.Where(x => x.IDTHT_CT == id).Select(g => g.THTID).FirstOrDefault();
            var check_ = db_context.ThoiHanBHLĐ_T.Where(x => x.IDTHT == idbhldx).FirstOrDefault();
            try
            {
                db_context.ThoiHanBHLĐ_T_CT_delete(id);
                TempData["msgSuccess"] = "<script>alert('Xóa thành công');</script>";
            }
            catch (Exception e)
            {
                TempData["msgSuccess"] = "<script>alert('Xóa dữ liệu thất bại: " + e.Message + "');</script>";
            }
            return RedirectToAction("Index", "Detail_ShowConsum", new { id = idbhldx });
        }
        public ActionResult Edit(int? id)
        {
            var res = (from a in db_context.ThoiHanBHLĐ_T_CT.Where(x => x.IDTHT_CT == id)
                       select new ConsumptionperiodDetaiValidation()
                       {
                           IDTHT_CT = a.IDTHT_CT,
                           THTID = (int)a.THTID,
                           BHLDID = (int)a.BHLDID,
                           ThoiHan = (int)a.ThoiHan,
                           ThoiHanNT = (DateTime?)a.ThoiHanNT ?? default,
                           ThoiHanNTT = (DateTime?)a.ThoiHanNTT ?? default,
                           SoLuong = (int)a.SoLuong,
                           SizeID = (int?)a.SizeID ?? default,
                           GhiChu = a.GhiChu
                       }).ToList();
            ConsumptionperiodDetaiValidation DO = new ConsumptionperiodDetaiValidation();

            if (res.Count > 0)
            {
                foreach (var a in res)
                {
                    DO.IDTHT_CT = a.IDTHT_CT;
                    DO.THTID = (int)a.THTID;
                    DO.BHLDID = (int)a.BHLDID;
                    DO.ThoiHan = (int)a.ThoiHan;
                    DO.ThoiHanNT = (DateTime?)a.ThoiHanNT ?? default;
                    DO.ThoiHanNTT = (DateTime?)a.ThoiHanNTT ?? default;
                    DO.SoLuong = (int)a.SoLuong;
                    DO.SizeID = (int?)a.SizeID ?? default;
                    DO.GhiChu = a.GhiChu;

                }
                db_context.Configuration.ProxyCreationEnabled = false;
                List<TrangBiDK> bh = db_context.TrangBiDKs.ToList();
                ViewBag.IDTBDK = new SelectList(bh, "IDTBDK", "TenTrangBi", DO.BHLDID);

                List<Size> s = db_context.Sizes.ToList();
                ViewBag.IDSize = new SelectList(s, "IDSize", "TenSize", DO.SizeID);

                List<TinhTrangSD> sd = db_context.TinhTrangSDs.ToList();
                ViewBag.IDSD = new SelectList(sd, "IDSD", "Tentinhtrang", DO.IDSD);

                ViewBag.THNT = DO.ThoiHanNT.ToString("yyyy-MM-dd");
                ViewBag.THNTT = DO.ThoiHanNTT.ToString("yyyy-MM-dd");
            }
            else
            {
                return HttpNotFound();
            }
            return PartialView(DO);
        }
        [HttpPost]
        public ActionResult Edit(ConsumptionperiodDetaiValidation _DO)
        {
           
            try
            {
                if(_DO.ThoiHanNT == DateTime.Parse("0001/01/01"))
                {
                   
                    db_context.ThoiHanBHLĐ_T_CT_update(_DO.IDTHT_CT, _DO.THTID, _DO.BHLDID, _DO.ThoiHan, null, null, _DO.SoLuong, _DO.SizeID, _DO.GhiChu);
                }    
                else
                {
                    DateTime ThoiHanNTT = _DO.ThoiHanNTT;
                    DateTime NgayNV = ThoiHanNTT.AddMonths(-(_DO.ThoiHan));

                    db_context.ThoiHanBHLĐ_T_CT_update(_DO.IDTHT_CT, _DO.THTID, _DO.BHLDID, _DO.ThoiHan, NgayNV, ThoiHanNTT, _DO.SoLuong, _DO.SizeID, _DO.GhiChu);
                }    
              

                TempData["msgSuccess"] = "<script>alert('Cập nhập thành công');</script>";
            }
            catch (Exception e)
            {
                TempData["msgSuccess"] = "<script>alert('Cập nhập thất bại " + e.Message + " ');</script>";
            }

            return RedirectToAction("Index", "Detail_ShowConsum", new { id = _DO.THTID});
        }

        public ActionResult Create()
        {
            List<TrangBiDK> bh = db_context.TrangBiDKs.ToList();
            ViewBag.TBList = new SelectList(bh, "IDTBDK", "TenTrangBi");

            return PartialView();
        }
        [HttpPost]
        public ActionResult Create(ConsumptionperiodDetaiValidation _DO, int id)
        {
            var IDTHT_CT = id;
            try
            {
                if (_DO.ThoiHanNTT == DateTime.Parse("0001/01/01"))
                {
                    db_context.ThoiHanBHLĐ_T_CT_insert(IDTHT_CT, _DO.BHLDID, _DO.ThoiHan, null, null, _DO.SoLuong, null, _DO.GhiChu);
                    TempData["msgSuccess"] = "<script>alert('Thêm mới thành công');</script>";
                }
                else
                {
                    DateTime ThoiHanNT = _DO.ThoiHanNT;
                    DateTime ThoiHanNTT = ThoiHanNT.AddMonths(_DO.ThoiHan);
                    db_context.ThoiHanBHLĐ_T_CT_insert(IDTHT_CT, _DO.BHLDID, _DO.ThoiHan, _DO.ThoiHanNT, ThoiHanNTT, _DO.SoLuong, null, _DO.GhiChu);

                    TempData["msgSuccess"] = "<script>alert('Thêm mới thành công');</script>";
                }
            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Có lỗi khi thêm mới: " + e.Message + "');</script>";
            }
            return RedirectToAction("Index", "Detail_ShowConsum", new { id = id});
        }

    }
}