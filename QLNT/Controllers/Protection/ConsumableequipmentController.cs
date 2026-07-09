using QLNT.Models;
using System.Collections.Generic;
using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using QLNT.Models.Protection;
using PagedList;

namespace QLNT.Controllers.Protection
{
    public class ConsumableequipmentController : Controller
    {
        QLNhaThauEntities db_context = new QLNhaThauEntities();
        // GET: Consumableequipment
        public ActionResult Index(int? page)
        {
            var res = (from a in db_context.TrangBiTHs
                       select new ConsumableequipmentValidation()
                       {
                           IDTBTH = a.IDTBTH,
                           TenTrangBi = a.TenTrangBi,
                           DonViTinh = a.DonViTinh
                       }).ToList();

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
        public ActionResult Create(ConsumableequipmentValidation _DO)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var data = db_context.TrangBiTH_insert(_DO.TenTrangBi,_DO.DonViTinh);
                    TempData["msgSuccess"] = "<script>alert('Thêm mới thành công');</script>";

                }
                catch (Exception e)
                {
                    TempData["msgError"] = "<script>alert('Có lỗi khi thêm mới công');</script>";
                }
            }

            return RedirectToAction("Index", "Consumableequipment");
        }
        public ActionResult Delete(int id)
        {
            try
            {
                db_context.TrangBiTH_delete(id);
            }
            catch (Exception e)
            {
                TempData["msgSuccess"] = "<script>alert('Xóa dữ liệu thất bại: " + e.Message + "');</script>";
            }
            return RedirectToAction("Index", "Consumableequipment");
        }
        public ActionResult Edit(int id)
        {
            var res = (from a in db_context.TrangBiTH_SearchByID(id)
                       select new ConsumableequipmentValidation
                       {
                           IDTBTH = a.IDTBTH,
                           TenTrangBi = a.TenTrangBi,
                           DonViTinh = a.DonViTinh
                       }).ToList();

            ConsumableequipmentValidation DO = new ConsumableequipmentValidation();
            if (res.Count > 0)
            {
                foreach (var a in res)
                {
                    DO.IDTBTH = a.IDTBTH;
                    DO.TenTrangBi = a.TenTrangBi;
                    DO.DonViTinh = a.DonViTinh;
                }
            }
            else
            {
                return HttpNotFound();
            }
            return PartialView(DO);
        }
        [HttpPost]
        public ActionResult Edit(ConsumableequipmentValidation _DO)
        {
            try
            {
                db_context.TrangBiTH_update(_DO.IDTBTH, _DO.TenTrangBi,_DO.DonViTinh);
                TempData["msgSuccess"] = "<script>alert('Cập nhập thành công');</script>";
            }
            catch (Exception e)
            {
                TempData["msgSuccess"] = "<script>alert('Cập nhập thất bại');</script>";
            }

            return RedirectToAction("Index", "Consumableequipment");
        }
    }
}