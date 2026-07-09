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
    public class SigndurationController : Controller
    {
        QLNhaThauEntities db_context = new QLNhaThauEntities();
        // GET: Signduration
        public ActionResult Index(int? page, int? IDPhongBan, DateTime? begind, DateTime? endd, int? IDLBHLD)
        {
            List<PhongBan> pb1 = db_context.PhongBans.ToList();
            if (IDPhongBan == null) IDPhongBan = 0;
            ViewBag.PBList = new SelectList(pb1, "IDPhongBan", "TenPhongBan", IDPhongBan);

            List<TrangBiBHLD> tb = db_context.TrangBiBHLDs.ToList();
            if (IDLBHLD == null) IDLBHLD = 0;
            ViewBag.TBList = new SelectList(tb, "IDLBHLD", "TenLoai", IDLBHLD);

            var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).SingleOrDefault();
            var pbt = db_context.PhongBans.Where(x => x.IDPhongBan == nd.NhanVien.IDPhongBan).SingleOrDefault();

            DateTime Now = DateTime.Now;
            DateTime startDay = new DateTime(Now.Year, Now.Month, 1);
            DateTime endDay = startDay.AddMonths(1).AddDays(-1);

            var res = (from a in db_context.UploadDurations
                       join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                       join t in db_context.LoaiTrangBis on a.TenFile equals t.IDLTB
                       select new FileDurationValidation()
                       {
                           IDUploadDuration = a.IDUploadDuration,
                           PhongBanID = (int)a.PhongBanID,
                           TenPB = pb.TenPhongBan,
                           TenFile = (int)a.TenFile,
                           TenLBHLĐ = t.TenLoai,
                           FilePath = a.FilePath,
                           NgayTK = (DateTime)a.NgayTK,
                           GhiChu = a.GhiChu,
                           TPBP = (int?)a.TPBP ?? default,
                           TKTPAT = (int?)a.TKTPAT ?? default,
                           NgayKDBP = (DateTime?)a.NgayKDBP ?? default,
                           NVAT = (int?)a.NVAT ?? default,
                           TKNVAT = (int?)a.TKNVAT ?? default,
                           NgayKDNVAT = (DateTime?)a.NgayKDNVAT ?? default,
                           TPAT = (int?)a.TPAT ?? default,
                           TKTPBP = (int?)a.TKTPBP ?? default,
                           NgayKDTPAT = (DateTime?)a.NgayKDTPAT ?? default,

                       });
            if (begind == null && endd == null)
            {
                res = res.Where(x => x.NgayTK >= startDay && x.NgayTK <= endDay);
            }
            else
            {
                res = res.Where(x => x.NgayTK >= begind && x.NgayTK <= endd);
            }

            if (nd.IDChucVu == 1)
            {
                res = res.Where(x => x.TPBP == nd.NhanVienID && x.TKTPBP == 0 && x.TKTPAT == 0 && x.TKNVAT == 0);
            }
            else if (nd.IDChucVu == 2)
            {
                res = res.Where(x => x.NVAT == nd.NhanVienID && x.TKTPBP == 1 && x.TKTPAT == 0 && x.TKNVAT == 0 || x.NVAT == nd.NhanVienID && x.TPBP == 0 && x.TKTPBP == 0 && x.TKTPAT == 0 && x.TKNVAT == 0);
            }
            else if (nd.IDChucVu == 3)
            {
                res = res.Where(x => x.TPAT == nd.NhanVienID && x.TKTPBP == 1 && x.TKNVAT == 1 && x.TKTPAT == 0 || x.TPAT == nd.NhanVienID && x.TPBP == 0 && x.TKTPBP == 0 && x.TKNVAT == 1 && x.TKTPAT == 0);
            }
            if (page == null) page = 1;
            int pageSize = 20;
            int pageNumber = ((int)(page ?? 1));
            return View(res.ToList().ToPagedList(pageNumber, pageSize));
        }

        public ActionResult Approve(int? page, int? IDPhongBan, DateTime? begind, DateTime? endd)

        {
            List<PhongBan> pb1 = db_context.PhongBans.ToList();
            if (IDPhongBan == null) IDPhongBan = 0;
            ViewBag.PBList = new SelectList(pb1, "IDPhongBan", "TenPhongBan", IDPhongBan);

            var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).SingleOrDefault();
            var pbt = db_context.PhongBans.Where(x => x.IDPhongBan == nd.NhanVien.IDPhongBan).SingleOrDefault();

            DateTime Now = DateTime.Now;
            DateTime startDay = new DateTime(Now.Year, Now.Month, 1);
            DateTime endDay = startDay.AddMonths(1).AddDays(-1);

            var res = (from a in db_context.UploadDurations.Where(x => x.TKTPBP == 1 && x.TKNVAT == 1 && x.TKTPAT == 1)
                       join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                       join t in db_context.LoaiTrangBis on a.TenFile equals t.IDLTB
                       select new FileDurationValidation()
                       {
                           IDUploadDuration = a.IDUploadDuration,
                           PhongBanID = (int)a.PhongBanID,
                           TenPB = pb.TenPhongBan,
                           TenFile = (int)a.TenFile,
                           TenLBHLĐ = t.TenLoai,
                           FilePath = a.FilePath,
                           NgayTK = (DateTime)a.NgayTK,
                           GhiChu = a.GhiChu,
                           TPBP = (int?)a.TPBP ?? default,
                           TKTPAT = (int?)a.TKTPAT ?? default,
                           NgayKDBP = (DateTime?)a.NgayKDBP ?? default,
                           NVAT = (int?)a.NVAT ?? default,
                           TKNVAT = (int?)a.TKNVAT ?? default,
                           NgayKDNVAT = (DateTime?)a.NgayKDNVAT ?? default,
                           TPAT = (int?)a.TPAT ?? default,
                           TKTPBP = (int?)a.TKTPBP ?? default,
                           NgayKDTPAT = (DateTime?)a.NgayKDTPAT ?? default,

                       });
            if (nd.IDChucVu == 1)
            {
                if (begind == null && endd == null)
                {
                    res = res.Where(x => x.NgayTK >= startDay && x.NgayTK <= endDay && x.TPBP == nd.NhanVienID && x.TKTPBP == 1);
                }
                else
                {
                    res = res.Where(x => x.NgayTK >= begind && x.NgayTK <= endd && x.TPBP == nd.NhanVienID && x.TKTPBP == 1);
                }
            }
            else if (nd.IDChucVu == 2)
            {
                if (begind == null && endd == null)
                {
                    res = res.Where(x => x.NgayTK >= startDay && x.NgayTK <= endDay && x.NVAT == nd.NhanVienID && x.TKNVAT == 1);
                }
                else
                {
                    res = res.Where(x => x.NgayTK >= begind && x.NgayTK <= endd && x.NVAT == nd.NhanVienID && x.TKNVAT == 1);
                }
            }
            else if (nd.IDChucVu == 3)
            {
                if (begind == null && endd == null)
                {
                    res = res.Where(x => x.NgayTK >= startDay && x.NgayTK <= endDay && x.TPAT == nd.NhanVienID && x.TKTPAT == 1);
                }
                else
                {
                    res = res.Where(x => x.NgayTK >= begind && x.NgayTK <= endd && x.TPAT == nd.NhanVienID && x.TKTPAT == 1);
                }
            }
            if (page == null) page = 1;
            int pageSize = 20;
            int pageNumber = ((int)(page ?? 1));
            return View(res.ToList().ToPagedList(pageNumber, pageSize));
        }
        public ActionResult Edit(int id)
        {
            var res = (from a in db_context.UploadDurations.Where(x=>x.IDUploadDuration == id)
                       join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                       select new FileDurationValidation()
                       {
                           IDUploadDuration = a.IDUploadDuration,
                           PhongBanID = (int)a.PhongBanID,
                           TenPB = pb.TenPhongBan,
                           TenFile = (int)a.TenFile,
                           FilePath = a.FilePath,
                           NgayTK = (DateTime)a.NgayTK,
                           TPBP = (int?)a.TPBP ?? default,
                           TKTPAT = (int?)a.TKTPAT ?? default,
                           NgayKDBP = (DateTime?)a.NgayKDBP ?? default,
                           NVAT = (int?)a.NVAT ?? default,
                           TKNVAT = (int?)a.TKNVAT ?? default,
                           NgayKDNVAT = (DateTime?)a.NgayKDNVAT ?? default,
                           TPAT = (int?)a.TPAT ?? default,
                           TKTPBP = (int?)a.TKTPBP ?? default,
                           NgayKDTPAT = (DateTime?)a.NgayKDTPAT ?? default,

                       }).ToList();
            FileDurationValidation DO = new FileDurationValidation();

            if (res.Count > 0)
            {
                foreach (var a in res)
                {
                    DO.IDUploadDuration = a.IDUploadDuration;
                    DO.PhongBanID = (int)a.PhongBanID;
                    DO.TenFile = (int)a.TenFile;
                    DO.FilePath = a.FilePath;
                    DO.NgayTK = (DateTime)a.NgayTK;
                    DO.GhiChu = a.GhiChu;
                    DO.TPBP = (int?)a.TPBP ?? default;
                    DO.TKTPAT = (int?)a.TKTPAT ?? default;
                    DO.NgayKDBP = (DateTime?)a.NgayKDBP ?? default;
                    DO.NVAT = (int?)a.NVAT ?? default;
                    DO.TKNVAT = (int?)a.TKNVAT ?? default;
                    DO.NgayKDNVAT = (DateTime?)a.NgayKDNVAT ?? default;
                    DO.TPAT = (int?)a.TPAT ?? default;
                    DO.TKTPBP = (int?)a.TKTPBP ?? default;
                    DO.NgayKDTPAT = (DateTime?)a.NgayKDTPAT ?? default;
                }

                List<TinhTrangTrinhKy> pb = db_context.TinhTrangTrinhKies.OrderByDescending(x => x.ID).ToList();
                ViewBag.TPBP = new SelectList(pb, "ID", "TinhTrang");

                List<TinhTrangTrinhKy> nv = db_context.TinhTrangTrinhKies.OrderByDescending(x => x.ID).ToList();
                ViewBag.NVAT = new SelectList(nv, "ID", "TinhTrang");

                List<TinhTrangTrinhKy> at = db_context.TinhTrangTrinhKies.OrderByDescending(x => x.ID).ToList();
                ViewBag.TPAT = new SelectList(at, "ID", "TinhTrang");

            }
            else
            {
                return HttpNotFound();
            }
            return PartialView(DO);
        }
        [HttpPost]
        public ActionResult Edit(FileDurationValidation _DO)
        {
            var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).SingleOrDefault();
            try
            {
                if (nd.IDChucVu == 1)
                {
                    db_context.UploadDuration_updateTPBP(_DO.IDUploadDuration, _DO.GhiChu, _DO.TPBP, DateTime.Now);
                    TempData["msgSuccess"] = "<script>alert('Phê duyệt thành công');</script>";

                    var IDUP = db_context.UploadDurations.Where(x => x.IDUploadDuration == _DO.IDUploadDuration).SingleOrDefault();
                    var IDPBUP = db_context.UploadDurations.Where(x => x.PhongBanID == IDUP.PhongBanID && x.IDUploadDuration == IDUP.IDUploadDuration).SingleOrDefault();
                    var IDLUP = db_context.UploadDurations.Where(x => x.TenFile == IDUP.TenFile && x.IDUploadDuration == IDUP.IDUploadDuration).SingleOrDefault();
                    var THDKUP = db_context.ThoiHanBHLDDKs.Where(x => x.PhongBanID == IDPBUP.PhongBanID && x.PheDuyetID == 0).ToList();
                    var THTHUP = db_context.ThoiHanBHLDTHs.Where(x => x.PhongBanID == IDPBUP.PhongBanID && x.PheDuyetID == 0).ToList();

                    if (_DO.TPBP == 0 && IDLUP.TenFile == 1)
                    {
                        foreach(var thdkup in THDKUP)
                        {
                            var CT = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == thdkup.IDTHDK).ToList();
                            foreach(var ct in CT)
                            {
                                db_context.ThoiHanBHLDDKCT_delete(ct.IDTHDDKCT);
                            }
                            db_context.ThoiHanBHLDDK_delete(thdkup.IDTHDK);
                            
                        }
                        db_context.UploadDuration_updateTPBP(_DO.IDUploadDuration, _DO.GhiChu, 2, DateTime.Now);

                    }
                    else if(_DO.TPBP == 0 && IDLUP.TenFile == 2)
                    {
                        foreach (var ththup in THTHUP)
                        {
                            var CT = db_context.ThoiHanBHLDTHCTs.Where(x => x.THTHID == ththup.IDTHTH).ToList();
                            foreach (var ct in CT)
                            {
                                db_context.ThoiHanBHLDTHCT_delete(ct.IDTHTHCT);
                            }
                            db_context.ThoiHanBHLDTH_delete(ththup.IDTHTH);

                           
                        }
                        db_context.UploadDuration_updateTPBP(_DO.IDUploadDuration, _DO.GhiChu,2, DateTime.Now);
                    }    

                }
                else if (nd.IDChucVu == 2)
                {
                    db_context.UploadDuration_updateNVAT(_DO.IDUploadDuration, _DO.GhiChu, _DO.NVAT, DateTime.Now);
                    TempData["msgSuccess"] = "<script>alert('Phê duyệt thành công');</script>";

                    ///Xóa dánh sách Import khi không phê duyệt

                    var IDUP = db_context.UploadDurations.Where(x => x.IDUploadDuration == _DO.IDUploadDuration).SingleOrDefault();
                    var IDPBUP = db_context.UploadDurations.Where(x => x.PhongBanID == IDUP.PhongBanID && x.IDUploadDuration == IDUP.IDUploadDuration).SingleOrDefault();
                    var IDLUP = db_context.UploadDurations.Where(x => x.TenFile == IDUP.TenFile && x.IDUploadDuration == IDUP.IDUploadDuration).SingleOrDefault();
                    var THDKUP = db_context.ThoiHanBHLDDKs.Where(x => x.PhongBanID == IDPBUP.PhongBanID && x.PheDuyetID == 0).ToList();
                    var THTHUP = db_context.ThoiHanBHLDTHs.Where(x => x.PhongBanID == IDPBUP.PhongBanID && x.PheDuyetID == 0).ToList();

                    if (_DO.NVAT == 0 && IDLUP.TenFile == 1)
                    {
                        foreach (var thdkup in THDKUP)
                        {
                            var CT = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == thdkup.IDTHDK).ToList();
                            foreach (var ct in CT)
                            {
                                db_context.ThoiHanBHLDDKCT_delete(ct.IDTHDDKCT);
                            }

                            db_context.ThoiHanBHLDDK_delete(thdkup.IDTHDK);

                            

                        }
                        db_context.UploadDuration_updateNVAT(_DO.IDUploadDuration, _DO.GhiChu, 2, DateTime.Now);
                    }
                    else if (_DO.NVAT == 0 && IDLUP.TenFile == 2)
                    {
                        foreach (var ththup in THTHUP)
                        {
                            var CT = db_context.ThoiHanBHLDTHCTs.Where(x => x.THTHID == ththup.IDTHTH).ToList();
                            foreach (var ct in CT)
                            {
                                db_context.ThoiHanBHLDTHCT_delete(ct.IDTHTHCT);
                            }

                            db_context.ThoiHanBHLDTH_delete(ththup.IDTHTH);

                            
                        }
                        db_context.UploadDuration_updateNVAT(_DO.IDUploadDuration, _DO.GhiChu, 2, DateTime.Now);
                    }
                }
                else if (nd.IDChucVu == 3)
                {
                    db_context.UploadDuration_updateTPAT(_DO.IDUploadDuration, _DO.GhiChu, _DO.TPAT, DateTime.Now);
                    TempData["msgSuccess"] = "<script>alert('Phê duyệt thành công');</script>";

                    ///Xóa dánh sách Import khi không phê duyệt

                    var IDUP = db_context.UploadDurations.Where(x => x.IDUploadDuration == _DO.IDUploadDuration).SingleOrDefault();
                    var IDPBUP = db_context.UploadDurations.Where(x => x.PhongBanID == IDUP.PhongBanID && x.IDUploadDuration == IDUP.IDUploadDuration).SingleOrDefault();
                    var IDLUP = db_context.UploadDurations.Where(x => x.TenFile == IDUP.TenFile && x.IDUploadDuration == IDUP.IDUploadDuration).SingleOrDefault();
                    var THDKUP = db_context.ThoiHanBHLDDKs.Where(x => x.PhongBanID == IDPBUP.PhongBanID && x.PheDuyetID == 0).ToList();
                    var THTHUP = db_context.ThoiHanBHLDTHs.Where(x => x.PhongBanID == IDPBUP.PhongBanID && x.PheDuyetID == 0).ToList();

                    if (_DO.TPAT == 0 && IDLUP.TenFile == 1)
                    {
                        foreach (var thdkup in THDKUP)
                        {
                            var CT = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == thdkup.IDTHDK).ToList();
                            foreach (var ct in CT)
                            {
                                db_context.ThoiHanBHLDDKCT_delete(ct.IDTHDDKCT);
                            }

                            db_context.ThoiHanBHLDDK_delete(thdkup.IDTHDK);


                        }
                        db_context.UploadDuration_updateTPAT(_DO.IDUploadDuration, _DO.GhiChu, 2, DateTime.Now);
                    }
                    else if (_DO.TPAT == 0 && IDLUP.TenFile == 2)
                    {
                        foreach (var ththup in THTHUP)
                        {
                            var CT = db_context.ThoiHanBHLDTHCTs.Where(x => x.THTHID == ththup.IDTHTH).ToList();
                            foreach (var ct in CT)
                            {
                                db_context.ThoiHanBHLDTHCT_delete(ct.IDTHTHCT);
                            }

                            db_context.ThoiHanBHLDTH_delete(ththup.IDTHTH);


                        }
                        db_context.UploadDuration_updateTPAT(_DO.IDUploadDuration, _DO.GhiChu, 2, DateTime.Now);
                    }
                }
                var ID = db_context.UploadDurations.Where(x => x.IDUploadDuration == _DO.IDUploadDuration && x.TKTPBP == 1 && x.TKNVAT == 1 && x.TKTPAT == 1 ||
                                                                 x.IDUploadDuration == _DO.IDUploadDuration && x.TKTPBP == 0 && x.TKNVAT == 1 && x.TKTPAT == 1).SingleOrDefault();

                if(ID != null)
                {
                    //var IDPB = db_context.UploadDurations.Where(x => x.PhongBanID == ID.PhongBanID && x.IDUploadDuration == ID.IDUploadDuration).SingleOrDefault();
                    //var IDL = db_context.UploadDurations.Where(x => x.TenFile == ID.TenFile && x.IDUploadDuration == ID.IDUploadDuration).SingleOrDefault();

                    if (ID.TenFile == 1)
                    {
                        var TH = db_context.ThoiHanBHLDDKs.Where(x => x.PhongBanID == ID.PhongBanID && x.PheDuyetID == 0).ToList();
                        foreach (var th in TH)
                        {
                            db_context.ThoiHanBHLDDK_updatePD(th.IDTHDK, 1);

                            var IDNV = db_context.NhanViens.Where(x=>x.ID == th.NhanSuID).FirstOrDefault();
                            var NVM = db_context.DinhBienNVs.Where(x=>x.MaNV == IDNV.MaNV).FirstOrDefault();
                            var BHLĐNVM = db_context.BHLĐXuat.Where(x=>x.BDNVID == NVM.IDBDNV && x.BHLDID == 11).FirstOrDefault();
                            var BHLĐTH = db_context.ThoiHanBHLDDKCTs.Where(x=>x.THDKID == th.IDTHDK && x.BHLDID ==11).FirstOrDefault();
                            if(BHLĐNVM != null && BHLĐTH != null)
                            {
                                int ThieuTon = (int)((BHLĐTH.SoLuong) - (BHLĐNVM.Soluong));
                                if (ThieuTon != 0)
                                {
                                    System.Data.Entity.Core.Objects.ObjectParameter returnIDBS = new System.Data.Entity.Core.Objects.ObjectParameter("IDBS", typeof(int));
                                    db_context.DinhBienBS_insertDS(th.NhanSuID, th.PhongBanID, th.ToID, th.VTLVID, th.NgayNhanViec, 0, 1, null, 2, returnIDBS);
                                    int IDBS = Convert.ToInt32(returnIDBS.Value);
                                    db_context.BHLDBS_insertDS(IDBS, BHLĐTH.BHLDID, ThieuTon, BHLĐTH.Size);
                                }
                            }    
  
                        }
                    }
                    else if (ID.TenFile == 2)
                    {
                        var TH = db_context.ThoiHanBHLDTHs.Where(x => x.PhongBanID == ID.PhongBanID && x.PheDuyetID == 0).ToList();
                        foreach (var th in TH)
                        {
                            db_context.ThoiHanBHLDTH_updatePD(th.IDTHTH, 1);
                        }

                    }
                }    
               

            }
            catch (Exception e)
            {

                TempData["msgSuccess"] = "<script>alert('Phê duyệt thất bại " + e.Message + " ');</script>";
            }

            return RedirectToAction("Index", "Signduration", new { begind = _DO.Begind, endd = _DO.Endd });
        }
        public ActionResult EditAll(DateTime? begind, DateTime? endd)
        {
            List<PhongBan> pb = db_context.PhongBans.ToList();
            ViewBag.PBList = new SelectList(pb, "IDPhongBan", "TenPhongBan");

            List<TinhTrangTrinhKy> tt = db_context.TinhTrangTrinhKies.ToList();
            ViewBag.TPBP = new SelectList(tt, "ID", "TinhTrang");

            List<TinhTrangTrinhKy> nv = db_context.TinhTrangTrinhKies.ToList();
            ViewBag.NVAT = new SelectList(nv, "ID", "TinhTrang");

            List<TinhTrangTrinhKy> at = db_context.TinhTrangTrinhKies.ToList();
            ViewBag.TPAT = new SelectList(at, "ID", "TinhTrang");

            return PartialView();
        }
        [HttpPost]
        public ActionResult EditAll(FileDurationValidation _DO, DateTime? begind, DateTime? endd)
        {
            var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).SingleOrDefault();
            var pbt = db_context.PhongBans.Where(x => x.IDPhongBan == nd.NhanVien.IDPhongBan).SingleOrDefault();
            try
            {
                if (nd.IDChucVu == 1)
                {
                  
                    var TPBP = db_context.UploadDurations.Where(x => x.TPBP == 0 && x.PhongBanID == pbt.IDPhongBan).ToList();
                    foreach(var tp in TPBP)
                    {
                        /// Update tình trạng phê duyệt
                        
                        db_context.UploadDuration_updateTPBP(tp.IDUploadDuration, _DO.GhiChu, _DO.TPBP, DateTime.Now);
                        TempData["msgSuccess"] = "<script>alert('Phê duyệt thành công');</script>";

                        ///Xóa dánh sách Import khi không phê duyệt

                        var IDUP = db_context.UploadDurations.Where(x => x.IDUploadDuration == tp.IDUploadDuration).SingleOrDefault();
                        var IDPBUP = db_context.UploadDurations.Where(x => x.PhongBanID == IDUP.PhongBanID && x.IDUploadDuration == IDUP.IDUploadDuration).SingleOrDefault();
                        var IDLUP = db_context.UploadDurations.Where(x => x.TenFile == IDUP.TenFile && x.IDUploadDuration == IDUP.IDUploadDuration).SingleOrDefault();
                        var THDKUP = db_context.ThoiHanBHLDDKs.Where(x => x.PhongBanID == IDPBUP.PhongBanID).ToList();
                        var THTHUP = db_context.ThoiHanBHLDTHs.Where(x => x.PhongBanID == IDPBUP.PhongBanID).ToList();

                        if (_DO.TPBP == 0 && IDLUP.TenFile == 1)
                        {
                            foreach (var thdkup in THDKUP)
                            {
                                var CT = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == thdkup.IDTHDK).ToList();
                                foreach (var ct in CT)
                                {
                                    db_context.ThoiHanBHLDDKCT_delete(ct.IDTHDDKCT);
                                }
                                db_context.ThoiHanBHLDDK_delete(thdkup.IDTHDK);

                            }
                            db_context.UploadDuration_delete(IDUP.IDUploadDuration);

                        }
                        else if (_DO.TPBP == 0 && IDLUP.TenFile == 2)
                        {
                            foreach (var ththup in THTHUP)
                            {
                                var CT = db_context.ThoiHanBHLDTHCTs.Where(x => x.THTHID == ththup.IDTHTH).ToList();
                                foreach (var ct in CT)
                                {
                                    db_context.ThoiHanBHLDTHCT_delete(ct.IDTHTHCT);
                                }
                                db_context.ThoiHanBHLDTH_delete(ththup.IDTHTH);


                            }
                            db_context.UploadDuration_delete(IDUP.IDUploadDuration);
                        }
                    }    
                   

                }
                else if (nd.IDChucVu == 2)
                {
                  
                    var NVAT = db_context.UploadDurations.Where(x => x.TPBP == 1 && x.NVAT == 0).ToList();
                    foreach(var nv in NVAT)
                    {
                        // update tình trạng phê duyệt

                        db_context.UploadDuration_updateNVAT(nv.IDUploadDuration, _DO.GhiChu, _DO.NVAT, DateTime.Now);
                        TempData["msgSuccess"] = "<script>alert('Phê duyệt thành công');</script>";

                        ///Xóa dánh sách Import khi không phê duyệt

                        var IDUP = db_context.UploadDurations.Where(x => x.IDUploadDuration == nv.IDUploadDuration).SingleOrDefault();
                        var IDPBUP = db_context.UploadDurations.Where(x => x.PhongBanID == IDUP.PhongBanID && x.IDUploadDuration == IDUP.IDUploadDuration).SingleOrDefault();
                        var IDLUP = db_context.UploadDurations.Where(x => x.TenFile == IDUP.TenFile && x.IDUploadDuration == IDUP.IDUploadDuration).SingleOrDefault();
                        var THDKUP = db_context.ThoiHanBHLDDKs.Where(x => x.PhongBanID == IDPBUP.PhongBanID).ToList();
                        var THTHUP = db_context.ThoiHanBHLDTHs.Where(x => x.PhongBanID == IDPBUP.PhongBanID).ToList();

                        if (_DO.NVAT == 0 && IDLUP.TenFile == 1)
                        {
                            foreach (var thdkup in THDKUP)
                            {
                                var CT = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == thdkup.IDTHDK).ToList();
                                foreach (var ct in CT)
                                {
                                    db_context.ThoiHanBHLDDKCT_delete(ct.IDTHDDKCT);
                                }

                                db_context.ThoiHanBHLDDK_delete(thdkup.IDTHDK);



                            }
                            db_context.UploadDuration_delete(IDUP.IDUploadDuration);
                        }
                        else if (_DO.NVAT == 0 && IDLUP.TenFile == 2)
                        {
                            foreach (var ththup in THTHUP)
                            {
                                var CT = db_context.ThoiHanBHLDTHCTs.Where(x => x.THTHID == ththup.IDTHTH).ToList();
                                foreach (var ct in CT)
                                {
                                    db_context.ThoiHanBHLDTHCT_delete(ct.IDTHTHCT);
                                }

                                db_context.ThoiHanBHLDTH_delete(ththup.IDTHTH);


                            }
                            db_context.UploadDuration_delete(IDUP.IDUploadDuration);
                        }
                    }    
                 
                   
                }
                else if (nd.IDChucVu == 3)
                {
                   
                    var TPAT = db_context.UploadDurations.Where(x => x.TPBP == 1 && x.NVAT == 1 && x.TPAT == 0).ToList();
                    foreach(var tpat in TPAT)
                    {
                        // update tình trạng phê duyệt

                        db_context.UploadDuration_updateTPAT(tpat.IDUploadDuration, _DO.GhiChu, _DO.TPAT, DateTime.Now);
                        TempData["msgSuccess"] = "<script>alert('Phê duyệt thành công');</script>";

                        ///Xóa dánh sách Import khi không phê duyệt

                        var IDUP = db_context.UploadDurations.Where(x => x.IDUploadDuration == tpat.IDUploadDuration).SingleOrDefault();
                        var IDPBUP = db_context.UploadDurations.Where(x => x.PhongBanID == IDUP.PhongBanID && x.IDUploadDuration == IDUP.IDUploadDuration).SingleOrDefault();
                        var IDLUP = db_context.UploadDurations.Where(x => x.TenFile == IDUP.TenFile && x.IDUploadDuration == IDUP.IDUploadDuration).SingleOrDefault();
                        var THDKUP = db_context.ThoiHanBHLDDKs.Where(x => x.PhongBanID == IDPBUP.PhongBanID).ToList();
                        var THTHUP = db_context.ThoiHanBHLDTHs.Where(x => x.PhongBanID == IDPBUP.PhongBanID).ToList();

                        if (_DO.TPAT == 0 && IDLUP.TenFile == 1)
                        {
                            foreach (var thdkup in THDKUP)
                            {
                                var CT = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == thdkup.IDTHDK).ToList();
                                foreach (var ct in CT)
                                {
                                    db_context.ThoiHanBHLDDKCT_delete(ct.IDTHDDKCT);
                                }

                                db_context.ThoiHanBHLDDK_delete(thdkup.IDTHDK);


                            }
                            db_context.UploadDuration_delete(IDUP.IDUploadDuration);
                        }
                        else if (_DO.TPAT == 0 && IDLUP.TenFile == 2)
                        {
                            foreach (var ththup in THTHUP)
                            {
                                var CT = db_context.ThoiHanBHLDTHCTs.Where(x => x.THTHID == ththup.IDTHTH).ToList();
                                foreach (var ct in CT)
                                {
                                    db_context.ThoiHanBHLDTHCT_delete(ct.IDTHTHCT);
                                }

                                db_context.ThoiHanBHLDTH_delete(ththup.IDTHTH);


                            }
                            db_context.UploadDuration_delete(IDUP.IDUploadDuration);
                        }

                    }    
                   
                   
                }
                var UploadDuration = db_context.UploadDurations.Where(x => x.TPBP == 1 && x.NVAT == 1 && x.TPAT == 1).ToList();
                foreach(var up in UploadDuration)
                { 
                     
                         if (up.TenFile == 1)
                            {
                                var TH = db_context.ThoiHanBHLDDKs.Where(x => x.PhongBanID == up.PhongBanID && x.PheDuyetID == 0).ToList();
                                foreach (var th in TH)
                                {
                                    db_context.ThoiHanBHLDDK_updatePD(th.IDTHDK, 1);
                                }
                            }
                         if (up.TenFile == 2)
                            {
                                var TH = db_context.ThoiHanBHLDTHs.Where(x => x.PhongBanID == up.PhongBanID && x.PheDuyetID == 0).ToList();
                                foreach (var th in TH)
                                {
                                    db_context.ThoiHanBHLDTH_updatePD(th.IDTHTH, 1);
                                }

                            }
    
                }
               
               
            }
            catch(Exception e)
            {
                TempData["msgSuccess"] = "<script>alert('Phê duyệt thất bại " + e.Message + " ');</script>";
            }
            return RedirectToAction("Index", "Signduration");
        }
     }
}