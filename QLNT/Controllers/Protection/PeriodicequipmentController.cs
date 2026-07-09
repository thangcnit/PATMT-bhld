using PagedList;
using QLNT.Models;
using QLNT.Models.Protection;
using System;
using System.Collections.Generic;
using System.Data.Entity.Migrations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QLNT.Controllers.Protection
{
    public class PeriodicequipmentController : Controller
    {
        QLNhaThauEntities db_context = new QLNhaThauEntities();
        // GET: Periodicequipment
        public ActionResult Index(int? page, int? IDTB)
        {
            List<TrangBiDK> pb1 = db_context.TrangBiDKs.ToList();
            if (IDTB == null) IDTB = 0;
            ViewBag.TBList = new SelectList(pb1, "IDTBDK", "TenTrangBi", IDTB);

            var res = (from a in db_context.TrangBiDKs
                       select new PeriodicequipmentValidation()
                       {
                           IDTBDK = a.IDTBDK,
                           TenTrangBi = a.TenTrangBi,
                           DonViTinh = a.DonViTinh,
                           TBID = (int?)a.TBID ?? default,
                           GiaTien = (int?)a.GiaTien??default
                       }).ToList();
            if(IDTB != 0)
            {
                res = res.Where(x=>x.IDTBDK == IDTB).ToList();
            }    
            if (page == null) page = 1;
            int pageSize = 10;
            int pageNumber = ((int)(page ?? 1));
            return View(res.ToList().ToPagedList(pageNumber, pageSize));
        }
        public ActionResult Create()
        {
            return PartialView();
        }
        [HttpPost]
        public ActionResult Create(PeriodicequipmentValidation _DO)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    //var data = db_context.TrangBiDK_insert(_DO.TenTrangBi,_DO.DonViTinh, _DO.GiaTien);

                    DateTime now = DateTime.Now;
                    TrangBiDK trangbi = new TrangBiDK()
                    {

                        TenTrangBi = _DO.TenTrangBi,
                        DonViTinh = _DO.DonViTinh,
                        GiaTien = _DO.GiaTien,
                        IDTBDK = 0,
                        ThoiGianKhoiTao = now,
                        ThoiGianCapNhat = now
                    };
                    db_context.TrangBiDKs.Add(trangbi);
                    db_context.SaveChanges();


                    var Check = db_context.TrangBiDKs.Where(x=>x.TenTrangBi == _DO.TenTrangBi).FirstOrDefault();
                    if(Check != null)
                    {
                        var data1 = db_context.LoaiBHLD_insert(Check.IDTBDK, Check.TenTrangBi, Check.DonViTinh);
                    }
                  
                    TempData["msgSuccess"] = "<script>alert('Thêm mới thành công');</script>";

                }
                catch (Exception e)
                {
                    TempData["msgError"] = "<script>alert('Có lỗi khi thêm mới công');</script>";
                }
            }

            return RedirectToAction("Index", "Periodicequipment");
        }
        public ActionResult Delete(int id)
        {
            try
            {
                db_context.TrangBiDK_delete(id);
            }
            catch (Exception e)
            {
                TempData["msgSuccess"] = "<script>alert('Xóa dữ liệu thất bại: " + e.Message + "');</script>";
            }
            return RedirectToAction("Index", "Periodicequipment");
        }
        public ActionResult Edit(int id)
        {
            var res = (from a in db_context.TrangBiDK_SearchByID(id)
                       select new PeriodicequipmentValidation
                       {
                           IDTBDK = a.IDTBDK,
                           TenTrangBi = a.TenTrangBi,
                           DonViTinh = a.DonViTinh,
                           TBID = (int?)a.TBID??default,
                           GiaTien = (int?)a.GiaTien??default
                       }).ToList();

            PeriodicequipmentValidation DO = new PeriodicequipmentValidation();
            if (res.Count > 0)
            {
                foreach (var a in res)
                {
                    DO.IDTBDK = a.IDTBDK;
                    DO.TenTrangBi = a.TenTrangBi;
                    DO.DonViTinh = a.DonViTinh;
                    DO.TBID = (int?)a.TBID ?? default;
                    DO.GiaTien = (int?)a.GiaTien ?? default;
                }
            }
            else
            {
                return HttpNotFound();
            }
            return PartialView(DO);
        }
        [HttpPost]
        public ActionResult Edit(PeriodicequipmentValidation _DO)
        {
            try
            {
                var trangbi = db_context.TrangBiDKs.FirstOrDefault(x => x.IDTBDK == _DO.IDTBDK);
                trangbi.TenTrangBi = _DO.TenTrangBi;
                trangbi.GiaTien = _DO.GiaTien;
                trangbi.DonViTinh = _DO.DonViTinh;
                trangbi.TBID = _DO.TBID;
                trangbi.ThoiGianCapNhat = DateTime.Now;
                db_context.TrangBiDKs.AddOrUpdate(trangbi);
                db_context.SaveChanges();

                //db_context.TrangBiDK_update(_DO.IDTBDK, _DO.TenTrangBi, _DO.DonViTinh,_DO.TBID, _DO.GiaTien);
                db_context.LoaiBHLD_update(_DO.IDTBDK, _DO.TenTrangBi, _DO.DonViTinh);
                TempData["msgSuccess"] = "<script>alert('Cập nhập thành công');</script>";
            }
            catch (Exception e)
            {
                TempData["msgSuccess"] = "<script>alert('Cập nhập thất bại');</script>";
            }

            return RedirectToAction("Index", "Periodicequipment");
        }
    }
}