using PagedList;
using QLNT.Models;
using QLNT.Models.Protection;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QLNT.Controllers.Protection
{
    public class FileDurationController : Controller
    {
        QLNhaThauEntities db_context = new QLNhaThauEntities();
        // GET: FileDuration
        public ActionResult Index(int? page, int? IDPhongBan, DateTime? begind, DateTime? endd)

        {
            List<PhongBan> pb1 = db_context.PhongBans.ToList();
            if (IDPhongBan == null) IDPhongBan = 0;
            ViewBag.PBList = new SelectList(pb1, "IDPhongBan", "TenPhongBan", IDPhongBan);

            var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).SingleOrDefault();
            var pbt = db_context.PhongBans.Where(x => x.IDPhongBan == nd.NhanVien.IDPhongBan).SingleOrDefault();

            DateTime Now = DateTime.Now;
            DateTime startDay = new DateTime(Now.Year, Now.Month, 1);
            DateTime endDay = startDay.AddMonths(1).AddDays(-1);

            if (nd.IDQuyen == 1 || nd.IDQuyen == 13 || nd.IDQuyen == 8 || nd.IDChucVu == 3)
            {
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
                if(begind == null && endd == null)
                {
                    res = res.Where(x=>x.NgayTK >= startDay && x.NgayTK <= endDay);
                }   
                else
                {
                    res = res.Where(x => x.NgayTK >= begind && x.NgayTK <= endd);
                }
                if (page == null) page = 1;
                int pageSize = 20;
                int pageNumber = ((int)(page ?? 1));
                return View(res.ToList().ToPagedList(pageNumber, pageSize));
            }    
           else
            {
                var res = (from a in db_context.UploadDurations.Where(x => x.PhongBanID == pbt.IDPhongBan || x.PhongBanID == nd.BDAID)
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
                if (page == null) page = 1;
                int pageSize = 20;
                int pageNumber = ((int)(page ?? 1));
                return View(res.ToList().ToPagedList(pageNumber, pageSize));
            }    
        }

        public ActionResult Create(DateTime? begind, DateTime? endd)
        {
            List<PhongBan> pb = db_context.PhongBans.ToList();
            ViewBag.PBList = new SelectList(pb, "IDPhongBan", "TenPhongBan");

            List<LoaiTrangBi> tb = db_context.LoaiTrangBis.ToList();
            ViewBag.TBList = new SelectList(tb, "IDLTB", "TenLoai");

            return PartialView();
        }
        [HttpPost]
        public ActionResult Create(FileDurationValidation _DO)
        {
            var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).SingleOrDefault();
            var pbt = db_context.PhongBans.Where(x => x.IDPhongBan == nd.NhanVien.IDPhongBan).SingleOrDefault();
            try
            {
                string path = Server.MapPath("~/FileApprove/");
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
                string FileName = _DO.ApproveFile.FileName != null ? DateTime.Now.ToString("yyyyMMddHHmm") : "";

                string FileExtension = _DO.ApproveFile != null ? Path.GetExtension(_DO.ApproveFile.FileName) : "";

                if (_DO.ApproveFile != null)
                {
                    FileName = FileName.Trim() + FileExtension;
                    _DO.ApproveFile.SaveAs(path + FileName);
                    _DO.FilePath = "~/FileApprove/" + FileName;
                }
                db_context.UploadDuration_insert(_DO.PhongBanID, _DO.TenFile, _DO.FilePath, _DO.NgayTK, _DO.GhiChu, 0, 0, 0, 0, 0, 0);

                TempData["msgSuccess"] = "<script>alert('Thêm mới thành công');</script>";
            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Có lỗi khi thêm mới: " + e.Message + "');</script>";
            }

            return RedirectToAction("Index", "FileDuration", new { begind = _DO.Begind, endd = _DO.Endd, IDPhongBan = pbt.IDPhongBan });
        }

        public ActionResult Delete(int id, DateTime? begind, DateTime? endd)
        {
            var idth = db_context.UploadDurations.Where(x => x.IDUploadDuration == id).FirstOrDefault();
            int IDPhongBan = Convert.ToInt32(idth.PhongBanID);
            try
            {
                db_context.UploadDuration_delete(id);
            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Xóa dữ liệu thất bại');</script>";
            }
            return RedirectToAction("Index", "FileDuration", new { begind = begind, endd = endd, IDPhongBan = IDPhongBan});
        }
        public ActionResult Edit(int id)
        {
            var res = (from a in db_context.UploadDuration_searchByID(id)
                       join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                       select new FileDurationValidation()
                       {
                           IDUploadDuration = a.IDUploadDuration,
                           PhongBanID = (int)a.PhongBanID,
                           TenPB = pb.TenPhongBan,
                           TenFile = (int)a.TenFile,
                           FilePath = a.FilePath,
                           NgayTK = (DateTime)a.NgayTK,
                           GhiChu = a.GhiChu,
                           TPBP = (int?)a.TPBP??default,
                           NVAT = (int?)a.NVAT??default,
                           TPAT = (int?)a.TPAT??default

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
                    DO.TPBP = (int?)a.TPBP??default;
                    DO.NVAT = (int?)a.NVAT??default;
                    DO.TPAT = (int?)a.TPAT??default;
                }

                List<PhongBan> pb = db_context.PhongBans.ToList();
                ViewBag.PhongBanID = new SelectList(pb, "IDPhongBan", "TenPhongBan", DO.PhongBanID);

                List<TrangBiBHLD> tb = db_context.TrangBiBHLDs.ToList();
                ViewBag.TBList = new SelectList(tb, "IDLBHLD", "TenLoai", DO.TenFile);

                ViewBag.NTK = DO.NgayTK.ToString("yyyy-MM-dd");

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
            var idth = db_context.UploadDurations.Where(x => x.IDUploadDuration == _DO.IDUploadDuration).FirstOrDefault();
            int IDPhongBan = Convert.ToInt32(idth.PhongBanID);
            try
            {
                string path = Server.MapPath("~/FileApprove/");
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
                if (_DO.ApproveFile != null)
                {
                    string FileName = _DO.ApproveFile.FileName != null ? DateTime.Now.ToString("yyyyMMddHHmm") : "";

                    string FileExtension = _DO.ApproveFile != null ? Path.GetExtension(_DO.ApproveFile.FileName) : "";

                    if (_DO.ApproveFile != null)
                    {
                        FileName = FileName.Trim() + FileExtension;
                        _DO.ApproveFile.SaveAs(path + FileName);
                        _DO.FilePath = "~/FileApprove/" + FileName;
                    }

                }

                db_context.UploadDuration_update(_DO.IDUploadDuration, _DO.PhongBanID, _DO.TenFile, _DO.FilePath, _DO.NgayTK, _DO.GhiChu, _DO.TPBP, _DO.NVAT, _DO.TPAT);

                TempData["msgSuccess"] = "<script>alert('Cập nhập thành công');</script>";
            }
            catch (Exception e)
            {

                TempData["msgSuccess"] = "<script>alert('Cập nhập thất bại " + e.Message + " ');</script>";
            }

            return RedirectToAction("Index", "FileDuration");
        }

        public ActionResult EditApprove(int id, DateTime? begind, DateTime? endd)
        {
            var res = (from a in db_context.UploadDuration_searchByID(id)
                       join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                       select new FileDurationValidation()
                       {
                           IDUploadDuration = a.IDUploadDuration,
                           PhongBanID = (int)a.PhongBanID,
                           TenPB = pb.TenPhongBan,
                           TenFile = (int)a.TenFile,
                           FilePath = a.FilePath,
                           NgayTK = (DateTime)a.NgayTK,
                           GhiChu = a.GhiChu,
                           TPBP = (int)a.TPBP,
                           NVAT = (int)a.NVAT,
                           TPAT = (int)a.TPAT,
                           Begind = (DateTime)begind,
                           Endd = (DateTime)endd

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
                    DO.TPBP = (int)a.TPBP;
                    DO.NVAT = (int)a.NVAT;
                    DO.TPAT = (int)a.TPAT;
                    DO.Begind = (DateTime)begind;
                    DO.Endd = (DateTime)endd;
                }

                List<PhongBan> pb = db_context.PhongBans.ToList();
                ViewBag.PhongBanID = new SelectList(pb, "IDPhongBan", "TenPhongBan", DO.PhongBanID);

                List<TrangBiBHLD> tb = db_context.TrangBiBHLDs.ToList();
                ViewBag.TBList = new SelectList(tb, "IDLBHLD", "TenLoai", DO.TenFile);

                List<TinhTrangTrinhKy> tpbp = db_context.TinhTrangTrinhKies.OrderByDescending(x => x.ID).ToList();
                ViewBag.TPBP = new SelectList(tpbp, "ID", "TinhTrang");

                List<TinhTrangTrinhKy> nv = db_context.TinhTrangTrinhKies.OrderByDescending(x => x.ID).ToList();
                ViewBag.NVAT = new SelectList(nv, "ID", "TinhTrang");

                List<TinhTrangTrinhKy> at = db_context.TinhTrangTrinhKies.OrderByDescending(x => x.ID).ToList();
                ViewBag.TPAT = new SelectList(at, "ID", "TinhTrang");

                ViewBag.NTK = DO.NgayTK.ToString("yyyy-MM-dd");

            }
            else
            {
                return HttpNotFound();
            }
            return PartialView(DO);
        }
        [HttpPost]
        public ActionResult EditApprove(FileDurationValidation _DO)
        {
            var idth = db_context.UploadDurations.Where(x => x.IDUploadDuration == _DO.IDUploadDuration).FirstOrDefault();
            int IDPhongBan = Convert.ToInt32(idth.PhongBanID);
            try
            {
                string path = Server.MapPath("~/FileApprove/");
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
                if (_DO.ApproveFile != null)
                {
                    string FileName = _DO.ApproveFile.FileName != null ? DateTime.Now.ToString("yyyyMMddHHmm") : "";

                    string FileExtension = _DO.ApproveFile != null ? Path.GetExtension(_DO.ApproveFile.FileName) : "";

                    if (_DO.ApproveFile != null)
                    {
                        FileName = FileName.Trim() + FileExtension;
                        _DO.ApproveFile.SaveAs(path + FileName);
                        _DO.FilePath = "~/FileApprove/" + FileName;
                    }

                }

                db_context.UploadDuration_update(_DO.IDUploadDuration, _DO.PhongBanID, _DO.TenFile, _DO.FilePath, _DO.NgayTK, _DO.GhiChu, _DO.TPBP, _DO.NVAT, _DO.TPAT);

                TempData["msgSuccess"] = "<script>alert('Cập nhập thành công');</script>";
            }
            catch (Exception e)
            {

                TempData["msgSuccess"] = "<script>alert('Cập nhập thất bại " + e.Message + " ');</script>";
            }

            return RedirectToAction("Index", "FileDuration", new { begind = _DO.Begind, endd = _DO.Endd, IDPhongBan = IDPhongBan });
        }

        public ActionResult CheckInformation(int? id)
        {
            var IDCVKN = Models.MyAuthentication.IDPhongban.ToString();
            //TP BP/NM
            var TPBP = (from au in db_context.NguoiDungs.Where(x=>x.IDChucVu == 1)
                       select new CheckInforUser
                       {
                           IDNhanVien = (int)au.NhanVienID,
                           HoTen = au.NhanVien.HoTen + " : " + au.NhanVien.MaNV,
                       }).ToList();
            //NV ATMT
            var NVATMT = (from au in db_context.NguoiDungs.Where(x=>x.IDChucVu == 2)
                          select new CheckInforUser
                          {
                              IDNhanVien = (int)au.NhanVienID,
                              HoTen = au.NhanVien.HoTen + " : " + au.NhanVien.MaNV,
                          }).ToList(); ;
            //TP P. ATMT
            var TPPATMT  = (from au in db_context.NguoiDungs.Where(x => x.IDChucVu == 3)
                        select new CheckInforUser
                        {
                            IDNhanVien = (int)au.NhanVienID,
                            HoTen = au.NhanVien.HoTen + " : " + au.NhanVien.MaNV,
                        }).ToList();

            ViewBag.TPBPList = new SelectList(TPBP, "IDNhanVien", "HoTen");
            ViewBag.NVATMTList = new SelectList(NVATMT, "IDNhanVien", "HoTen");
            ViewBag.TPPATMTList = new SelectList(TPPATMT, "IDNhanVien", "HoTen");
            return PartialView();
        }
        [HttpPost]
        public ActionResult CheckInformation(FileDurationValidation _DO,int? id)
        {
            try
            {
                var Signer = db_context.UploadDuration_Signer(id, _DO.TPBP,0,null, _DO.NVAT, 0, null, _DO.TPAT,0, null);
                TempData["msgSuccess"] = "<script>alert('Trình ký thành công');</script>";
            }

            catch (Exception e)
            {
                TempData["msgSuccess"] = "<script>alert('Trình ký thất bại: " + e.Message + "');</script>";
            }
            return RedirectToAction("Index", "FileDuration");
        }
        public ActionResult Cancel(int? id)
        {
            try
            {
                var Signer = db_context.UploadDuration_Signer(id, 0, 0, null, 0,0,null,0,0,null);
                TempData["msgSuccess"] = "<script>alert('Hủy trình ký thành công');</script>";
            }
            catch (Exception e)
            {
                TempData["msgSuccess"] = "<script>alert('Hủy trình ký thất bại: " + e.Message + "');</script>";
            }
            return RedirectToAction("Index", "FileDuration");
        }
        public ActionResult Show(int? page, int? IDUploadDuration)

        {
            var res = (from a in db_context.UploadDurations.Where(x=>x.IDUploadDuration== IDUploadDuration)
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
            if (page == null) page = 1;
            int pageSize = 20;
            int pageNumber = ((int)(page ?? 1));
            return View(res.ToList().ToPagedList(pageNumber, pageSize));
        }
    }

}