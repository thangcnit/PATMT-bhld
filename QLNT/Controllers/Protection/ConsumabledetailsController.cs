using PagedList;
using QLNT.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QLNHATHAU.Controllers
{
    public class ConsumabledetailsController : Controller
    {
        QLNhaThauEntities db_context = new QLNhaThauEntities();
        // GET: Consumabledetails
        public ActionResult Index(int? page, int? id)
        {

            var res = (from a in db_context.BHLDTHs.Where(x => x.DBTHID == id)
                       join db in db_context.DinhBienTHs on a.DBTHID equals db.IDDBTH
                       join dk in db_context.TrangBiDKs on a.BHLDID equals dk.IDTBDK
                       select new ConsumabledetailsValidation()
                       {
                           IDBHLDTH = a.IDBHLDTH,
                           DBTHID = (int)a.DBTHID,
                           BHLDID = (int)a.BHLDID,
                           TenBHLD = dk.TenTrangBi,
                           Soluong = (int)a.Soluong,
                           TinhTrangID=(int?)db.PheDuyetID?? default
                       });

            if (page == null) page = 1;
            int pageSize = 20;
            int pageNumber = ((int)(page ?? 1));
            return View(res.ToList().ToPagedList(pageNumber, pageSize));
        }
        public ActionResult Delete(int? id)
        {
            var idbhldx = db_context.BHLDTHs.Where(x => x.IDBHLDTH == id).Select(g => g.DBTHID).FirstOrDefault();
            try
            {
                db_context.BHLDTH_delete(id);
            }
            catch (Exception e)
            {
                TempData["msgSuccess"] = "<script>alert('Xóa dữ liệu thất bại: " + e.Message + "');</script>";
            }
            return RedirectToAction("Index", "Consumabledetails", new { id = idbhldx });
        }
        public ActionResult Edit(int? id)
        {
            var res = (from a in db_context.BHLDTH_searchByID(id)
                       select new ConsumabledetailsValidation
                       {
                           IDBHLDTH = a.IDBHLDTH,
                           DBTHID = (int)a.DBTHID,
                           BHLDID = (int)a.BHLDID,
                           Soluong = (int)a.Soluong

                       }).ToList();
            ConsumabledetailsValidation DO = new ConsumabledetailsValidation();

            if (res.Count > 0)
            {
                foreach (var a in res)
                {
                    DO.IDBHLDTH = a.IDBHLDTH;
                    DO.DBTHID = (int)a.DBTHID;
                    DO.BHLDID = (int)a.BHLDID;
                    DO.Soluong = (int)a.Soluong;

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
        public ActionResult Edit(ConsumabledetailsValidation _DO, int? id)
        {
            var idbhldxedit = db_context.BHLDTHs.Where(x => x.IDBHLDTH == id).Select(g => g.DBTHID).FirstOrDefault();
            var dk = db_context.DinhBienTHs.Where(x => x.IDDBTH == idbhldxedit).FirstOrDefault();
            var th = db_context.ThoiHanBHLDDKs.Where(x => x.NhanSuID == dk.NhanSuID).FirstOrDefault();
            var cttb = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == th.IDTHDK && x.BHLDID == _DO.BHLDID).FirstOrDefault();
            try
            {
                var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).SingleOrDefault();

                var pbt = db_context.PhongBans.Where(x => x.IDPhongBan == nd.NhanVien.IDPhongBan).SingleOrDefault();
                if (nd.IDQuyen == 3 || nd.IDQuyen == 9)
                {
                    if(cttb != null)
                    {
                        if (cttb.BHLDID == _DO.BHLDID && cttb.SoLuong == _DO.Soluong)
                        {
                            db_context.BHLDTH_update(_DO.IDBHLDTH, _DO.BHLDID, _DO.Soluong);

                            TempData["msgSuccess"] = "<script>alert('Cập nhập thành công');</script>";
                        }
                        else if (cttb.BHLDID == _DO.BHLDID && cttb.SoLuong != _DO.Soluong)
                        {
                            TempData["msgSuccess"] = "<script>alert('Cập nhập sai định biên');</script>";
                        }
                        else if (cttb.BHLDID != _DO.BHLDID && cttb.SoLuong != _DO.Soluong)
                        {
                            TempData["msgSuccess"] = "<script>alert('Trang bị không đúng trong định biên');</script>";
                        }
                    }    

                }
                else
                {
                    db_context.BHLDTH_update(_DO.IDBHLDTH, _DO.BHLDID, _DO.Soluong);

                    TempData["msgSuccess"] = "<script>alert('Cập nhập thành công');</script>";
                }

            }
            catch (Exception e)
            {
                TempData["msgSuccess"] = "<script>alert('Cập nhập thất bại " + e.Message + " ');</script>";
            }

            return RedirectToAction("Index", "Consumabledetails", new { id = idbhldxedit });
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
        public ActionResult Create(ConsumabledetailsValidation _DO, int? id)
        {

            var DBDKID = id;

            try
            {
                db_context.BHLDTH_insert(DBDKID, _DO.BHLDID, _DO.Soluong);
                TempData["msgSuccess"] = "<script>alert('Thêm mới thành công');</script>";

            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Có lỗi khi thêm mới: " + e.Message + "');</script>";
            }

            return RedirectToAction("Index", "Consumabledetails", new { id = id });
        }
    }
}