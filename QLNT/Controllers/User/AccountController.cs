using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.VariantTypes;
using ExcelDataReader;
using PagedList;
using QLNT.Common;
using QLNT.Models;
using QLNT.Models.User;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QLNT.Controllers
{
    public class AccountController : Controller
    {
        QLNhaThauEntities db_context = new QLNhaThauEntities();
        // GET: Account
        public ActionResult Index( int? page, string search)
        {

            var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).FirstOrDefault();
            var pbt = db_context.PhongBans.Where(x => x.IDPhongBan == nd.NhanVien.IDPhongBan).FirstOrDefault();
            var res = (from a in db_context.NguoiDungs
                       join nv in db_context.NhanViens on a.NhanVienID equals nv.ID
                       join q in db_context.Quyens on a.IDQuyen equals q.IDQuyen
                       join cv in db_context.ChucVus on a.IDChucVu equals cv.IDCV
                   
                       select new NguoiDungValidation()
                       {
                           IDNguoiDung = a.IDNguoiDung,
                           TenDangNhap = a.TenDangNhap,
                           NhanVienID =(int)a.NhanVienID,
                           PhongBanID =(int?)nv.IDPhongBan?? default,
                           MaNV = nv.MaNV,
                           HoTen = nv.HoTen,
                           TenPhongBan = a.NhanVien.PhongBan.TenPhongBan,
                           TenViTri = a.NhanVien.Vitri.TenViTri,
                           IDQuyen = (int)a.IDQuyen,
                           TenQuyen = q.TenQuyen,
                           IDChucVu = (int)a.IDChucVu,
                           TenCV = cv.TenCV,
                           ChuKy = a.ChuKy
                       }).ToList();
            if (nd.IDQuyen == 1 || nd.IDQuyen == 8)
            {
                if (search != null)
                {
                    res = res.Where(x => x.MaNV.Contains(search) || x.HoTen.Contains(search)).ToList();
                }
            }
            else
            {
                if (search != null)
                {
                    res = res.Where(x => x.MaNV.Contains(search) && x.PhongBanID == pbt.IDPhongBan || x.HoTen.Contains(search) && x.PhongBanID == pbt.IDPhongBan ||
                                        x.MaNV.Contains(search) && x.PhongBanID == nd.BDAID || x.HoTen.Contains(search) && x.PhongBanID == nd.BDAID).ToList();
                }
                else
                {
                    res = res.Where(x => x.PhongBanID == pbt.IDPhongBan || x.PhongBanID == pbt.IDPhongBan).ToList();
                }    
            }
            if (page == null) page = 1;
            int pageSize = 20;
            int pageNumber = ((int)(page ?? 1));
            return View(res.OrderByDescending(x => x.NhanVienID).ToList().ToPagedList(pageNumber, pageSize));

        }
        public ActionResult Delete(int id)
        {
            try
            {
                db_context.NguoiDung_delete(id);
            }
            catch (Exception e)
            {
                TempData["msgSuccess"] = "<script>alert('Xóa dữ liệu thất bại: " + e.Message + "');</script>";
            }
            return RedirectToAction("Index", "Account");
        }
        public ActionResult Create()
        {
            List<PhongBan> pb = db_context.PhongBans.ToList();
            ViewBag.PBList = new SelectList(pb, "IDPhongBan", "TenPhongBan");

            List<Quyen> q = db_context.Quyens.ToList();
            ViewBag.QList = new SelectList(q, "IDQuyen", "TenQuyen");

            List<ChucVu> cv = db_context.ChucVus.ToList();
            ViewBag.CVList = new SelectList(cv, "IDCV", "TenCV");

            List<PhongBan> da = db_context.PhongBans.ToList();
            ViewBag.DAList = new SelectList(da, "IDPhongBan", "TenPhongBan");

            var NhanVien = (from nv in db_context.NhanViens
                            select new NhanVienValidation
                            {
                                ID = (int)nv.ID,
                                HoTen = nv.MaNV + " : " + nv.HoTen
                            }).ToList();
            ViewBag.NVList = new SelectList(NhanVien, "ID", "HoTen");

            return PartialView();
        }
        [HttpPost]
        public ActionResult Create(NguoiDungValidation _DO, int? PhongBanDAID)
        {
            string MatKhau = "123456a@";
            var IDNhanVien = db_context.NhanViens.Where(x=>x.ID == _DO.NhanVienID).FirstOrDefault();
            try
            {
                db_context.NguoiDung_insert(IDNhanVien.MaNV, Encryptor.MD5Hash(MatKhau), _DO.NhanVienID, _DO.IDQuyen, 0, _DO.IDChucVu, PhongBanDAID);
                TempData["msgSuccess"] = "<script>alert('Thêm mới thành công');</script>";
            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Có lỗi khi thêm mới: " + e.Message + "');</script>";
            }

            return RedirectToAction("Index", "Account");
        }

        public ActionResult Edit(int id)
        {
            var res = (from a in db_context.NguoiDungs.Where(x=>x.IDNguoiDung == id)
                       select new NguoiDungValidation
                       {
                           IDNguoiDung = a.IDNguoiDung,
                           TenDangNhap = a.TenDangNhap,
                           NhanVienID =(int)a.NhanVienID,
                           IDQuyen = (int)a.IDQuyen,
                           IDChucVu =(int)a.IDChucVu,
                           BDAID =(int?)a.BDAID??default
                       }).ToList();
            NguoiDungValidation DO = new NguoiDungValidation();

            if (res.Count > 0)
            {
                foreach (var a in res)
                {
                    DO.IDNguoiDung = a.IDNguoiDung;
                    DO.TenDangNhap = a.TenDangNhap;
                    DO.NhanVienID = (int)a.NhanVienID;
                    DO.IDQuyen = (int)a.IDQuyen;
                    DO.IDChucVu = (int)a.IDChucVu;
                    DO.BDAID =(int?)a.BDAID??default;
                }

                List<NhanVien> nv = db_context.NhanViens.ToList();
                ViewBag.NVList = new SelectList(nv, "ID", "HoTen", DO.NhanVienID);

                List<Quyen> q = db_context.Quyens.ToList();
                ViewBag.QList = new SelectList(q, "IDQuyen", "TenQuyen", DO.IDQuyen);

                List<ChucVu> cv = db_context.ChucVus.ToList();
                ViewBag.CVList = new SelectList(cv, "IDCV", "TenCV", DO.IDChucVu);

                List<PhongBan> pb = db_context.PhongBans.ToList();
                ViewBag.PBList = new SelectList(pb, "IDPhongBan", "TenPhongBan",DO.BDAID);
            }
            else
            {
                return HttpNotFound();
            }
            return PartialView(DO);
        }
        [HttpPost]
        public ActionResult Edit(NguoiDungValidation _DO)
        {
            try
            {

                db_context.NguoiDung_updateTK(_DO.IDNguoiDung, _DO.TenDangNhap, _DO.NhanVienID,_DO.IDQuyen, _DO.IDChucVu, _DO.BDAID);

                TempData["msgSuccess"] = "<script>alert('Cập nhập thành công');</script>";
            }
            catch (Exception e)
            {

                TempData["msgSuccess"] = "<script>alert('Cập nhập thất bại " + e.Message + " ');</script>";
            }

            return RedirectToAction("Index", "Account");
        }
        public ActionResult ImportExcel()
        {
            return PartialView();
        }
        [HttpPost]
        public ActionResult ImportExcel(NguoiDungValidation _DO)
        {
            string filePath = string.Empty;
            if (Request != null)
            {
                HttpPostedFileBase file = Request.Files["FileUpload"];
                if ((file != null) && (file.ContentLength > 0) && !string.IsNullOrEmpty(file.FileName))
                {
                    string path = Server.MapPath("~/UploadedFiles/");
                    if (!Directory.Exists(path))
                    {
                        Directory.CreateDirectory(path);
                    }
                    filePath = path + Path.GetFileName(DateTime.Now.ToString("yyyyMMddHHmm") + "-" + file.FileName);

                    file.SaveAs(filePath);
                    Stream stream = file.InputStream;

                    IExcelDataReader reader = null;
                    if (file.FileName.EndsWith(".xls"))
                    {
                        reader = ExcelReaderFactory.CreateBinaryReader(stream);
                    }
                    else if (file.FileName.EndsWith(".xlsx"))
                    {
                        reader = ExcelReaderFactory.CreateOpenXmlReader(stream);
                    }
                    else
                    {
                        TempData["msg"] = "<script>alert('Vui lòng chọn đúng định dạng file Excel');</script>";
                        return View();
                    }
                    DataSet result = reader.AsDataSet();
                    DataTable dt = result.Tables[0];
                    reader.Close();
                    try
                    {
                        for (int i = 1; i < dt.Rows.Count; i++)
                        {

                            string TenDangNhap = dt.Rows[i][0].ToString().Trim();
                            string MatKhau = dt.Rows[i][1].ToString().Trim();
                            var id = db_context.NhanViens.Where(x=>x.MaNV == TenDangNhap).FirstOrDefault();
                            string QuyenID = dt.Rows[i][2].ToString().Trim();
                            string ChucVuID = dt.Rows[i][4].ToString().Trim();
                            string BDA = dt.Rows[i][5].ToString().Trim();
                            var idda = db_context.PhongBans.Where(x=>x.TenPhongBan == BDA).FirstOrDefault();

                            db_context.NguoiDung_insert(TenDangNhap, Encryptor.MD5Hash(MatKhau),id.ID, Convert.ToInt32(QuyenID),0, Convert.ToInt32(ChucVuID), idda.IDPhongBan);
                        }

                        TempData["msgSuccess"] = "<script>alert('Import dữ liệu thành công');</script>";
                    }
                    catch (Exception ex)
                    {
                        TempData["msgSuccess"] = "<script>alert('File import không đúng định dạng. Vui lòng tải biểu mẫu file import');</script>";
                    }
                }
                else
                {
                    TempData["msgSuccess"] = "<script>alert('Vui lòng nhập file Import');</script>";
                }
            }
            else
            {
                TempData["msgSuccess"] = "<script>alert('Vui lòng nhập file Import');</script>";
            }

            return RedirectToAction("Index", "Account");
        }
        public ActionResult Reset(int id)
        {
            var res = (from a in db_context.NguoiDung_SearchByID(id)
                       select new NguoiDungValidation
                       {
                           IDNguoiDung = a.IDNguoiDung,
                           MatKhau = a.MatKhau
                       }).ToList();
            NguoiDungValidation DO = new NguoiDungValidation();

            if (res.Count > 0)
            {
                foreach (var a in res)
                {
                    DO.IDNguoiDung = a.IDNguoiDung;
                    DO.MatKhau = a.MatKhau;
                }
            }
            else
            {
                return HttpNotFound();
            }
            return PartialView(DO);
        }
        [HttpPost]
        public ActionResult Reset(NguoiDungValidation _DO)
        {
            try
            {
                db_context.NguoiDung_reset(_DO.IDNguoiDung,_DO.MatKhau);

                TempData["msgSuccess"] = "<script>alert('Cập nhập thành công');</script>";
            }
            catch (Exception e)
            {

                TempData["msgSuccess"] = "<script>alert('Cập nhập thất bại " + e.Message + " ');</script>";
            }

            return RedirectToAction("Index", "Account");
        }
        public ActionResult ResetAccount(int? id)
        {
            string MatKhau ="123456a@";
            try
            {
                db_context.NguoiDung_reset(id, Encryptor.MD5Hash(MatKhau));

                TempData["msgSuccess"] = "<script>alert('Reset thành công');</script>";
            }
            catch (Exception e)
            {

                TempData["msgSuccess"] = "<script>alert('Reset thất bại " + e.Message + " ');</script>";
            }
            return RedirectToAction("Index", "Account");
        }

        public ActionResult Signature(int? id)
        {
            NguoiDungValidation DO = new NguoiDungValidation();
            if (id == null)
            {
                var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).FirstOrDefault();
                ViewBag.ID_ND = nd.IDNguoiDung;

                var res = (from a in db_context.NguoiDungs.Where(x => x.IDNguoiDung == nd.IDNguoiDung)
                           select new NguoiDungValidation
                           {
                               IDNguoiDung = a.IDNguoiDung,
                               TenDangNhap = a.TenDangNhap,
                               NhanVienID = (int)a.NhanVienID,
                               IDQuyen = (int)a.IDQuyen,
                               IDChucVu = (int)a.IDChucVu,
                               BDAID = (int?)a.BDAID ?? default,
                               ChuKy = a.ChuKy
                           }).ToList();
                if (res.Count > 0)
                {
                    foreach (var a in res)
                    {
                        DO.IDNguoiDung = a.IDNguoiDung;
                        DO.TenDangNhap = a.TenDangNhap;
                        DO.NhanVienID = (int)a.NhanVienID;
                        DO.IDQuyen = (int)a.IDQuyen;
                        DO.IDChucVu = (int)a.IDChucVu;
                        DO.BDAID = (int?)a.BDAID ?? default;
                        DO.ChuKy = a.ChuKy;
                    }
                }
                else
                {
                    return HttpNotFound();
                }

            }  
            else
            {
                var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == id).FirstOrDefault();
                ViewBag.ID_ND = nd.IDNguoiDung;
                var res = (from a in db_context.NguoiDungs.Where(x => x.IDNguoiDung == nd.IDNguoiDung)
                           select new NguoiDungValidation
                           {
                               IDNguoiDung = a.IDNguoiDung,
                               TenDangNhap = a.TenDangNhap,
                               NhanVienID = (int)a.NhanVienID,
                               IDQuyen = (int)a.IDQuyen,
                               IDChucVu = (int)a.IDChucVu,
                               BDAID = (int?)a.BDAID ?? default,
                               ChuKy = a.ChuKy
                           }).ToList();
                if (res.Count > 0)
                {
                    foreach (var a in res)
                    {
                        DO.IDNguoiDung = a.IDNguoiDung;
                        DO.TenDangNhap = a.TenDangNhap;
                        DO.NhanVienID = (int)a.NhanVienID;
                        DO.IDQuyen = (int)a.IDQuyen;
                        DO.IDChucVu = (int)a.IDChucVu;
                        DO.BDAID = (int?)a.BDAID ?? default;
                        DO.ChuKy = a.ChuKy;
                    }
                }
                else
                {
                    return HttpNotFound();
                }

            }

            return PartialView(DO);
        }
        [HttpPost]
        public ActionResult Signature(NguoiDungValidation _DO)
        {
            try
            {
                string path = Server.MapPath("~/UploadedFiles/");
                //string path ="~/Images/";
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
                var IDNV = db_context.NguoiDungs.Where(x => x.IDNguoiDung == _DO.IDNguoiDung).FirstOrDefault();
                string FileName = _DO.ImgChuky != null ? IDNV.TenDangNhap + DateTime.Now.ToString("yyyyMMddHHmm") + "_" + "Chukynhay" : "";
                //To Get File Extension  
                string FileExtension = _DO.ImgChuky != null ? Path.GetExtension(_DO.ImgChuky.FileName) : "";

                if (_DO.ImgChuky != null)
                {
                    FileName = FileName.Trim() + FileExtension;
                    _DO.ImgChuky.SaveAs(path + FileName);
                    _DO.ChuKy = "~/UploadedFiles/" + FileName;
                }
                else
                {
                    TempData["msgSuccess"] = "<script>alert('Vui lòng chọn chữ ký');</script>";
                    return RedirectToAction("Index", "Account");
                }
                db_context.NguoiDung_ChuKy(_DO.IDNguoiDung, _DO.ChuKy);
                TempData["msgSuccess"] = "<script>alert('Cập nhật chữ ký thành công');</script>";
            }
            catch (Exception e)
            {
                TempData["msgSuccess"] = "<script>alert('Cập nhập thất bại:" + e.Message + "');</script>";

            }

            return RedirectToAction("Index", "Account");
        }
    }
}
