using PagedList;
using QLNT.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QLNT.Controllers
{
    public class PeriodicdetailsController : Controller
    {
        QLNhaThauEntities db_context = new QLNhaThauEntities();
        // GET: Periodicdetails
        public ActionResult Index(int? page, int? id, int? idnv)
        {
       
            var res = (from a in db_context.BHLDDKs.Where(x => x.DBDKID == id)
                       join db in db_context.DinhBienDKs on a.DBDKID equals db.IDDBDK
                       join s in db_context.Sizes on a.Size equals s.IDSize into ulist1
                       from s in ulist1.DefaultIfEmpty()
                       join dk in db_context.TrangBiDKs on a.BHLDID equals dk.IDTBDK
                       select new PeriodicdetailsValidation()
                       {
                           IDBHLDDK = a.IDBHLDDK,
                           DBDKID = (int)a.DBDKID,
                           TinhTrangID = (int?)db.PheDuyetID??default,
                           BHLDID = (int)a.BHLDID,
                           TenBHLD = dk.TenTrangBi,
                           Soluong = (int)a.Soluong,
                           Size = (int)a.Size,
                           TenSize = s.TenSize,
                           GhiChu = a.GhiChu
                       });
            ViewBag.IDNV = idnv;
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
        public ActionResult Create(PeriodicdetailsValidation _DO, int? id)
        {
            
                var DBDKID = id;
                var dk = db_context.DinhBienDKs.Where(x => x.IDDBDK == id).FirstOrDefault();
                var nv = db_context.DinhBienDKs.Where(x => x.NhanSuID == dk.NhanSuID).FirstOrDefault();
                var th = db_context.ThoiHanBHLDDKs.Where(x => x.NhanSuID == nv.NhanSuID).SingleOrDefault();
                var thnv = db_context.ThoiHanBHLDDKs.Where(x => x.IDTHDK == th.IDTHDK).SingleOrDefault();
                var cttb = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == thnv.IDTHDK).ToList();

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
                            db_context.BHLDDK_insertDS(DBDKID, _DO.BHLDID, _DO.Soluong, _DO.Size, _DO.GhiChu);
                            TempData["msgSuccess"] = "<script>alert('Thêm mới thành công');</script>";
                        }
                        else if (kt.BHLDID == _DO.BHLDID && kt.SoLuong != _DO.Soluong)
                        {
                            TempData["msgSuccess"] = "<script>alert('Thêm mới sai định biên');</script>";
                        }
                        else if (kt.BHLDID != _DO.BHLDID && kt.SoLuong != _DO.Soluong)
                        {
                            TempData["msgSuccess"] = "<script>alert('Trang bị không đúng trong định biên');</script>";
                        }
                    }
                }
                else
                {
                    db_context.BHLDDK_insertDS(DBDKID, _DO.BHLDID, _DO.Soluong, _DO.Size,_DO.GhiChu);
                    TempData["msgSuccess"] = "<script>alert('Thêm mới thành công');</script>";

                }    
                   
                }
                catch (Exception e)
                {
                    TempData["msgError"] = "<script>alert('Có lỗi khi thêm mới: " + e.Message + "');</script>";
                }
        
            return RedirectToAction("Index", "Periodicdetails", new { id = id , idnv = nv.NhanSuID});
        }
        public ActionResult Delete(int? id, int? iddk)
        {
            var IDDK = db_context.DinhBienDKs.Where(x=>x.IDDBDK == iddk).FirstOrDefault();
            var idbhlddk = db_context.BHLDDKs.Where(x => x.IDBHLDDK == id).Select(g => g.DBDKID).FirstOrDefault();
            try
            {
                db_context.BHLDDK_delete(id);
            }
            catch (Exception e)
            {
                TempData["msgSuccess"] = "<script>alert('Xóa dữ liệu thất bại: " + e.Message + "');</script>";
            }
            return RedirectToAction("Index", "Periodicdetails", new { id = idbhlddk, idnv = IDDK.NhanSuID });
        }

        public ActionResult Edit(int? id)
        {
            var CTID = db_context.BHLDDKs.Where(x => x.IDBHLDDK == id).FirstOrDefault();
            var ID_DK = db_context.DinhBienDKs.Where(x => x.IDDBDK == CTID.DBDKID).FirstOrDefault();
            var res = (from a in db_context.BHLDDK_searchByID(id)
                       select new PeriodicdetailsValidation
                       {
                           IDBHLDDK = a.IDBHLDDK,
                           DBDKID = (int)a.DBDKID,
                           BHLDID = (int)a.BHLDID,
                           Soluong = (int)a.Soluong,
                           Size = (int)a.Size,
                           TinhTrangID =(int)ID_DK.PheDuyetID

                       }).ToList();
            PeriodicdetailsValidation DO = new PeriodicdetailsValidation();

            if (res.Count > 0)
            {
                foreach (var a in res)
                {
                    DO.IDBHLDDK = a.IDBHLDDK;
                    DO.DBDKID = (int)a.DBDKID;
                    DO.BHLDID = (int)a.BHLDID;
                    DO.Soluong = (int)a.Soluong;
                    DO.Size = (int)a.Size;
                    DO.TinhTrangID = (int)ID_DK.PheDuyetID;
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
         
            ViewBag.TinhTrangID = ID_DK.PheDuyetID;
            return PartialView(DO);
        }
        [HttpPost]
        public ActionResult Edit(PeriodicdetailsValidation _DO, int id, int? iddk)
        {
            var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).SingleOrDefault();
            var idbhldedit = db_context.BHLDDKs.Where(x => x.IDBHLDDK == id).Select(g => g.DBDKID).FirstOrDefault();
            var dk = db_context.DinhBienDKs.Where(x => x.IDDBDK == idbhldedit).FirstOrDefault();
            var th = db_context.ThoiHanBHLDDKs.Where(x => x.NhanSuID == dk.NhanSuID).FirstOrDefault();

            try
            {
                if (nd.IDQuyen == 1 || nd.IDQuyen == 8)
                {
                    db_context.BHLDDK_update(_DO.IDBHLDDK, _DO.BHLDID, _DO.Soluong, _DO.Size);

                    // cập nhật thông tin danh sách đã ký duyệt
                    var KT = db_context.DinhBienTKs.Where(x => x.NhanSuID == dk.NhanSuID && x.NgayXuat == dk.NgayXuat).FirstOrDefault();
                    if(KT != null)
                    {
                        var CT = db_context.BHLDTKs.Where(x => x.DBTKID == KT.IDDSTK && x.BHLDID == _DO.BHLDID).FirstOrDefault();
                        if (CT != null)
                        {
                            db_context.BHLDTK_update(CT.IDBHLDTK, _DO.Soluong, _DO.Size);
                        }
                    }
                    var TH_CT = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == th.IDTHDK && x.BHLDID == _DO.BHLDID).FirstOrDefault();
                    if(TH_CT != null)
                    {
                        db_context.ThoiHanBHLDDKCT_Size(TH_CT.IDTHDDKCT, _DO.Size);
                    }    
                    TempData["msgSuccess"] = "<script>alert('Cập nhập thành công');</script>";
                }
                else
                {
                    if (_DO.TinhTrangID == 0)
                    {
                        var cttb = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == th.IDTHDK && x.BHLDID == _DO.BHLDID).FirstOrDefault();
                        if (cttb != null)
                        {
                            db_context.ThoiHanBHLDDKCT_Size(cttb.IDTHDDKCT, _DO.Size);
                        }
                        if (cttb == null)
                        {
                            TempData["msgSuccess"] = "<script>alert('Trang bị không đúng với định biên');</script>";

                            return RedirectToAction("Index", "Periodicdetails", new { id = idbhldedit, idnv = dk.NhanSuID });
                        }
                        if (cttb.BHLDID == _DO.BHLDID && cttb.SoLuong < _DO.Soluong)
                        {
                            TempData["msgSuccess"] = "<script>alert('Số lượng không đúng với định biên');</script>";
                        }

                        db_context.BHLDDK_update(_DO.IDBHLDDK, _DO.BHLDID, _DO.Soluong, _DO.Size);
                        // cập nhật thông tin danh sách đã ký duyệt
                        var KT = db_context.DinhBienTKs.Where(x => x.NhanSuID == dk.NhanSuID && x.NgayXuat == dk.NgayXuat).FirstOrDefault();
                        var CT = db_context.BHLDTKs.Where(x => x.DBTKID == KT.IDDSTK && x.BHLDID == _DO.BHLDID).FirstOrDefault();
                        if (CT != null)
                        {
                            db_context.BHLDTK_update(CT.IDBHLDTK, _DO.Soluong, _DO.Size);
                        }
                        TempData["msgSuccess"] = "<script>alert('Cập nhập thành công');</script>";
                    }    
                    else
                    {
                        var ID_CT = db_context.BHLDDKs.Where(x => x.IDBHLDDK == _DO.IDBHLDDK).FirstOrDefault();
                        if(ID_CT != null)
                        {
                            db_context.BHLDDK_update(ID_CT.IDBHLDDK, ID_CT.BHLDID, ID_CT.Soluong, _DO.Size);
                        }
                        var KT = db_context.DinhBienTKs.Where(x => x.NhanSuID == dk.NhanSuID && x.NgayXuat == dk.NgayXuat).FirstOrDefault();
                        if(KT != null)
                        {
                            var CT = db_context.BHLDTKs.Where(x => x.DBTKID == KT.IDDSTK && x.BHLDID == _DO.BHLDID).FirstOrDefault();
                            if (CT != null)
                            {
                                db_context.BHLDTK_update(CT.IDBHLDTK, CT.Soluong, _DO.Size);
                            }
                        }
                        TempData["msgSuccess"] = "<script>alert('Cập nhập thành công');</script>";
                    }    
                }
            }
            catch (Exception e)
            {
                TempData["msgSuccess"] = "<script>alert('Cập nhập thất bại " + e.Message + " ');</script>";
            }

            return RedirectToAction("Index", "Periodicdetails", new { id = idbhldedit, idnv = dk.NhanSuID });
        }
        public ActionResult Upload(int? id)
        {
            List<TrangBiDK> dk = db_context.TrangBiDKs.ToList();
            ViewBag.BHLDList = new SelectList(dk, "IDTBDK", "TenTrangBi");

            List<PhongBan> pb = db_context.PhongBans.ToList();
            ViewBag.PBList = new SelectList(pb, "IDPhongBan", "TenPhongBan");

            return PartialView();
        }
        [HttpPost]
        public ActionResult Upload(PeriodicdetailsValidation _DO, int? id, int? Tu, int? Den)
        {
            var DBDKID = id;
            DateTime now = DateTime.Now;
            var startDate = new DateTime(now.Year, now.Month, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);
            var dk = db_context.DinhBienDKs.Where(x => x.IDDBDK == id).FirstOrDefault();
            var nvdk = db_context.DinhBienDKs.Where(x => x.NgayXuat >= startDate && x.NgayXuat <= endDate && x.PhongBanID == dk.PhongBanID).ToList();
            

            try
            {
                foreach(var nv in nvdk)
                {
                    var dkct = db_context.BHLDDKs.Where(x => x.DBDKID == nv.IDDBDK).ToList();
                    foreach(var tb in dkct)
                    {
                        if(tb.BHLDID == _DO.BHLDID)
                        {
                            db_context.BHLDDK_upload(tb.IDBHLDDK, _DO.Soluong);
                        }    
                    }    
                }
                TempData["msgSuccess"] = "<script>alert('Cập nhập thành công');</script>";

            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Có lỗi khi cập nhật: " + e.Message + "');</script>";
            }

            return RedirectToAction("Index", "Periodicdetails", new { id = id });
        }
    }
}