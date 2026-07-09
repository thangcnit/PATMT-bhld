using PagedList;
using QLNT.Models;
using QLNT.Models.Protection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QLNT.Controllers.Protection
{
    public class AddnewConsumptionDetailsController : Controller
    {
        QLNhaThauEntities db_context = new QLNhaThauEntities();
        // GET: AddnewConsumptionDetails
        public ActionResult Index(int? page, int? id)
        {

            var res = (from a in db_context.BHLDBSTHs.Where(x => x.BSTHID == id)
                       join db in db_context.DinhBienBSTHs on a.BSTHID equals db.IDBSTH
                       join th in db_context.TrangBiTHs on a.BHLDID equals th.IDTBTH
                       select new AddnewConsumptionDetailValidation()
                       {
                           IDBSTHCT = a.IDBSTHCT,
                           BSTHID = (int)a.BSTHID,
                           BHLDID = (int)a.BHLDID,
                           TenBHLD = th.TenTrangBi,
                           Soluong = (int)a.Soluong
                       });

            if (page == null) page = 1;
            int pageSize = 10;
            int pageNumber = ((int)(page ?? 1));
            return View(res.ToList().ToPagedList(pageNumber, pageSize));
        }
        public ActionResult Create(int? id)
        {
            List<TrangBiTH> th = db_context.TrangBiTHs.ToList();
            ViewBag.BHLDList = new SelectList(th, "IDTBTH", "TenTrangBi");

            return PartialView();
        }
        [HttpPost]
        public ActionResult Create(AddnewConsumptionDetailValidation _DO, int id)
        {
            if (ModelState.IsValid)
            {
                var DBTHID = id;
                var dk = db_context.DinhBienBSTHs.Where(x => x.IDBSTH == id).FirstOrDefault();
                var nv = db_context.DinhBienBSTHs.Where(x => x.NhanSuID == dk.NhanSuID).FirstOrDefault();
                var th = db_context.ThoiHanBHLDTHs.Where(x => x.NhanSuID == nv.NhanSuID).SingleOrDefault();
                var thnv = db_context.ThoiHanBHLDTHs.Where(x => x.IDTHTH == th.IDTHTH).SingleOrDefault();
                var cttb = db_context.ThoiHanBHLDTHCTs.Where(x => x.THTHID == thnv.IDTHTH).ToList();
                try
                {
                    var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).SingleOrDefault();

                    var pbt = db_context.PhongBans.Where(x => x.IDPhongBan == nd.NhanVien.IDPhongBan).SingleOrDefault();

                    if (nd.IDQuyen == 3 || nd.IDQuyen == 9)
                    {
                        foreach (var kt in cttb)
                        {
                            if (kt.BHLDID == _DO.BHLDID && kt.SoLuong == _DO.Soluong)
                            {
                                db_context.BHLDBSTH_insertDS(DBTHID, _DO.BHLDID, _DO.Soluong);

                                TempData["msgSuccess"] = "<script>alert('Thêm mới thành công');</script>";
                            }
                            else if (kt.BHLDID == _DO.BHLDID && kt.SoLuong != _DO.Soluong)
                            {
                                TempData["msgSuccess"] = "<script>alert('Trang bị không đúng trong định biên');</script>";
                            }
                            else if (kt.BHLDID != _DO.BHLDID && kt.SoLuong != _DO.Soluong)
                            {
                                TempData["msgSuccess"] = "<script>alert('Trang bị không đúng trong định biên');</script>";
                            }
                        }
                    }
                    else
                    {
                        db_context.BHLDBSTH_insertDS(DBTHID, _DO.BHLDID, _DO.Soluong);

                        TempData["msgSuccess"] = "<script>alert('Thêm mới thành công');</script>";
                    }


                }
                catch (Exception e)
                {
                    TempData["msgError"] = "<script>alert('Có lỗi khi thêm mới: " + e.Message + "');</script>";
                }
            }
            return RedirectToAction("Index", "AddnewConsumptionDetails", new { id = id });
        }
        public ActionResult Delete(int? id)
        {
            var idbhldx = db_context.BHLDBSTHs.Where(x => x.IDBSTHCT == id).Select(g => g.BSTHID).FirstOrDefault();
            try
            {
                db_context.BHLDBSTH_delete(id);
            }
            catch (Exception e)
            {
                TempData["msgSuccess"] = "<script>alert('Xóa dữ liệu thất bại: " + e.Message + "');</script>";
            }
            return RedirectToAction("Index", "AddnewConsumptionDetails", new { id = idbhldx });
        }
    }
}