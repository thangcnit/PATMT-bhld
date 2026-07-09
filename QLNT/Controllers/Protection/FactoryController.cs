using QLNT.Models;
using QLNT.Models.Protection;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PagedList;
using ExcelDataReader;
using System.Data;
using System.IO;

namespace QLNT.Controllers.Protection
{
    public class FactoryController : Controller
    {
        QLNhaThauEntities db_context = new QLNhaThauEntities();
        // GET: Factory
        public ActionResult Index(int? page, int? PXID)
        {
            var px = (from nv in db_context.PhanXuongTheoDinhBiens
                         select new NestValidation
                         {
                             IDPX = (int)nv.IDPX,
                             TenPhanXuong = nv.IDPX + " : " + nv.TenPhanXuong
                         }).ToList();
            if (PXID == null) PXID = 0;
            ViewBag.PXList = new SelectList(px, "IDPX", "TenPhanXuong", PXID);

            var res = (from a in db_context.PhanXuongTheoDinhBiens
                       select new NestValidation()
                       {
                           IDPX = a.IDPX,
                           TenPhanXuong = a.TenPhanXuong
                       }).ToList();
            if (PXID != 0)
            {
                res = res.Where(x => x.IDPX == PXID).ToList();
            }
            if (page == null) page = 1;
            int pageSize = 50;
            int pageNumber = (page ?? 1);

            return View(res.ToPagedList(pageNumber, pageSize));
        }
        public ActionResult Delete(int id)
        {

            try
            {
                var IDVT = db_context.ThoiHanBHLDDKs.Where(x => x.PhanXuongID == id).Count();
                var Check_ID = db_context.DinhBienBHLDDKs.Where(x => x.PhanXuong == id).Count();
                if (IDVT > 0 || Check_ID > 0)
                {
                    TempData["msgError"] = "<script>alert('Dữ liệu đang tồn tại. Vui lòng kiểm tra lại');</script>";
                }
                else
                {
                    db_context.PhanXuongTheoDinhBien_delete(id);
                    TempData["msgError"] = "<script>alert('Xóa dữ liệu thành công');</script>";
                }
            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Xóa dữ liệu thất bại');</script>";
            }
            return RedirectToAction("Index", "Factory");
        }
        public ActionResult Edit(int id)
        {
            var res = (from a in db_context.PhanXuongTheoDinhBiens.Where(x => x.IDPX == id)
                       select new NestValidation()
                       {
                           IDPX = a.IDPX,
                           TenTo = a.TenPhanXuong
                       }).ToList();
            NestValidation DO = new NestValidation();

            if (res.Count > 0)
            {
                foreach (var a in res)
                {
                    DO.IDPX = a.IDPX;
                    DO.TenPhanXuong = a.TenPhanXuong;
                }
            }
            else
            {
                return HttpNotFound();
            }
            return PartialView(DO);
        }
        [HttpPost]
        public ActionResult Edit(NestValidation _DO)
        {
            try
            {

                db_context.PhanXuongTheoDinhBien_update(_DO.IDPX, _DO.TenPhanXuong);

                TempData["msgSuccess"] = "<script>alert('Cập nhập thành công');</script>";
            }
            catch (Exception e)
            {

                TempData["msgSuccess"] = "<script>alert('Cập nhập thất bại " + e.Message + " ');</script>";
            }

            return RedirectToAction("Index", "Factory");
        }
        public ActionResult ImportExcel()
        {
            return PartialView();
        }
        [HttpPost]
        public ActionResult ImportExcel(NestValidation _DO)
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
                    string TenTo = "";
                    try
                    {
                        for (int i = 2; i < dt.Rows.Count; i++)
                        {

                            TenTo = dt.Rows[i][0].ToString();
                            var Check_ID = db_context.PhanXuongTheoDinhBiens.Where(x => x.TenPhanXuong == TenTo).FirstOrDefault();
                            if(Check_ID != null)
                            {
                                db_context.PhanXuongTheoDinhBien_update(Check_ID.IDPX,TenTo);
                            }
                            else
                            {
                                db_context.PhanXuongTheoDinhBien_insert(TenTo);
                            }    
                        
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

            return RedirectToAction("Index", "Factory");
        }
    }
}