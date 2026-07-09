using ClosedXML.Excel;
using DocumentFormat.OpenXml.EMMA;
using PagedList;
using QLNT.Models;
using QLNT.Models.Protection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QLNT.Controllers
{
    public class CompleteapprovalDKController : Controller
    {
        QLNhaThauEntities db_context = new QLNhaThauEntities();
        // GET: CompleteapprovalDK
        public ActionResult Index(int? page, DateTime? begind, DateTime? endd, int? IDTBDK , int? IDSize, int? IDPhongBan)
        {
            List<PhongBan> pb1 = db_context.PhongBans.ToList();
            if (IDPhongBan == null) IDPhongBan = 0;
            ViewBag.PBList = new SelectList(pb1, "IDPhongBan", "TenPhongBan", IDPhongBan);


            var res = (from a in db_context.BHLDTKs
                       join dk in db_context.DinhBienTKs on a.DBTKID equals dk.IDDSTK
                       join bhld in db_context.TrangBiDKs on a.BHLDID equals bhld.IDTBDK
                       join s in db_context.Sizes on a.Size equals s.IDSize into ulist1
                       from s in ulist1.DefaultIfEmpty()
                       select new PeriodicdetailsValidation()
                       {
                           IDBHLDTK = a.IDBHLDTK,
                           NhanSuID = (int?)dk.NhanSuID??default,
                           DBTKID = (int)a.DBTKID,
                           PhongBanID = (int)dk.PhongBanID,
                           NgayXuat = (DateTime)dk.NgayXuat,
                           BHLDID = (int)a.BHLDID,
                           TenBHLD = bhld.TenTrangBi,
                           Soluong = (int)a.Soluong,
                           Size = (int?)a.Size??default,
                           TenSize = s.TenSize
                       }).ToList();
            if (IDPhongBan == 0)
            {
                res = res.Where(x => x.NgayXuat >= begind && x.NgayXuat <= endd && x.Soluong == 0).ToList();
            }
            else
            {
                res = res.Where(x => x.PhongBanID == IDPhongBan && x.NgayXuat >= begind && x.NgayXuat <= endd && x.Soluong == 0).ToList();
            }
            if (page == null) page = 1;
            int pageSize = 10000;
            int pageNumber = (page ?? 1);

            return View(res.OrderByDescending(x=>x.NgayXuat).ToPagedList(pageNumber, pageSize));
        }
        private List<PeriodicdetailsValidation> GetDemarcation(int? IDPhongBan, DateTime? begind, DateTime? endd)
        {
            var res = (from a in db_context.BHLDTKs
                       join dk in db_context.DinhBienTKs on a.DBTKID equals dk.IDDSTK
                       join bhld in db_context.TrangBiDKs on a.BHLDID equals bhld.IDTBDK
                       join s in db_context.Sizes on a.Size equals s.IDSize into ulist1
                       from s in ulist1.DefaultIfEmpty()
                       select new PeriodicdetailsValidation()
                       {
                           IDBHLDTK = a.IDBHLDTK,
                           NhanSuID = (int?)dk.NhanSuID ?? default,
                           DBTKID = (int)a.DBTKID,
                           PhongBanID = (int)dk.PhongBanID,
                           NgayXuat = (DateTime)dk.NgayXuat,
                           BHLDID = (int)a.BHLDID,
                           TenBHLD = bhld.TenTrangBi,
                           Soluong = (int)a.Soluong,
                           Size = (int?)a.Size ?? default,
                           TenSize = s.TenSize
                       }).ToList();
            if (IDPhongBan == 0)
            {
                res = res.Where(x => x.NgayXuat >= begind && x.NgayXuat <= endd && x.Soluong == 0).ToList();
            }
            else
            {
                res = res.Where(x => x.PhongBanID == IDPhongBan && x.NgayXuat >= begind && x.NgayXuat <= endd && x.Soluong == 0).ToList();
            }
            return res;
        }
        public ActionResult ExportToExcel(int? IDPhongBan, DateTime? begind, DateTime? endd)
        {
            var PhongBanID = "";
            var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).SingleOrDefault();
            var pbt = db_context.PhongBans.Where(x => x.IDPhongBan == nd.NhanVien.IDPhongBan).SingleOrDefault();
            DateTime now = DateTime.Now;
            var startDate = new DateTime(now.Year, now.Month, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);
            if (IDPhongBan == null)
            {
                PhongBanID = pbt.IDPhongBan.ToString();
            }
            else
            {
                PhongBanID = IDPhongBan.ToString();
                startDate = (DateTime)begind;
                endDate = (DateTime)endd;
            }
            int IDCT = 0;
            try
            {
                string fileNamemau = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\BM_ThongKeBPNM.xlsx";
                string fileNamemaunew = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\BM_ThongKeBPNM_Temp.xlsx";
                XLWorkbook Workbook = new XLWorkbook(fileNamemau);
                IXLWorksheet Worksheet = Workbook.Worksheet("TK");
                List<PeriodicdetailsValidation> Data = GetDemarcation(Convert.ToInt32(PhongBanID), startDate, endDate);
                List<int> al = new List<int>();
                List<int> Sz = new List<int>();
                var List = new List<PeriodicdetailsValidation>();
                foreach (var item in Data)
                {
                    al.Add((int)item.BHLDID);
                    Sz.Add((int)item.Size);

                }
                List<int> dissize = Sz.Distinct().ToList();
                List<int> distinct = al.Distinct().ToList();
                int row = 6, stt = 0, icol = 1;
                if (Data.Count > 0)
                {
                    foreach (var dis in distinct)
                    {
                        foreach (var size in dissize)
                        {
                            foreach (var item in Data)
                            {
                                var TH = db_context.ThoiHanBHLDDKs.Where(x => x.NhanSuID == item.NhanSuID).FirstOrDefault();
                                var CT = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == TH.IDTHDK && x.BHLDID == dis && x.Size == size).FirstOrDefault();
                                if (CT != null)
                                {
                                    //students.Add()
                                    List.Add(new PeriodicdetailsValidation()
                                    {
                                        BHLDID = (int)CT.BHLDID,
                                        SoLuong_TH = (int)CT.SoLuong,
                                        Size = (int)item.Size,
                                    });
                                }
                            }

                            var sum = List.Where(x => x.BHLDID == dis && x.Size == size).Sum(x => x.SoLuong_TH);
                            if (sum != 0)
                            {
                                row++; stt++; icol = 1;

                                var TenBHLD = db_context.TrangBiDKs.Where(x => x.IDTBDK == dis).FirstOrDefault();
                                Worksheet.Cell(row, icol).Value = stt;
                                Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                //Worksheet.Range("A7","B7").Merge();

                                icol++;

                                Worksheet.Cell(row, icol).Value = TenBHLD.TenTrangBi;
                                Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;


                                icol++;
                                Worksheet.Cell(row, icol).Value = sum;
                                Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                                Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                                //Worksheet.Range(row, icol, (row + ChiTiet.Count), icol).Merge();

                                var TenSize = db_context.Sizes.Where(x => x.IDSize == size).FirstOrDefault();
                                if (TenSize != null)
                                {
                                    icol++;
                                    Worksheet.Cell(row, icol).Value = TenSize.TenSize;
                                }
                                else
                                {
                                    Worksheet.Cell(row, icol).Value = "";
                                }
                                Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                                Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                                //Worksheet.Range(row, icol, (row + ChiTiet.Count), icol).Merge();
                            }
                        }
                    }

                    Worksheet.Range("A7:D" + (row)).Style.Font.SetFontName("Times New Roman");
                    Worksheet.Range("A7:D" + (row)).Style.Font.SetFontSize(13);
                    Worksheet.Range("A7:D" + (row)).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    Worksheet.Range("A7:D" + (row)).Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                    Worksheet.Cell("A3").Value = "Ngày: " + DateTime.Now.Date.ToString("dd/MM/yyyy");
                    Workbook.SaveAs(fileNamemaunew);
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                    string fileName = "Danh sách thống kê - " + DateTime.Now.Date.ToString("dd/MM/yyyy") + ".xlsx";
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
                }
                else
                {

                    Worksheet.Cell("A3").Value = "Ngày: " + DateTime.Now.Date.ToString("dd/MM/yyyy");
                    Workbook.SaveAs(fileNamemaunew);
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                    string fileName = "Danh sách thống kê - " + DateTime.Now.Date.ToString("dd/MM/yyyy") + ".xlsx";
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
                }
            }
            catch (Exception ex)
            {
                TempData["msgSuccess"] = "<script>alert('Xuất thống kê thất bại');</script>";
                return RedirectToAction("Index", "CompleteapprovalTH", new { begind = begind, endd = endd, IDPhongBan = IDPhongBan });
            }
        }
    }
}