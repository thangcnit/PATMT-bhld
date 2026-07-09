using PagedList;
using QLNT.Models;
using QLNT.Models.Protection;
using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Web.Mvc;
using Font = iTextSharp.text.Font;
using static iTextSharp.text.Font;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Rotativa;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Drawing.Diagrams;
using ClosedXML.Excel;
using System.Drawing;
using DocumentFormat.OpenXml.Spreadsheet;
//using Rotativa;

namespace QLNT.Controllers.Protection
{
    public class FilenewstaffController : Controller
    {
        QLNhaThauEntities db_context = new QLNhaThauEntities();
        // GET: Filenewstaff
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

            if (nd.IDQuyen == 1 || nd.IDQuyen == 13 || nd.IDQuyen == 8 || nd.IDChucVu == 3 || nd.IDChucVu == 4)
            {

                if (begind == null && endd == null && IDPhongBan == 0)
                {
                    res = res.Where(x => x.NgayTK >= startDay && x.NgayTK <= endDay);
                }
                else if(begind != null && endd != null && IDPhongBan == 0)
                {
                    res = res.Where(x => x.NgayTK >= begind && x.NgayTK <= endd);
                }
                else if (begind != null && endd != null && IDPhongBan != 0)
                {
                    res = res.Where(x => x.NgayTK >= begind && x.NgayTK <= endd && x.PhongBanID == IDPhongBan);
                }
            }
            else
            {
                if (nd.BDAID == IDPhongBan)
                {
                    if (begind == null && endd == null)
                    {
                        res = res.Where(x => x.NgayTK >= startDay && x.NgayTK <= endDay && x.PhongBanID == nd.BDAID);
                    }
                    else
                    {
                        res = res.Where(x => x.NgayTK >= begind && x.NgayTK <= endd && x.PhongBanID == nd.BDAID);
                    }
                }
                else
                {
                    if (begind == null && endd == null)
                    {
                        res = res.Where(x => x.NgayTK >= startDay && x.NgayTK <= endDay && x.PhongBanID == pbt.IDPhongBan);
                    }
                    else
                    {
                        res = res.Where(x => x.NgayTK >= begind && x.NgayTK <= endd && x.PhongBanID == pbt.IDPhongBan);
                    }
                }
           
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
            if(nd.IDChucVu == 1)
            {
                if (begind == null && endd == null)
                {
                    res = res.Where(x => x.NgayTK >= startDay && x.NgayTK <= endDay && x.TPBP == nd.NhanVienID);
                }
                else
                {
                    res = res.Where(x => x.NgayTK >= begind && x.NgayTK <= endd && x.TPBP == nd.NhanVienID);
                }
            }    
            else if(nd.IDChucVu == 2)
            {
                if (begind == null && endd == null)
                {
                    res = res.Where(x => x.NgayTK >= startDay && x.NgayTK <= endDay && x.NVAT == nd.NhanVienID);
                }
                else
                {
                    res = res.Where(x => x.NgayTK >= begind && x.NgayTK <= endd && x.NVAT == nd.NhanVienID);
                }
            }
            else if (nd.IDChucVu == 3)
            {
                if (begind == null && endd == null)
                {
                    res = res.Where(x => x.NgayTK >= startDay && x.NgayTK <= endDay && x.TPAT == nd.NhanVienID);
                }
                else
                {
                    res = res.Where(x => x.NgayTK >= begind && x.NgayTK <= endd && x.TPAT == nd.NhanVienID);
                }
            }
            if (page == null) page = 1;
            int pageSize = 20;
            int pageNumber = ((int)(page ?? 1));
            return View(res.ToList().ToPagedList(pageNumber, pageSize));
        }
        public ActionResult Create()
        {
            List<PhongBan> pb = db_context.PhongBans.ToList();
            ViewBag.PBList = new SelectList(pb, "IDPhongBan", "TenPhongBan");

            List<TrangBiBHLD> tb = db_context.TrangBiBHLDs.ToList();
            ViewBag.TBList = new SelectList(tb, "IDLBHLD", "TenLoai");

            return PartialView();
        }
        [HttpPost]
        public ActionResult Create(FilenewstaffValidation _DO)
        {
            
            try
            {

                var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).FirstOrDefault();
                if(nd.ChuKy == null) {
                    var ID_NV = db_context.NhanViens.Where(x => x.ID == nd.NhanVienID).FirstOrDefault();

                    TempData["msgSuccess"] = "<script>alert('Vui lòng cập nhật chứ ký CBNV: " + ID_NV.MaNV + ": " + ID_NV.HoTen + "');</script>";
                    return RedirectToAction("Index", "Filenewstaff");
                }
                if(_DO.TenFile == 1)
                {
                    var check_ = db_context.DinhBienDKs.Where(x => x.PhongBanID == _DO.PhongBanID && x.NgayXuat == _DO.NgayTK).Count();
                    if (check_ == 0)
                    {
                        TempData["msgSuccess"] = "<script>alert('Vui lòng kiểm tra lại ngày trình ký');</script>";
                        return RedirectToAction("Index", "Filenewstaff");
                    }
                }
                else if(_DO.TenFile == 2)
                {
                    var check_ = db_context.DinhBien_T.Where(x => x.PhongBanID == _DO.PhongBanID && x.NgayXuat == _DO.NgayTK).Count();
                    if (check_ == 0)
                    {
                        TempData["msgSuccess"] = "<script>alert('Vui lòng kiểm tra lại ngày trình ký');</script>";
                        return RedirectToAction("Index", "Filenewstaff");
                    }
                }   
                else if(_DO.TenFile == 3)
                {
                    var check_ = db_context.DinhBienTHs.Where(x => x.PhongBanID == _DO.PhongBanID && x.NgayXuat == _DO.NgayTK).Count();
                    if (check_ == 0)
                    {
                        TempData["msgSuccess"] = "<script>alert('Vui lòng kiểm tra lại ngày trình ký');</script>";
                        return RedirectToAction("Index", "Filenewstaff");
                    }
                }    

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

                    db_context.Upload_insert(_DO.PhongBanID, nd.NhanVienID, _DO.TenFile, _DO.FilePath, _DO.NgayTK, _DO.GhiChu, 0, 0, 0, 0, 0, 0);
                }
                else
                {
                    db_context.Upload_insert(_DO.PhongBanID, nd.NhanVienID, _DO.TenFile, null, _DO.NgayTK, _DO.GhiChu, 0, 0, 0, 0, 0, 0);
                }
                TempData["msgSuccess"] = "<script>alert('Thêm mới thành công');</script>";



            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Có lỗi khi thêm mới: " + e.Message + "');</script>";
            }

            return RedirectToAction("Index", "Filenewstaff");
        }
        public ActionResult Delete(int id, DateTime? begind, DateTime? endd)
        {
            var idt = db_context.Uploads.Where(x => x.IDUpload == id).FirstOrDefault();
            int IDPhongBan = Convert.ToInt32(idt.PhongBanID);
            try
            {
                db_context.Upload_delete(id);

                var DK = db_context.DinhBienDKs.Where(x => x.PhongBanID == idt.PhongBanID && x.NgayXuat == idt.NgayTK).ToList();
                foreach (var item in DK)
                {
                    db_context.DinhBienDK_saveALLds(item.IDDBDK, 0);
                }
            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Xóa dữ liệu thất bại');</script>";
            }
            return RedirectToAction("Index", "Filenewstaff", new { begind = begind, endd = endd, IDPhongBan = IDPhongBan });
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
        public ActionResult Edit(FilenewstaffValidation _DO)
        {
            var idt = db_context.Uploads.Where(x => x.IDUpload == _DO.IDUpload).FirstOrDefault();
            int IDPhongBan = Convert.ToInt32(idt.PhongBanID);
            try
            {
                string path = Server.MapPath("~/FileApprove/");
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
                if(_DO.ApproveFile != null)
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

                db_context.Upload_update(_DO.IDUpload,_DO.PhongBanID, idt.NhanVien_TK,_DO.TenFile, _DO.FilePath, _DO.NgayTK, _DO.GhiChu, _DO.TPBP,_DO.NVAT,_DO.TPAT);

                TempData["msgSuccess"] = "<script>alert('Cập nhập thành công');</script>";
            }
            catch (Exception e)
            {

                TempData["msgSuccess"] = "<script>alert('Cập nhập thất bại " + e.Message + " ');</script>";
            }

            return RedirectToAction("Index", "Filenewstaff", new { begind = _DO.Begind, endd = _DO.Endd, IDPhongBan = IDPhongBan });
        }

        public ActionResult EditApprove(int id, DateTime? begind, DateTime? endd)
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
                           TPBP = (int?)a.TPBP ?? default,
                           TKTPAT = (int?)a.TKTPAT ?? default,
                           NgayKDBP = (DateTime?)a.NgayKDBP ?? default,
                           NVAT = (int?)a.NVAT ?? default,
                           TKNVAT = (int?)a.TKNVAT ?? default,
                           NgayKDNVAT = (DateTime?)a.NgayKDNVAT ?? default,
                           TPAT = (int?)a.TPAT ?? default,
                           TKTPBP = (int?)a.TKTPBP ?? default,
                           NgayKDTPAT = (DateTime?)a.NgayKDTPAT ?? default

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

                List<PhongBan> pb = db_context.PhongBans.ToList();
                ViewBag.PhongBanID = new SelectList(pb, "IDPhongBan", "TenPhongBan", DO.PhongBanID);

                List<TrangBiBHLD> tb = db_context.TrangBiBHLDs.ToList();
                ViewBag.TBList = new SelectList(tb, "IDLBHLD", "TenLoai", DO.TenFile);

                List<TinhTrangTrinhKy> tpbp = db_context.TinhTrangTrinhKies.OrderByDescending(x => x.ID).ToList();
                ViewBag.TKTPBP = new SelectList(tpbp, "ID", "TinhTrang", DO.TKTPBP);

                List<TinhTrangTrinhKy> nv = db_context.TinhTrangTrinhKies.OrderByDescending(x => x.ID).ToList();
                ViewBag.TKNVAT = new SelectList(nv, "ID", "TinhTrang", DO.TKNVAT);

                List<TinhTrangTrinhKy> at = db_context.TinhTrangTrinhKies.OrderByDescending(x => x.ID).ToList();
                ViewBag.TKTPAT = new SelectList(at, "ID", "TinhTrang", DO.TKTPAT);

                ViewBag.NTK = DO.NgayTK.ToString("yyyy-MM-dd");

            }
            else
            {
                return HttpNotFound();
            }
            return PartialView(DO);
        }
        [HttpPost]
        public ActionResult EditApprove(FilenewstaffValidation _DO)
        {
            var IDUpload = db_context.Uploads.Where(x => x.IDUpload == _DO.IDUpload).FirstOrDefault();
            try
            {
                if(_DO.TKTPBP == 1)
                {
                    db_context.Upload_updateTPBP(_DO.IDUpload, _DO.GhiChu, _DO.TKTPBP, DateTime.Now);
                }    
                else
                {
                    db_context.Upload_updateTPBP(_DO.IDUpload, _DO.GhiChu, _DO.TKTPBP, null);
                }
                if (_DO.TKNVAT == 1)
                {
                    db_context.Upload_updateNVAT(_DO.IDUpload, _DO.GhiChu, _DO.TKNVAT, DateTime.Now);
                }
                else
                {
                    db_context.Upload_updateNVAT(_DO.IDUpload, _DO.GhiChu, _DO.TKNVAT, null);
                }
                if (_DO.TKTPAT == 1)
                {
                    db_context.Upload_updateTPAT(_DO.IDUpload, _DO.GhiChu, _DO.TKTPAT, DateTime.Now);
                }
                else
                {
                    db_context.Upload_updateTPAT(_DO.IDUpload, _DO.GhiChu, _DO.TKTPAT, null);
                }

              
                TempData["msgSuccess"] = "<script>alert('Cập nhập thành công');</script>";
            }
            catch (Exception e)
            {

                TempData["msgSuccess"] = "<script>alert('Cập nhập thất bại " + e.Message + " ');</script>";
            }

            return RedirectToAction("Index", "Filenewstaff");
        }

        public ActionResult CheckInformation(int? id, int? idpb)
        {
            var IDCVKN = Models.MyAuthentication.IDPhongban.ToString();
            var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).SingleOrDefault();
            var pbt = db_context.PhongBans.Where(x => x.IDPhongBan == nd.NhanVien.IDPhongBan).SingleOrDefault();
            //TP BP/NM
            var TPBP = (from au in db_context.NguoiDungs.Where(x => x.IDChucVu == 1)
                        select new CheckInforUser
                        {
                            IDNhanVien = (int)au.NhanVienID,
                            HoTen = au.NhanVien.HoTen + " : " + au.NhanVien.MaNV,
                        }).ToList();
            //NV ATMT
            var NVATMT = (from au in db_context.NguoiDungs.Where(x => x.IDChucVu == 2)
                          select new CheckInforUser
                          {
                              IDNhanVien = (int)au.NhanVienID,
                              HoTen = au.NhanVien.HoTen + " : " + au.NhanVien.MaNV,
                          }).ToList(); ;
            //TP P. ATMT
            var TPPATMT = (from au in db_context.NguoiDungs.Where(x => x.IDChucVu == 3)
                           select new CheckInforUser
                           {
                               IDNhanVien = (int)au.NhanVienID,
                               HoTen = au.NhanVien.HoTen + " : " + au.NhanVien.MaNV,
                           }).ToList();

            ViewBag.TPBPList = new SelectList(TPBP, "IDNhanVien", "HoTen");
            ViewBag.NVATMTList = new SelectList(NVATMT, "IDNhanVien", "HoTen");
            ViewBag.TPPATMTList = new SelectList(TPPATMT, "IDNhanVien", "HoTen");
            ViewBag.IDPhongBan = idpb;
            return PartialView();
        }
        [HttpPost]
        public ActionResult CheckInformation(FileDurationValidation _DO, int? id)
        {
            try
            {
                if(_DO.TPBP != 0)
                {
                    var ID_NV = db_context.NhanViens.Where(x => x.ID == _DO.TPBP).FirstOrDefault();
                    var Check_= db_context.NguoiDungs.Where(x=>x.TenDangNhap == ID_NV.MaNV).FirstOrDefault();
                    if (Check_.ChuKy == null)
                    {
                        TempData["msgSuccess"] = "<script>alert('Vui lòng cập nhật chứ ký CBNV: " + ID_NV.MaNV +": "+ ID_NV.HoTen + "');</script>";
                        return RedirectToAction("Index", "Filenewstaff");
                    }
                }
                if (_DO.NVAT != 0)
                {
                    var ID_NV = db_context.NhanViens.Where(x => x.ID == _DO.NVAT).FirstOrDefault();
                    var Check_ = db_context.NguoiDungs.Where(x => x.TenDangNhap == ID_NV.MaNV).FirstOrDefault();
                    if (Check_.ChuKy == null)
                    {
                        TempData["msgSuccess"] = "<script>alert('Vui lòng cập nhật chứ ký CBNV: " + ID_NV.MaNV + ": " + ID_NV.HoTen + "');</script>";
                        return RedirectToAction("Index", "Filenewstaff");
                    }
                }
                if (_DO.TPAT != 0)
                {
                    var ID_NV = db_context.NhanViens.Where(x => x.ID == _DO.TPAT).FirstOrDefault();
                    var Check_ = db_context.NguoiDungs.Where(x => x.TenDangNhap == ID_NV.MaNV).FirstOrDefault();
                    if (Check_.ChuKy == null)
                    {
                        TempData["msgSuccess"] = "<script>alert('Vui lòng cập nhật chứ ký CBNV: " + ID_NV.MaNV + ": " + ID_NV.HoTen + "');</script>";
                        return RedirectToAction("Index", "Filenewstaff");
                    }

                }

                var Signer = db_context.Upload_Signer(id, _DO.TPBP,0,null, _DO.NVAT, 0, null, _DO.TPAT, 0, null);


                //Insert danh sách để cập nhật thiếu tồn
                var DO = db_context.Uploads.Where (x=>x.IDUpload == id).FirstOrDefault();
                if (DO.TenFile == 1)
                {
                    var DK = db_context.DinhBienDKs.Where(x => x.PhongBanID == DO.PhongBanID && x.NgayXuat == DO.NgayTK).ToList();
                    foreach (var item in DK)
                    {
                        db_context.DinhBienDK_saveALLds(item.IDDBDK, 1);
                    }

                    TempData["msgSuccess"] = "<script>alert('Trình ký thành công');</script>";
                }
                else if (DO.TenFile == 2)
                {
                    var DK = db_context.DinhBien_T.Where(x => x.PhongBanID == DO.PhongBanID && x.NgayXuat == DO.NgayTK).ToList();
                    foreach (var item in DK)
                    {
                        db_context.DinhBien_T_saveALLds(item.IDDB_T, 1);
                    }

                    TempData["msgSuccess"] = "<script>alert('Trình ký thành công');</script>";
                }
                else if (DO.TenFile == 3)
                {
                    var TH = db_context.DinhBienTHs.Where(x => x.PhongBanID == DO.PhongBanID && x.NgayXuat == DO.NgayTK).ToList();
                    foreach (var item in TH)
                    {
                        db_context.DinhBienTH_saveAllds(item.IDDBTH, 1);
                    }

                    TempData["msgSuccess"] = "<script>alert('Trình ký thành công');</script>";
                }

            }

            catch (Exception e)
            {
                TempData["msgSuccess"] = "<script>alert('Trình ký thất bại: " + e.Message + "');</script>";
            }
            return RedirectToAction("Index", "Filenewstaff");
        }
        public ActionResult Cancel(int? id)
        {
            try
            {
                var Signer = db_context.Upload_Signer(id, 0, 0,null,0, 0,null,0,0,null);

                var DO = db_context.Uploads.Where(x => x.IDUpload == id).FirstOrDefault();
                if(DO.TenFile == 1)
                {
                    var DK = db_context.DinhBienDKs.Where(x => x.PhongBanID == DO.PhongBanID && x.NgayXuat == DO.NgayTK).ToList();
                    foreach (var item in DK)
                    {
                        db_context.DinhBienDK_saveALLds(item.IDDBDK, 0);
                    }
                }    
                else if(DO.TenFile == 2)
                {
                    var DK = db_context.DinhBien_T.Where(x => x.PhongBanID == DO.PhongBanID && x.NgayXuat == DO.NgayTK).ToList();
                    foreach (var item in DK)
                    {
                        db_context.DinhBien_T_saveALLds(item.IDDB_T, 0);
                    }
                }
                else if(DO.TenFile == 3)
                {
                    var DK = db_context.DinhBienTHs.Where(x => x.PhongBanID == DO.PhongBanID && x.NgayXuat == DO.NgayTK).ToList();
                    foreach (var item in DK)
                    {
                        db_context.DinhBienTH_saveAllds(item.IDDBTH, 0);
                    }
                }    
                TempData["msgSuccess"] = "<script>alert('Hủy trình ký thành công');</script>";
            }
            catch (Exception e)
            {
                TempData["msgSuccess"] = "<script>alert('Hủy trình ký thất bại: " + e.Message + "');</script>";
            }
            return RedirectToAction("Index", "Filenewstaff");
        }

        //Xuất Excel danh sách định kỳ sau khi ký duyệt 
        private List<Demarcation_WarehouseValidation> GetDemarcation(int? IDPhongBan, DateTime? begind, DateTime? endd)
        {
            List<PhongBan> pb1 = db_context.PhongBans.ToList();
            if (IDPhongBan == null) IDPhongBan = 0;
            ViewBag.PBList = new SelectList(pb1, "IDPhongBan", "TenPhongBan", IDPhongBan);

            var res = (from a in db_context.DinhBienTKs
                       join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                       join ns in db_context.NhanViens on a.NhanSuID equals ns.ID
                       join vt in db_context.ViTriTheoDinhBiens on a.VTLVID equals vt.IDVT into ulist4
                       from vt in ulist4.DefaultIfEmpty()
                       join to in db_context.ToTheoDinhBiens on a.ToID equals to.IDT into ulist2
                       from to in ulist2.DefaultIfEmpty()
                       join tt in db_context.TinhTrangNBHLDs on a.TinhTrangNĐ equals tt.IDNBHLD
                       where (a.PhongBanID == IDPhongBan && a.NgayXuat >= begind && a.NgayXuat <= endd)
                       select new Demarcation_WarehouseValidation()
                       {
                           IDDSTK = a.IDDSTK,
                           NhanSuID = (int)a.NhanSuID,
                           MaNV = ns.MaNV,
                           HoTen = ns.HoTen,
                           PhongBanID = (int)a.PhongBanID,
                           TenPhongBan = pb.TenPhongBan,
                           VTLVID = (int?)a.VTLVID ?? default,
                           TenVTLV = vt.TenViTri ?? default,
                           NgayXuat = (DateTime)a.NgayXuat,
                           TinhTrangID = (int)a.TinhTrangID,
                           TinhTrangNĐ = (int)a.TinhTrangNĐ,
                           TenTT = tt.TenTT,
                           ToID = (int?)a.ToID ?? default,
                           TenTo = to.TenTo ?? default
                       }).OrderBy(x => x.NhanSuID).ToList();
            return res;
        }
        private List<PeriodicdetailsValidation> GetDetai(int id)
        {

            var res = (from a in db_context.BHLDTKs.Where(x => x.DBTKID == id)
                       join dk in db_context.DinhBienTKs on a.DBTKID equals dk.IDDSTK
                       join bhld in db_context.TrangBiDKs on a.BHLDID equals bhld.IDTBDK
                       join s in db_context.Sizes on a.Size equals s.IDSize into ulist1
                       from s in ulist1.DefaultIfEmpty()
                       select new PeriodicdetailsValidation()
                       {
                           IDBHLDTK = a.IDBHLDTK,
                           DBTKID = (int)a.DBTKID,
                           PhongBanID = (int)dk.PhongBanID,
                           BHLDID = (int)a.BHLDID,
                           TenBHLD = bhld.TenTrangBi,
                           Soluong = (int)a.Soluong,
                           Size = (int?)a.Size ?? default,
                           TenSize = s.TenSize
                       }).ToList();
            return res;

        }
        private List<PeriodicequipmentValidation> GetEquipment()
        {
            var res = (from a in db_context.TrangBiDKs
                       select new PeriodicequipmentValidation()
                       {
                           IDTBDK = a.IDTBDK,
                           TenTrangBi = a.TenTrangBi
                       }).ToList();

            return res;
        }
        public ActionResult ExportToExcel(int? IDUpload)
        {
            var IDUpLoad = db_context.Uploads.Where(x => x.IDUpload == IDUpload).FirstOrDefault();
            int IDPhongBan = Convert.ToInt32(IDUpLoad.PhongBanID);
            int checkID = 0;
            try
            {

                string fileNamemau = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\DS_PD.xlsx";
                string fileNamemaunew = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\DS_PD_Temp.xlsx";
                XLWorkbook Workbook = new XLWorkbook(fileNamemau);
                IXLWorksheet Worksheet = Workbook.Worksheet("DK");
                List<Demarcation_WarehouseValidation> Data = GetDemarcation(IDPhongBan, IDUpLoad.NgayTK, IDUpLoad.NgayTK);
                List<PeriodicdetailsValidation> Detai = null;
                List<PeriodicequipmentValidation> Equipment = GetEquipment();
                List<int> al = new List<int>();

                var CheckDBDK = db_context.DinhBienTKs.Where(x => x.PhongBanID == IDPhongBan && x.NgayXuat >= IDUpLoad.NgayTK && x.NgayXuat <= IDUpLoad.NgayTK).OrderBy(x => x.NhanSuID).ToList();
                foreach (var dbdk in CheckDBDK)
                {
                    var TB = db_context.BHLDTKs.Where(x => x.DBTKID == dbdk.IDDSTK).ToList();

                    foreach (var tb in TB)
                    {
                        checkID = (int)tb.DBTKID;
                        var CheckTB = db_context.BHLDTKs.Where(x => x.BHLDID == tb.BHLDID && x.DBTKID == tb.DBTKID).FirstOrDefault();
                        al.Add((int)CheckTB.BHLDID);
                    }

                }
                int row = 6, stt = 0, icol = 1;
                int iclo_in = 0;
                if (Data.Count > 0)
                {
                    List<int> distinct = al.Distinct().ToList();
                    foreach (var check in distinct)
                    {
                        foreach (var item2 in Equipment)
                        {
                            if (item2.IDTBDK == check)
                            {
                                icol++;
                                Worksheet.Cell(row = 5, (icol + 5)).Value = item2.TenTrangBi;
                                Worksheet.Cell(row = 5, (icol + 5)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row = 5, (icol + 5)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                Worksheet.Cell(row = 5, (icol + 5)).Style.Alignment.WrapText = true;
                                Worksheet.Cell(row = 5, (icol + 5)).Style.Font.Bold = true;
                                Worksheet.Range (Worksheet.Cell(row = 5, (icol + 5)), Worksheet.Cell(row = 5, (icol + 6))).Merge();
                                //Worksheet.Cell(row = 5, (icol + 3)).MergedRange();

                                //icol++;
                                Worksheet.Cell(row = 6, (icol + 5)).Value = "Số lượng";
                                Worksheet.Cell(row = 6, (icol + 5)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row = 6, (icol + 5)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                Worksheet.Cell(row = 6, (icol + 5)).Style.Font.Bold = true;
                                Worksheet.Cell(row = 6, (icol + 5)).Style.Alignment.WrapText = true;

                                ////////////icol++;
                                Worksheet.Cell(row = 6, (icol + 6)).Value = "Size";
                                Worksheet.Cell(row = 6, (icol + 6)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row = 6, (icol + 6)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                Worksheet.Cell(row = 6, (icol + 6)).Style.Font.Bold = true;
                                Worksheet.Cell(row = 6, (icol + 6)).Style.Alignment.WrapText = true;

                                icol++;
                                iclo_in = icol + 4;
                                //row++;
                            }


                        }
                    }

                    foreach (var item in Data)
                    {

                        row++; stt++; icol = 1;

                        Detai = GetDetai(item.IDDSTK);

                        Worksheet.Cell(row, icol).Value = stt;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        //Worksheet.Range("A7","B7").Merge();

                        icol++;

                        Worksheet.Cell(row, icol).Value = item.MaNV;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                        //Worksheet.Range("C7", "D7").Merge();

                        icol++;
                        Worksheet.Cell(row, icol).Value = item.HoTen;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                        //Worksheet.Range(row, icol, (row + ChiTiet.Count), icol).Merge();

                        icol++;
                        Worksheet.Cell(row, icol).Value = item.TenVTLV;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                        //Worksheet.Range(row, icol, (row + ChiTiet.Count), icol).Merge();
                      
                        foreach (var item1 in Detai)
                        {
                            int icol1 = 1;

                            foreach (var item2 in Equipment)
                            {
                                var res = Worksheet.Cell(5, (icol1 + 6)).Value.ToString();
                                icol1++;
                                if (res == item1.TenBHLD)
                                {
                                    if (item1.TenBHLD != null && item1.Size != null || item1.TenBHLD != null && item1.Size != 0)
                                    {
                                        //icol++;
                                        Worksheet.Cell(row, (icol1 + 5)).Value = item1.Soluong;
                                        Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.WrapText = true;

                                        icol++;
                                        Worksheet.Cell(row, (icol1 + 6)).Value = item1.TenSize;
                                        Worksheet.Cell(row, (icol1 + 6)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 6)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 6)).Style.Alignment.WrapText = true;
                                        icol++;
                                       
                                    }
                                    else
                                    {
                                        Worksheet.Cell(row, (icol1 + 5)).Value = item1.Soluong;
                                        Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.WrapText = true;

                                        icol++;
                                        Worksheet.Cell(row, (icol1 + 6)).Value = "Không Size";
                                        Worksheet.Cell(row, (icol1 + 6)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 6)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 6)).Style.Alignment.WrapText = true;
                                        icol++;
                                    }
                                    break;
                                }
                                icol1++;

                            }

                        }

                    }
                 
                    int ChuKy = iclo_in / 3;

                    // Xử lý xuất kèm chữ ký khi phê duyệt
                     if (IDUpLoad.TPBP == 0 && IDUpLoad.TKNVAT == 1 && IDUpLoad.TPAT == 0 )
                    {
                        //Merge vị trí làm việc

                        var ID_NVAT = db_context.NhanViens.Where(x => x.ID == IDUpLoad.NVAT).FirstOrDefault();
                        var NVAT = db_context.NguoiDungs.Where(x => x.TenDangNhap == ID_NVAT.MaNV).FirstOrDefault();
                        var imagePath_NVAT = AppDomain.CurrentDomain.BaseDirectory + @Url.Content("~/UploadedFiles/" + System.IO.Path.GetFileName(NVAT.ChuKy));
                        Worksheet.Range(Worksheet.Cell(row + 2, 2), Worksheet.Cell(row + 3, ChuKy)).Merge();
                        Worksheet.Range(Worksheet.Cell(row + 2, 2), Worksheet.Cell(row + 3, ChuKy)).Value = "P.ATMT";
                        Worksheet.Range(Worksheet.Cell(row + 2, 2), Worksheet.Cell(row + 3, ChuKy)).Style.Font.SetFontSize(12);
                        Worksheet.Range(Worksheet.Cell(row + 2, 2), Worksheet.Cell(row + 3, ChuKy)).Style.Font.Bold = true;

                        //Merge ảnh chữ ký
                        Worksheet.Range(Worksheet.Cell(row + 4, 2), Worksheet.Cell(row + 6, ChuKy)).Merge();
                        if (NVAT.ChuKy != null)
                        {

                            var image = Worksheet.AddPicture(imagePath_NVAT)
                           .MoveTo(Worksheet.Cell(row + 4, 2))
                           .Scale(0.3);
                            image.Height = 50;
                            image.Width = 100;
                            Worksheet.Cell(row + 4, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            Worksheet.Cell(row + 4, 2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        }
                        else
                        {
                            var imagePath = AppDomain.CurrentDomain.BaseDirectory + @"Content\assets\images\logoExport.png";
                            var image = Worksheet.AddPicture(imagePath)
                         .MoveTo(Worksheet.Cell(row + 4, 2))
                         .Scale(0.3);
                            image.Height = 50;
                            image.Width = 100;
                            Worksheet.Cell(row + 4, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            Worksheet.Cell(row + 4, 2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        }

                        //Merge tên người duyệt
                        Worksheet.Range(Worksheet.Cell(row + 7, 2), Worksheet.Cell(row + 8, ChuKy)).Merge();
                        Worksheet.Range(Worksheet.Cell(row + 7, 2), Worksheet.Cell(row + 8, ChuKy)).Value = ID_NVAT.HoTen;
                        Worksheet.Range(Worksheet.Cell(row + 7, 2), Worksheet.Cell(row + 8, ChuKy)).Style.Font.SetFontSize(12);
                        Worksheet.Range(Worksheet.Cell(row + 7, 2), Worksheet.Cell(row + 8, ChuKy)).Style.Font.Bold = true;

                        //Merge vị trí làm việc
                        Worksheet.Range(Worksheet.Cell(row + 2, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 3, iclo_in)).Merge();
                        Worksheet.Range(Worksheet.Cell(row + 2, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 3, iclo_in)).Value = "Người lập";
                        Worksheet.Range(Worksheet.Cell(row + 2, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 3, iclo_in)).Style.Font.SetFontSize(12);
                        Worksheet.Range(Worksheet.Cell(row + 2, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 3, iclo_in)).Style.Font.Bold = true;

                        var ID_NL = db_context.NhanViens.Where(x => x.ID == IDUpLoad.NhanVien_TK).FirstOrDefault();
                        if (ID_NL != null)
                        {
                            var NL = db_context.NguoiDungs.Where(x => x.TenDangNhap == ID_NL.MaNV).FirstOrDefault();
                            Worksheet.Range(Worksheet.Cell(row + 4, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 6, iclo_in)).Merge();
                            var imagePath_NL = AppDomain.CurrentDomain.BaseDirectory + @Url.Content("~/UploadedFiles/" + System.IO.Path.GetFileName(NL.ChuKy));
                            //Merge ảnh chữ ký
                            if (NL.ChuKy != null)
                            {
                                var image = Worksheet.AddPicture(imagePath_NL)
                                          .MoveTo(Worksheet.Cell(row + 4, (ChuKy + ChuKy) + 1))
                                          .Scale(0.3);
                                image.Height = 50;
                                image.Width = 100;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                                //Merge ảnh chữ ký
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Merge();
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Value = ID_NL.HoTen;
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Font.SetFontSize(12);
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Font.Bold = true;
                            }

                        }
                        else
                        {
                            Worksheet.Range(Worksheet.Cell(row + 4, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 6, iclo_in)).Merge();
                            var imagePath = AppDomain.CurrentDomain.BaseDirectory + @"Content\assets\images\logoExport.png";
                            var image = Worksheet.AddPicture(imagePath)
                                     .MoveTo(Worksheet.Cell(row + 4, (ChuKy + ChuKy) + 1))
                                     .Scale(0.3);
                            image.Height = 50;
                            image.Width = 100;
                            Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                            var BP_NM = db_context.PhongBans.Where(x => x.IDPhongBan == IDUpLoad.PhongBanID).FirstOrDefault();
                            //Merge ảnh chữ ký
                            Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Merge();
                            Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Value = BP_NM.TenPhongBan;
                            Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Font.SetFontSize(12);
                            Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Font.Bold = true;
                        }
                    }
                    else if (IDUpLoad.TKTPBP == 1 && IDUpLoad.TKNVAT == 1 && IDUpLoad.TKTPAT == 1 )
                    {
                        //Merge vị trí làm việc
                        var ID_TPAT = db_context.NhanViens.Where(x => x.ID == IDUpLoad.TPAT).FirstOrDefault();
                        var TP_ATMT = db_context.NguoiDungs.Where(x => x.TenDangNhap == ID_TPAT.MaNV).FirstOrDefault();
                        var imagePath_TPAT = AppDomain.CurrentDomain.BaseDirectory + @Url.Content("~/UploadedFiles/" + System.IO.Path.GetFileName(TP_ATMT.ChuKy));


                        var ID_NVAT = db_context.NhanViens.Where(x => x.ID == IDUpLoad.NVAT).FirstOrDefault();
                        var NVAT = db_context.NguoiDungs.Where(x => x.TenDangNhap == ID_NVAT.MaNV).FirstOrDefault();
                        var imagePath_NVAT = AppDomain.CurrentDomain.BaseDirectory + @Url.Content("~/UploadedFiles/" + System.IO.Path.GetFileName(NVAT.ChuKy));



                        Worksheet.Range(Worksheet.Cell(row + 2, 2), Worksheet.Cell(row + 3, ChuKy)).Merge();
                        Worksheet.Range(Worksheet.Cell(row + 2, 2), Worksheet.Cell(row + 3, ChuKy)).Value = "T/P P.ATMT";
                        Worksheet.Range(Worksheet.Cell(row + 2, 2), Worksheet.Cell(row + 3, ChuKy)).Style.Font.SetFontSize(12);
                        Worksheet.Range(Worksheet.Cell(row + 2, 2), Worksheet.Cell(row + 3, ChuKy)).Style.Font.Bold = true;

                        if (NVAT.ChuKy != null)
                        {
                            var image = Worksheet.AddPicture(imagePath_NVAT)
                           .MoveTo(Worksheet.Cell(row + 2, 3))
                           .Scale(0.3);
                            image.Height = 15;
                            image.Width = 30;
                            Worksheet.Cell(row + 4, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            Worksheet.Cell(row + 4, 2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        }


                        //Merge ảnh chữ ký
                        Worksheet.Range(Worksheet.Cell(row + 4, 2), Worksheet.Cell(row + 6, ChuKy)).Merge();
                        if (TP_ATMT.ChuKy != null)
                        {
                            var image = Worksheet.AddPicture(imagePath_TPAT)
                           .MoveTo(Worksheet.Cell(row + 4, 2))
                           .Scale(0.3);
                            image.Height = 50;
                            image.Width = 100;
                            Worksheet.Cell(row + 4, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            Worksheet.Cell(row + 4, 2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        }
                        else
                        {
                            var imagePath = AppDomain.CurrentDomain.BaseDirectory + @"Content\assets\images\logoExport.png";
                            var image = Worksheet.AddPicture(imagePath)
                         .MoveTo(Worksheet.Cell(row + 4, 2))
                         .Scale(0.3);
                            image.Height = 50;
                            image.Width = 100;
                            Worksheet.Cell(row + 4, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            Worksheet.Cell(row + 4, 2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        }

                        //Merge tên người duyệt
                        Worksheet.Range(Worksheet.Cell(row + 7, 2), Worksheet.Cell(row + 8, ChuKy)).Merge();
                        Worksheet.Range(Worksheet.Cell(row + 7, 2), Worksheet.Cell(row + 8, ChuKy)).Value = ID_TPAT.HoTen;
                        Worksheet.Range(Worksheet.Cell(row + 7, 2), Worksheet.Cell(row + 8, ChuKy)).Style.Font.SetFontSize(12);
                        Worksheet.Range(Worksheet.Cell(row + 7, 2), Worksheet.Cell(row + 8, ChuKy)).Style.Font.Bold = true;


                        //Merge vị trí làm việc
                        var ID_TPBP = db_context.NhanViens.Where(x => x.ID == IDUpLoad.TPBP).FirstOrDefault();
                        if (ID_TPBP != null)
                        {
                            var TP_BP = db_context.NguoiDungs.Where(x => x.TenDangNhap == ID_TPBP.MaNV).FirstOrDefault();
                            var imagePath_BP = AppDomain.CurrentDomain.BaseDirectory + @Url.Content("~/UploadedFiles/" + System.IO.Path.GetFileName(TP_BP.ChuKy));

                            Worksheet.Range(Worksheet.Cell(row + 2, ChuKy + 1), Worksheet.Cell(row + 3, ChuKy + ChuKy)).Merge();
                            Worksheet.Range(Worksheet.Cell(row + 2, ChuKy + 1), Worksheet.Cell(row + 3, ChuKy + ChuKy)).Value = "T/P BP/NM";
                            Worksheet.Range(Worksheet.Cell(row + 2, ChuKy + 1), Worksheet.Cell(row + 3, ChuKy + ChuKy)).Style.Font.SetFontSize(12);
                            Worksheet.Range(Worksheet.Cell(row + 2, ChuKy + 1), Worksheet.Cell(row + 3, ChuKy + ChuKy)).Style.Font.Bold = true;

                            //Merge ảnh chữ ký
                            Worksheet.Range(Worksheet.Cell(row + 4, ChuKy + 1), Worksheet.Cell(row + 6, ChuKy + ChuKy)).Merge();

                            if (TP_BP.ChuKy != null)
                            {
                                var image = Worksheet.AddPicture(imagePath_BP)
                                          .MoveTo(Worksheet.Cell(row + 4, ChuKy + 1))
                                          .Scale(0.3);
                                image.Height = 50;
                                image.Width = 100;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                            }
                            else
                            {
                                var imagePath = AppDomain.CurrentDomain.BaseDirectory + @"Content\assets\images\logoExport.png";
                                var image = Worksheet.AddPicture(imagePath)
                                          .MoveTo(Worksheet.Cell(row + 4, ChuKy + 1))
                                          .Scale(0.3);
                                image.Height = 50;
                                image.Width = 100;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                            }
                            //Merge tên người duyệt
                            Worksheet.Range(Worksheet.Cell(row + 7, ChuKy + 1), Worksheet.Cell(row + 8, ChuKy + ChuKy)).Merge();
                            Worksheet.Range(Worksheet.Cell(row + 7, ChuKy + 1), Worksheet.Cell(row + 8, ChuKy + ChuKy)).Value = ID_TPBP.HoTen;
                            Worksheet.Range(Worksheet.Cell(row + 7, ChuKy + 1), Worksheet.Cell(row + 8, ChuKy + ChuKy)).Style.Font.SetFontSize(12);
                            Worksheet.Range(Worksheet.Cell(row + 7, ChuKy + 1), Worksheet.Cell(row + 8, ChuKy + ChuKy)).Style.Font.Bold = true;
                        }
                        //Merge vị trí làm việc
                        Worksheet.Range(Worksheet.Cell(row + 2, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 3, iclo_in)).Merge();
                        Worksheet.Range(Worksheet.Cell(row + 2, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 3, iclo_in)).Value = "Người lập";
                        Worksheet.Range(Worksheet.Cell(row + 2, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 3, iclo_in)).Style.Font.SetFontSize(12);
                        Worksheet.Range(Worksheet.Cell(row + 2, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 3, iclo_in)).Style.Font.Bold = true;

                        var ID_NL = db_context.NhanViens.Where(x => x.ID == IDUpLoad.NhanVien_TK).FirstOrDefault();
                        if (ID_NL != null)
                        {
                            var NL = db_context.NguoiDungs.Where(x => x.TenDangNhap == ID_NL.MaNV).FirstOrDefault();
                            Worksheet.Range(Worksheet.Cell(row + 4, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 6, iclo_in)).Merge();
                            var imagePath_NL = AppDomain.CurrentDomain.BaseDirectory + @Url.Content("~/UploadedFiles/" + System.IO.Path.GetFileName(NL.ChuKy));
                            //Merge ảnh chữ ký
                            if (NL.ChuKy != null)
                            {
                                var image = Worksheet.AddPicture(imagePath_NL)
                                          .MoveTo(Worksheet.Cell(row + 4, (ChuKy + ChuKy) + 1))
                                          .Scale(0.3);
                                image.Height = 50;
                                image.Width = 100;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                                //Merge ảnh chữ ký
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Merge();
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Value = ID_NL.HoTen;
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Font.SetFontSize(12);
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Font.Bold = true;
                            }

                        }
                        else
                        {
                            Worksheet.Range(Worksheet.Cell(row + 4, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 6, iclo_in)).Merge();
                            var imagePath = AppDomain.CurrentDomain.BaseDirectory + @"Content\assets\images\logoExport.png";
                            var image = Worksheet.AddPicture(imagePath)
                                     .MoveTo(Worksheet.Cell(row + 4, (ChuKy + ChuKy) + 1))
                                     .Scale(0.3);
                            image.Height = 50;
                            image.Width = 100;
                            Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                            var BP_NM = db_context.PhongBans.Where(x => x.IDPhongBan == IDUpLoad.PhongBanID).FirstOrDefault();
                            //Merge ảnh chữ ký
                            Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Merge();
                            Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Value = BP_NM.TenPhongBan;
                            Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Font.SetFontSize(12);
                            Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Font.Bold = true;
                        }
                    }
                    else if (IDUpLoad.TKTPBP == 0 && IDUpLoad.TKNVAT == 1 && IDUpLoad.TKTPAT == 1)
                    {
                        //Merge vị trí làm việc
                        var ID_TPAT = db_context.NhanViens.Where(x => x.ID == IDUpLoad.TPAT).FirstOrDefault();
                        var ID_NVAT = db_context.NhanViens.Where(x => x.ID == IDUpLoad.NVAT).FirstOrDefault();
                        var TP_ATMT = db_context.NguoiDungs.Where(x => x.TenDangNhap == ID_TPAT.MaNV).FirstOrDefault();
                        var NVAT = db_context.NguoiDungs.Where(x => x.TenDangNhap == ID_NVAT.MaNV).FirstOrDefault();
                        var imagePath_NVAT = AppDomain.CurrentDomain.BaseDirectory + @Url.Content("~/UploadedFiles/" + System.IO.Path.GetFileName(NVAT.ChuKy));
                        Worksheet.Range(Worksheet.Cell(row + 2, 2), Worksheet.Cell(row + 3, ChuKy)).Merge();
                        Worksheet.Range(Worksheet.Cell(row + 2, 2), Worksheet.Cell(row + 3, ChuKy)).Value = "P.ATMT";
                        Worksheet.Range(Worksheet.Cell(row + 2, 2), Worksheet.Cell(row + 3, ChuKy)).Style.Font.SetFontSize(12);
                        Worksheet.Range(Worksheet.Cell(row + 2, 2), Worksheet.Cell(row + 3, ChuKy)).Style.Font.Bold = true;

                        //Merge ảnh chữ ký
                        Worksheet.Range(Worksheet.Cell(row + 4, 2), Worksheet.Cell(row + 6, ChuKy)).Merge();
                        if (NVAT.ChuKy != null)
                        {
                            var image = Worksheet.AddPicture(imagePath_NVAT)
                           .MoveTo(Worksheet.Cell(row + 4, 2))
                           .Scale(0.3);
                            image.Height = 50;
                            image.Width = 100;
                            Worksheet.Cell(row + 4, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            Worksheet.Cell(row + 4, 2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        }
                        else
                        {
                            var imagePath = AppDomain.CurrentDomain.BaseDirectory + @"Content\assets\images\logoExport.png";
                            var image = Worksheet.AddPicture(imagePath)
                         .MoveTo(Worksheet.Cell(row + 4, 2))
                         .Scale(0.3);
                            image.Height = 50;
                            image.Width = 100;
                            Worksheet.Cell(row + 4, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            Worksheet.Cell(row + 4, 2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        }

                        //Merge tên người duyệt
                        Worksheet.Range(Worksheet.Cell(row + 7, 2), Worksheet.Cell(row + 8, ChuKy)).Merge();
                        Worksheet.Range(Worksheet.Cell(row + 7, 2), Worksheet.Cell(row + 8, ChuKy)).Value = ID_NVAT.HoTen;
                        Worksheet.Range(Worksheet.Cell(row + 7, 2), Worksheet.Cell(row + 8, ChuKy)).Style.Font.SetFontSize(12);
                        Worksheet.Range(Worksheet.Cell(row + 7, 2), Worksheet.Cell(row + 8, ChuKy)).Style.Font.Bold = true;


                        //Merge vị trí làm việc
                        
                        if (ID_TPAT != null)
                        {
                            var TP_BP = db_context.NguoiDungs.Where(x => x.TenDangNhap == ID_TPAT.MaNV).FirstOrDefault();
                            var imagePath_BP = AppDomain.CurrentDomain.BaseDirectory + @Url.Content("~/UploadedFiles/" + System.IO.Path.GetFileName(TP_BP.ChuKy));

                            Worksheet.Range(Worksheet.Cell(row + 2, ChuKy + 1), Worksheet.Cell(row + 3, ChuKy + ChuKy)).Merge();
                            Worksheet.Range(Worksheet.Cell(row + 2, ChuKy + 1), Worksheet.Cell(row + 3, ChuKy + ChuKy)).Value = "T/PBP";
                            Worksheet.Range(Worksheet.Cell(row + 2, ChuKy + 1), Worksheet.Cell(row + 3, ChuKy + ChuKy)).Style.Font.SetFontSize(12);
                            Worksheet.Range(Worksheet.Cell(row + 2, ChuKy + 1), Worksheet.Cell(row + 3, ChuKy + ChuKy)).Style.Font.Bold = true;

                            //Merge ảnh chữ ký
                            Worksheet.Range(Worksheet.Cell(row + 4, ChuKy + 1), Worksheet.Cell(row + 6, ChuKy + ChuKy)).Merge();

                            if (TP_BP.ChuKy != null)
                            {
                                var image = Worksheet.AddPicture(imagePath_BP)
                                          .MoveTo(Worksheet.Cell(row + 4, ChuKy + 1))
                                          .Scale(0.3);
                                image.Height = 50;
                                image.Width = 100;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                            }
                            else
                            {
                                var imagePath = AppDomain.CurrentDomain.BaseDirectory + @"Content\assets\images\logoExport.png";
                                var image = Worksheet.AddPicture(imagePath)
                                          .MoveTo(Worksheet.Cell(row + 4, ChuKy + 1))
                                          .Scale(0.3);
                                image.Height = 50;
                                image.Width = 100;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                            }
                            //Merge tên người duyệt
                            Worksheet.Range(Worksheet.Cell(row + 7, ChuKy + 1), Worksheet.Cell(row + 8, ChuKy + ChuKy)).Merge();
                            Worksheet.Range(Worksheet.Cell(row + 7, ChuKy + 1), Worksheet.Cell(row + 8, ChuKy + ChuKy)).Value = ID_TPAT.HoTen;
                            Worksheet.Range(Worksheet.Cell(row + 7, ChuKy + 1), Worksheet.Cell(row + 8, ChuKy + ChuKy)).Style.Font.SetFontSize(12);
                            Worksheet.Range(Worksheet.Cell(row + 7, ChuKy + 1), Worksheet.Cell(row + 8, ChuKy + ChuKy)).Style.Font.Bold = true;
                        }
                        //Merge vị trí làm việc
                        Worksheet.Range(Worksheet.Cell(row + 2, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 3, iclo_in)).Merge();
                        Worksheet.Range(Worksheet.Cell(row + 2, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 3, iclo_in)).Value = "Người lập";
                        Worksheet.Range(Worksheet.Cell(row + 2, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 3, iclo_in)).Style.Font.SetFontSize(12);
                        Worksheet.Range(Worksheet.Cell(row + 2, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 3, iclo_in)).Style.Font.Bold = true;

                        var ID_NL = db_context.NhanViens.Where(x => x.ID == IDUpLoad.NhanVien_TK).FirstOrDefault();
                        if (ID_NL != null)
                        {
                            var NL = db_context.NguoiDungs.Where(x => x.TenDangNhap == ID_NL.MaNV).FirstOrDefault();
                            Worksheet.Range(Worksheet.Cell(row + 4, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 6, iclo_in)).Merge();
                            var imagePath_NL = AppDomain.CurrentDomain.BaseDirectory + @Url.Content("~/UploadedFiles/" + System.IO.Path.GetFileName(NL.ChuKy));
                            //Merge ảnh chữ ký
                            if (NL.ChuKy != null)
                            {
                                var image = Worksheet.AddPicture(imagePath_NL)
                                          .MoveTo(Worksheet.Cell(row + 4, (ChuKy + ChuKy) + 1))
                                          .Scale(0.3);
                                image.Height = 50;
                                image.Width = 100;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                                //Merge ảnh chữ ký
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Merge();
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Value = ID_NL.HoTen;
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Font.SetFontSize(12);
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Font.Bold = true;
                            }

                        }
                        else
                        {
                            Worksheet.Range(Worksheet.Cell(row + 4, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 6, iclo_in)).Merge();
                            var imagePath = AppDomain.CurrentDomain.BaseDirectory + @"Content\assets\images\logoExport.png";
                            var image = Worksheet.AddPicture(imagePath)
                                     .MoveTo(Worksheet.Cell(row + 4, (ChuKy + ChuKy) + 1))
                                     .Scale(0.3);
                            image.Height = 50;
                            image.Width = 100;
                            Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                            var BP_NM = db_context.PhongBans.Where(x => x.IDPhongBan == IDUpLoad.PhongBanID).FirstOrDefault();
                            //Merge ảnh chữ ký
                            Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Merge();
                            Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Value = BP_NM.TenPhongBan;
                            Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Font.SetFontSize(12);
                            Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Font.Bold = true;
                        }
                    }
                    else if (IDUpLoad.TKTPBP == 1 && IDUpLoad.TKNVAT == 1 && IDUpLoad.TPAT == 0 || IDUpLoad.TKTPBP == 0 && IDUpLoad.TKNVAT == 1 && IDUpLoad.TPAT == 0)
                    {
                        //Merge vị trí làm việc
                       
                        var ID_NVAT = db_context.NhanViens.Where(x => x.ID == IDUpLoad.NVAT).FirstOrDefault();
                        var NVAT = db_context.NguoiDungs.Where(x => x.TenDangNhap == ID_NVAT.MaNV).FirstOrDefault();
                        var imagePath_NVAT = AppDomain.CurrentDomain.BaseDirectory + @Url.Content("~/UploadedFiles/" + System.IO.Path.GetFileName(NVAT.ChuKy));
                        Worksheet.Range(Worksheet.Cell(row + 2, 2), Worksheet.Cell(row + 3, ChuKy)).Merge();
                        Worksheet.Range(Worksheet.Cell(row + 2, 2), Worksheet.Cell(row + 3, ChuKy)).Value = "P.ATMT";
                        Worksheet.Range(Worksheet.Cell(row + 2, 2), Worksheet.Cell(row + 3, ChuKy)).Style.Font.SetFontSize(12);
                        Worksheet.Range(Worksheet.Cell(row + 2, 2), Worksheet.Cell(row + 3, ChuKy)).Style.Font.Bold = true;

                        //Merge ảnh chữ ký
                        Worksheet.Range(Worksheet.Cell(row + 4, 2), Worksheet.Cell(row + 6, ChuKy)).Merge();
                        if (NVAT.ChuKy != null)
                        {
                            var image = Worksheet.AddPicture(imagePath_NVAT)
                           .MoveTo(Worksheet.Cell(row + 4, 2))
                           .Scale(0.3);
                            image.Height = 50;
                            image.Width = 100;
                            Worksheet.Cell(row + 4, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            Worksheet.Cell(row + 4, 2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        }
                        else
                        {
                            var imagePath = AppDomain.CurrentDomain.BaseDirectory + @"Content\assets\images\logoExport.png";
                            var image = Worksheet.AddPicture(imagePath)
                         .MoveTo(Worksheet.Cell(row + 4, 2))
                         .Scale(0.3);
                            image.Height = 50;
                            image.Width = 100;
                            Worksheet.Cell(row + 4, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            Worksheet.Cell(row + 4, 2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        }

                        //Merge tên người duyệt
                        Worksheet.Range(Worksheet.Cell(row + 7, 2), Worksheet.Cell(row + 8, ChuKy)).Merge();
                        Worksheet.Range(Worksheet.Cell(row + 7, 2), Worksheet.Cell(row + 8, ChuKy)).Value = ID_NVAT.HoTen;
                        Worksheet.Range(Worksheet.Cell(row + 7, 2), Worksheet.Cell(row + 8, ChuKy)).Style.Font.SetFontSize(12);
                        Worksheet.Range(Worksheet.Cell(row + 7, 2), Worksheet.Cell(row + 8, ChuKy)).Style.Font.Bold = true;


                        //Merge vị trí làm việc
                        var ID_TPBP = db_context.NhanViens.Where(x => x.ID == IDUpLoad.TPBP).FirstOrDefault();
                        if (ID_TPBP != null)
                        {
                            var TP_BP = db_context.NguoiDungs.Where(x => x.TenDangNhap == ID_TPBP.MaNV).FirstOrDefault();
                            var imagePath_BP = AppDomain.CurrentDomain.BaseDirectory + @Url.Content("~/UploadedFiles/" + System.IO.Path.GetFileName(TP_BP.ChuKy));

                            Worksheet.Range(Worksheet.Cell(row + 2, ChuKy + 1), Worksheet.Cell(row + 3, ChuKy + ChuKy)).Merge();
                            Worksheet.Range(Worksheet.Cell(row + 2, ChuKy + 1), Worksheet.Cell(row + 3, ChuKy + ChuKy)).Value = "T/PBP";
                            Worksheet.Range(Worksheet.Cell(row + 2, ChuKy + 1), Worksheet.Cell(row + 3, ChuKy + ChuKy)).Style.Font.SetFontSize(12);
                            Worksheet.Range(Worksheet.Cell(row + 2, ChuKy + 1), Worksheet.Cell(row + 3, ChuKy + ChuKy)).Style.Font.Bold = true;

                            //Merge ảnh chữ ký
                            Worksheet.Range(Worksheet.Cell(row + 4, ChuKy + 1), Worksheet.Cell(row + 6, ChuKy + ChuKy)).Merge();

                            if (TP_BP.ChuKy != null)
                            {
                                var image = Worksheet.AddPicture(imagePath_BP)
                                          .MoveTo(Worksheet.Cell(row + 4, ChuKy + 1))
                                          .Scale(0.3);
                                image.Height = 50;
                                image.Width = 100;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                            }
                            else
                            {
                                var imagePath = AppDomain.CurrentDomain.BaseDirectory + @"Content\assets\images\logoExport.png";
                                var image = Worksheet.AddPicture(imagePath)
                                          .MoveTo(Worksheet.Cell(row + 4, ChuKy + 1))
                                          .Scale(0.3);
                                image.Height = 50;
                                image.Width = 100;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                            }
                            //Merge tên người duyệt
                            Worksheet.Range(Worksheet.Cell(row + 7, ChuKy + 1), Worksheet.Cell(row + 8, ChuKy + ChuKy)).Merge();
                            Worksheet.Range(Worksheet.Cell(row + 7, ChuKy + 1), Worksheet.Cell(row + 8, ChuKy + ChuKy)).Value = ID_TPBP.HoTen;
                            Worksheet.Range(Worksheet.Cell(row + 7, ChuKy + 1), Worksheet.Cell(row + 8, ChuKy + ChuKy)).Style.Font.SetFontSize(12);
                            Worksheet.Range(Worksheet.Cell(row + 7, ChuKy + 1), Worksheet.Cell(row + 8, ChuKy + ChuKy)).Style.Font.Bold = true;
                        }
                        //Merge vị trí làm việc
                        Worksheet.Range(Worksheet.Cell(row + 2, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 3, iclo_in)).Merge();
                        Worksheet.Range(Worksheet.Cell(row + 2, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 3, iclo_in)).Value = "Người lập";
                        Worksheet.Range(Worksheet.Cell(row + 2, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 3, iclo_in)).Style.Font.SetFontSize(12);
                        Worksheet.Range(Worksheet.Cell(row + 2, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 3, iclo_in)).Style.Font.Bold = true;

                        var ID_NL = db_context.NhanViens.Where(x => x.ID == IDUpLoad.NhanVien_TK).FirstOrDefault();
                        if (ID_NL != null)
                        {
                            var NL = db_context.NguoiDungs.Where(x => x.TenDangNhap == ID_NL.MaNV).FirstOrDefault();
                            Worksheet.Range(Worksheet.Cell(row + 4, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 6, iclo_in)).Merge();
                            var imagePath_NL = AppDomain.CurrentDomain.BaseDirectory + @Url.Content("~/UploadedFiles/" + System.IO.Path.GetFileName(NL.ChuKy));
                            //Merge ảnh chữ ký
                            if (NL.ChuKy != null)
                            {
                                var image = Worksheet.AddPicture(imagePath_NL)
                                          .MoveTo(Worksheet.Cell(row + 4, (ChuKy + ChuKy) + 1))
                                          .Scale(0.3);
                                image.Height = 50;
                                image.Width = 100;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                                //Merge ảnh chữ ký
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Merge();
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Value = ID_NL.HoTen;
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Font.SetFontSize(12);
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Font.Bold = true;
                            }

                        }
                        else
                        {
                            Worksheet.Range(Worksheet.Cell(row + 4, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 6, iclo_in)).Merge();
                            var imagePath = AppDomain.CurrentDomain.BaseDirectory + @"Content\assets\images\logoExport.png";
                            var image = Worksheet.AddPicture(imagePath)
                                     .MoveTo(Worksheet.Cell(row + 4, (ChuKy + ChuKy) + 1))
                                     .Scale(0.3);
                            image.Height = 50;
                            image.Width = 100;
                            Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                            var BP_NM = db_context.PhongBans.Where(x => x.IDPhongBan == IDUpLoad.PhongBanID).FirstOrDefault();
                            //Merge ảnh chữ ký
                            Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Merge();
                            Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Value = BP_NM.TenPhongBan;
                            Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Font.SetFontSize(12);
                            Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Font.Bold = true;
                        }
                    }



                    Worksheet.Cell(1, (iclo_in)).Value = "BM.02/QT.18.09 \r\n Ngày hiệu lực: 15/09/2024 \r\n Lần sửa đổi: 03";
                    Worksheet.Range(Worksheet.Cell(1, (iclo_in)), Worksheet.Cell(1, iclo_in)).Style.Font.SetFontName("Times New Roman");
                    Worksheet.Cell(1, (iclo_in)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                    //Worksheet.Cell(1, (iclo_in)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Left;
                    Worksheet.Cell(1, (iclo_in)).Style.Alignment.WrapText = true;
                    Worksheet.Range(Worksheet.Cell(1, (iclo_in)), Worksheet.Cell(1, iclo_in + 1)).Merge();


                    Worksheet.Range(Worksheet.Cell(2, 1), Worksheet.Cell(2, iclo_in + 1)).Merge();

                    Worksheet.Range(Worksheet.Cell(4, 7), Worksheet.Cell(4, iclo_in + 1)).Merge();

                    string bp = IDUpLoad.NgayTK.ToString();
                    DateTime Ngay_TK = DateTime.Parse(bp);
                    Worksheet.Cell(3, (iclo_in)).Value = "Tháng/Năm: " + Ngay_TK.ToString("dd/MM/yyyy");
                    Worksheet.Range(Worksheet.Cell(3, (iclo_in)), Worksheet.Cell(3, iclo_in)).Style.Font.SetFontName("Times New Roman");
                    Worksheet.Cell(3, (iclo_in)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    Worksheet.Cell(3, (iclo_in)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    Worksheet.Cell(3, (iclo_in)).Style.Alignment.WrapText = true;
                    Worksheet.Range(Worksheet.Cell(3, (iclo_in)), Worksheet.Cell(3, iclo_in + 1)).Merge();


                    //Worksheet.Range(Worksheet.Cell(1, (iclo_in - 1)), Worksheet.Cell(1, iclo_in)).Merge();
                    Worksheet.Range("A4:AB" + (row)).Style.Font.SetFontName("Times New Roman");
                    Worksheet.Range("A4:AB" + (row)).Style.Font.SetFontSize(11);
                    Worksheet.Range(Worksheet.Cell(4, 1), Worksheet.Cell(row, iclo_in + 1)).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    Worksheet.Range(Worksheet.Cell(4, 1), Worksheet.Cell(row, iclo_in + 1)).Style.Border.InsideBorder = XLBorderStyleValues.Thin;



                  


                    var ID_PB = db_context.PhongBans.Where(x=>x.IDPhongBan == IDUpLoad.PhongBanID).FirstOrDefault();
                    Worksheet.Cell("A3").Value = "Bộ Phận:  " + ID_PB.TenPhongBan;
                    Worksheet.Range("A3").Style.Font.SetFontSize(12);
                    Worksheet.Cell(3, 1).Style.Font.Bold = true;
                    Workbook.SaveAs(fileNamemaunew);
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                   
                    string fileName = ID_PB.TenPhongBan + "_" + Ngay_TK.ToString("ddMMyyyy") + ".xlsx";
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
                }
                else
                {
                    var ID_PB = db_context.PhongBans.Where(x => x.IDPhongBan == IDUpLoad.PhongBanID).FirstOrDefault();
                    Worksheet.Cell("A3").Value = "Bộ Phận " + ID_PB.TenPhongBan;
                    Worksheet.Cell(3, 1).Style.Font.Bold = true;
                    Workbook.SaveAs(fileNamemaunew);
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                    string bp = IDUpLoad.NgayTK.ToString();
                    DateTime Ngay_TK = DateTime.Parse(bp);
                    string fileName = ID_PB.TenPhongBan + "_" + Ngay_TK.ToString("ddMMyyyy") + ".xlsx";
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
                }
            }
            catch (Exception ex)
            {
                TempData["msg"] = "<script>alert('" + ex + "');window.location.href = '/Everyday/'</script>";
                return View(TempData);
            }
        }

        //Xuất Excel danh sách theo tổ sau khi ký duyệt 
        private List<ConsumedregularlyValidation> GetDemarcation_T(int? IDPhongBan, DateTime? begind, DateTime? endd)
        {
            List<PhongBan> pb1 = db_context.PhongBans.ToList();
            if (IDPhongBan == null) IDPhongBan = 0;
            ViewBag.PBList = new SelectList(pb1, "IDPhongBan", "TenPhongBan", IDPhongBan);

            var res = (from a in db_context.DinhBien_T
                       join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                       join to in db_context.ToTheoDinhBiens on a.ToID equals to.IDT into ulist2
                       from to in ulist2.DefaultIfEmpty()
                       join px in db_context.PhanXuongTheoDinhBiens on a.PhanXuongID equals px.IDPX into ulist3
                       from px in ulist3.DefaultIfEmpty()
                       where (a.PhongBanID == IDPhongBan && a.NgayXuat >= begind && a.NgayXuat <= endd)
                       select new ConsumedregularlyValidation()
                       {
                           IDDB_T = a.IDDB_T,
                           PhongBanID = (int)a.PhongBanID,
                           TenPhongBan = pb.TenPhongBan,
                           ToID = (int?)a.ToID??default,
                           TenTo = to.TenTo,
                           PhanXuongID =(int?)a.PhanXuongID ?? default,
                           TenPhanXuong = px.TenPhanXuong,
                           NgayXuat = (DateTime?)a.NgayXuat ?? default,
                           NgayThucNhan = (DateTime?)a.NgayThucNhan ?? default,
                           TinhTrangID = (int?)a.TinhTrangID ?? default,
                           PheDuyetID = (int?)a.PheDuyetID ?? default
                       }).ToList();

            return res;
        }
        private List<ConsumedregularlyDetaiValidation> GetDetai_T(int id)
        {

            var res = (from a in db_context.BHLD_T.Where(x => x.DB_T_ID == id)
                       join s in db_context.Sizes on a.SizeID equals s.IDSize into ulist1
                       from s in ulist1.DefaultIfEmpty()
                       join dk in db_context.TrangBiDKs on a.BHLDID equals dk.IDTBDK
                       join db in db_context.DinhBien_T on a.DB_T_ID equals db.IDDB_T
                       select new ConsumedregularlyDetaiValidation()
                       {
                           IDDBT_CT = a.IDDBT_CT,
                           BHLDID = (int)a.BHLDID,
                           TenBHLD = dk.TenTrangBi,
                           DB_T_ID = (int)a.DB_T_ID,
                           SizeID = (int?)a.SizeID ?? default,
                           TenSize = s.TenSize ?? default,
                           SoLuong = (int)a.Soluong,
                           GhiChu = a.GhiChu
                       }).ToList();
            return res;

        }
        private List<PeriodicequipmentValidation> GetEquipment_T()
        {
            var res = (from a in db_context.TrangBiDKs
                       select new PeriodicequipmentValidation()
                       {
                           IDTBDK = a.IDTBDK,
                           TenTrangBi = a.TenTrangBi
                       }).ToList();

            return res;
        }
        public ActionResult ExportToExcel_T(int? IDUpLoad)
        {
            var ID_UpLoad = db_context.Uploads.Where(x => x.IDUpload == IDUpLoad).FirstOrDefault();
            int IDPhongBan = Convert.ToInt32(ID_UpLoad.PhongBanID);
            int IDPB = IDPhongBan;
            var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).SingleOrDefault();
            var pbt = db_context.PhongBans.Where(x => x.IDPhongBan == nd.NhanVien.IDPhongBan).SingleOrDefault();
            DateTime now = DateTime.Now;
            var startDate = new DateTime(now.Year, now.Month, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);

            int IDCT = 0;
            try
            {
                string fileNamemau = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\DS_PD_T.xlsx";
                string fileNamemaunew = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\DS_PD_T_Temp.xlsx";
                XLWorkbook Workbook = new XLWorkbook(fileNamemau);
                IXLWorksheet Worksheet = Workbook.Worksheet("To");
                List<ConsumedregularlyValidation> Data = GetDemarcation_T( ID_UpLoad.PhongBanID, ID_UpLoad.NgayTK, ID_UpLoad.NgayTK );
                List<ConsumedregularlyDetaiValidation> Detai = null;
                List<PeriodicequipmentValidation> Equipment = GetEquipment_T();

                List<int> al = new List<int>();
             
                var CheckDBDK = db_context.DinhBien_T.Where(x => x.PhongBanID == IDPB && x.NgayXuat >= ID_UpLoad.NgayTK && x.NgayXuat <= ID_UpLoad.NgayTK).OrderBy(x => x.ToID).ToList();
                foreach (var dbdk in CheckDBDK)
                {
                    var TB = db_context.BHLD_T.Where(x => x.DB_T_ID == dbdk.IDDB_T).ToList();
                    foreach (var tb in TB)
                    {
                        IDCT = tb.IDDBT_CT;
                        var CheckTB = db_context.BHLD_T.Where(x => x.BHLDID == tb.BHLDID && x.DB_T_ID == tb.DB_T_ID).SingleOrDefault();
                        al.Add((int)CheckTB.BHLDID);
                    }
                }

                int row = 6, stt = 0, icol = 1;
                int iclo_in = 0;
                if (Data.Count > 0)
                {
                    List<int> distinct = al.Distinct().ToList();
                    foreach (var check in distinct)
                    {
                        foreach (var item2 in Equipment)
                        {
                            if (item2.IDTBDK == check)
                            {
                                icol++;
                                Worksheet.Range(Worksheet.Cell(row = 5, (icol + 5)), Worksheet.Cell(row = 5, (icol + 6))).Merge();
                                Worksheet.Cell(row = 5, (icol + 5)).Value = item2.TenTrangBi;
                                Worksheet.Cell(row = 5, (icol + 5)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row = 5, (icol + 5)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                Worksheet.Cell(row = 5, (icol + 5)).Style.Alignment.WrapText = true;


                                //icol++;
                                Worksheet.Cell(row = 6, (icol + 5)).Value = "Số lượng";
                                Worksheet.Cell(row = 6, (icol + 5)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row = 6, (icol + 5)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                Worksheet.Cell(row = 6, (icol + 5)).Style.Alignment.WrapText = true;

                                ////////////icol++;
                                Worksheet.Cell(row = 6, (icol + 6)).Value = "Size";
                                Worksheet.Cell(row = 6, (icol + 6)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row = 6, (icol + 6)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                Worksheet.Cell(row = 6, (icol + 6)).Style.Alignment.WrapText = true;

                                icol++;
                                iclo_in = icol + 3;
                                //row++;
                            }


                        }


                    }

                    foreach (var item in Data)
                    {

                        row++; stt++; icol = 1;

                        Detai = GetDetai_T(item.IDDB_T);

                        Worksheet.Cell(row, icol).Value = stt;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                        icol++;

                        Worksheet.Cell(row, icol).Value = item.TenPhongBan;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;

                        icol++;

                        Worksheet.Cell(row, icol).Value = item.TenPhanXuong;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;

                        icol++;
                        Worksheet.Cell(row, icol).Value = item.TenTo;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;


                        foreach (var item1 in Detai)
                        {
                            int icol1 = 1;

                            foreach (var item2 in Equipment)
                            {

                                var res = Worksheet.Cell(5, (icol1 + 6)).Value.ToString();
                                icol1++;

                                if (res == item1.TenBHLD)
                                {
                                    if (item1.TenBHLD != null && item1.SizeID != null)
                                    {
                                        //icol++;
                                        Worksheet.Cell(row, (icol1 + 5)).Value = item1.SoLuong;
                                        Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.WrapText = true;

                                        icol++;
                                        Worksheet.Cell(row, (icol1 + 6)).Value = item1.TenSize;
                                        Worksheet.Cell(row, (icol1 + 6)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 6)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 6)).Style.Alignment.WrapText = true;
                                        icol++;
                                    }
                                    else
                                    {
                                        icol++;
                                        Worksheet.Cell(row, (icol1 + 5)).Value = item1.SoLuong;
                                        Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.WrapText = true;

                                        icol++;
                                        Worksheet.Cell(row, (icol1 + 6)).Value = "Không size";
                                        Worksheet.Cell(row, (icol1 + 6)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 6)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 6)).Style.Alignment.WrapText = true;
                                        icol++;
                                    }
                                    break;
                                }
                                icol1++;

                            }

                        }

                    }
                    int ChuKy = iclo_in / 3;
                    if (ID_UpLoad.TPBP == 0 && ID_UpLoad.TKNVAT == 1 && ID_UpLoad.TPAT == 0 || ID_UpLoad.TPBP == 0 && ID_UpLoad.TKNVAT == 1 && ID_UpLoad.TPAT == 0)
                    {
                        var ID_NVAT = db_context.NhanViens.Where(x => x.ID == ID_UpLoad.NVAT).FirstOrDefault();
                        var NVAT = db_context.NguoiDungs.Where(x => x.TenDangNhap == ID_NVAT.MaNV).FirstOrDefault();
                        var imagePath_NVAT = AppDomain.CurrentDomain.BaseDirectory + @Url.Content("~/UploadedFiles/" + System.IO.Path.GetFileName(NVAT.ChuKy));

                        Worksheet.Range(Worksheet.Cell(row + 2, 2), Worksheet.Cell(row + 3, ChuKy)).Merge();
                        Worksheet.Range(Worksheet.Cell(row + 2, 2), Worksheet.Cell(row + 3, ChuKy)).Value = "T/P P.ATMT";
                        Worksheet.Range(Worksheet.Cell(row + 2, 2), Worksheet.Cell(row + 3, ChuKy)).Style.Font.SetFontSize(12);
                        Worksheet.Range(Worksheet.Cell(row + 2, 2), Worksheet.Cell(row + 3, ChuKy)).Style.Font.Bold = true;

                        //Merge ảnh chữ ký
                        Worksheet.Range(Worksheet.Cell(row + 4, 2), Worksheet.Cell(row + 6, ChuKy)).Merge();
                        if (NVAT.ChuKy != null)
                        {
                            var image = Worksheet.AddPicture(imagePath_NVAT)
                           .MoveTo(Worksheet.Cell(row + 4, 2))
                           .Scale(0.3);
                            image.Height = 50;
                            image.Width = 100;
                            Worksheet.Cell(row + 4, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            Worksheet.Cell(row + 4, 2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        }
                        else
                        {
                            var imagePath = AppDomain.CurrentDomain.BaseDirectory + @"Content\assets\images\logoExport.png";
                            var image = Worksheet.AddPicture(imagePath)
                         .MoveTo(Worksheet.Cell(row + 4, 2))
                         .Scale(0.3);
                            image.Height = 50;
                            image.Width = 100;
                            Worksheet.Cell(row + 4, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            Worksheet.Cell(row + 4, 2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        }

                        //Merge tên người duyệt
                        Worksheet.Range(Worksheet.Cell(row + 7, 2), Worksheet.Cell(row + 8, ChuKy)).Merge();
                        Worksheet.Range(Worksheet.Cell(row + 7, 2), Worksheet.Cell(row + 8, ChuKy)).Value = ID_NVAT.HoTen;
                        Worksheet.Range(Worksheet.Cell(row + 7, 2), Worksheet.Cell(row + 8, ChuKy)).Style.Font.SetFontSize(12);
                        Worksheet.Range(Worksheet.Cell(row + 7, 2), Worksheet.Cell(row + 8, ChuKy)).Style.Font.Bold = true;


                     


                        //Merge vị trí làm việc


                        Worksheet.Range(Worksheet.Cell(row + 2, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 3, iclo_in)).Merge();
                        Worksheet.Range(Worksheet.Cell(row + 2, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 3, iclo_in)).Value = "Người lập";
                        Worksheet.Range(Worksheet.Cell(row + 2, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 3, iclo_in)).Style.Font.SetFontSize(12);
                        Worksheet.Range(Worksheet.Cell(row + 2, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 3, iclo_in)).Style.Font.Bold = true;

                        var ID_NL = db_context.NhanViens.Where(x => x.ID == ID_UpLoad.NhanVien_TK).FirstOrDefault();
                        if (ID_NL != null)
                        {
                            var NL = db_context.NguoiDungs.Where(x => x.TenDangNhap == ID_NL.MaNV).FirstOrDefault();
                            Worksheet.Range(Worksheet.Cell(row + 4, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 6, iclo_in)).Merge();
                            var imagePath_NL = AppDomain.CurrentDomain.BaseDirectory + @Url.Content("~/UploadedFiles/" + System.IO.Path.GetFileName(NL.ChuKy));
                            //Merge ảnh chữ ký
                            if (NL.ChuKy != null)
                            {
                                var image = Worksheet.AddPicture(imagePath_NL)
                                          .MoveTo(Worksheet.Cell(row + 4, (ChuKy + ChuKy) + 1))
                                          .Scale(0.3);
                                image.Height = 50;
                                image.Width = 100;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                                //Merge ảnh chữ ký
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Merge();
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Value = ID_NL.HoTen;
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Font.SetFontSize(12);
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                Worksheet.Range(Worksheet.Cell(row + 8, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Font.Bold = true;
                            }

                        }
                        else
                        {
                            Worksheet.Range(Worksheet.Cell(row + 4, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 6, iclo_in)).Merge();
                            var imagePath = AppDomain.CurrentDomain.BaseDirectory + @"Content\assets\images\logoExport.png";
                            var image = Worksheet.AddPicture(imagePath)
                                     .MoveTo(Worksheet.Cell(row + 4, (ChuKy + ChuKy) + 1))
                                     .Scale(0.3);
                            image.Height = 50;
                            image.Width = 100;
                            Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                            var BP_NM = db_context.PhongBans.Where(x => x.IDPhongBan == ID_UpLoad.PhongBanID).FirstOrDefault();
                            //Merge ảnh chữ ký
                            Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Merge();
                            Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Value = BP_NM.TenPhongBan;
                            Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Font.SetFontSize(12);
                            Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Font.Bold = true;
                        }
                    }

                    else if (ID_UpLoad.TPBP == 0 && ID_UpLoad.TKNVAT == 1 && ID_UpLoad.TPAT == 0)
                    {
                        var ID_NVAT = db_context.NhanViens.Where(x => x.ID == ID_UpLoad.NVAT).FirstOrDefault();
                        var NVAT = db_context.NguoiDungs.Where(x => x.TenDangNhap == ID_NVAT.MaNV).FirstOrDefault();
                        var imagePath_NVAT = AppDomain.CurrentDomain.BaseDirectory + @Url.Content("~/UploadedFiles/" + System.IO.Path.GetFileName(NVAT.ChuKy));

                        Worksheet.Range(Worksheet.Cell(row + 2, 2), Worksheet.Cell(row + 3, ChuKy)).Merge();
                        Worksheet.Range(Worksheet.Cell(row + 2, 2), Worksheet.Cell(row + 3, ChuKy)).Value = "T/P P.ATMT";
                        Worksheet.Range(Worksheet.Cell(row + 2, 2), Worksheet.Cell(row + 3, ChuKy)).Style.Font.SetFontSize(12);
                        Worksheet.Range(Worksheet.Cell(row + 2, 2), Worksheet.Cell(row + 3, ChuKy)).Style.Font.Bold = true;

                       
                        Worksheet.Range(Worksheet.Cell(row + 4, 2), Worksheet.Cell(row + 6, ChuKy)).Merge();
                        if (NVAT.ChuKy != null)
                        {
                            var image = Worksheet.AddPicture(imagePath_NVAT)
                           .MoveTo(Worksheet.Cell(row + 4, 2))
                           .Scale(0.3);
                            image.Height = 50;
                            image.Width = 100;
                            Worksheet.Cell(row + 4, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            Worksheet.Cell(row + 4, 2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        }
                        else
                        {
                            var imagePath = AppDomain.CurrentDomain.BaseDirectory + @"Content\assets\images\logoExport.png";
                            var image = Worksheet.AddPicture(imagePath)
                         .MoveTo(Worksheet.Cell(row + 4, 2))
                         .Scale(0.3);
                            image.Height = 50;
                            image.Width = 100;
                            Worksheet.Cell(row + 4, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            Worksheet.Cell(row + 4, 2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        }

                        //Merge tên người duyệt
                        Worksheet.Range(Worksheet.Cell(row + 7, 2), Worksheet.Cell(row + 8, ChuKy)).Merge();
                        Worksheet.Range(Worksheet.Cell(row + 7, 2), Worksheet.Cell(row + 8, ChuKy)).Value = ID_NVAT.HoTen;
                        Worksheet.Range(Worksheet.Cell(row + 7, 2), Worksheet.Cell(row + 8, ChuKy)).Style.Font.SetFontSize(12);
                        Worksheet.Range(Worksheet.Cell(row + 7, 2), Worksheet.Cell(row + 8, ChuKy)).Style.Font.Bold = true;





                        //Merge vị trí làm việc


                        Worksheet.Range(Worksheet.Cell(row + 2, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 3, iclo_in)).Merge();
                        Worksheet.Range(Worksheet.Cell(row + 2, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 3, iclo_in)).Value = "Người lập";
                        Worksheet.Range(Worksheet.Cell(row + 2, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 3, iclo_in)).Style.Font.SetFontSize(12);
                        Worksheet.Range(Worksheet.Cell(row + 2, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 3, iclo_in)).Style.Font.Bold = true;

                        var ID_NL = db_context.NhanViens.Where(x => x.ID == ID_UpLoad.NhanVien_TK).FirstOrDefault();
                        if (ID_NL != null)
                        {
                            var NL = db_context.NguoiDungs.Where(x => x.TenDangNhap == ID_NL.MaNV).FirstOrDefault();
                            Worksheet.Range(Worksheet.Cell(row + 4, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 6, iclo_in)).Merge();
                            var imagePath_NL = AppDomain.CurrentDomain.BaseDirectory + @Url.Content("~/UploadedFiles/" + System.IO.Path.GetFileName(NL.ChuKy));
                            //Merge ảnh chữ ký
                            if (NL.ChuKy != null)
                            {
                                var image = Worksheet.AddPicture(imagePath_NL)
                                          .MoveTo(Worksheet.Cell(row + 4, (ChuKy + ChuKy) + 1))
                                          .Scale(0.3);
                                image.Height = 50;
                                image.Width = 100;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                                //Merge ảnh chữ ký
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Merge();
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Value = ID_NL.HoTen;
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Font.SetFontSize(12);
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                Worksheet.Range(Worksheet.Cell(row + 8, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Font.Bold = true;
                            }

                        }
                        else
                        {
                            Worksheet.Range(Worksheet.Cell(row + 4, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 6, iclo_in)).Merge();
                            var imagePath = AppDomain.CurrentDomain.BaseDirectory + @"Content\assets\images\logoExport.png";
                            var image = Worksheet.AddPicture(imagePath)
                                     .MoveTo(Worksheet.Cell(row + 4, (ChuKy + ChuKy) + 1))
                                     .Scale(0.3);
                            image.Height = 50;
                            image.Width = 100;
                            Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                            var BP_NM = db_context.PhongBans.Where(x => x.IDPhongBan == ID_UpLoad.PhongBanID).FirstOrDefault();
                            //Merge ảnh chữ ký
                            Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Merge();
                            Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Value = BP_NM.TenPhongBan;
                            Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Font.SetFontSize(12);
                            Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Font.Bold = true;
                        }
                    }

                    else if (ID_UpLoad.TKTPBP == 1 && ID_UpLoad.TKNVAT == 1 && ID_UpLoad.TKTPAT == 1)
                    {
                        //Merge vị trí làm việc
                        var ID_TPAT = db_context.NhanViens.Where(x => x.ID == ID_UpLoad.TPAT).FirstOrDefault();
                        var TP_ATMT = db_context.NguoiDungs.Where(x => x.TenDangNhap == ID_TPAT.MaNV).FirstOrDefault();
                        var imagePath_TPAT = AppDomain.CurrentDomain.BaseDirectory + @Url.Content("~/UploadedFiles/" + System.IO.Path.GetFileName(TP_ATMT.ChuKy));

                        var ID_NVAT = db_context.NhanViens.Where(x => x.ID == ID_UpLoad.NVAT).FirstOrDefault();
                        var NVAT = db_context.NguoiDungs.Where(x => x.TenDangNhap == ID_NVAT.MaNV).FirstOrDefault();
                        var imagePath_NVAT = AppDomain.CurrentDomain.BaseDirectory + @Url.Content("~/UploadedFiles/" + System.IO.Path.GetFileName(NVAT.ChuKy));

                        Worksheet.Range(Worksheet.Cell(row + 2, 2), Worksheet.Cell(row + 3, ChuKy)).Merge();
                        Worksheet.Range(Worksheet.Cell(row + 2, 2), Worksheet.Cell(row + 3, ChuKy)).Value = "T/P P.ATMT";
                        Worksheet.Range(Worksheet.Cell(row + 2, 2), Worksheet.Cell(row + 3, ChuKy)).Style.Font.SetFontSize(12);
                        Worksheet.Range(Worksheet.Cell(row + 2, 2), Worksheet.Cell(row + 3, ChuKy)).Style.Font.Bold = true;

                        if (NVAT.ChuKy != null)
                        {
                            var image = Worksheet.AddPicture(imagePath_NVAT)
                           .MoveTo(Worksheet.Cell(row + 2, 3))
                           .Scale(0.3);
                            image.Height = 15;
                            image.Width = 30;
                            Worksheet.Cell(row + 4, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            Worksheet.Cell(row + 4, 2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        }

                        //Merge ảnh chữ ký
                        Worksheet.Range(Worksheet.Cell(row + 4, 2), Worksheet.Cell(row + 6, ChuKy)).Merge();
                        if (TP_ATMT.ChuKy != null)
                        {
                            var image = Worksheet.AddPicture(imagePath_TPAT)
                           .MoveTo(Worksheet.Cell(row + 4, 2))
                           .Scale(0.3);
                            image.Height = 50;
                            image.Width = 100;
                            Worksheet.Cell(row + 4, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            Worksheet.Cell(row + 4, 2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        }
                        else
                        {
                            var imagePath = AppDomain.CurrentDomain.BaseDirectory + @"Content\assets\images\logoExport.png";
                            var image = Worksheet.AddPicture(imagePath)
                         .MoveTo(Worksheet.Cell(row + 4, 2))
                         .Scale(0.3);
                            image.Height = 50;
                            image.Width = 100;
                            Worksheet.Cell(row + 4, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            Worksheet.Cell(row + 4, 2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        }

                        //Merge tên người duyệt
                        Worksheet.Range(Worksheet.Cell(row + 7, 2), Worksheet.Cell(row + 8, ChuKy)).Merge();
                        Worksheet.Range(Worksheet.Cell(row + 7, 2), Worksheet.Cell(row + 8, ChuKy)).Value = ID_TPAT.HoTen;
                        Worksheet.Range(Worksheet.Cell(row + 7, 2), Worksheet.Cell(row + 8, ChuKy)).Style.Font.SetFontSize(12);
                        Worksheet.Range(Worksheet.Cell(row + 7, 2), Worksheet.Cell(row + 8, ChuKy)).Style.Font.Bold = true;


                        //Merge vị trí làm việc
                        var ID_TPBP = db_context.NhanViens.Where(x => x.ID == ID_UpLoad.TPBP).FirstOrDefault();
                        if (ID_TPBP != null)
                        {
                            var TP_BP = db_context.NguoiDungs.Where(x => x.TenDangNhap == ID_TPBP.MaNV).FirstOrDefault();
                            var imagePath_BP = AppDomain.CurrentDomain.BaseDirectory + @Url.Content("~/UploadedFiles/" + System.IO.Path.GetFileName(TP_BP.ChuKy));

                            Worksheet.Range(Worksheet.Cell(row + 2, ChuKy + 1), Worksheet.Cell(row + 3, ChuKy + ChuKy)).Merge();
                            Worksheet.Range(Worksheet.Cell(row + 2, ChuKy + 1), Worksheet.Cell(row + 3, ChuKy + ChuKy)).Value = "T/P BP/NM";
                            Worksheet.Range(Worksheet.Cell(row + 2, ChuKy + 1), Worksheet.Cell(row + 3, ChuKy + ChuKy)).Style.Font.SetFontSize(12);
                            Worksheet.Range(Worksheet.Cell(row + 2, ChuKy + 1), Worksheet.Cell(row + 3, ChuKy + ChuKy)).Style.Font.Bold = true;

                            //Merge ảnh chữ ký
                            Worksheet.Range(Worksheet.Cell(row + 4, ChuKy + 1), Worksheet.Cell(row + 6, ChuKy + ChuKy)).Merge();

                            if (TP_BP.ChuKy != null)
                            {
                                var image = Worksheet.AddPicture(imagePath_BP)
                                          .MoveTo(Worksheet.Cell(row + 4, ChuKy + 1))
                                          .Scale(0.3);
                                image.Height = 50;
                                image.Width = 100;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                            }
                            else
                            {
                                var imagePath = AppDomain.CurrentDomain.BaseDirectory + @"Content\assets\images\logoExport.png";
                                var image = Worksheet.AddPicture(imagePath)
                                          .MoveTo(Worksheet.Cell(row + 4, ChuKy + 1))
                                          .Scale(0.3);
                                image.Height = 50;
                                image.Width = 100;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                            }
                            //Merge tên người duyệt
                            Worksheet.Range(Worksheet.Cell(row + 7, ChuKy + 1), Worksheet.Cell(row + 8, ChuKy + ChuKy)).Merge();
                            Worksheet.Range(Worksheet.Cell(row + 7, ChuKy + 1), Worksheet.Cell(row + 8, ChuKy + ChuKy)).Value = ID_TPBP.HoTen;
                            Worksheet.Range(Worksheet.Cell(row + 7, ChuKy + 1), Worksheet.Cell(row + 8, ChuKy + ChuKy)).Style.Font.SetFontSize(12);
                            Worksheet.Range(Worksheet.Cell(row + 7, ChuKy + 1), Worksheet.Cell(row + 8, ChuKy + ChuKy)).Style.Font.Bold = true;
                        }




                        //Merge vị trí làm việc


                        Worksheet.Range(Worksheet.Cell(row + 2, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 3, iclo_in)).Merge();
                        Worksheet.Range(Worksheet.Cell(row + 2, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 3, iclo_in)).Value = "Người lập";
                        Worksheet.Range(Worksheet.Cell(row + 2, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 3, iclo_in)).Style.Font.SetFontSize(12);
                        Worksheet.Range(Worksheet.Cell(row + 2, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 3, iclo_in)).Style.Font.Bold = true;

                        var ID_NL = db_context.NhanViens.Where(x => x.ID == ID_UpLoad.NhanVien_TK).FirstOrDefault();
                        if (ID_NL != null)
                        {
                            var NL = db_context.NguoiDungs.Where(x => x.TenDangNhap == ID_NL.MaNV).FirstOrDefault();
                            Worksheet.Range(Worksheet.Cell(row + 4, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 6, iclo_in)).Merge();
                            var imagePath_NL = AppDomain.CurrentDomain.BaseDirectory + @Url.Content("~/UploadedFiles/" + System.IO.Path.GetFileName(NL.ChuKy));
                            //Merge ảnh chữ ký
                            if (NL.ChuKy != null)
                            {
                                var image = Worksheet.AddPicture(imagePath_NL)
                                          .MoveTo(Worksheet.Cell(row + 4, (ChuKy + ChuKy) + 1))
                                          .Scale(0.3);
                                image.Height = 50;
                                image.Width = 100;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                                //Merge ảnh chữ ký
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Merge();
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Value = ID_NL.HoTen;
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Font.SetFontSize(12);
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                Worksheet.Range(Worksheet.Cell(row + 8, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Font.Bold = true;
                            }

                        }
                        else
                        {
                            Worksheet.Range(Worksheet.Cell(row + 4, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 6, iclo_in)).Merge();
                            var imagePath = AppDomain.CurrentDomain.BaseDirectory + @"Content\assets\images\logoExport.png";
                            var image = Worksheet.AddPicture(imagePath)
                                     .MoveTo(Worksheet.Cell(row + 4, (ChuKy + ChuKy) + 1))
                                     .Scale(0.3);
                            image.Height = 50;
                            image.Width = 100;
                            Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                            var BP_NM = db_context.PhongBans.Where(x => x.IDPhongBan == ID_UpLoad.PhongBanID).FirstOrDefault();
                            //Merge ảnh chữ ký
                            Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Merge();
                            Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Value = BP_NM.TenPhongBan;
                            Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Font.SetFontSize(12);
                            Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Font.Bold = true;
                        }
                    }
                    else if (ID_UpLoad.TKTPBP == 0 && ID_UpLoad.TKNVAT == 1 && ID_UpLoad.TKTPAT == 1)
                    {
                        //Merge vị trí làm việc
                        var ID_TPAT = db_context.NhanViens.Where(x => x.ID == ID_UpLoad.TPAT).FirstOrDefault();
                        var ID_NVAT = db_context.NhanViens.Where(x => x.ID == ID_UpLoad.NVAT).FirstOrDefault();
                        var TP_ATMT = db_context.NguoiDungs.Where(x => x.TenDangNhap == ID_TPAT.MaNV).FirstOrDefault();
                        var NVAT = db_context.NguoiDungs.Where(x => x.TenDangNhap == ID_NVAT.MaNV).FirstOrDefault();
                        var imagePath_NVAT = AppDomain.CurrentDomain.BaseDirectory + @Url.Content("~/UploadedFiles/" + System.IO.Path.GetFileName(NVAT.ChuKy));
                        Worksheet.Range(Worksheet.Cell(row + 2, 2), Worksheet.Cell(row + 3, ChuKy)).Merge();
                        Worksheet.Range(Worksheet.Cell(row + 2, 2), Worksheet.Cell(row + 3, ChuKy)).Value = "P.ATMT";
                        Worksheet.Range(Worksheet.Cell(row + 2, 2), Worksheet.Cell(row + 3, ChuKy)).Style.Font.SetFontSize(12);
                        Worksheet.Range(Worksheet.Cell(row + 2, 2), Worksheet.Cell(row + 3, ChuKy)).Style.Font.Bold = true;

                        //Merge ảnh chữ ký
                        Worksheet.Range(Worksheet.Cell(row + 4, 2), Worksheet.Cell(row + 6, ChuKy)).Merge();
                        if (NVAT.ChuKy != null)
                        {
                            var image = Worksheet.AddPicture(imagePath_NVAT)
                           .MoveTo(Worksheet.Cell(row + 4, 2))
                           .Scale(0.3);
                            image.Height = 50;
                            image.Width = 100;
                            Worksheet.Cell(row + 4, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            Worksheet.Cell(row + 4, 2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        }
                        else
                        {
                            var imagePath = AppDomain.CurrentDomain.BaseDirectory + @"Content\assets\images\logoExport.png";
                            var image = Worksheet.AddPicture(imagePath)
                         .MoveTo(Worksheet.Cell(row + 4, 2))
                         .Scale(0.3);
                            image.Height = 50;
                            image.Width = 100;
                            Worksheet.Cell(row + 4, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            Worksheet.Cell(row + 4, 2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        }

                        //Merge tên người duyệt
                        Worksheet.Range(Worksheet.Cell(row + 7, 2), Worksheet.Cell(row + 8, ChuKy)).Merge();
                        Worksheet.Range(Worksheet.Cell(row + 7, 2), Worksheet.Cell(row + 8, ChuKy)).Value = ID_NVAT.HoTen;
                        Worksheet.Range(Worksheet.Cell(row + 7, 2), Worksheet.Cell(row + 8, ChuKy)).Style.Font.SetFontSize(12);
                        Worksheet.Range(Worksheet.Cell(row + 7, 2), Worksheet.Cell(row + 8, ChuKy)).Style.Font.Bold = true;


                        //Merge vị trí làm việc

                        if (ID_TPAT != null)
                        {
                            var TP_BP = db_context.NguoiDungs.Where(x => x.TenDangNhap == ID_TPAT.MaNV).FirstOrDefault();
                            var imagePath_BP = AppDomain.CurrentDomain.BaseDirectory + @Url.Content("~/UploadedFiles/" + System.IO.Path.GetFileName(TP_BP.ChuKy));

                            Worksheet.Range(Worksheet.Cell(row + 2, ChuKy + 1), Worksheet.Cell(row + 3, ChuKy + ChuKy)).Merge();
                            Worksheet.Range(Worksheet.Cell(row + 2, ChuKy + 1), Worksheet.Cell(row + 3, ChuKy + ChuKy)).Value = "T/PBP";
                            Worksheet.Range(Worksheet.Cell(row + 2, ChuKy + 1), Worksheet.Cell(row + 3, ChuKy + ChuKy)).Style.Font.SetFontSize(12);
                            Worksheet.Range(Worksheet.Cell(row + 2, ChuKy + 1), Worksheet.Cell(row + 3, ChuKy + ChuKy)).Style.Font.Bold = true;

                            //Merge ảnh chữ ký
                            Worksheet.Range(Worksheet.Cell(row + 4, ChuKy + 1), Worksheet.Cell(row + 6, ChuKy + ChuKy)).Merge();

                            if (TP_BP.ChuKy != null)
                            {
                                var image = Worksheet.AddPicture(imagePath_BP)
                                          .MoveTo(Worksheet.Cell(row + 4, ChuKy + 1))
                                          .Scale(0.3);
                                image.Height = 50;
                                image.Width = 100;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                            }
                            else
                            {
                                var imagePath = AppDomain.CurrentDomain.BaseDirectory + @"Content\assets\images\logoExport.png";
                                var image = Worksheet.AddPicture(imagePath)
                                          .MoveTo(Worksheet.Cell(row + 4, ChuKy + 1))
                                          .Scale(0.3);
                                image.Height = 50;
                                image.Width = 100;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                            }
                            //Merge tên người duyệt
                            Worksheet.Range(Worksheet.Cell(row + 7, ChuKy + 1), Worksheet.Cell(row + 8, ChuKy + ChuKy)).Merge();
                            Worksheet.Range(Worksheet.Cell(row + 7, ChuKy + 1), Worksheet.Cell(row + 8, ChuKy + ChuKy)).Value = ID_TPAT.HoTen;
                            Worksheet.Range(Worksheet.Cell(row + 7, ChuKy + 1), Worksheet.Cell(row + 8, ChuKy + ChuKy)).Style.Font.SetFontSize(12);
                            Worksheet.Range(Worksheet.Cell(row + 7, ChuKy + 1), Worksheet.Cell(row + 8, ChuKy + ChuKy)).Style.Font.Bold = true;
                        }
                        //Merge vị trí làm việc
                        Worksheet.Range(Worksheet.Cell(row + 2, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 3, iclo_in)).Merge();
                        Worksheet.Range(Worksheet.Cell(row + 2, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 3, iclo_in)).Value = "Người lập";
                        Worksheet.Range(Worksheet.Cell(row + 2, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 3, iclo_in)).Style.Font.SetFontSize(12);
                        Worksheet.Range(Worksheet.Cell(row + 2, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 3, iclo_in)).Style.Font.Bold = true;

                        var ID_NL = db_context.NhanViens.Where(x => x.ID == ID_UpLoad.NhanVien_TK).FirstOrDefault();
                        if (ID_NL != null)
                        {
                            var NL = db_context.NguoiDungs.Where(x => x.TenDangNhap == ID_NL.MaNV).FirstOrDefault();
                            Worksheet.Range(Worksheet.Cell(row + 4, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 6, iclo_in)).Merge();
                            var imagePath_NL = AppDomain.CurrentDomain.BaseDirectory + @Url.Content("~/UploadedFiles/" + System.IO.Path.GetFileName(NL.ChuKy));
                            //Merge ảnh chữ ký
                            if (NL.ChuKy != null)
                            {
                                var image = Worksheet.AddPicture(imagePath_NL)
                                          .MoveTo(Worksheet.Cell(row + 4, (ChuKy + ChuKy) + 1))
                                          .Scale(0.3);
                                image.Height = 50;
                                image.Width = 100;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                                //Merge ảnh chữ ký
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Merge();
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Value = ID_NL.HoTen;
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Font.SetFontSize(12);
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Font.Bold = true;
                            }

                        }
                        else
                        {
                            Worksheet.Range(Worksheet.Cell(row + 4, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 6, iclo_in)).Merge();
                            var imagePath = AppDomain.CurrentDomain.BaseDirectory + @"Content\assets\images\logoExport.png";
                            var image = Worksheet.AddPicture(imagePath)
                                     .MoveTo(Worksheet.Cell(row + 4, (ChuKy + ChuKy) + 1))
                                     .Scale(0.3);
                            image.Height = 50;
                            image.Width = 100;
                            Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                            var BP_NM = db_context.PhongBans.Where(x => x.IDPhongBan == ID_UpLoad.PhongBanID).FirstOrDefault();
                            //Merge ảnh chữ ký
                            Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Merge();
                            Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Value = BP_NM.TenPhongBan;
                            Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Font.SetFontSize(12);
                            Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Font.Bold = true;
                        }
                    }
                    else if (ID_UpLoad.TKTPBP == 1 && ID_UpLoad.TKNVAT == 1 && ID_UpLoad.TPAT == 0 || ID_UpLoad.TKTPBP == 0 && ID_UpLoad.TKNVAT == 1 && ID_UpLoad.TPAT == 0)
                    {
                        //Merge vị trí làm việc
                        //var ID_TPAT = db_context.NhanViens.Where(x => x.ID == ID_UpLoad.TPAT).FirstOrDefault();
                        //var TP_ATMT = db_context.NguoiDungs.Where(x => x.TenDangNhap == ID_TPAT.MaNV).FirstOrDefault();
                        //var imagePath_TPAT = AppDomain.CurrentDomain.BaseDirectory + @Url.Content("~/UploadedFiles/" + System.IO.Path.GetFileName(TP_ATMT.ChuKy));

                        var ID_NVAT = db_context.NhanViens.Where(x => x.ID == ID_UpLoad.NVAT).FirstOrDefault();
                        var NVAT = db_context.NguoiDungs.Where(x => x.TenDangNhap == ID_NVAT.MaNV).FirstOrDefault();
                        var imagePath_NVAT = AppDomain.CurrentDomain.BaseDirectory + @Url.Content("~/UploadedFiles/" + System.IO.Path.GetFileName(NVAT.ChuKy));

                        Worksheet.Range(Worksheet.Cell(row + 2, 2), Worksheet.Cell(row + 3, ChuKy)).Merge();
                        Worksheet.Range(Worksheet.Cell(row + 2, 2), Worksheet.Cell(row + 3, ChuKy)).Value = "T/P P.ATMT";
                        Worksheet.Range(Worksheet.Cell(row + 2, 2), Worksheet.Cell(row + 3, ChuKy)).Style.Font.SetFontSize(12);
                        Worksheet.Range(Worksheet.Cell(row + 2, 2), Worksheet.Cell(row + 3, ChuKy)).Style.Font.Bold = true;

                        //if (NVAT.ChuKy != null)
                        //{
                        //    var image = Worksheet.AddPicture(imagePath_NVAT)
                        //   .MoveTo(Worksheet.Cell(row + 2, 3))
                        //   .Scale(0.3);
                        //    image.Height = 15;
                        //    image.Width = 30;
                        //    Worksheet.Cell(row + 4, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        //    Worksheet.Cell(row + 4, 2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        //}

                        //Merge ảnh chữ ký
                        Worksheet.Range(Worksheet.Cell(row + 4, 2), Worksheet.Cell(row + 6, ChuKy)).Merge();
                        if (NVAT.ChuKy != null)
                        {
                            var image = Worksheet.AddPicture(imagePath_NVAT)
                           .MoveTo(Worksheet.Cell(row + 4, 2))
                           .Scale(0.3);
                            image.Height = 50;
                            image.Width = 100;
                            Worksheet.Cell(row + 4, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            Worksheet.Cell(row + 4, 2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        }
                        else
                        {
                            var imagePath = AppDomain.CurrentDomain.BaseDirectory + @"Content\assets\images\logoExport.png";
                            var image = Worksheet.AddPicture(imagePath)
                         .MoveTo(Worksheet.Cell(row + 4, 2))
                         .Scale(0.3);
                            image.Height = 50;
                            image.Width = 100;
                            Worksheet.Cell(row + 4, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            Worksheet.Cell(row + 4, 2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        }

                        //Merge tên người duyệt
                        Worksheet.Range(Worksheet.Cell(row + 7, 2), Worksheet.Cell(row + 8, ChuKy)).Merge();
                        Worksheet.Range(Worksheet.Cell(row + 7, 2), Worksheet.Cell(row + 8, ChuKy)).Value = ID_NVAT.HoTen;
                        Worksheet.Range(Worksheet.Cell(row + 7, 2), Worksheet.Cell(row + 8, ChuKy)).Style.Font.SetFontSize(12);
                        Worksheet.Range(Worksheet.Cell(row + 7, 2), Worksheet.Cell(row + 8, ChuKy)).Style.Font.Bold = true;


                        //Merge vị trí làm việc
                        var ID_TPBP = db_context.NhanViens.Where(x => x.ID == ID_UpLoad.TPBP).FirstOrDefault();
                        if (ID_TPBP != null)
                        {
                            var TP_BP = db_context.NguoiDungs.Where(x => x.TenDangNhap == ID_TPBP.MaNV).FirstOrDefault();
                            var imagePath_BP = AppDomain.CurrentDomain.BaseDirectory + @Url.Content("~/UploadedFiles/" + System.IO.Path.GetFileName(TP_BP.ChuKy));

                            Worksheet.Range(Worksheet.Cell(row + 2, ChuKy + 1), Worksheet.Cell(row + 3, ChuKy + ChuKy)).Merge();
                            Worksheet.Range(Worksheet.Cell(row + 2, ChuKy + 1), Worksheet.Cell(row + 3, ChuKy + ChuKy)).Value = "T/P BP/NM";
                            Worksheet.Range(Worksheet.Cell(row + 2, ChuKy + 1), Worksheet.Cell(row + 3, ChuKy + ChuKy)).Style.Font.SetFontSize(12);
                            Worksheet.Range(Worksheet.Cell(row + 2, ChuKy + 1), Worksheet.Cell(row + 3, ChuKy + ChuKy)).Style.Font.Bold = true;

                            //Merge ảnh chữ ký
                            Worksheet.Range(Worksheet.Cell(row + 4, ChuKy + 1), Worksheet.Cell(row + 6, ChuKy + ChuKy)).Merge();

                            if (TP_BP.ChuKy != null)
                            {
                                var image = Worksheet.AddPicture(imagePath_BP)
                                          .MoveTo(Worksheet.Cell(row + 4, ChuKy + 1))
                                          .Scale(0.3);
                                image.Height = 50;
                                image.Width = 100;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                            }
                            else
                            {
                                var imagePath = AppDomain.CurrentDomain.BaseDirectory + @"Content\assets\images\logoExport.png";
                                var image = Worksheet.AddPicture(imagePath)
                                          .MoveTo(Worksheet.Cell(row + 4, ChuKy + 1))
                                          .Scale(0.3);
                                image.Height = 50;
                                image.Width = 100;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                            }
                            //Merge tên người duyệt
                            Worksheet.Range(Worksheet.Cell(row + 7, ChuKy + 1), Worksheet.Cell(row + 8, ChuKy + ChuKy)).Merge();
                            Worksheet.Range(Worksheet.Cell(row + 7, ChuKy + 1), Worksheet.Cell(row + 8, ChuKy + ChuKy)).Value = ID_TPBP.HoTen;
                            Worksheet.Range(Worksheet.Cell(row + 7, ChuKy + 1), Worksheet.Cell(row + 8, ChuKy + ChuKy)).Style.Font.SetFontSize(12);
                            Worksheet.Range(Worksheet.Cell(row + 7, ChuKy + 1), Worksheet.Cell(row + 8, ChuKy + ChuKy)).Style.Font.Bold = true;
                        }




                        //Merge vị trí làm việc


                        Worksheet.Range(Worksheet.Cell(row + 2, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 3, iclo_in)).Merge();
                        Worksheet.Range(Worksheet.Cell(row + 2, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 3, iclo_in)).Value = "Người lập";
                        Worksheet.Range(Worksheet.Cell(row + 2, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 3, iclo_in)).Style.Font.SetFontSize(12);
                        Worksheet.Range(Worksheet.Cell(row + 2, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 3, iclo_in)).Style.Font.Bold = true;

                        var ID_NL = db_context.NhanViens.Where(x => x.ID == ID_UpLoad.NhanVien_TK).FirstOrDefault();
                        if (ID_NL != null)
                        {
                            var NL = db_context.NguoiDungs.Where(x => x.TenDangNhap == ID_NL.MaNV).FirstOrDefault();
                            Worksheet.Range(Worksheet.Cell(row + 4, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 6, iclo_in)).Merge();
                            var imagePath_NL = AppDomain.CurrentDomain.BaseDirectory + @Url.Content("~/UploadedFiles/" + System.IO.Path.GetFileName(NL.ChuKy));
                            //Merge ảnh chữ ký
                            if (NL.ChuKy != null)
                            {
                                var image = Worksheet.AddPicture(imagePath_NL)
                                          .MoveTo(Worksheet.Cell(row + 4, (ChuKy + ChuKy) + 1))
                                          .Scale(0.3);
                                image.Height = 50;
                                image.Width = 100;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                                //Merge ảnh chữ ký
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Merge();
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Value = ID_NL.HoTen;
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Font.SetFontSize(12);
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                Worksheet.Range(Worksheet.Cell(row + 8, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Font.Bold = true;
                            }

                        }
                        else
                        {
                            Worksheet.Range(Worksheet.Cell(row + 4, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 6, iclo_in)).Merge();
                            var imagePath = AppDomain.CurrentDomain.BaseDirectory + @"Content\assets\images\logoExport.png";
                            var image = Worksheet.AddPicture(imagePath)
                                     .MoveTo(Worksheet.Cell(row + 4, (ChuKy + ChuKy) + 1))
                                     .Scale(0.3);
                            image.Height = 50;
                            image.Width = 100;
                            Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                            var BP_NM = db_context.PhongBans.Where(x => x.IDPhongBan == ID_UpLoad.PhongBanID).FirstOrDefault();
                            //Merge ảnh chữ ký
                            Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Merge();
                            Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Value = BP_NM.TenPhongBan;
                            Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Font.SetFontSize(12);
                            Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Font.Bold = true;
                        }
                    }



                    Worksheet.Cell(1, (iclo_in + 1)).Value = "BM.02/QT.18.09\r\n Ngày hiệu lực: 15/09/2024 \r\n Lần sửa đổi: 03";
                    Worksheet.Cell(1, (iclo_in + 1)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                    //Worksheet.Cell(1, (iclo_in + 1)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    Worksheet.Cell(1, (iclo_in + 1)).Style.Font.Bold = true;
                    Worksheet.Cell(1, (iclo_in + 1)).Style.Alignment.WrapText = true;
                    Worksheet.Range(Worksheet.Cell(1, (iclo_in + 1)), Worksheet.Cell(1, iclo_in + 2)).Merge();



                    Worksheet.Range(Worksheet.Cell(2, 1), Worksheet.Cell(2, iclo_in + 2)).Merge();

                    Worksheet.Range(Worksheet.Cell(4, 7), Worksheet.Cell(4, iclo_in + 2)).Merge();

                    string bp = ID_UpLoad.NgayTK.ToString();
                    DateTime Ngay_TK = DateTime.Parse(bp);
                    Worksheet.Cell(3, (iclo_in + 1)).Value = "Tháng/Năm: " + Ngay_TK.ToString("dd/MM/yyyy");
                    Worksheet.Range(Worksheet.Cell(3, (iclo_in + 1)), Worksheet.Cell(3, iclo_in + 1)).Style.Font.SetFontName("Times New Roman");
                    Worksheet.Cell(3, (iclo_in + 1)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    Worksheet.Cell(3, (iclo_in + 1)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    Worksheet.Cell(3, (iclo_in + 1)).Style.Alignment.WrapText = true;
                    Worksheet.Range(Worksheet.Cell(3, (iclo_in + 1)), Worksheet.Cell(3, iclo_in + 2)).Merge();


                    //Worksheet.Range(Worksheet.Cell(1, (iclo_in - 3)), Worksheet.Cell(1, iclo_in)).Merge();
                    Worksheet.Range("A4:AB" + (row)).Style.Font.SetFontName("Times New Roman");
                    Worksheet.Range("A4:AB" + (row)).Style.Font.SetFontSize(11);
                    Worksheet.Range(Worksheet.Cell(4, 1), Worksheet.Cell(row, iclo_in + 2)).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    Worksheet.Range(Worksheet.Cell(4, 1), Worksheet.Cell(row, iclo_in + 2)).Style.Border.InsideBorder = XLBorderStyleValues.Thin;






                    var ID_PB = db_context.PhongBans.Where(x => x.IDPhongBan == ID_UpLoad.PhongBanID).FirstOrDefault();
                    Worksheet.Cell("A3").Value = "Bộ Phận:  " + ID_PB.TenPhongBan;
                    Worksheet.Range("A3").Style.Font.SetFontSize(12);
                    Worksheet.Cell(3, 1).Style.Font.Bold = true;
                    Workbook.SaveAs(fileNamemaunew);
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);

                    string fileName = ID_PB.TenPhongBan + "_" + Ngay_TK.ToString("ddMMyyyy") + ".xlsx";
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
                }
                else
                {

                    var ID_PB = db_context.PhongBans.Where(x => x.IDPhongBan == ID_UpLoad.PhongBanID).FirstOrDefault();
                    Worksheet.Cell("A3").Value = "Bộ Phận " + ID_PB.TenPhongBan;
                    Worksheet.Cell(3, 1).Style.Font.Bold = true;
                    Workbook.SaveAs(fileNamemaunew);
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                    string bp = ID_UpLoad.NgayTK.ToString();
                    DateTime Ngay_TK = DateTime.Parse(bp);
                    string fileName = ID_PB.TenPhongBan + "_" + Ngay_TK.ToString("ddMMyyyy") + ".xlsx";
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
                }
            }
            catch (Exception ex)
            {
                var CT = db_context.BHLD_T.Where(x => x.IDDBT_CT == IDCT).FirstOrDefault();
                var DK = db_context.DinhBien_T.Where(x => x.IDDB_T == CT.DB_T_ID).FirstOrDefault();
                var ID = db_context.ToTheoDinhBiens.Where(x => x.IDT == DK.ToID).FirstOrDefault();
                TempData["msgSuccess"] = "<script>alert('Cập nhập thất bại ở tổ:  " + ID.TenTo + " ');</script>";

                return RedirectToAction("Index", "Consumedregularly");
            }
        }

        //Xuất Excel danh sách tiêu hao sau khi ký duyệt 
        private List<ConsumptionValidation> GetConsumption_TH(int? IDPhongBan, DateTime? begind, DateTime? endd)
        {
            List<PhongBan> pb1 = db_context.PhongBans.ToList();
            if (IDPhongBan == null) IDPhongBan = 0;
            ViewBag.PBList = new SelectList(pb1, "IDPhongBan", "TenPhongBan", IDPhongBan);

            var res = (from a in db_context.DinhBienTHs
                       join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                       join ns in db_context.NhanViens on a.NhanSuID equals ns.ID
                       join vt in db_context.ViTriTheoDinhBiens on a.VTLVID equals vt.IDVT into ulist4
                       from vt in ulist4.DefaultIfEmpty()
                       join to in db_context.ToTheoDinhBiens on a.ToID equals to.IDT into ulist2
                       from to in ulist2.DefaultIfEmpty()
                       join tt in db_context.TinhTrangNBHLDs on a.TinhTrangID equals tt.IDNBHLD
                       where (a.PhongBanID == IDPhongBan && a.NgayXuat >= begind && a.NgayXuat <= endd)
                       select new ConsumptionValidation()
                       {
                           IDDBTH = a.IDDBTH,
                           NhanSuID = (int)a.NhanSuID,
                           MaNV = ns.MaNV,
                           HoTen = ns.HoTen,
                           PhongBanID = (int)a.PhongBanID,
                           TenPhongBan = pb.TenPhongBan,
                           VTLVID = (int?)a.VTLVID ?? default,
                           TenVTLV = vt.TenViTri,
                           NgayXuat = (DateTime)a.NgayXuat,
                           TinhTrangID = (int)a.TinhTrangID,
                           TenTT = tt.TenTT,
                           ToID = (int?)a.ToID ?? default,
                           TenTo = to.TenTo ?? default
                       }).OrderBy(x => x.NhanSuID).ToList();

            return res;
        }
        private List<ConsumabledetailsValidation> GetDetai_TH(int id)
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
                           Soluong = (int)a.Soluong
                       }).ToList();
            return res;

        }
        private List<PeriodicequipmentValidation> GetEquipment_TH()
        {
            var res = (from a in db_context.TrangBiDKs
                       select new PeriodicequipmentValidation()
                       {
                           IDTBDK = a.IDTBDK,
                           TenTrangBi = a.TenTrangBi
                       }).ToList();

            return res;
        }
        public ActionResult ExportToExcel_TH(int? IDUpLoad)
        {
            try
            {
                var ID_UpLoad = db_context.Uploads.Where(x => x.IDUpload == IDUpLoad).FirstOrDefault();

                int IDPhongBan = Convert.ToInt32(ID_UpLoad.PhongBanID);
                string fileNamemau = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\DS_PD_TH.xlsx";
                string fileNamemaunew = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\DS_PD_TH_Temp.xlsx";
                XLWorkbook Workbook = new XLWorkbook(fileNamemau);
                IXLWorksheet Worksheet = Workbook.Worksheet("TH");
                List<ConsumptionValidation> Data = GetConsumption_TH(IDPhongBan, ID_UpLoad.NgayTK, ID_UpLoad.NgayTK);
                List<ConsumabledetailsValidation> Detai = null;
                List<PeriodicequipmentValidation> Equipment = GetEquipment_TH();

                List<int> al = new List<int>();
                var CheckDBDK = db_context.DinhBienTHs.Where(x => x.PhongBanID == IDPhongBan && x.NgayXuat >= ID_UpLoad.NgayTK && x.NgayXuat <= ID_UpLoad.NgayTK).OrderBy(x => x.NhanSuID).ToList();
                foreach (var dbdk in CheckDBDK)
                {
                    var TB = db_context.BHLDTHs.Where(x => x.DBTHID == dbdk.IDDBTH).ToList();

                    foreach (var tb in TB)
                    {
                        var CheckTB = db_context.BHLDTHs.Where(x => x.BHLDID == tb.BHLDID && x.DBTHID == tb.DBTHID).SingleOrDefault();

                        al.Add((int)CheckTB.BHLDID);
                    }

                }

                int row = 6, stt = 0, icol = 1;
                int iclo_in = 0;
                if (Data.Count > 0)
                {
                    List<int> distinct = al.Distinct().ToList();
                    foreach (var check in distinct)
                    {
                        foreach (var item2 in Equipment)
                        {
                            if (item2.IDTBDK == check)
                            {
                                icol++;
                                Worksheet.Cell(row = 5, (icol + 5)).Value = item2.TenTrangBi;
                                Worksheet.Cell(row = 5, (icol + 5)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row = 5, (icol + 5)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                Worksheet.Cell(row = 5, (icol + 5)).Style.Alignment.WrapText = true;

                                Worksheet.Cell(row = 6, (icol + 5)).Value = "Số lượng";
                                Worksheet.Cell(row = 6, (icol + 5)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row = 6, (icol + 5)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                Worksheet.Cell(row = 6, (icol + 5)).Style.Alignment.WrapText = true;
                                iclo_in = icol + 3;
                            }
                        }
                    }
                    foreach (var item in Data)
                    {

                        row++; stt++; icol = 1;

                        Detai = GetDetai_TH(item.IDDBTH);

                        Worksheet.Cell(row, icol).Value = stt;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        icol++;
                        Worksheet.Cell(row, icol).Value = item.MaNV;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                        icol++;
                        Worksheet.Cell(row, icol).Value = item.HoTen;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                        icol++;
                        Worksheet.Cell(row, icol).Value = item.TenVTLV;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                        foreach (var item1 in Detai)
                        {
                            int icol1 = 1;
                            foreach (var item2 in Equipment)
                            {
                                var res = Worksheet.Cell(5, (icol1 + 6)).Value.ToString();
                                if (res == item1.TenBHLD)
                                {
                                    Worksheet.Cell(row, (icol1 + 6)).Value = item1.Soluong;
                                    Worksheet.Cell(row, (icol1 + 6)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                    Worksheet.Cell(row, (icol1 + 6)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                    Worksheet.Cell(row, (icol1 + 6)).Style.Alignment.WrapText = true;
                                    break;
                                }
                                icol1++;
                            }

                        }

                    }

                    int ChuKy = iclo_in / 3;
                    if (ID_UpLoad.TPBP == 0 && ID_UpLoad.TKNVAT == 1 && ID_UpLoad.TPAT == 0 || ID_UpLoad.TPBP == 0 && ID_UpLoad.TKNVAT == 1 && ID_UpLoad.TPAT == 0)
                    {

                        var ID_NVAT = db_context.NhanViens.Where(x => x.ID == ID_UpLoad.NVAT).FirstOrDefault();
                        var NVAT = db_context.NguoiDungs.Where(x => x.TenDangNhap == ID_NVAT.MaNV).FirstOrDefault();
                        var imagePath_NVAT = AppDomain.CurrentDomain.BaseDirectory + @Url.Content("~/UploadedFiles/" + System.IO.Path.GetFileName(NVAT.ChuKy));

                        Worksheet.Range(Worksheet.Cell(row + 2, 2), Worksheet.Cell(row + 3, ChuKy)).Merge();
                        Worksheet.Range(Worksheet.Cell(row + 2, 2), Worksheet.Cell(row + 3, ChuKy)).Value = "T/P P.ATMT";
                        Worksheet.Range(Worksheet.Cell(row + 2, 2), Worksheet.Cell(row + 3, ChuKy)).Style.Font.SetFontSize(12);
                        Worksheet.Range(Worksheet.Cell(row + 2, 2), Worksheet.Cell(row + 3, ChuKy)).Style.Font.Bold = true;

                        

                        //Merge ảnh chữ ký
                        Worksheet.Range(Worksheet.Cell(row + 4, 2), Worksheet.Cell(row + 6, ChuKy)).Merge();
                        if (NVAT.ChuKy != null)
                        {
                            var image = Worksheet.AddPicture(imagePath_NVAT)
                           .MoveTo(Worksheet.Cell(row + 4, 2))
                           .Scale(0.3);
                            image.Height = 50;
                            image.Width = 100;
                            Worksheet.Cell(row + 4, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            Worksheet.Cell(row + 4, 2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        }
                        else
                        {
                            var imagePath = AppDomain.CurrentDomain.BaseDirectory + @"Content\assets\images\logoExport.png";
                            var image = Worksheet.AddPicture(imagePath)
                         .MoveTo(Worksheet.Cell(row + 4, 2))
                         .Scale(0.3);
                            image.Height = 50;
                            image.Width = 100;
                            Worksheet.Cell(row + 4, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            Worksheet.Cell(row + 4, 2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        }

                        //Merge tên người duyệt
                        Worksheet.Range(Worksheet.Cell(row + 7, 2), Worksheet.Cell(row + 8, ChuKy)).Merge();
                        Worksheet.Range(Worksheet.Cell(row + 7, 2), Worksheet.Cell(row + 8, ChuKy)).Value = ID_NVAT.HoTen;
                        Worksheet.Range(Worksheet.Cell(row + 7, 2), Worksheet.Cell(row + 8, ChuKy)).Style.Font.SetFontSize(12);
                        Worksheet.Range(Worksheet.Cell(row + 7, 2), Worksheet.Cell(row + 8, ChuKy)).Style.Font.Bold = true;





                        //Merge vị trí làm việc


                        Worksheet.Range(Worksheet.Cell(row + 2, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 3, iclo_in)).Merge();
                        Worksheet.Range(Worksheet.Cell(row + 2, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 3, iclo_in)).Value = "Người lập";
                        Worksheet.Range(Worksheet.Cell(row + 2, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 3, iclo_in)).Style.Font.SetFontSize(12);
                        Worksheet.Range(Worksheet.Cell(row + 2, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 3, iclo_in)).Style.Font.Bold = true;

                        var ID_NL = db_context.NhanViens.Where(x => x.ID == ID_UpLoad.NhanVien_TK).FirstOrDefault();
                        if (ID_NL != null)
                        {
                            var NL = db_context.NguoiDungs.Where(x => x.TenDangNhap == ID_NL.MaNV).FirstOrDefault();
                            Worksheet.Range(Worksheet.Cell(row + 4, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 6, iclo_in)).Merge();
                            var imagePath_NL = AppDomain.CurrentDomain.BaseDirectory + @Url.Content("~/UploadedFiles/" + System.IO.Path.GetFileName(NL.ChuKy));
                            //Merge ảnh chữ ký
                            if (NL.ChuKy != null)
                            {
                                var image = Worksheet.AddPicture(imagePath_NL)
                                          .MoveTo(Worksheet.Cell(row + 4, (ChuKy + ChuKy) + 1))
                                          .Scale(0.3);
                                image.Height = 50;
                                image.Width = 100;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                                //Merge ảnh chữ ký
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Merge();
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Value = ID_NL.HoTen;
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Font.SetFontSize(12);
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Font.Bold = true;
                            }

                        }
                        else
                        {
                            Worksheet.Range(Worksheet.Cell(row + 4, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 6, iclo_in)).Merge();
                            var imagePath = AppDomain.CurrentDomain.BaseDirectory + @"Content\assets\images\logoExport.png";
                            var image = Worksheet.AddPicture(imagePath)
                                     .MoveTo(Worksheet.Cell(row + 4, (ChuKy + ChuKy) + 1))
                                     .Scale(0.3);
                            image.Height = 50;
                            image.Width = 100;
                            Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                            var BP_NM = db_context.PhongBans.Where(x => x.IDPhongBan == ID_UpLoad.PhongBanID).FirstOrDefault();
                            //Merge ảnh chữ ký
                            Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Merge();
                            Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Value = BP_NM.TenPhongBan;
                            Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Font.SetFontSize(12);
                            Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Font.Bold = true;
                        }
                    }
                    else if (ID_UpLoad.TKTPBP == 1 && ID_UpLoad.TKNVAT == 1 && ID_UpLoad.TKTPAT == 1 )
                    {
                        //Merge vị trí làm việc
                        var ID_TPAT = db_context.NhanViens.Where(x => x.ID == ID_UpLoad.TPAT).FirstOrDefault();
                        var TP_ATMT = db_context.NguoiDungs.Where(x => x.TenDangNhap == ID_TPAT.MaNV).FirstOrDefault();
                        var imagePath_TPAT = AppDomain.CurrentDomain.BaseDirectory + @Url.Content("~/UploadedFiles/" + System.IO.Path.GetFileName(TP_ATMT.ChuKy));

                        var ID_NVAT = db_context.NhanViens.Where(x => x.ID == ID_UpLoad.NVAT).FirstOrDefault();
                        var NVAT = db_context.NguoiDungs.Where(x => x.TenDangNhap == ID_NVAT.MaNV).FirstOrDefault();
                        var imagePath_NVAT = AppDomain.CurrentDomain.BaseDirectory + @Url.Content("~/UploadedFiles/" + System.IO.Path.GetFileName(NVAT.ChuKy));

                        Worksheet.Range(Worksheet.Cell(row + 2, 2), Worksheet.Cell(row + 3, ChuKy)).Merge();
                        Worksheet.Range(Worksheet.Cell(row + 2, 2), Worksheet.Cell(row + 3, ChuKy)).Value = "T/P P.ATMT";
                        Worksheet.Range(Worksheet.Cell(row + 2, 2), Worksheet.Cell(row + 3, ChuKy)).Style.Font.SetFontSize(12);
                        Worksheet.Range(Worksheet.Cell(row + 2, 2), Worksheet.Cell(row + 3, ChuKy)).Style.Font.Bold = true;

                        if (NVAT.ChuKy != null)
                        {
                            var image = Worksheet.AddPicture(imagePath_NVAT)
                           .MoveTo(Worksheet.Cell(row + 2, 3))
                           .Scale(0.3);
                            image.Height = 15;
                            image.Width = 30;
                            Worksheet.Cell(row + 4, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            Worksheet.Cell(row + 4, 2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        }

                        //Merge ảnh chữ ký
                        Worksheet.Range(Worksheet.Cell(row + 4, 2), Worksheet.Cell(row + 6, ChuKy)).Merge();
                        if (TP_ATMT.ChuKy != null)
                        {
                            var image = Worksheet.AddPicture(imagePath_TPAT)
                           .MoveTo(Worksheet.Cell(row + 4, 2))
                           .Scale(0.3);
                            image.Height = 50;
                            image.Width = 100;
                            Worksheet.Cell(row + 4, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            Worksheet.Cell(row + 4, 2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        }
                        else
                        {
                            var imagePath = AppDomain.CurrentDomain.BaseDirectory + @"Content\assets\images\logoExport.png";
                            var image = Worksheet.AddPicture(imagePath)
                         .MoveTo(Worksheet.Cell(row + 4, 2))
                         .Scale(0.3);
                            image.Height = 50;
                            image.Width = 100;
                            Worksheet.Cell(row + 4, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            Worksheet.Cell(row + 4, 2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        }

                        //Merge tên người duyệt
                        Worksheet.Range(Worksheet.Cell(row + 7, 2), Worksheet.Cell(row + 8, ChuKy)).Merge();
                        Worksheet.Range(Worksheet.Cell(row + 7, 2), Worksheet.Cell(row + 8, ChuKy)).Value = ID_TPAT.HoTen;
                        Worksheet.Range(Worksheet.Cell(row + 7, 2), Worksheet.Cell(row + 8, ChuKy)).Style.Font.SetFontSize(12);
                        Worksheet.Range(Worksheet.Cell(row + 7, 2), Worksheet.Cell(row + 8, ChuKy)).Style.Font.Bold = true;


                        //Merge vị trí làm việc
                        var ID_TPBP = db_context.NhanViens.Where(x => x.ID == ID_UpLoad.TPBP).FirstOrDefault();
                        if (ID_TPBP != null)
                        {
                            var TP_BP = db_context.NguoiDungs.Where(x => x.TenDangNhap == ID_TPBP.MaNV).FirstOrDefault();
                            var imagePath_BP = AppDomain.CurrentDomain.BaseDirectory + @Url.Content("~/UploadedFiles/" + System.IO.Path.GetFileName(TP_BP.ChuKy));

                            Worksheet.Range(Worksheet.Cell(row + 2, ChuKy + 1), Worksheet.Cell(row + 3, ChuKy + ChuKy)).Merge();
                            Worksheet.Range(Worksheet.Cell(row + 2, ChuKy + 1), Worksheet.Cell(row + 3, ChuKy + ChuKy)).Value = "T/P BP/NM";
                            Worksheet.Range(Worksheet.Cell(row + 2, ChuKy + 1), Worksheet.Cell(row + 3, ChuKy + ChuKy)).Style.Font.SetFontSize(12);
                            Worksheet.Range(Worksheet.Cell(row + 2, ChuKy + 1), Worksheet.Cell(row + 3, ChuKy + ChuKy)).Style.Font.Bold = true;

                            //Merge ảnh chữ ký
                            Worksheet.Range(Worksheet.Cell(row + 4, ChuKy + 1), Worksheet.Cell(row + 6, ChuKy + ChuKy)).Merge();

                            if (TP_BP.ChuKy != null)
                            {
                                var image = Worksheet.AddPicture(imagePath_BP)
                                          .MoveTo(Worksheet.Cell(row + 4, ChuKy + 1))
                                          .Scale(0.3);
                                image.Height = 50;
                                image.Width = 100;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                            }
                            else
                            {
                                var imagePath = AppDomain.CurrentDomain.BaseDirectory + @"Content\assets\images\logoExport.png";
                                var image = Worksheet.AddPicture(imagePath)
                                          .MoveTo(Worksheet.Cell(row + 4, ChuKy + 1))
                                          .Scale(0.3);
                                image.Height = 50;
                                image.Width = 100;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                            }
                            //Merge tên người duyệt
                            Worksheet.Range(Worksheet.Cell(row + 7, ChuKy + 1), Worksheet.Cell(row + 8, ChuKy + ChuKy)).Merge();
                            Worksheet.Range(Worksheet.Cell(row + 7, ChuKy + 1), Worksheet.Cell(row + 8, ChuKy + ChuKy)).Value = ID_TPBP.HoTen;
                            Worksheet.Range(Worksheet.Cell(row + 7, ChuKy + 1), Worksheet.Cell(row + 8, ChuKy + ChuKy)).Style.Font.SetFontSize(12);
                            Worksheet.Range(Worksheet.Cell(row + 7, ChuKy + 1), Worksheet.Cell(row + 8, ChuKy + ChuKy)).Style.Font.Bold = true;
                        }




                        //Merge vị trí làm việc


                        Worksheet.Range(Worksheet.Cell(row + 2, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 3, iclo_in)).Merge();
                        Worksheet.Range(Worksheet.Cell(row + 2, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 3, iclo_in)).Value = "Người lập";
                        Worksheet.Range(Worksheet.Cell(row + 2, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 3, iclo_in)).Style.Font.SetFontSize(12);
                        Worksheet.Range(Worksheet.Cell(row + 2, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 3, iclo_in)).Style.Font.Bold = true;

                        var ID_NL = db_context.NhanViens.Where(x => x.ID == ID_UpLoad.NhanVien_TK).FirstOrDefault();
                        if (ID_NL != null)
                        {
                            var NL = db_context.NguoiDungs.Where(x => x.TenDangNhap == ID_NL.MaNV).FirstOrDefault();
                            Worksheet.Range(Worksheet.Cell(row + 4, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 6, iclo_in)).Merge();
                            var imagePath_NL = AppDomain.CurrentDomain.BaseDirectory + @Url.Content("~/UploadedFiles/" + System.IO.Path.GetFileName(NL.ChuKy));
                            //Merge ảnh chữ ký
                            if (NL.ChuKy != null)
                            {
                                var image = Worksheet.AddPicture(imagePath_NL)
                                          .MoveTo(Worksheet.Cell(row + 4, (ChuKy + ChuKy) + 1))
                                          .Scale(0.3);
                                image.Height = 50;
                                image.Width = 100;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                                //Merge ảnh chữ ký
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Merge();
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Value = ID_NL.HoTen;
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Font.SetFontSize(12);
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Font.Bold = true;
                            }

                        }
                        else
                        {
                            Worksheet.Range(Worksheet.Cell(row + 4, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 6, iclo_in)).Merge();
                            var imagePath = AppDomain.CurrentDomain.BaseDirectory + @"Content\assets\images\logoExport.png";
                            var image = Worksheet.AddPicture(imagePath)
                                     .MoveTo(Worksheet.Cell(row + 4, (ChuKy + ChuKy) + 1))
                                     .Scale(0.3);
                            image.Height = 50;
                            image.Width = 100;
                            Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                            var BP_NM = db_context.PhongBans.Where(x => x.IDPhongBan == ID_UpLoad.PhongBanID).FirstOrDefault();
                            //Merge ảnh chữ ký
                            Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Merge();
                            Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Value = BP_NM.TenPhongBan;
                            Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Font.SetFontSize(12);
                            Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Font.Bold = true;
                        }
                    }
                    else if (ID_UpLoad.TKTPBP == 0 && ID_UpLoad.TKNVAT == 1 && ID_UpLoad.TKTPAT == 1)
                    {
                        //Merge vị trí làm việc
                        var ID_TPAT = db_context.NhanViens.Where(x => x.ID == ID_UpLoad.TPAT).FirstOrDefault();
                        var ID_NVAT = db_context.NhanViens.Where(x => x.ID == ID_UpLoad.NVAT).FirstOrDefault();
                        var TP_ATMT = db_context.NguoiDungs.Where(x => x.TenDangNhap == ID_TPAT.MaNV).FirstOrDefault();
                        var NVAT = db_context.NguoiDungs.Where(x => x.TenDangNhap == ID_NVAT.MaNV).FirstOrDefault();
                        var imagePath_NVAT = AppDomain.CurrentDomain.BaseDirectory + @Url.Content("~/UploadedFiles/" + System.IO.Path.GetFileName(NVAT.ChuKy));
                        Worksheet.Range(Worksheet.Cell(row + 2, 2), Worksheet.Cell(row + 3, ChuKy)).Merge();
                        Worksheet.Range(Worksheet.Cell(row + 2, 2), Worksheet.Cell(row + 3, ChuKy)).Value = "P.ATMT";
                        Worksheet.Range(Worksheet.Cell(row + 2, 2), Worksheet.Cell(row + 3, ChuKy)).Style.Font.SetFontSize(12);
                        Worksheet.Range(Worksheet.Cell(row + 2, 2), Worksheet.Cell(row + 3, ChuKy)).Style.Font.Bold = true;

                        //Merge ảnh chữ ký
                        Worksheet.Range(Worksheet.Cell(row + 4, 2), Worksheet.Cell(row + 6, ChuKy)).Merge();
                        if (NVAT.ChuKy != null)
                        {
                            var image = Worksheet.AddPicture(imagePath_NVAT)
                           .MoveTo(Worksheet.Cell(row + 4, 2))
                           .Scale(0.3);
                            image.Height = 50;
                            image.Width = 100;
                            Worksheet.Cell(row + 4, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            Worksheet.Cell(row + 4, 2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        }
                        else
                        {
                            var imagePath = AppDomain.CurrentDomain.BaseDirectory + @"Content\assets\images\logoExport.png";
                            var image = Worksheet.AddPicture(imagePath)
                         .MoveTo(Worksheet.Cell(row + 4, 2))
                         .Scale(0.3);
                            image.Height = 50;
                            image.Width = 100;
                            Worksheet.Cell(row + 4, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            Worksheet.Cell(row + 4, 2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        }

                        //Merge tên người duyệt
                        Worksheet.Range(Worksheet.Cell(row + 7, 2), Worksheet.Cell(row + 8, ChuKy)).Merge();
                        Worksheet.Range(Worksheet.Cell(row + 7, 2), Worksheet.Cell(row + 8, ChuKy)).Value = ID_NVAT.HoTen;
                        Worksheet.Range(Worksheet.Cell(row + 7, 2), Worksheet.Cell(row + 8, ChuKy)).Style.Font.SetFontSize(12);
                        Worksheet.Range(Worksheet.Cell(row + 7, 2), Worksheet.Cell(row + 8, ChuKy)).Style.Font.Bold = true;


                        //Merge vị trí làm việc

                        if (ID_TPAT != null)
                        {
                            var TP_BP = db_context.NguoiDungs.Where(x => x.TenDangNhap == ID_TPAT.MaNV).FirstOrDefault();
                            var imagePath_BP = AppDomain.CurrentDomain.BaseDirectory + @Url.Content("~/UploadedFiles/" + System.IO.Path.GetFileName(TP_BP.ChuKy));

                            Worksheet.Range(Worksheet.Cell(row + 2, ChuKy + 1), Worksheet.Cell(row + 3, ChuKy + ChuKy)).Merge();
                            Worksheet.Range(Worksheet.Cell(row + 2, ChuKy + 1), Worksheet.Cell(row + 3, ChuKy + ChuKy)).Value = "T/PBP";
                            Worksheet.Range(Worksheet.Cell(row + 2, ChuKy + 1), Worksheet.Cell(row + 3, ChuKy + ChuKy)).Style.Font.SetFontSize(12);
                            Worksheet.Range(Worksheet.Cell(row + 2, ChuKy + 1), Worksheet.Cell(row + 3, ChuKy + ChuKy)).Style.Font.Bold = true;

                            //Merge ảnh chữ ký
                            Worksheet.Range(Worksheet.Cell(row + 4, ChuKy + 1), Worksheet.Cell(row + 6, ChuKy + ChuKy)).Merge();

                            if (TP_BP.ChuKy != null)
                            {
                                var image = Worksheet.AddPicture(imagePath_BP)
                                          .MoveTo(Worksheet.Cell(row + 4, ChuKy + 1))
                                          .Scale(0.3);
                                image.Height = 50;
                                image.Width = 100;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                            }
                            else
                            {
                                var imagePath = AppDomain.CurrentDomain.BaseDirectory + @"Content\assets\images\logoExport.png";
                                var image = Worksheet.AddPicture(imagePath)
                                          .MoveTo(Worksheet.Cell(row + 4, ChuKy + 1))
                                          .Scale(0.3);
                                image.Height = 50;
                                image.Width = 100;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                            }
                            //Merge tên người duyệt
                            Worksheet.Range(Worksheet.Cell(row + 7, ChuKy + 1), Worksheet.Cell(row + 8, ChuKy + ChuKy)).Merge();
                            Worksheet.Range(Worksheet.Cell(row + 7, ChuKy + 1), Worksheet.Cell(row + 8, ChuKy + ChuKy)).Value = ID_TPAT.HoTen;
                            Worksheet.Range(Worksheet.Cell(row + 7, ChuKy + 1), Worksheet.Cell(row + 8, ChuKy + ChuKy)).Style.Font.SetFontSize(12);
                            Worksheet.Range(Worksheet.Cell(row + 7, ChuKy + 1), Worksheet.Cell(row + 8, ChuKy + ChuKy)).Style.Font.Bold = true;
                        }
                        //Merge vị trí làm việc
                        Worksheet.Range(Worksheet.Cell(row + 2, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 3, iclo_in)).Merge();
                        Worksheet.Range(Worksheet.Cell(row + 2, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 3, iclo_in)).Value = "Người lập";
                        Worksheet.Range(Worksheet.Cell(row + 2, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 3, iclo_in)).Style.Font.SetFontSize(12);
                        Worksheet.Range(Worksheet.Cell(row + 2, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 3, iclo_in)).Style.Font.Bold = true;

                        var ID_NL = db_context.NhanViens.Where(x => x.ID == ID_UpLoad.NhanVien_TK).FirstOrDefault();
                        if (ID_NL != null)
                        {
                            var NL = db_context.NguoiDungs.Where(x => x.TenDangNhap == ID_NL.MaNV).FirstOrDefault();
                            Worksheet.Range(Worksheet.Cell(row + 4, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 6, iclo_in)).Merge();
                            var imagePath_NL = AppDomain.CurrentDomain.BaseDirectory + @Url.Content("~/UploadedFiles/" + System.IO.Path.GetFileName(NL.ChuKy));
                            //Merge ảnh chữ ký
                            if (NL.ChuKy != null)
                            {
                                var image = Worksheet.AddPicture(imagePath_NL)
                                          .MoveTo(Worksheet.Cell(row + 4, (ChuKy + ChuKy) + 1))
                                          .Scale(0.3);
                                image.Height = 50;
                                image.Width = 100;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                                //Merge ảnh chữ ký
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Merge();
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Value = ID_NL.HoTen;
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Font.SetFontSize(12);
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Font.Bold = true;
                            }

                        }
                        else
                        {
                            Worksheet.Range(Worksheet.Cell(row + 4, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 6, iclo_in)).Merge();
                            var imagePath = AppDomain.CurrentDomain.BaseDirectory + @"Content\assets\images\logoExport.png";
                            var image = Worksheet.AddPicture(imagePath)
                                     .MoveTo(Worksheet.Cell(row + 4, (ChuKy + ChuKy) + 1))
                                     .Scale(0.3);
                            image.Height = 50;
                            image.Width = 100;
                            Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                            var BP_NM = db_context.PhongBans.Where(x => x.IDPhongBan == ID_UpLoad.PhongBanID).FirstOrDefault();
                            //Merge ảnh chữ ký
                            Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Merge();
                            Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Value = BP_NM.TenPhongBan;
                            Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Font.SetFontSize(12);
                            Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Font.Bold = true;
                        }
                    }
                    else if (ID_UpLoad.TKTPBP == 1 && ID_UpLoad.TKNVAT == 1 && ID_UpLoad.TPAT == 0 || ID_UpLoad.TKTPBP == 0 && ID_UpLoad.TKNVAT == 1 && ID_UpLoad.TPAT == 0)
                    {
                        //Merge vị trí làm việc
                        //var ID_TPAT = db_context.NhanViens.Where(x => x.ID == ID_UpLoad.TPAT).FirstOrDefault();
                        //var TP_ATMT = db_context.NguoiDungs.Where(x => x.TenDangNhap == ID_TPAT.MaNV).FirstOrDefault();
                        //var imagePath_TPAT = AppDomain.CurrentDomain.BaseDirectory + @Url.Content("~/UploadedFiles/" + System.IO.Path.GetFileName(TP_ATMT.ChuKy));

                        var ID_NVAT = db_context.NhanViens.Where(x => x.ID == ID_UpLoad.NVAT).FirstOrDefault();
                        var NVAT = db_context.NguoiDungs.Where(x => x.TenDangNhap == ID_NVAT.MaNV).FirstOrDefault();
                        var imagePath_NVAT = AppDomain.CurrentDomain.BaseDirectory + @Url.Content("~/UploadedFiles/" + System.IO.Path.GetFileName(NVAT.ChuKy));

                        Worksheet.Range(Worksheet.Cell(row + 2, 2), Worksheet.Cell(row + 3, ChuKy)).Merge();
                        Worksheet.Range(Worksheet.Cell(row + 2, 2), Worksheet.Cell(row + 3, ChuKy)).Value = "T/P P.ATMT";
                        Worksheet.Range(Worksheet.Cell(row + 2, 2), Worksheet.Cell(row + 3, ChuKy)).Style.Font.SetFontSize(12);
                        Worksheet.Range(Worksheet.Cell(row + 2, 2), Worksheet.Cell(row + 3, ChuKy)).Style.Font.Bold = true;

                        //if (NVAT.ChuKy != null)
                        //{
                        //    var image = Worksheet.AddPicture(imagePath_NVAT)
                        //   .MoveTo(Worksheet.Cell(row + 2, 3))
                        //   .Scale(0.3);
                        //    image.Height = 15;
                        //    image.Width = 30;
                        //    Worksheet.Cell(row + 4, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        //    Worksheet.Cell(row + 4, 2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        //}

                        //Merge ảnh chữ ký
                        Worksheet.Range(Worksheet.Cell(row + 4, 2), Worksheet.Cell(row + 6, ChuKy)).Merge();
                        if (NVAT.ChuKy != null)
                        {
                            var image = Worksheet.AddPicture(imagePath_NVAT)
                           .MoveTo(Worksheet.Cell(row + 4, 2))
                           .Scale(0.3);
                            image.Height = 50;
                            image.Width = 100;
                            Worksheet.Cell(row + 4, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            Worksheet.Cell(row + 4, 2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        }
                        else
                        {
                            var imagePath = AppDomain.CurrentDomain.BaseDirectory + @"Content\assets\images\logoExport.png";
                            var image = Worksheet.AddPicture(imagePath)
                         .MoveTo(Worksheet.Cell(row + 4, 2))
                         .Scale(0.3);
                            image.Height = 50;
                            image.Width = 100;
                            Worksheet.Cell(row + 4, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            Worksheet.Cell(row + 4, 2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        }

                        //Merge tên người duyệt
                        Worksheet.Range(Worksheet.Cell(row + 7, 2), Worksheet.Cell(row + 8, ChuKy)).Merge();
                        Worksheet.Range(Worksheet.Cell(row + 7, 2), Worksheet.Cell(row + 8, ChuKy)).Value = ID_NVAT.HoTen;
                        Worksheet.Range(Worksheet.Cell(row + 7, 2), Worksheet.Cell(row + 8, ChuKy)).Style.Font.SetFontSize(12);
                        Worksheet.Range(Worksheet.Cell(row + 7, 2), Worksheet.Cell(row + 8, ChuKy)).Style.Font.Bold = true;


                        //Merge vị trí làm việc
                        var ID_TPBP = db_context.NhanViens.Where(x => x.ID == ID_UpLoad.TPBP).FirstOrDefault();
                        if (ID_TPBP != null)
                        {
                            var TP_BP = db_context.NguoiDungs.Where(x => x.TenDangNhap == ID_TPBP.MaNV).FirstOrDefault();
                            var imagePath_BP = AppDomain.CurrentDomain.BaseDirectory + @Url.Content("~/UploadedFiles/" + System.IO.Path.GetFileName(TP_BP.ChuKy));

                            Worksheet.Range(Worksheet.Cell(row + 2, ChuKy + 1), Worksheet.Cell(row + 3, ChuKy + ChuKy)).Merge();
                            Worksheet.Range(Worksheet.Cell(row + 2, ChuKy + 1), Worksheet.Cell(row + 3, ChuKy + ChuKy)).Value = "T/P BP/NM";
                            Worksheet.Range(Worksheet.Cell(row + 2, ChuKy + 1), Worksheet.Cell(row + 3, ChuKy + ChuKy)).Style.Font.SetFontSize(12);
                            Worksheet.Range(Worksheet.Cell(row + 2, ChuKy + 1), Worksheet.Cell(row + 3, ChuKy + ChuKy)).Style.Font.Bold = true;

                            //Merge ảnh chữ ký
                            Worksheet.Range(Worksheet.Cell(row + 4, ChuKy + 1), Worksheet.Cell(row + 6, ChuKy + ChuKy)).Merge();

                            if (TP_BP.ChuKy != null)
                            {
                                var image = Worksheet.AddPicture(imagePath_BP)
                                          .MoveTo(Worksheet.Cell(row + 4, ChuKy + 1))
                                          .Scale(0.3);
                                image.Height = 50;
                                image.Width = 100;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                            }
                            else
                            {
                                var imagePath = AppDomain.CurrentDomain.BaseDirectory + @"Content\assets\images\logoExport.png";
                                var image = Worksheet.AddPicture(imagePath)
                                          .MoveTo(Worksheet.Cell(row + 4, ChuKy + 1))
                                          .Scale(0.3);
                                image.Height = 50;
                                image.Width = 100;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                            }
                            //Merge tên người duyệt
                            Worksheet.Range(Worksheet.Cell(row + 7, ChuKy + 1), Worksheet.Cell(row + 8, ChuKy + ChuKy)).Merge();
                            Worksheet.Range(Worksheet.Cell(row + 7, ChuKy + 1), Worksheet.Cell(row + 8, ChuKy + ChuKy)).Value = ID_TPBP.HoTen;
                            Worksheet.Range(Worksheet.Cell(row + 7, ChuKy + 1), Worksheet.Cell(row + 8, ChuKy + ChuKy)).Style.Font.SetFontSize(12);
                            Worksheet.Range(Worksheet.Cell(row + 7, ChuKy + 1), Worksheet.Cell(row + 8, ChuKy + ChuKy)).Style.Font.Bold = true;
                        }




                        //Merge vị trí làm việc


                        Worksheet.Range(Worksheet.Cell(row + 2, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 3, iclo_in)).Merge();
                        Worksheet.Range(Worksheet.Cell(row + 2, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 3, iclo_in)).Value = "Người lập";
                        Worksheet.Range(Worksheet.Cell(row + 2, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 3, iclo_in)).Style.Font.SetFontSize(12);
                        Worksheet.Range(Worksheet.Cell(row + 2, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 3, iclo_in)).Style.Font.Bold = true;

                        var ID_NL = db_context.NhanViens.Where(x => x.ID == ID_UpLoad.NhanVien_TK).FirstOrDefault();
                        if (ID_NL != null)
                        {
                            var NL = db_context.NguoiDungs.Where(x => x.TenDangNhap == ID_NL.MaNV).FirstOrDefault();
                            Worksheet.Range(Worksheet.Cell(row + 4, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 6, iclo_in)).Merge();
                            var imagePath_NL = AppDomain.CurrentDomain.BaseDirectory + @Url.Content("~/UploadedFiles/" + System.IO.Path.GetFileName(NL.ChuKy));
                            //Merge ảnh chữ ký
                            if (NL.ChuKy != null)
                            {
                                var image = Worksheet.AddPicture(imagePath_NL)
                                          .MoveTo(Worksheet.Cell(row + 4, (ChuKy + ChuKy) + 1))
                                          .Scale(0.3);
                                image.Height = 50;
                                image.Width = 100;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                                //Merge ảnh chữ ký
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Merge();
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Value = ID_NL.HoTen;
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Font.SetFontSize(12);
                                Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Font.Bold = true;
                            }

                        }
                        else
                        {
                            Worksheet.Range(Worksheet.Cell(row + 4, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 6, iclo_in)).Merge();
                            var imagePath = AppDomain.CurrentDomain.BaseDirectory + @"Content\assets\images\logoExport.png";
                            var image = Worksheet.AddPicture(imagePath)
                                     .MoveTo(Worksheet.Cell(row + 4, (ChuKy + ChuKy) + 1))
                                     .Scale(0.3);
                            image.Height = 50;
                            image.Width = 100;
                            Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            Worksheet.Cell(row + 4, ((ChuKy + ChuKy) + 1)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                            var BP_NM = db_context.PhongBans.Where(x => x.IDPhongBan == ID_UpLoad.PhongBanID).FirstOrDefault();
                            //Merge ảnh chữ ký
                            Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Merge();
                            Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Value = BP_NM.TenPhongBan;
                            Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Font.SetFontSize(12);
                            Worksheet.Range(Worksheet.Cell(row + 7, (ChuKy + ChuKy) + 1), Worksheet.Cell(row + 8, iclo_in)).Style.Font.Bold = true;
                        }
                    }


                    Worksheet.Cell(1, (iclo_in + 1 )).Value = "BM.02/QT.18.09\r\n Ngày hiệu lực: 15/09/2024 \r\n Lần sửa đổi: 03";
                    Worksheet.Cell(1, (iclo_in + 1)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                    //Worksheet.Cell(1, (iclo_in + 1)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    Worksheet.Cell(1, (iclo_in + 1)).Style.Font.Bold = true;
                    Worksheet.Cell(1, (iclo_in + 1)).Style.Alignment.WrapText = true;
                    Worksheet.Range(Worksheet.Cell(1, (iclo_in + 1)), Worksheet.Cell(1, iclo_in + 2)).Merge();



                    Worksheet.Range(Worksheet.Cell(2, 1), Worksheet.Cell(2, iclo_in + 2)).Merge();

                    Worksheet.Range(Worksheet.Cell(4, 7), Worksheet.Cell(4, iclo_in + 2)).Merge();


                    string bp = ID_UpLoad.NgayTK.ToString();
                    DateTime Ngay_TK = DateTime.Parse(bp);
                    Worksheet.Cell(3, (iclo_in + 1)).Value = "Tháng/Năm: " + Ngay_TK.ToString("dd/MM/yyyy");
                    Worksheet.Range(Worksheet.Cell(3, (iclo_in + 1)), Worksheet.Cell(3, iclo_in + 1)).Style.Font.SetFontName("Times New Roman");
                    Worksheet.Cell(3, (iclo_in + 1)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    Worksheet.Cell(3, (iclo_in + 1)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    Worksheet.Cell(3, (iclo_in + 1)).Style.Alignment.WrapText = true;
                    Worksheet.Range(Worksheet.Cell(3, (iclo_in + 1)), Worksheet.Cell(3, iclo_in + 2)).Merge();


                    //Worksheet.Range(Worksheet.Cell(1, (iclo_in - 3)), Worksheet.Cell(1, iclo_in)).Merge();
                    Worksheet.Range("A4:AB" + (row)).Style.Font.SetFontName("Times New Roman");
                    Worksheet.Range("A4:AB" + (row)).Style.Font.SetFontSize(11);
                    Worksheet.Range(Worksheet.Cell(4, 1), Worksheet.Cell(row, iclo_in + 2)).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    Worksheet.Range(Worksheet.Cell(4, 1), Worksheet.Cell(row, iclo_in + 2)).Style.Border.InsideBorder = XLBorderStyleValues.Thin;






                    var ID_PB = db_context.PhongBans.Where(x => x.IDPhongBan == ID_UpLoad.PhongBanID).FirstOrDefault();
                    Worksheet.Cell("A3").Value = "Bộ Phận:  " + ID_PB.TenPhongBan;
                    Worksheet.Range("A3").Style.Font.SetFontSize(12);
                    Worksheet.Cell(3, 1).Style.Font.Bold = true;
                    Workbook.SaveAs(fileNamemaunew);
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);

                    string fileName = ID_PB.TenPhongBan + "_" + Ngay_TK.ToString("ddMMyyyy") + ".xlsx";
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
                }
                else
                {

                    Worksheet.Cell("A3").Value = "Ngày xuất file: " + DateTime.Now.Date.ToString("dd/MM/yyyy");
                    Workbook.SaveAs(fileNamemaunew);
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                    string fileName = "Danh sách Tiêu hao - " + DateTime.Now.Date.ToString("dd/MM/yyyy") + ".xlsx";
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
                }
            }
            catch (Exception ex)
            {
                TempData["msg"] = "<script>alert('" + ex + "');window.location.href = '/Everyday/'</script>";
                return View(TempData);
            }
        }


        public ActionResult Create_New()
        {

            var IDCVKN = Models.MyAuthentication.IDPhongban.ToString();
            var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).SingleOrDefault();
            var pbt = db_context.PhongBans.Where(x => x.IDPhongBan == nd.NhanVien.IDPhongBan).SingleOrDefault();
            //TP BP/NM
            var TPBP = (from au in db_context.NguoiDungs.Where(x => x.IDChucVu == 1)
                        select new CheckInforUser
                        {
                            IDNhanVien = (int)au.NhanVienID,
                            HoTen = au.NhanVien.HoTen + " : " + au.NhanVien.MaNV,
                        }).ToList();
            //NV ATMT
            var NVATMT = (from au in db_context.NguoiDungs.Where(x => x.IDChucVu == 2)
                          select new CheckInforUser
                          {
                              IDNhanVien = (int)au.NhanVienID,
                              HoTen = au.NhanVien.HoTen + " : " + au.NhanVien.MaNV,
                          }).ToList(); ;
            //TP P. ATMT
            var TPPATMT = (from au in db_context.NguoiDungs.Where(x => x.IDChucVu == 3)
                           select new CheckInforUser
                           {
                               IDNhanVien = (int)au.NhanVienID,
                               HoTen = au.NhanVien.HoTen + " : " + au.NhanVien.MaNV,
                           }).ToList();

            ViewBag.TPBPList = new SelectList(TPBP, "IDNhanVien", "HoTen");
            ViewBag.NVATMTList = new SelectList(NVATMT, "IDNhanVien", "HoTen");
            ViewBag.TPPATMTList = new SelectList(TPPATMT, "IDNhanVien", "HoTen");

            List<PhongBan> pb = db_context.PhongBans.ToList();
            ViewBag.PBList = new SelectList(pb, "IDPhongBan", "TenPhongBan");

            List<TrangBiBHLD> tb = db_context.TrangBiBHLDs.ToList();
            ViewBag.TBList = new SelectList(tb, "IDLBHLD", "TenLoai");

            return PartialView();
        }

        [HttpPost]
        public ActionResult Create_New(FilenewstaffValidation _DO)
        {

            try
            {
                // Thêm mới danh sách tháng
                int ID_Upload = 0;
                DateTime Now = _DO.NgayTK;
                DateTime startDay = new DateTime(Now.Year, Now.Month, 1);
                DateTime endDay = startDay.AddMonths(1).AddDays(-1);
                var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).FirstOrDefault();
                if (nd.ChuKy == null)
                {
                    var ID_NV = db_context.NhanViens.Where(x => x.ID == nd.NhanVienID).FirstOrDefault();

                    TempData["msgSuccess"] = "<script>alert('Vui lòng cập nhật chứ ký CBNV: " + ID_NV.MaNV + ": " + ID_NV.HoTen + "');</script>";
                    return RedirectToAction("Index", "Filenewstaff");
                }
                if (_DO.TenFile == 1)
                {

                    var check_ = db_context.DinhBienDKs.Where(x => x.PhongBanID == _DO.PhongBanID && x.NgayXuat >= startDay && x.NgayXuat <= endDay && x.PheDuyetID == 0).ToList();
                    foreach (var t in check_)
                    {
                        db_context.DinhBienDK_update(t.IDDBDK, t.NhanSuID, t.PhongBanID, t.ToID, t.VTLVID, _DO.NgayTK, 0);
                    }
                }
                else if (_DO.TenFile == 2)
                {
                    var check_ = db_context.DinhBien_T.Where(x => x.PhongBanID == _DO.PhongBanID && x.NgayXuat >= startDay && x.NgayXuat <= endDay && x.PheDuyetID == 0).ToList();
                    foreach (var item in check_)
                    {
                        db_context.DinhBien_T_update(item.IDDB_T, item.PhongBanID, item.PhanXuongID, item.ToID, _DO.NgayTK);
                    }
                }
                else if (_DO.TenFile == 3)
                {
                    var check_ = db_context.DinhBienTHs.Where(x => x.PhongBanID == _DO.PhongBanID && x.NgayXuat >= startDay && x.NgayXuat <= endDay && x.PheDuyetID == 0).ToList();
                    foreach (var t in check_)
                    {
                        db_context.DinhBienTH_update(t.IDDBTH, t.NhanSuID, t.PhongBanID, t.ToID, t.VTLVID, _DO.NgayTK, t.TinhTrangID);
                    }
                }


                // lưu file

                if (_DO.ApproveFile != null)
                {
                    string path = Server.MapPath("~/FileApprove/");
                    if (!Directory.Exists(path))
                    {
                        Directory.CreateDirectory(path);
                    }
                    string FileName = _DO.ApproveFile.FileName != null ? DateTime.Now.ToString("yyyyMMddHHmm") : "";

                    string FileExtension = _DO.ApproveFile != null ? Path.GetExtension(_DO.ApproveFile.FileName) : "";


                    FileName = FileName.Trim() + FileExtension;
                    _DO.ApproveFile.SaveAs(path + FileName);
                    _DO.FilePath = "~/FileApprove/" + FileName;


                    System.Data.Entity.Core.Objects.ObjectParameter returnIDUpload = new System.Data.Entity.Core.Objects.ObjectParameter("IDUpload", typeof(int));
                    db_context.Upload_insert_all(_DO.PhongBanID, nd.NhanVienID, _DO.TenFile, _DO.FilePath, _DO.NgayTK, _DO.GhiChu, 0, 0, 0, 0, 0, 0, returnIDUpload);
                    ID_Upload = Convert.ToInt32(returnIDUpload.Value);
                }
                else
                {
                    System.Data.Entity.Core.Objects.ObjectParameter returnIDUpload = new System.Data.Entity.Core.Objects.ObjectParameter("IDUpload", typeof(int));
                    db_context.Upload_insert_all(_DO.PhongBanID, nd.NhanVienID, _DO.TenFile, null, _DO.NgayTK, _DO.GhiChu, 0, 0, 0, 0, 0, 0, returnIDUpload);
                    ID_Upload = Convert.ToInt32(returnIDUpload.Value);
                }


                //Trình ký danh sách tháng
                if (_DO.TPBP != 0)
                {
                    var ID_NV = db_context.NhanViens.Where(x => x.ID == _DO.TPBP).FirstOrDefault();
                    var Check_ = db_context.NguoiDungs.Where(x => x.TenDangNhap == ID_NV.MaNV).FirstOrDefault();
                    if (Check_.ChuKy == null)
                    {
                        TempData["msgSuccess"] = "<script>alert('Vui lòng cập nhật chứ ký CBNV: " + ID_NV.MaNV + ": " + ID_NV.HoTen + "');</script>";
                        return RedirectToAction("Index", "Filenewstaff");
                    }
                }
                if (_DO.NVAT != 0)
                {
                    var ID_NV = db_context.NhanViens.Where(x => x.ID == _DO.NVAT).FirstOrDefault();
                    var Check_ = db_context.NguoiDungs.Where(x => x.TenDangNhap == ID_NV.MaNV).FirstOrDefault();
                    if (Check_.ChuKy == null)
                    {
                        TempData["msgSuccess"] = "<script>alert('Vui lòng cập nhật chứ ký CBNV: " + ID_NV.MaNV + ": " + ID_NV.HoTen + "');</script>";
                        return RedirectToAction("Index", "Filenewstaff");
                    }
                }
                if (_DO.TPAT != 0)
                {
                    var ID_NV = db_context.NhanViens.Where(x => x.ID == _DO.TPAT).FirstOrDefault();
                    var Check_ = db_context.NguoiDungs.Where(x => x.TenDangNhap == ID_NV.MaNV).FirstOrDefault();
                    if (Check_.ChuKy == null)
                    {
                        TempData["msgSuccess"] = "<script>alert('Vui lòng cập nhật chứ ký CBNV: " + ID_NV.MaNV + ": " + ID_NV.HoTen + "');</script>";
                        return RedirectToAction("Index", "Filenewstaff");
                    }

                }

                var Signer = db_context.Upload_Signer(ID_Upload, _DO.TPBP, 0, null, _DO.NVAT, 0, null, _DO.TPAT, 0, null);
                var DO = db_context.Uploads.Where(x => x.IDUpload == ID_Upload).FirstOrDefault();
                if (DO.TenFile == 1)
                {
                    var DK = db_context.DinhBienDKs.Where(x => x.PhongBanID == DO.PhongBanID && x.NgayXuat == DO.NgayTK).ToList();
                    foreach (var item in DK)
                    {
                        db_context.DinhBienDK_saveALLds(item.IDDBDK, 1);
                    }

                    TempData["msgSuccess"] = "<script>alert('Trình ký thành công');</script>";
                }
                else if (DO.TenFile == 2)
                {
                    var DK = db_context.DinhBien_T.Where(x => x.PhongBanID == DO.PhongBanID && x.NgayXuat == DO.NgayTK).ToList();
                    foreach (var item in DK)
                    {
                        db_context.DinhBien_T_saveALLds(item.IDDB_T, 1);
                    }

                    TempData["msgSuccess"] = "<script>alert('Trình ký thành công');</script>";
                }
                else if (DO.TenFile == 3)
                {
                    var TH = db_context.DinhBienTHs.Where(x => x.PhongBanID == DO.PhongBanID && x.NgayXuat == DO.NgayTK).ToList();
                    foreach (var item in TH)
                    {
                        db_context.DinhBienTH_saveAllds(item.IDDBTH, 1);
                    }

                    TempData["msgSuccess"] = "<script>alert('Trình ký thành công');</script>";
                }

                //Phê duyệt P. ATMT
                //if (nd.NhanVienID == _DO.NVAT)
                //{
                //    db_context.Upload_updateNVAT(ID_Upload, _DO.GhiChu, 1, DateTime.Now);
                //}

                TempData["msgSuccess"] = "<script>alert('Thêm mới trình ký thành công');</script>";



            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Có lỗi khi thêm mới: " + e.Message + "');</script>";
            }

            return RedirectToAction("Index", "Filenewstaff");
        }

        //[HttpPost]
        //public ActionResult Create_New(FilenewstaffValidation _DO)
        //{

        //    try
        //    {
        //        // Thêm mới danh sách tháng
        //        int ID_Upload = 0;
        //        DateTime Now = _DO.NgayTK;
        //        DateTime startDay = new DateTime(Now.Year, Now.Month, 1);
        //        DateTime endDay = startDay.AddMonths(1).AddDays(-1);
        //        var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).FirstOrDefault();
        //        if (nd.ChuKy == null)
        //        {
        //            var ID_NV = db_context.NhanViens.Where(x => x.ID == nd.NhanVienID).FirstOrDefault();

        //            TempData["msgSuccess"] = "<script>alert('Vui lòng cập nhật chứ ký CBNV: " + ID_NV.MaNV + ": " + ID_NV.HoTen + "');</script>";
        //            return RedirectToAction("Index", "Filenewstaff");
        //        }
        //        if (_DO.TenFile == 1)
        //        {

        //            var check_ = db_context.DinhBienDKs.Where(x => x.PhongBanID == _DO.PhongBanID && x.NgayXuat >= startDay && x.NgayXuat <= endDay && x.PheDuyetID == 0).ToList();
        //            foreach(var t in check_)
        //            {
        //                db_context.DinhBienDK_update(t.IDDBDK, t.NhanSuID, t.PhongBanID, t.ToID, t.VTLVID, _DO.NgayTK, 0);
        //            }    
        //        }
        //        else if (_DO.TenFile == 2)
        //        {
        //            var check_ = db_context.DinhBien_T.Where(x => x.PhongBanID == _DO.PhongBanID && x.NgayXuat >= startDay && x.NgayXuat <= endDay && x.PheDuyetID == 0).ToList();
        //            foreach(var item in check_)
        //            {
        //                db_context.DinhBien_T_update(item.IDDB_T, item.PhongBanID, item.PhanXuongID, item.ToID, _DO.NgayTK);
        //            }    
        //        }
        //        else if (_DO.TenFile == 3)
        //        {
        //            var check_ = db_context.DinhBienTHs.Where(x => x.PhongBanID == _DO.PhongBanID && x.NgayXuat >= startDay && x.NgayXuat <= endDay && x.PheDuyetID == 0).ToList();
        //            foreach (var t in check_)
        //            {
        //                db_context.DinhBienTH_update(t.IDDBTH, t.NhanSuID, t.PhongBanID, t.ToID, t.VTLVID, _DO.NgayTK, t.TinhTrangID);
        //            }
        //        }


        //        // lưu file

        //        if (_DO.ApproveFile != null)
        //        {
        //            string path = Server.MapPath("~/FileApprove/");
        //            if (!Directory.Exists(path))
        //            {
        //                Directory.CreateDirectory(path);
        //            }
        //            string FileName = _DO.ApproveFile.FileName != null ? DateTime.Now.ToString("yyyyMMddHHmm") : "";

        //            string FileExtension = _DO.ApproveFile != null ? Path.GetExtension(_DO.ApproveFile.FileName) : "";


        //            FileName = FileName.Trim() + FileExtension;
        //            _DO.ApproveFile.SaveAs(path + FileName);
        //            _DO.FilePath = "~/FileApprove/" + FileName;


        //            System.Data.Entity.Core.Objects.ObjectParameter returnIDUpload = new System.Data.Entity.Core.Objects.ObjectParameter("IDUpload", typeof(int));
        //            db_context.Upload_insert_all(_DO.PhongBanID, nd.NhanVienID, _DO.TenFile, _DO.FilePath, _DO.NgayTK, _DO.GhiChu, 0, 0, 0, 0, 0, 0, returnIDUpload);
        //            ID_Upload = Convert.ToInt32(returnIDUpload.Value);
        //        }
        //        else
        //        {
        //            System.Data.Entity.Core.Objects.ObjectParameter returnIDUpload = new System.Data.Entity.Core.Objects.ObjectParameter("IDUpload", typeof(int));
        //            db_context.Upload_insert_all(_DO.PhongBanID, nd.NhanVienID, _DO.TenFile, null, _DO.NgayTK, _DO.GhiChu, 0, 0, 0, 0, 0, 0, returnIDUpload);
        //            ID_Upload = Convert.ToInt32(returnIDUpload.Value);
        //        }


        //        //Trình ký danh sách tháng
        //        if (_DO.TPBP != 0)
        //        {
        //            var ID_NV = db_context.NhanViens.Where(x => x.ID == _DO.TPBP).FirstOrDefault();
        //            var Check_ = db_context.NguoiDungs.Where(x => x.TenDangNhap == ID_NV.MaNV).FirstOrDefault();
        //            if (Check_.ChuKy == null)
        //            {
        //                TempData["msgSuccess"] = "<script>alert('Vui lòng cập nhật chứ ký CBNV: " + ID_NV.MaNV + ": " + ID_NV.HoTen + "');</script>";
        //                return RedirectToAction("Index", "Filenewstaff");
        //            }
        //        }
        //        if (_DO.NVAT != 0)
        //        {
        //            var ID_NV = db_context.NhanViens.Where(x => x.ID == _DO.NVAT).FirstOrDefault();
        //            var Check_ = db_context.NguoiDungs.Where(x => x.TenDangNhap == ID_NV.MaNV).FirstOrDefault();
        //            if (Check_.ChuKy == null)
        //            {
        //                TempData["msgSuccess"] = "<script>alert('Vui lòng cập nhật chứ ký CBNV: " + ID_NV.MaNV + ": " + ID_NV.HoTen + "');</script>";
        //                return RedirectToAction("Index", "Filenewstaff");
        //            }
        //        }
        //        if (_DO.TPAT != 0)
        //        {
        //            var ID_NV = db_context.NhanViens.Where(x => x.ID == _DO.TPAT).FirstOrDefault();
        //            var Check_ = db_context.NguoiDungs.Where(x => x.TenDangNhap == ID_NV.MaNV).FirstOrDefault();
        //            if (Check_.ChuKy == null)
        //            {
        //                TempData["msgSuccess"] = "<script>alert('Vui lòng cập nhật chứ ký CBNV: " + ID_NV.MaNV + ": " + ID_NV.HoTen + "');</script>";
        //                return RedirectToAction("Index", "Filenewstaff");
        //            }

        //        }

        //        var Signer = db_context.Upload_Signer(ID_Upload, _DO.TPBP, 0, null, _DO.NVAT, 0, null, _DO.TPAT, 0, null);
        //        var DO = db_context.Uploads.Where(x => x.IDUpload == ID_Upload).FirstOrDefault();
        //        if (DO.TenFile == 1)
        //        {
        //            var DK = db_context.DinhBienDKs.Where(x => x.PhongBanID == DO.PhongBanID && x.NgayXuat == DO.NgayTK).ToList();
        //            foreach (var item in DK)
        //            {
        //                db_context.DinhBienDK_saveALLds(item.IDDBDK, 1);
        //            }

        //            TempData["msgSuccess"] = "<script>alert('Trình ký thành công');</script>";
        //        }
        //        else if (DO.TenFile == 2)
        //        {
        //            var DK = db_context.DinhBien_T.Where(x => x.PhongBanID == DO.PhongBanID && x.NgayXuat == DO.NgayTK).ToList();
        //            foreach (var item in DK)
        //            {
        //                db_context.DinhBien_T_saveALLds(item.IDDB_T, 1);
        //            }

        //            TempData["msgSuccess"] = "<script>alert('Trình ký thành công');</script>";
        //        }
        //        else if (DO.TenFile == 3)
        //        {
        //            var TH = db_context.DinhBienTHs.Where(x => x.PhongBanID == DO.PhongBanID && x.NgayXuat == DO.NgayTK).ToList();
        //            foreach (var item in TH)
        //            {
        //                db_context.DinhBienTH_saveAllds(item.IDDBTH, 1);
        //            }

        //            TempData["msgSuccess"] = "<script>alert('Trình ký thành công');</script>";
        //        }

        //        // Phê duyệt P. ATMT
        //        if(nd.NhanVienID == _DO.NVAT)
        //        {
        //            db_context.Upload_updateNVAT(ID_Upload, _DO.GhiChu, 1, DateTime.Now);
        //        }    

        //        TempData["msgSuccess"] = "<script>alert('Thêm mới trình ký thành công');</script>";



        //    }
        //    catch (Exception e)
        //    {
        //        TempData["msgError"] = "<script>alert('Có lỗi khi thêm mới: " + e.Message + "');</script>";
        //    }

        //    return RedirectToAction("Index", "Filenewstaff");
        //}
    }
}

