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
    public class SignapprovalController : Controller
    {
        QLNhaThauEntities db_context = new QLNhaThauEntities();
        // GET: Signapproval
        public ActionResult Index(int? page, int? IDPhongBan, DateTime? begind, DateTime? endd, int? IDLBHLD)
        {
            List<PhongBan> pb1 = db_context.PhongBans.ToList();
            if (IDPhongBan == null) IDPhongBan = 0;
            ViewBag.PBList = new SelectList(pb1, "IDPhongBan", "TenPhongBan");

            List<TrangBiBHLD> tb = db_context.TrangBiBHLDs.ToList();
            if (IDLBHLD == null) IDLBHLD = 0;
            ViewBag.TBList = new SelectList(tb, "IDLBHLD", "TenLoai");

            var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).SingleOrDefault();
            var pbt = db_context.PhongBans.Where(x => x.IDPhongBan == nd.NhanVien.IDPhongBan).SingleOrDefault();

            DateTime Now = DateTime.Now;
            DateTime startDay = new DateTime(Now.Year, Now.Month, 1);
            DateTime endDay = startDay.AddMonths(1).AddDays(-1);

            var res = (from a in db_context.Uploads
                      join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                      join t in db_context.TrangBiBHLDs on a.TenFile equals t.IDLBHLD
                      select new FilenewstaffValidation()
                      {
                          IDUpload = a.IDUpload,
                          PhongBanID = (int)a.PhongBanID,
                          TenPB = pb.TenPhongBan,
                          NhanVien_TK = (int?)a.NhanVien_TK ?? default,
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
            else if(begind != null && endd != null && IDLBHLD == 0)
            {
                res = res.Where(x => x.NgayTK >= begind && x.NgayTK <= endd);
            }
            else if (begind != null && endd != null && IDLBHLD != 0)
            {
                res = res.Where(x => x.NgayTK >= begind && x.NgayTK <= endd && x.TenFile == IDLBHLD);
            }    

            if (nd.IDChucVu == 1)
            {
                res = res.Where(x => (x.TPBP == nd.NhanVienID && x.TKTPBP == 0 && x.TKTPAT == 0 && x.TKNVAT == 0));
            }    
            else if(nd.IDChucVu == 2)
            {
                res = res.Where(x => x.NVAT == nd.NhanVienID && x.TKTPBP == 1 && x.TKTPAT == 0 && x.TKNVAT == 0 || x.NVAT == nd.NhanVienID && x.TPBP == 0 && x.TKTPBP == 0 && x.TKTPAT == 0 && x.TKNVAT == 0);
            } 
            else if(nd.IDChucVu == 3)
            {
                //res = res.Where(x => x.TPAT == nd.NhanVienID && x.TKTPBP == 1 && x.TKNVAT == 1 && x.TKTPAT == 0 || x.TPAT == nd.NhanVienID && x.TPBP == 0 && x.TKTPBP == 0 && x.TKNVAT == 1 && x.TKTPAT == 0 || (x.TPBP == nd.NhanVienID && x.TKTPBP == 0 && x.TKNVAT == 1));
                res = res.Where(x => x.TPBP == nd.NhanVienID && x.TKTPBP == 0 && x.TKNVAT == 0);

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

            var res = (from a in db_context.Uploads
                       join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                       join t in db_context.TrangBiBHLDs on a.TenFile equals t.IDLBHLD
                       select new FilenewstaffValidation()
                       {
                           IDUpload = a.IDUpload,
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
                    res = res.Where(x => x.NgayTK >= startDay && x.NgayTK <= endDay && x.TPBP == nd.NhanVienID && x.TKTPBP == 1 
                    || x.NgayTK >= startDay && x.NgayTK <= endDay && x.TPBP == 1 && x.TKTPBP == 1 && x.PhongBanID ==pbt.IDPhongBan);
                }
                else
                {
                    res = res.Where(x => x.NgayTK >= begind && x.NgayTK <= endd && x.TPBP == nd.NhanVienID && x.TKTPBP == 1 
                    || x.NgayTK >= startDay && x.NgayTK <= endDay && x.TPBP == 1 && x.TKTPBP == 1 && x.PhongBanID == pbt.IDPhongBan);
                }
            }
            else if (nd.IDChucVu == 2)
            {
                if (begind == null && endd == null)
                {
                    res = res.Where(x => x.NgayTK >= startDay && x.NgayTK <= endDay && x.NVAT == nd.NhanVienID && x.TKNVAT == 1 || x.NgayTK >= startDay && x.NgayTK <= endDay && x.NVAT == 1 && x.TKNVAT == 1);
                }
                else
                {
                    res = res.Where(x => x.NgayTK >= begind && x.NgayTK <= endd && x.NVAT == nd.NhanVienID && x.TKNVAT == 1 || x.NgayTK >= startDay && x.NgayTK <= endDay && x.NVAT == 1 && x.TKNVAT == 1);
                }
            }
            else if (nd.IDChucVu == 3)
            {
                if (begind == null && endd == null)
                {
                    res = res.Where(x => x.NgayTK >= startDay && x.NgayTK <= endDay && x.TPAT == nd.NhanVienID && x.TKTPAT == 1 || x.NgayTK >= startDay && x.NgayTK <= endDay && x.TPAT == 1 && x.TKTPAT == 1);
                }
                else
                {
                    res = res.Where(x => x.NgayTK >= begind && x.NgayTK <= endd && x.TPAT == nd.NhanVienID && x.TKTPAT == 1 || x.NgayTK >= startDay && x.NgayTK <= endDay && x.TPAT == 1 && x.TKTPAT == 1);
                }
            }
            if (page == null) page = 1;
            int pageSize = 20;
            int pageNumber = ((int)(page ?? 1));
            return View(res.ToList().ToPagedList(pageNumber, pageSize));
        }
        public ActionResult Edit(int id, DateTime? begind, DateTime? endd)
        {
            var res = (from a in db_context.Uploads.Where(x=>x.IDUpload == id)
                       join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                       select new FilenewstaffValidation()
                       {
                           IDUpload = a.IDUpload,
                           PhongBanID = (int)a.PhongBanID,
                           TenPB = pb.TenPhongBan,
                           TenFile = (int)a.TenFile,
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

                       }).ToList();
            FilenewstaffValidation DO = new FilenewstaffValidation();

            if (res.Count > 0)
            {
                foreach (var a in res)
                {
                    DO.IDUpload = a.IDUpload;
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

                List<TinhTrangTrinhKy> pb = db_context.TinhTrangTrinhKies.OrderByDescending(x =>x.ID).ToList();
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
        public ActionResult Edit(FilenewstaffValidation _DO)
        {
            var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).SingleOrDefault();
            try
            {
                // Cập nhật phê duyệt (TP BP/NM, NV P. ATMT, TP P. ATMT)
                var IDUP = db_context.Uploads.Where(x => x.IDUpload == _DO.IDUpload).SingleOrDefault();
                var DK = db_context.DinhBienDKs.Where(x => x.PhongBanID == IDUP.PhongBanID && x.NgayXuat == IDUP.NgayTK).ToList();
                var TH = db_context.DinhBienTHs.Where(x => x.PhongBanID == IDUP.PhongBanID && x.NgayXuat == IDUP.NgayTK).ToList();
                var DKBS = db_context.DinhBienBS.Where(x => x.PhongBanID == IDUP.PhongBanID && x.NgayXuat == IDUP.NgayTK).ToList();
                var THBS = db_context.DinhBienBSTHs.Where(x => x.PhongBanID == IDUP.PhongBanID && x.NgayXuat == IDUP.NgayTK).ToList();
                if (nd.IDChucVu == 1)
                {
                    db_context.Upload_updateTPBP(_DO.IDUpload, _DO.GhiChu, _DO.TPBP, DateTime.Now);
                    TempData["msgSuccess"] = "<script>alert('Phê duyệt thành công');</script>";

                    if (_DO.TPBP == 0 && IDUP.TenFile == 1)
                    {
                        foreach (var delete in DK)
                        {
                            var ct = db_context.BHLDDKs.Where(x => x.DBDKID == delete.IDDBDK).ToList();
                            foreach (var xoa in ct)
                            {
                                db_context.BHLDDK_deleteAll(xoa.DBDKID);
                            }

                            db_context.DinhBienDK_delete(delete.IDDBDK);

                        }
                        db_context.Upload_updateTPBP(_DO.IDUpload, _DO.GhiChu, 2, DateTime.Now);
                    }
                    else if (_DO.TPBP == 0 && IDUP.TenFile == 2)
                    {
                        foreach (var delete in TH)
                        {
                            var ct = db_context.BHLDTHs.Where(x => x.DBTHID == delete.IDDBTH).ToList();
                            foreach (var xoa in ct)
                            {
                                db_context.BHLDTH_deleteAll(xoa.DBTHID);
                            }

                            db_context.DinhBienTH_delete(delete.IDDBTH);

                        }
                        db_context.Upload_updateTPBP(_DO.IDUpload, _DO.GhiChu, 2, DateTime.Now);
                    }
                    else if (_DO.TPBP == 0 && IDUP.TenFile == 3)
                    {
                        foreach (var delete in DKBS)
                        {
                            var ct = db_context.BHLDBS.Where(x => x.BSID == delete.IDBS).ToList();
                            foreach (var xoa in ct)
                            {
                                db_context.BHLDBS_deleteAll(xoa.BSID);
                            }

                            db_context.DinhBienBSTH_delete(delete.IDBS);

                        }
                        db_context.Upload_updateTPBP(_DO.IDUpload, _DO.GhiChu, 2, DateTime.Now);
                    }
                    else if (_DO.TPBP == 0 && IDUP.TenFile == 4)
                    {
                        foreach (var delete in THBS)
                        {
                            var ct = db_context.BHLDBSTHs.Where(x => x.BSTHID == delete.IDBSTH).ToList();
                            foreach (var xoa in ct)
                            {
                                db_context.BHLDTH_deleteAll(xoa.BSTHID);
                            }

                            db_context.DinhBienBSTH_delete(delete.IDBSTH);

                        }
                        db_context.Upload_updateTPBP(_DO.IDUpload, _DO.GhiChu, 2, DateTime.Now);
                    }
                }    
                else if(nd.IDChucVu == 2)
                {
                    db_context.Upload_updateNVAT(_DO.IDUpload, _DO.GhiChu, _DO.NVAT, DateTime.Now);
                    TempData["msgSuccess"] = "<script>alert('Phê duyệt thành công');</script>";

                    if (_DO.NVAT == 0 && IDUP.TenFile == 1)
                    {
                        foreach (var delete in DK)
                        {
                            var ct = db_context.BHLDDKs.Where(x => x.DBDKID == delete.IDDBDK).ToList();
                            foreach (var xoa in ct)
                            {
                                db_context.BHLDDK_deleteAll(xoa.DBDKID);
                            }

                            db_context.DinhBienDK_delete(delete.IDDBDK);

                        }
                        db_context.Upload_updateNVAT(_DO.IDUpload, _DO.GhiChu, 2, DateTime.Now);
                    }
                    else if (_DO.NVAT == 0 && IDUP.TenFile == 2)
                    {
                        foreach (var delete in TH)
                        {
                            var ct = db_context.BHLDTHs.Where(x => x.DBTHID == delete.IDDBTH).ToList();
                            foreach (var xoa in ct)
                            {
                                db_context.BHLDTH_deleteAll(xoa.DBTHID);
                            }

                            db_context.DinhBienTH_delete(delete.IDDBTH);

                        }
                        db_context.Upload_updateNVAT(_DO.IDUpload, _DO.GhiChu, 2, DateTime.Now);
                    }
                    else if (_DO.NVAT == 0 && IDUP.TenFile == 3)
                    {
                        foreach (var delete in DKBS)
                        {
                            var ct = db_context.BHLDBS.Where(x => x.BSID == delete.IDBS).ToList();
                            foreach (var xoa in ct)
                            {
                                db_context.BHLDBS_deleteAll(xoa.BSID);
                            }

                            db_context.DinhBienBSTH_delete(delete.IDBS);

                        }
                        db_context.Upload_updateNVAT(_DO.IDUpload, _DO.GhiChu, 2, DateTime.Now);
                    }
                    else if (_DO.NVAT == 0 && IDUP.TenFile == 4)
                    {
                        foreach (var delete in THBS)
                        {
                            var ct = db_context.BHLDBSTHs.Where(x => x.BSTHID == delete.IDBSTH).ToList();
                            foreach (var xoa in ct)
                            {
                                db_context.BHLDTH_deleteAll(xoa.BSTHID);
                            }

                            db_context.DinhBienBSTH_delete(delete.IDBSTH);

                        }
                        db_context.Upload_updateNVAT(_DO.IDUpload, _DO.GhiChu, 2, DateTime.Now);
                    }
                }    
                else if (nd.IDChucVu == 3)
                {
                    db_context.Upload_updateTPAT(_DO.IDUpload, _DO.GhiChu, _DO.TPAT, DateTime.Now);
                    TempData["msgSuccess"] = "<script>alert('Phê duyệt thành công');</script>";

                    if (_DO.TPAT == 0 && IDUP.TenFile == 1)
                    {
                        foreach (var delete in DK)
                        {
                            var ct = db_context.BHLDDKs.Where(x => x.DBDKID == delete.IDDBDK).ToList();
                            foreach (var xoa in ct)
                            {
                                db_context.BHLDDK_deleteAll(xoa.DBDKID);
                            }

                            db_context.DinhBienDK_delete(delete.IDDBDK);

                        }
                        db_context.Upload_updateTPAT(_DO.IDUpload, _DO.GhiChu, 2, DateTime.Now);
                    }
                    else if (_DO.TPAT == 0 && IDUP.TenFile == 2)
                    {
                        foreach (var delete in TH)
                        {
                            var ct = db_context.BHLDTHs.Where(x => x.DBTHID == delete.IDDBTH).ToList();
                            foreach (var xoa in ct)
                            {
                                db_context.BHLDTH_deleteAll(xoa.DBTHID);
                            }

                            db_context.DinhBienTH_delete(delete.IDDBTH);

                        }
                        db_context.Upload_updateTPAT(_DO.IDUpload, _DO.GhiChu, 2, DateTime.Now);
                    }
                    else if (_DO.TPAT == 0 && IDUP.TenFile == 3)
                    {
                        foreach (var delete in DKBS)
                        {
                            var ct = db_context.BHLDBS.Where(x => x.BSID == delete.IDBS).ToList();
                            foreach (var xoa in ct)
                            {
                                db_context.BHLDBS_deleteAll(xoa.BSID);
                            }

                            db_context.DinhBienBSTH_delete(delete.IDBS);

                        }
                        db_context.Upload_updateTPAT(_DO.IDUpload, _DO.GhiChu, 2, DateTime.Now);
                    }
                    else if (_DO.TPAT == 0 && IDUP.TenFile == 4)
                    {
                        foreach (var delete in THBS)
                        {
                            var ct = db_context.BHLDBSTHs.Where(x => x.BSTHID == delete.IDBSTH).ToList();
                            foreach (var xoa in ct)
                            {
                                db_context.BHLDTH_deleteAll(xoa.BSTHID);
                            }

                            db_context.DinhBienBSTH_delete(delete.IDBSTH);

                        }
                        db_context.Upload_updateTPAT(_DO.IDUpload, _DO.GhiChu, 2, DateTime.Now);
                    }
                }

                // Cập nhật danh sách phê duyệt
                var ID = db_context.Uploads.Where(x => x.IDUpload == _DO.IDUpload && x.TKTPBP == 1 && x.TKNVAT == 1 && x.TKTPAT == 1 || 
                                                  x.IDUpload == _DO.IDUpload && x.TPBP == 0 && x.TKTPBP == 0 && x.TKNVAT == 1 && x.TKTPAT == 1).SingleOrDefault();
                DateTime now = DateTime.Now;
                var startDate = new DateTime(now.Year, now.Month, 1);
                var endDate = startDate.AddMonths(1).AddDays(-1);

                if (ID != null)
                {
                    if (ID.TenFile == 1)
                    {
                        var UploadDK = db_context.DinhBienDKs.Where(x => x.NgayXuat == ID.NgayTK && x.PhongBanID == ID.PhongBanID).ToList();
                        foreach (var dk in UploadDK)
                        {
                            db_context.DinhBienDK_saveALLds(dk.IDDBDK, 1);
                        }

                         // Cập nhật danh sách đã trình ký
                        foreach (var item in UploadDK)
                        {
                            db_context.DinhBienTK_insert(item.IDDBDK, item.NhanSuID, item.PhongBanID, item.ToID, item.VTLVID, item.NgayXuat,1,0);
                            var CT = db_context.BHLDDKs.Where(x => x.DBDKID == item.IDDBDK).ToList();
                            foreach (var item2 in CT)
                            {
                                db_context.BHLDTK_insert(item2.DBDKID, item2.BHLDID, item2.Soluong, item2.Size, item2.GhiChu);
                            }
                        }

                    }
                    else if (ID.TenFile == 2)
                    {
                        var UploadTH = db_context.DinhBienTHs.Where(x => x.NgayXuat == ID.NgayTK && x.PhongBanID == ID.PhongBanID).ToList();
                        foreach (var dk in UploadTH)
                        {
                            db_context.DinhBienTH_saveAllds(dk.IDDBTH, 1);
                        }

                    }
                    else if (ID.TenFile == 3)
                    {
                        var UploadBSDK = db_context.DinhBienBS.Where(x => x.NgayXuat == ID.NgayTK && x.PhongBanID == ID.PhongBanID).ToList();
                        foreach (var dk in UploadBSDK)
                        {
                            db_context.DinhBienBS_saveALLds(dk.IDBS, 1);
                        }

                    }
                    else if (ID.TenFile == 4)
                    {
                        var UploadBSTH = db_context.DinhBienBSTHs.Where(x => x.NgayXuat == ID.NgayTK && x.PhongBanID == ID.PhongBanID).ToList();
                        foreach (var dk in UploadBSTH)
                        {
                            db_context.DinhBienBSTH_Saveds(dk.IDBSTH, 1);
                        }
                    }

                }

            }
            catch (Exception e)
            {

                TempData["msgSuccess"] = "<script>alert('Phê duyệt thất bại " + e.Message + " ');</script>";
            }

            return RedirectToAction("Index", "Signapproval", new { begind = _DO.Begind, endd = _DO.Endd });
        }
        public ActionResult Delete(int id)
        {
            try
            {

                db_context.Upload_delete(id);
            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Xóa dữ liệu thất bại: Vui lòng xóa chi tiết trang bị BHLĐ');</script>";
            }
            return RedirectToAction("Index", "Signapproval");
        }
        public ActionResult Approve_DK(FilenewstaffValidation _DO, int? id)
        {
            var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).SingleOrDefault();
            try
            {
                // Cập nhật phê duyệt (TP BP/NM, NV P. ATMT, TP P. ATMT)
                var IDUP = db_context.Uploads.Where(x => x.IDUpload == id).FirstOrDefault();
                //var DK = db_context.DinhBienDKs.Where(x => x.PhongBanID == IDUP.PhongBanID && x.NgayXuat == IDUP.NgayTK).ToList();
                if (nd.IDChucVu == 1|| (nd.IDChucVu == 3 && IDUP.TPBP == nd.NhanVienID))
                {
                    db_context.Upload_updateTPBP(id, IDUP.GhiChu ,1, DateTime.Now);
                  
                }
                else if (nd.IDChucVu == 2)
                {
                    db_context.Upload_updateNVAT(id, IDUP.GhiChu, 1, DateTime.Now);
                 
                }
                else if (nd.IDChucVu == 3)
                {
                    db_context.Upload_updateTPAT(id, IDUP.GhiChu, 1, DateTime.Now);
                
                }

                // Cập nhật danh sách phê duyệt
                var ID = db_context.Uploads.Where(x => x.IDUpload == id && x.TKTPBP == 1 && x.TKNVAT == 1 && x.TKTPAT == 1 ||
                                                  x.IDUpload == id && x.TPBP == 0 && x.TKTPBP == 0 && x.TKNVAT == 1 && x.TKTPAT == 1 ||
                                                  x.IDUpload == id && x.TKTPBP == 1 && x.TKNVAT == 1 && x.TPAT == 0 ||
                                                  x.IDUpload == id && x.TPBP == 0 && x.TKNVAT == 1 && x.TPAT == 0).SingleOrDefault();
                DateTime now = DateTime.Now;
                var startDate = new DateTime(now.Year, now.Month, 1);
                var endDate = startDate.AddMonths(1).AddDays(-1);

                if (ID != null)
                {
                    if (ID.TenFile == 1)
                    {
                        var UploadDK = db_context.DinhBienDKs.Where(x => x.NgayXuat == ID.NgayTK && x.PhongBanID == ID.PhongBanID).ToList();
                        foreach (var dk in UploadDK)
                        {
                            db_context.DinhBienDK_saveALLds(dk.IDDBDK, 2);
                        }

                        // Cập nhật danh sách đã trình ký
                        foreach (var item in UploadDK)
                        {
                            db_context.DinhBienTK_insert(item.IDDBDK, item.NhanSuID, item.PhongBanID, item.ToID, item.VTLVID, item.NgayXuat, 1, 0);
                            var CT = db_context.BHLDDKs.Where(x => x.DBDKID == item.IDDBDK).ToList();
                            foreach (var item2 in CT)
                            {
                                BHLDTK bHLDDK = new BHLDTK()
                                {
                                    DBTKID = item2.DBDKID,
                                    BHLDID = item2.BHLDID,
                                    Size = item2.Size,
                                    GhiChu = item2.GhiChu,
                                    Soluong = item2.Soluong
                                };
                                db_context.BHLDTKs.Add(bHLDDK);
                                db_context.SaveChanges();
                                //db_context.BHLDTK_insert(item2.DBDKID, item2.BHLDID, item2.Soluong, item2.Size, item2.GhiChu);
                            }
                        }

                    }
                    else if (ID.TenFile == 2)
                    {
                        var Upload_T = db_context.DinhBien_T.Where(x => x.NgayXuat == ID.NgayTK && x.PhongBanID == ID.PhongBanID).ToList();
                        foreach (var dk in Upload_T)
                        {
                            db_context.DinhBien_T_saveALLds(dk.IDDB_T, 2);
                        }
                    }
                    else if (ID.TenFile == 3)
                    {
                        var UploadTH = db_context.DinhBienTHs.Where(x => x.NgayXuat == ID.NgayTK && x.PhongBanID == ID.PhongBanID).ToList();
                        foreach (var dk in UploadTH)
                        {
                            db_context.DinhBienTH_saveAllds(dk.IDDBTH, 2);
                        }

                    }

                }

            }
            catch (Exception e)
            {

                TempData["msgSuccess"] = "<script>alert('Phê duyệt thất bại " + e.Message + " ');</script>";
            }

            return RedirectToAction("Index", "Signapproval", new { begind = _DO.Begind, endd = _DO.Endd });
        }

        public ActionResult Cancel_DK(FilenewstaffValidation _DO, int? id)
        {
            var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).SingleOrDefault();
            try
            {
                // Cập nhật phê duyệt (TP BP/NM, NV P. ATMT, TP P. ATMT)
                var IDUP = db_context.Uploads.Where(x => x.IDUpload == id).FirstOrDefault();
                var DK = db_context.DinhBienDKs.Where(x => x.PhongBanID == IDUP.PhongBanID && x.NgayXuat == IDUP.NgayTK).ToList();
                if (nd.IDChucVu == 1)
                {
                    db_context.Upload_updateTPBP(id, IDUP.GhiChu, 2, DateTime.Now);
                
                }
                else if (nd.IDChucVu == 2)
                {
                    db_context.Upload_updateNVAT(id, IDUP.GhiChu, 2, DateTime.Now);
                   
                }
                else if (nd.IDChucVu == 3)
                {
                    db_context.Upload_updateTPAT(id, IDUP.GhiChu, 2, DateTime.Now);
                   
                }
            }
            catch (Exception e)
            {

                TempData["msgSuccess"] = "<script>alert('Hủy phiếu thất bại " + e.Message + " ');</script>";
            }

            return RedirectToAction("Index", "Signapproval", new { begind = _DO.Begind, endd = _DO.Endd });
        }
    }
}