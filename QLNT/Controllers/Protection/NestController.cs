using ClosedXML.Excel;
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
    public class NestController : Controller
    {
        QLNhaThauEntities db_context = new QLNhaThauEntities();
        // GET: Nest
        public ActionResult Index(int? page, int? ToID)
        {
            var Vitri = (from nv in db_context.ToTheoDinhBiens
                         select new NestValidation
                         {
                             IDT = (int)nv.IDT,
                             TenTo = nv.IDT + " : " + nv.TenTo
                         }).ToList();
            if (ToID == null) ToID = 0;
            ViewBag.TList = new SelectList(Vitri, "IDT", "TenTo", ToID);

            var res = (from a in db_context.ToTheoDinhBiens
                       select new NestValidation()
                       {
                           IDT = a.IDT,
                           TenTo = a.TenTo
                       }).ToList();
            if (ToID != 0)
            {
                res = res.Where(x => x.IDT == ToID).ToList();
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
                var IDVT = db_context.ThoiHanBHLDDKs.Where(x => x.ToID == id).Count();
                var Check_ID = db_context.DinhBienBHLDDKs.Where(x => x.ToLV == id).Count();
                if (IDVT > 0 || Check_ID > 0)
                {
                    TempData["msgError"] = "<script>alert('Dữ liệu đang tồn tại. Vui lòng kiểm tra lại');</script>";
                }
                else
                {
                    db_context.ToTheoDinhBien_delete(id);
                    TempData["msgError"] = "<script>alert('Xóa dữ liệu thành công');</script>";
                }
            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Xóa dữ liệu thất bại: Vui lòng xóa chi tiết trang bị BHLĐ');</script>";
            }
            return RedirectToAction("Index", "Nest");
        }
        public ActionResult Edit(int id)
        {
            var res = (from a in db_context.ToTheoDinhBiens.Where(x=>x.IDT == id)
                       select new NestValidation()
                       {
                           IDT = a.IDT,
                           TenTo = a.TenTo
                       }).ToList();
            NestValidation DO = new NestValidation();

            if (res.Count > 0)
            {
                foreach (var a in res)
                {
                    DO.IDT = a.IDT;
                    DO.TenTo = a.TenTo;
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

                db_context.ToTheoDinhBien_update(_DO.IDT, _DO.TenTo);

                TempData["msgSuccess"] = "<script>alert('Cập nhập thành công');</script>";
            }
            catch (Exception e)
            {

                TempData["msgSuccess"] = "<script>alert('Cập nhập thất bại " + e.Message + " ');</script>";
            }

            return RedirectToAction("Index", "Nest");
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
                            var Check = db_context.ToTheoDinhBiens.Where(x => x.TenTo.Contains(TenTo)).FirstOrDefault();
                            if(Check != null)
                            {
                                db_context.ToTheoDinhBien_update(Check.IDT,TenTo);
                            }
                            else
                            {
                                db_context.ToTheoDinhBien_insert(TenTo);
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

            return RedirectToAction("Index", "Nest");
        }
        public ActionResult ExportToExcel()
        {
            try
            {
                string fileNamemau = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\BM_Export.xlsx";
                string fileNamemaunew = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\BM_Export_Temp.xlsx";
                XLWorkbook Workbook = new XLWorkbook(fileNamemau);
                IXLWorksheet Worksheet = Workbook.Worksheet("VT");
                var Data = db_context.ToTheoDinhBiens.ToList();
                int row = 3;
                if (Data.Count > 0)
                {
                    foreach (var item in Data)
                    {
                        Worksheet.Cell(row, "A").Value = item.TenTo;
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
                    string fileName = "Danh sách tổ" + ".xlsx";
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
                }
                else
                {

                    //Worksheet.Cell("A3").Value = "Ngày: " + DateTime.Now.Date.ToString("dd/MM/yyyy");
                    Workbook.SaveAs(fileNamemaunew);
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                    string fileName = "Danh sách tổ" + ".xlsx";
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
                }
            }
            catch (Exception ex)
            {
                TempData["msgSuccess"] = "<script>alert('Xuất danh sách thất bại ');</script>";
                return RedirectToAction("Index", "Nest");
            }
        }

    }
}