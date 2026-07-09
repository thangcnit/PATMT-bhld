using DocumentFormat.OpenXml.Wordprocessing;
using PagedList;
using QLNT.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QLNT.Controllers
{
    public class ConsumptionperiodDetaiController : Controller
    {
        QLNhaThauEntities db_context = new QLNhaThauEntities();
        // GET: ConsumptionperiodDetai
        public ActionResult Index(int? page, int? id, DateTime? begind, DateTime? endd)
        {
            if (!begind.HasValue || !endd.HasValue)
            {
                return View();
            }

            int pageSize = 10;
            int pageNumber = page ?? 1;

            DateTime start = begind.Value;
            DateTime end = endd.Value;

            // Base query
            var query = db_context.ThoiHanBHLĐ_T_CT
                .Where(x => x.THTID == id);

            // Điều kiện lọc
            if (start == DateTime.MinValue)
            {
                query = query.Where(x => x.ThoiHanNTT == null || x.ThoiHanNTT == DateTime.MinValue);
            }
            else
            {
                query = query.Where(x => x.ThoiHanNTT.HasValue
                                      && x.ThoiHanNTT.Value >= start
                                      && x.ThoiHanNTT.Value <= end);
            }

            // Join + select
            var res = from a in query
                      join bh in db_context.TrangBiDKs
                      on a.BHLDID equals bh.IDTBDK
                      select new ConsumptionperiodDetaiValidation()
                      {
                          IDTHT_CT = a.IDTHT_CT,
                          THTID = a.THTID ?? 0,
                          BHLDID = a.BHLDID ?? 0,
                          TenBHLD = bh.TenTrangBi,
                          ThoiHan = a.ThoiHan ?? 0,
                          ThoiHanNT = a.ThoiHanNT ?? DateTime.MinValue,
                          ThoiHanNTT = a.ThoiHanNTT ?? DateTime.MinValue,
                          SoLuong = a.SoLuong ?? 0,
                          GhiChu = a.GhiChu,
                          Begind = begind,
                          Endd = endd
                      };

            return View(res.ToList().ToPagedList(pageNumber, pageSize));
        }
        //public ActionResult Create(int? id)
        //{
        //    List<TrangBiTH> bh = db_context.TrangBiTHs.ToList();
        //    ViewBag.BHLDList = new SelectList(bh, "IDTBTH", "TenTrangBi");

        //    return PartialView();
        //}
        //[HttpPost]
        //public ActionResult Create(ConsumptionperiodDetaiValidation _DO, int id)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        var THTHID = id;
        //        DateTime NgayNV = _DO.NgayNV;
        //        DateTime ThoiHanNTT = NgayNV.AddMonths(_DO.ThoiHan);
        //        try
        //        {

        //            db_context.ThoiHanBHLDTHCT_insert(THTHID, _DO.BHLDID, _DO.ThoiHan, _DO.NgayNV, ThoiHanNTT,_DO.SoLuong,1,_DO.GhiChu);

        //            TempData["msgSuccess"] = "<script>alert('Thêm mới thành công');</script>";
        //        }
        //        catch (Exception e)
        //        {
        //            TempData["msgError"] = "<script>alert('Có lỗi khi thêm mới: " + e.Message + "');</script>";
        //        }
        //    }
        //    return RedirectToAction("Index", "ConsumptionperiodDetai", new { id = id });
        //}
        //public ActionResult Delete(int? id)
        //{
        //    var idbhldx = db_context.ThoiHanBHLDTHCTs.Where(x => x.IDTHTHCT == id).Select(g => g.THTHID).FirstOrDefault();
        //    try
        //    {
        //        db_context.ThoiHanBHLDTHCT_delete(id);
        //    }
        //    catch (Exception e)
        //    {
        //        TempData["msgSuccess"] = "<script>alert('Xóa dữ liệu thất bại: " + e.Message + "');</script>";
        //    }
        //    return RedirectToAction("Index", "ConsumptionperiodDetai", new { id = idbhldx });
        //}
        //public ActionResult Edit(int? id)
        //{
        //    var res = (from a in db_context.ThoiHanBHLDTHCTs.Where(x=>x.IDTHTHCT == id)
        //               select new ConsumptionperiodDetaiValidation
        //               {
        //                   IDTHTHCT = a.IDTHTHCT,
        //                   THTHID = (int)a.THTHID,
        //                   BHLDID = (int)a.BHLDID,
        //                   ThoiHan = (int)a.ThoiHan,
        //                   NgayNV = (DateTime?)a.NgayNV ?? default,
        //                   ThoiHanNTT = (DateTime?)a.ThoiHanNTT ?? default,
        //                   SoLuong =(int)a.SoLuong,
        //                   IDSD = (int?)a.IDSD ?? default,
        //                   GhiChu = a.GhiChu

        //               }).ToList();
        //    ConsumptionperiodDetaiValidation DO = new ConsumptionperiodDetaiValidation();

        //    if (res.Count > 0)
        //    {
        //        foreach (var a in res)
        //        {
        //            DO.IDTHTHCT = a.IDTHTHCT;
        //            DO.THTHID = (int)a.THTHID;
        //            DO.BHLDID = (int)a.BHLDID;
        //            DO.ThoiHan = (int)a.ThoiHan;
        //            DO.NgayNV = (DateTime?)a.NgayNV ?? default;
        //            DO.ThoiHanNTT = (DateTime?)a.ThoiHanNTT ?? default;
        //            DO.SoLuong = (int)a.SoLuong;
        //            DO.IDSD = (int?)a.IDSD ?? default;
        //            DO.GhiChu = a.GhiChu;
        //        }
        //        List<TrangBiTH> bh = db_context.TrangBiTHs.ToList();
        //        ViewBag.BHLDList = new SelectList(bh, "IDTBTH", "TenTrangBi");

        //        List<TinhTrangSD> sd = db_context.TinhTrangSDs.ToList();
        //        ViewBag.IDSD = new SelectList(sd, "IDSD", "Tentinhtrang", DO.IDSD);
        //        ViewBag.NNV = DO.NgayNV.ToString("yyyy-MM-dd");
        //    }
        //    else
        //    {
        //        return HttpNotFound();
        //    }
        //    return PartialView(DO);
        //}
        //[HttpPost]
        //public ActionResult Edit(ConsumptionperiodDetaiValidation _DO, int id)
        //{
        //    var idbhldxedit = db_context.ThoiHanBHLDTHCTs.Where(x => x.IDTHTHCT == id).Select(g => g.THTHID).FirstOrDefault();
        //    DateTime NgayNV = _DO.NgayNV;
        //    DateTime ThoiHanNTT = NgayNV.AddMonths(_DO.ThoiHan);
        //    try
        //    {

        //        db_context.ThoiHanBHLDTHCT_update(_DO.IDTHTHCT, _DO.BHLDID, _DO.ThoiHan, _DO.NgayNV,ThoiHanNTT,_DO.SoLuong,_DO.IDSD,_DO.GhiChu);

        //        TempData["msgSuccess"] = "<script>alert('Cập nhập thành công');</script>";
        //    }
        //    catch (Exception e)
        //    {
        //        TempData["msgSuccess"] = "<script>alert('Cập nhập thất bại " + e.Message + " ');</script>";
        //    }

        //    return RedirectToAction("Index", "ConsumptionperiodDetai", new { id = idbhldxedit });
        //}
    }
}