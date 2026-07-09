//using ClosedXML.Excel;
//using PagedList;
//using QLNT.Models;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Web;
//using System.Web.Mvc;

//namespace QLNHATHAU.Controllers
//{
//    public class RegistrationDetaiController : Controller
//    {
//        QLNhaThauEntities db_context = new QLNhaThauEntities();
//        // GET: RegistrationDetai
//        public ActionResult Index(int? page, int? id)
//        {

//            var res = (from a in db_context.DKKhachCTs.Where(x => x.DangKyKHID == id)
//                       join dk in db_context.DKKhaches on a.DangKyKHID equals dk.IDDangKyKH
//                       select new RegistrationDetaiValidation()
//                       {
//                           IDDKKCT = a.IDDKKCT,
//                           DangKyKHID = (int)a.DangKyKHID,
//                           HoTen = a.HoTen,
//                           CMNN = a.CMNN
//                       });

//            if (page == null) page = 1;
//            int pageSize = 10;
//            int pageNumber = (int)(page ?? 1);
//            return View(res.ToList().ToPagedList(pageNumber, pageSize));
//        }
//        public ActionResult Create(int? id)
//        {
//            db_context.Configuration.ProxyCreationEnabled = false;
//            List<DKKhach> dk = db_context.DKKhaches.Where(x => x.IDDangKyKH == id).ToList();
//            ViewBag.DKKList = new SelectList(dk, "IDDangKyKH", "NguoiDaiDien");

//            return PartialView();
//        }
//        [HttpPost]
//        public ActionResult Create(RegistrationDetaiValidation _DO)
//        {
//            if (ModelState.IsValid)
//            {

//                try
//                {

//                    db_context.DKKhachCT_insert(_DO.DangKyKHID, _DO.HoTen, _DO.CMNN);

//                    TempData["msgSuccess"] = "<script>alert('Thêm mới thành công');</script>";
//                }
//                catch (Exception e)
//                {
//                    TempData["msgError"] = "<script>alert('Có lỗi khi thêm mới: " + e.Message + "');</script>";
//                }
//            }
//            return RedirectToAction("Index", "RegistrationDetai", new { id = _DO.DangKyKHID });
//        }
//        public ActionResult Delete(int? id)
//        {
//            var iddkct = db_context.DKKhachCTs.Where(x => x.IDDKKCT == id).Select(g => g.DangKyKHID).FirstOrDefault();
//            try
//            {
//                db_context.DKKhachCT_delete(id);
//            }
//            catch (Exception e)
//            {
//                TempData["msgSuccess"] = "<script>alert('Xóa dữ liệu thất bại: " + e.Message + "');</script>";
//            }
//            return RedirectToAction("Index", "RegistrationDetai", new { id = iddkct });
//        }
//        public ActionResult Edit(int? id)
//        {
//            var res = (from a in db_context.DKKhachCT_searchByID(id)
//                       select new RegistrationDetaiValidation
//                       {
//                           IDDKKCT = a.IDDKKCT,
//                           DangKyKHID = (int)a.DangKyKHID,
//                           HoTen = a.HoTen,
//                           CMNN = a.CMNN

//                       }).ToList();
//            RegistrationDetaiValidation DO = new RegistrationDetaiValidation();

//            if (res.Count > 0)
//            {
//                foreach (var a in res)
//                {
//                    DO.IDDKKCT = a.IDDKKCT;
//                    DO.DangKyKHID = (int)a.DangKyKHID;
//                    DO.HoTen = a.HoTen;
//                    DO.CMNN = a.CMNN;
//                }

//                db_context.Configuration.ProxyCreationEnabled = false;
//                List<DKKhach> dk = db_context.DKKhaches.Where(x => x.IDDangKyKH == id).ToList();
//                ViewBag.DKKList = new SelectList(dk, "IDDangKyKH", "NguoiDaiDien");
//            }
//            else
//            {
//                return HttpNotFound();
//            }
//            return PartialView(DO);
//        }
//        [HttpPost]
//        public ActionResult Edit(RegistrationDetaiValidation _DO, int id)
//        {
//            var iddkedit = db_context.DKKhachCTs.Where(x => x.IDDKKCT == id).Select(g => g.DangKyKHID).FirstOrDefault();
//            try
//            {

//                db_context.DKKhachCT_update(_DO.IDDKKCT, _DO.HoTen, _DO.CMNN);

//                TempData["msgSuccess"] = "<script>alert('Cập nhập thành công');</script>";
//            }
//            catch (Exception e)
//            {
//                TempData["msgSuccess"] = "<script>alert('Cập nhập thất bại " + e.Message + " ');</script>";
//            }

//            return RedirectToAction("Index", "RegistrationDetai", new { id = iddkedit });
//        }

//        public IList<RegistrationDetaiValidation> GetRegistration(int id)
//        {
//            var res = (from a in db_context.DKKhachCTs
//                       join dk in db_context.DKKhaches on a.DangKyKHID equals dk.IDDangKyKH
//                       select new RegistrationDetaiValidation()
//                       {
//                           IDDKKCT = a.IDDKKCT,
//                           DangKyKHID = (int)a.DangKyKHID,
//                           HoTen = a.HoTen,
//                           CMNN = a.CMNN,
//                           NguoiDaiDien = dk.NguoiDaiDien,
//                           TenNhaThau = dk.NhaThau.Ten,
//                           TenKhach = dk.LoaiKhach.TenLoai,
//                           TenCong = dk.Cong.TenCong,
//                           PhuongTien = dk.PhuongTien,
//                           BienSo = dk.BienSo,
//                           HKTT = dk.HKTT,
//                           NgayBL = (DateTime)dk.NgayBL
//                       }).Where(x => x.DangKyKHID == id).ToList();

//            return res;
//        }

//        public ActionResult ExportToExcel(int id)
//        {
//            var DangKyKHID = id;
//            try
//            {

//                string fileNameMau = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\MauDKK.xlsx";
//                string fileNameMauTemp = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\MauDKK_temp.xlsx";
//                XLWorkbook Workbook = new XLWorkbook(fileNameMau);
//                IXLWorksheet Worksheet = Workbook.Worksheet("DKK");

//                IList<RegistrationDetaiValidation> Registration = GetRegistration(DangKyKHID);

//                if (Registration.Count > 0)
//                {



//                    int row = 8, rowlast = 8, stt = 0;
//                    foreach (var item in Registration)
//                    {

//                        Worksheet.Cell("B5").Value = item.TenKhach;
//                        Worksheet.Cell("B5" + row).Style.Alignment.Horizontal = (ClosedXML.Excel.XLAlignmentHorizontalValues)XLAlignmentHorizontalValues.Center;
//                        Worksheet.Cell("B5" + row).Style.Alignment.Vertical = (ClosedXML.Excel.XLAlignmentVerticalValues)XLAlignmentVerticalValues.Center;
//                        Worksheet.Cell("B5" + row).Style.Alignment.WrapText = true;


//                        Worksheet.Cell("D5").Value = item.NgayBL.ToString("dd/MM/yyyy");
//                        Worksheet.Cell("D5" + row).Style.Alignment.Horizontal = (ClosedXML.Excel.XLAlignmentHorizontalValues)XLAlignmentHorizontalValues.Center;
//                        Worksheet.Cell("D5" + row).Style.Alignment.Vertical = (ClosedXML.Excel.XLAlignmentVerticalValues)XLAlignmentVerticalValues.Center;
//                        Worksheet.Cell("D5" + row).Style.DateFormat.Format = "dd/MM/yyyy";


//                        Worksheet.Cell("F5").Value = item.NguoiDaiDien;
//                        Worksheet.Cell("F5" + row).Style.Alignment.Horizontal = (ClosedXML.Excel.XLAlignmentHorizontalValues)XLAlignmentHorizontalValues.Center;
//                        Worksheet.Cell("F5" + row).Style.Alignment.Vertical = (ClosedXML.Excel.XLAlignmentVerticalValues)XLAlignmentVerticalValues.Center;
//                        Worksheet.Cell("F5" + row).Style.Alignment.WrapText = true;


//                        Worksheet.Cell("H5").Value = item.PhuongTien;
//                        Worksheet.Cell("H5" + row).Style.Alignment.Horizontal = (ClosedXML.Excel.XLAlignmentHorizontalValues)XLAlignmentHorizontalValues.Center;
//                        Worksheet.Cell("H5" + row).Style.Alignment.Vertical = (ClosedXML.Excel.XLAlignmentVerticalValues)XLAlignmentVerticalValues.Center;
//                        Worksheet.Cell("H5" + row).Style.Alignment.WrapText = true;

//                        Worksheet.Cell("B6").Value = item.TenCong;
//                        Worksheet.Cell("B6" + row).Style.Alignment.Horizontal = (ClosedXML.Excel.XLAlignmentHorizontalValues)XLAlignmentHorizontalValues.Center;
//                        Worksheet.Cell("B6" + row).Style.Alignment.Vertical = (ClosedXML.Excel.XLAlignmentVerticalValues)XLAlignmentVerticalValues.Center;
//                        Worksheet.Cell("B6" + row).Style.Alignment.WrapText = true;

//                        Worksheet.Cell("D6").Value = item.HKTT;
//                        Worksheet.Cell("D6" + row).Style.Alignment.Horizontal = (ClosedXML.Excel.XLAlignmentHorizontalValues)XLAlignmentHorizontalValues.Center;
//                        Worksheet.Cell("D6" + row).Style.Alignment.Vertical = (ClosedXML.Excel.XLAlignmentVerticalValues)XLAlignmentVerticalValues.Center;
//                        Worksheet.Cell("D6" + row).Style.Alignment.WrapText = true;

//                        Worksheet.Cell("F6").Value = item.TenNhaThau;
//                        Worksheet.Cell("F6" + row).Style.Alignment.Horizontal = (ClosedXML.Excel.XLAlignmentHorizontalValues)XLAlignmentHorizontalValues.Center;
//                        Worksheet.Cell("F6" + row).Style.Alignment.Vertical = (ClosedXML.Excel.XLAlignmentVerticalValues)XLAlignmentVerticalValues.Center;
//                        Worksheet.Cell("F6" + row).Style.Alignment.WrapText = true;

//                        Worksheet.Cell("H6").Value = item.BienSo;
//                        Worksheet.Cell("H6" + row).Style.Alignment.Horizontal = (ClosedXML.Excel.XLAlignmentHorizontalValues)XLAlignmentHorizontalValues.Center;
//                        Worksheet.Cell("H6" + row).Style.Alignment.Vertical = (ClosedXML.Excel.XLAlignmentVerticalValues)XLAlignmentVerticalValues.Center;
//                        Worksheet.Cell("H6" + row).Style.Alignment.WrapText = true;
//                        row++; stt++;
//                        rowlast = row + 1;

//                        Worksheet.Cell("A" + row).Value = stt;
//                        Worksheet.Cell("A" + row).Style.Alignment.Horizontal = (ClosedXML.Excel.XLAlignmentHorizontalValues)XLAlignmentHorizontalValues.Center;
//                        Worksheet.Cell("A" + row).Style.Alignment.Vertical = (ClosedXML.Excel.XLAlignmentVerticalValues)XLAlignmentVerticalValues.Center;
//                        Worksheet.Cell("A" + row).Style.Alignment.WrapText = true;

//                        Worksheet.Cell("B" + row).Value = item.HoTen;
//                        Worksheet.Cell("B" + row).Style.Alignment.Horizontal = (ClosedXML.Excel.XLAlignmentHorizontalValues)XLAlignmentHorizontalValues.Center;
//                        Worksheet.Cell("B" + row).Style.Alignment.Vertical = (ClosedXML.Excel.XLAlignmentVerticalValues)XLAlignmentVerticalValues.Center;
//                        Worksheet.Cell("B" + row).Style.Alignment.WrapText = true;

//                        Worksheet.Cell("C" + row).Value = item.CMNN;
//                        Worksheet.Cell("C" + row).Style.Alignment.Horizontal = (ClosedXML.Excel.XLAlignmentHorizontalValues)XLAlignmentHorizontalValues.Center;
//                        Worksheet.Cell("C" + row).Style.Alignment.Vertical = (ClosedXML.Excel.XLAlignmentVerticalValues)XLAlignmentVerticalValues.Center;
//                        Worksheet.Cell("C" + row).Style.Alignment.WrapText = true;

//                        row = rowlast - 1;
//                    }
//                    Worksheet.Range("A9:C" + (row)).Style.Font.SetFontName("Times New Roman");
//                    Worksheet.Range("A9:C" + (row)).Style.Font.SetFontSize(11);
//                    Worksheet.Range("A9:C" + (row)).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
//                    Worksheet.Range("A9:C" + (row)).Style.Border.InsideBorder = XLBorderStyleValues.Thin;
//                    Worksheet.Column("C").AdjustToContents();
//                    Worksheet.Cell("A1").Value = "Ngày xuất file: " + DateTime.Now.Date.ToString("dd/MM/yyyy");
//                    Workbook.SaveAs(fileNameMauTemp);
//                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNameMauTemp);
//                    string fileName = "Danh sách Khách.xlsx";
//                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
//                }
//                else
//                {
//                    TempData["msg"] = "<script>alert('Không có dữ liệu');window.location.href = '/RegistrationDetai'</script>";
//                    return RedirectToAction("Index", "RegistrationDetai", new { id = DangKyKHID });
//                }

//            }
//            catch (Exception ex)
//            {
//                TempData["msg"] = "<script>alert('" + ex + "');window.location.href = '/RegistrationDetai'</script>";
//                return RedirectToAction("Index", "RegistrationDetai", new { id = DangKyKHID });
//            }

//        }

//    }
//}