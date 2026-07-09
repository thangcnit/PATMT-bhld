using ClosedXML.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using ExcelDataReader;
using PagedList;
using QLNT.Models;
using QLNT.Models.Protection;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QLNT.Controllers.Protection
{
    public class WorkingpositionController : Controller
    {
        QLNhaThauEntities db_context = new QLNhaThauEntities();
        // GET: Workingposition
        public ActionResult Index(int? page, int? ViTriID)
        {
         
            var Vitri = (from nv in db_context.ViTriTheoDinhBiens
                         select new WorkingpositionValidation
                         {
                                IDVT = (int)nv.IDVT,
                                TenViTri = nv.IDVT + " : " + nv.TenViTri
                            }).ToList();
            if (ViTriID == null) ViTriID = 0;
            ViewBag.VTList = new SelectList(Vitri, "IDVT", "TenViTri", ViTriID);

            var res = (from a in db_context.ViTriTheoDinhBiens
                       select new WorkingpositionValidation()
                       {
                           IDVT = a.IDVT,
                           TenViTri = a.TenViTri
                       }).ToList();
            if(ViTriID > 0)
            {
                res = res.Where(x=>x.IDVT == ViTriID).ToList();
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
                var IDVT = db_context.ThoiHanBHLDDKs.Where(x=>x.VTLVID == id).Count();
                var Check_ID = db_context.DinhBienBHLDDKs.Where(x=>x.ViTriLamViec == id).Count();
                if (IDVT > 0 || Check_ID > 0)
                {
                    TempData["msgError"] = "<script>alert('Dữ liệu đang tồn tại. Vui lòng kiểm tra lại');</script>";
                }   
                else
                {
                    db_context.ViTriTheoDinhBien_delete(id);
                    TempData["msgError"] = "<script>alert('Xóa dữ liệu thành công');</script>";
                }                  
            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Xóa dữ liệu thất bại: Vui lòng xóa chi tiết trang bị BHLĐ');</script>";
            }
            return RedirectToAction("Index", "Workingposition");
        }

        public ActionResult Edit(int id)
        {
            var res = (from a in db_context.ViTriTheoDinhBiens.Where(x=>x.IDVT == id)
                       select new WorkingpositionValidation()
                       {
                           IDVT = a.IDVT,
                           TenViTri = a.TenViTri
                       }).ToList();
            WorkingpositionValidation DO = new WorkingpositionValidation();

            if (res.Count > 0)
            {
                foreach (var a in res)
                {
                    DO.IDVT = a.IDVT;
                    DO.TenViTri = a.TenViTri;

                }
                List<ViTriTheoDinhBien> vt = db_context.ViTriTheoDinhBiens.ToList();
                ViewBag.IDVT = new SelectList(vt, "IDViTri", "TenViTri", DO.IDVT);
            }
            else
            {
                return HttpNotFound();
            }
            return PartialView(DO);
        }
        [HttpPost]
        public ActionResult Edit(WorkingpositionValidation _DO)
        {
            try
            {

                db_context.ViTriTheoDinhBien_update(_DO.IDVT, _DO.TenViTri);

                TempData["msgSuccess"] = "<script>alert('Cập nhập thành công');</script>";
            }
            catch (Exception e)
            {

                TempData["msgSuccess"] = "<script>alert('Cập nhập thất bại " + e.Message + " ');</script>";
            }

            return RedirectToAction("Index", "Workingposition");
        }
        public ActionResult ImportExcel()
        {
            return PartialView();
        }
        [HttpPost]
        public ActionResult ImportExcel(WorkingpositionValidation _DO)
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
                    string TenViTri = "";
                    try
                    {
                        for (int i = 2; i < dt.Rows.Count; i++)
                        {

                            TenViTri = dt.Rows[i][0].ToString();
                            var Check = db_context.ViTriTheoDinhBiens.Where(x=>x.TenViTri.Contains(TenViTri)).FirstOrDefault();
                            if(Check != null)
                            {
                                db_context.ViTriTheoDinhBien_update(Check.IDVT,TenViTri);
                            }
                            else
                            {
                                db_context.ViTriTheoDinhBien_insert(TenViTri);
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

            return RedirectToAction("Index", "Workingposition");
        }
        public ActionResult ExportToExcel(int? IDPhongBan, DateTime? begind, DateTime? endd)
        {
            try
            {
                string fileNamemau = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\BM_Export.xlsx";
                string fileNamemaunew = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\BM_Export_Temp.xlsx";
                XLWorkbook Workbook = new XLWorkbook(fileNamemau);
                IXLWorksheet Worksheet = Workbook.Worksheet("VT");
                var Data = db_context.ViTriTheoDinhBiens.ToList();
                int row = 3;
                if (Data.Count > 0)
                {
                    foreach(var item in Data)
                    {
                        Worksheet.Cell(row, "A").Value = item.TenViTri;
                        Worksheet.Cell(row, "A").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, "A").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, "A").Style.Alignment.WrapText = true;
                        row++;
                    }    
                 

                    Worksheet.Range("A3" + (row)).Style.Font.SetFontName("Times New Roman");
                    Worksheet.Range("A3" + (row)).Style.Font.SetFontSize(13);
                    Worksheet.Range("A3" + (row)).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    Worksheet.Range("A3" + (row)).Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                    //Worksheet.Cell("A3").Value = "Ngày: " + DateTime.Now.Date.ToString("dd/MM/yyyy");
                    Workbook.SaveAs(fileNamemaunew);
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                    string fileName = "Danh sách vị trí" + ".xlsx";
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
                }
                else
                {

                    //Worksheet.Cell("A3").Value = "Ngày: " + DateTime.Now.Date.ToString("dd/MM/yyyy");
                    Workbook.SaveAs(fileNamemaunew);
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                    string fileName = "Danh sách vị trí" + ".xlsx";
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
                }
            }
            catch (Exception ex)
            {
                TempData["msgSuccess"] = "<script>alert('Xuất danh sách thất bại ');</script>";
                return RedirectToAction("Index", "Workingposition");
            }
        }
    }

}