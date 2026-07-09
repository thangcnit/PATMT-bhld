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
    public class MaterialcodeController : Controller
    {
        QLNhaThauEntities db_context = new QLNhaThauEntities();
        // GET: Materialcode
        public ActionResult Index(int? page)
        {
            var res = (from a in db_context.MaVatTus
                       select new MaterialcodeValidation()
                       {
                           IDVatTu = a.IDVatTu,
                           MaVatTu = a.MaVatTu1,
                           TenVatTu = a.TenVatTu
                       }).ToList();

            if (page == null) page = 1;
            int pageSize = 50;
            int pageNumber = (page ?? 1);

            return View(res.ToPagedList(pageNumber, pageSize));
        }
        public ActionResult ImportExcel()
        {
            return PartialView();
        }
        [HttpPost]
        public ActionResult ImportExcel(MaterialcodeValidation _DO)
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
                    string MaVatTu = "";
                    string TenVatTu = "";
                    try
                    {
                        for (int i = 2; i < dt.Rows.Count; i++)
                        {

                            MaVatTu = dt.Rows[i][0].ToString();
                            TenVatTu = dt.Rows[i][1].ToString();
                            db_context.MaVatTu_insert(MaVatTu, TenVatTu);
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

            return RedirectToAction("Index", "Materialcode");
        }
    }
}