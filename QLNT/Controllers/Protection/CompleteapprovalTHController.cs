using ClosedXML.Excel;
using DocumentFormat.OpenXml.EMMA;
using DocumentFormat.OpenXml.Office2010.Excel;
using PagedList;
using QLNT.Models;
using QLNT.Models.Protection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QLNHATHAU.Controllers
{
    public class CompleteapprovalTHController : Controller
    {
        QLNhaThauEntities db_context = new QLNhaThauEntities();
        public ActionResult Index(int? page, DateTime? begind, DateTime? endd, int? IDPhongBan)
        {
            List<PhongBan> pb1 = db_context.PhongBans.ToList();
            if (IDPhongBan == null) IDPhongBan = 0;
            ViewBag.PBList = new SelectList(pb1, "IDPhongBan", "TenPhongBan", IDPhongBan);

            var res = (from a in db_context.ThoiHanBHLDDKCTs
                       join dk in db_context.ThoiHanBHLDDKs on a.THDKID equals dk.IDTHDK
                       join bh in db_context.TrangBiDKs on a.BHLDID equals bh.IDTBDK
                       join s in db_context.Sizes on a.Size equals s.IDSize into ulist1
                       from s in ulist1.DefaultIfEmpty()
                       join sd in db_context.TinhTrangSDs on a.IDSD equals sd.IDSD into ulist2
                       from sd in ulist2.DefaultIfEmpty()
                       select new PeriodicalperiodDetaiValidation()
                       {
                           IDTHDDKCT = a.IDTHDDKCT,
                           THDKID = (int)a.THDKID,
                           BHLDID = (int)a.BHLDID,
                           TenBHLD = bh.TenTrangBi,
                           ThoiHan = (int)a.ThoiHan,
                           NgayNV = (DateTime?)a.NgayNV ?? default,
                           ThoiHanNTT = (DateTime?)a.ThoiHanNTT ?? default,
                           SoLuong = (int)a.SoLuong,
                           Size = (int?)a.Size ?? default,
                           TenSize = s.TenSize,
                           IDSD = (int?)a.IDSD ?? default,
                           Tentinhtrang = sd.Tentinhtrang,
                           GhiChu = a.GhiChu,
                           PhongBanID = (int)dk.PhongBanID
                       }).ToList();
            if(IDPhongBan == 0)
            {
                res = res.Where(x=>x.ThoiHanNTT >= begind && x.ThoiHanNTT <= endd && x.IDSD == 1).ToList();
            }    
            else
            {
                res = res.Where(x => x.ThoiHanNTT >= begind && x.ThoiHanNTT <= endd && x.IDSD == 1 && x.PhongBanID == IDPhongBan).ToList();
            }
                if (page == null) page = 1;
            int pageSize = 100000;
            int pageNumber = (page ?? 1);
            return View(res.ToPagedList(pageNumber, pageSize));
        }
        private List<PeriodicalperiodDetaiValidation> GetDemarcation(int? IDPhongBan, DateTime? begind, DateTime? endd)
        {
            var res = (from a in db_context.ThoiHanBHLDDKCTs
                       join dk in db_context.ThoiHanBHLDDKs on a.THDKID equals dk.IDTHDK
                       join bh in db_context.TrangBiDKs on a.BHLDID equals bh.IDTBDK
                       join s in db_context.Sizes on a.Size equals s.IDSize into ulist1
                       from s in ulist1.DefaultIfEmpty()
                       join sd in db_context.TinhTrangSDs on a.IDSD equals sd.IDSD into ulist2
                       from sd in ulist2.DefaultIfEmpty()
                       select new PeriodicalperiodDetaiValidation()
                       {
                           IDTHDDKCT = a.IDTHDDKCT,
                           THDKID = (int)a.THDKID,
                           BHLDID = (int)a.BHLDID,
                           TenBHLD = bh.TenTrangBi,
                           ThoiHan = (int)a.ThoiHan,
                           NgayNV = (DateTime?)a.NgayNV ?? default,
                           ThoiHanNTT = (DateTime?)a.ThoiHanNTT ?? default,
                           SoLuong = (int)a.SoLuong,
                           Size = (int?)a.Size ?? default,
                           TenSize = s.TenSize,
                           IDSD = (int?)a.IDSD ?? default,
                           Tentinhtrang = sd.Tentinhtrang,
                           GhiChu = a.GhiChu,
                           PhongBanID = (int)dk.PhongBanID
                       }).ToList();
            if (IDPhongBan == 0)
            {
                res = res.Where(x => x.ThoiHanNTT >= begind && x.ThoiHanNTT <= endd && x.IDSD == 1).ToList();
            }
            else
            {
                res = res.Where(x => x.ThoiHanNTT >= begind && x.ThoiHanNTT <= endd && x.IDSD == 1 && x.PhongBanID == IDPhongBan).ToList();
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
                List<PeriodicalperiodDetaiValidation> Data = GetDemarcation(Convert.ToInt32(PhongBanID), startDate, endDate);
                List<int> al = new List<int>();
                List<int> Sz = new List<int>();
                foreach(var item in Data)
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
                            var TenTB = db_context.ThoiHanBHLDDKCTs.Where(x => x.BHLDID == dis && x.Size == size).FirstOrDefault();
                            var sum = Data.Where(x => x.BHLDID == dis && x.Size == size).Sum(x => x.SoLuong);
                            if (TenTB != null)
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

                                //MaNhanVien = item.MaNV.ToString();
                                //Worksheet.Range("C7", "D7").Merge();

                                icol++;
                                Worksheet.Cell(row, icol).Value = sum;
                                Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                                Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                                //Worksheet.Range(row, icol, (row + ChiTiet.Count), icol).Merge();

                                var TenSize = db_context.Sizes.Where(x => x.IDSize == size).FirstOrDefault();
                                if(TenSize != null)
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
                return RedirectToAction("Index", "CompleteapprovalTH", new {begind = begind, endd = endd, IDPhongBan = IDPhongBan });
            }
        }


        public ActionResult Price(int? page, DateTime? begind, DateTime? endd, int? IDPhongBan)
        {
            List<PhongBan> pb1 = db_context.PhongBans.ToList();
            if (IDPhongBan == null) IDPhongBan = 0;
            ViewBag.PBList = new SelectList(pb1, "IDPhongBan", "TenPhongBan", IDPhongBan);

            var res = (from a in db_context.ThoiHanBHLDDKCTs
                       join dk in db_context.ThoiHanBHLDDKs on a.THDKID equals dk.IDTHDK
                       join bh in db_context.TrangBiDKs on a.BHLDID equals bh.IDTBDK
                       join s in db_context.Sizes on a.Size equals s.IDSize into ulist1
                       from s in ulist1.DefaultIfEmpty()
                       join sd in db_context.TinhTrangSDs on a.IDSD equals sd.IDSD into ulist2
                       from sd in ulist2.DefaultIfEmpty()
                       select new PeriodicalperiodDetaiValidation()
                       {
                           IDTHDDKCT = a.IDTHDDKCT,
                           THDKID = (int)a.THDKID,
                           BHLDID = (int)a.BHLDID,
                           GiaTien = (int?)bh.GiaTien??default,
                           TenBHLD = bh.TenTrangBi,
                           ThoiHan = (int)a.ThoiHan,
                           NgayNV = (DateTime?)a.NgayNV ?? default,
                           ThoiHanNTT = (DateTime?)a.ThoiHanNTT ?? default,
                           SoLuong = (int)a.SoLuong,
                           Size = (int?)a.Size ?? default,
                           TenSize = s.TenSize,
                           IDSD = (int?)a.IDSD ?? default,
                           Tentinhtrang = sd.Tentinhtrang,
                           GhiChu = a.GhiChu,
                           PhongBanID = (int)dk.PhongBanID
                       }).ToList();
            if (IDPhongBan == 0)
            {
                res = res.Where(x => x.ThoiHanNTT >= begind && x.ThoiHanNTT <= endd && x.IDSD == 1).ToList();
            }
            else
            {
                res = res.Where(x => x.ThoiHanNTT >= begind && x.ThoiHanNTT <= endd && x.IDSD == 1 && x.PhongBanID == IDPhongBan).ToList();
            }
            if (page == null) page = 1;
            int pageSize = 100000;
            int pageNumber = (page ?? 1);
            return View(res.ToPagedList(pageNumber, pageSize));
        }
        public ActionResult ExportToExcel_Price(int? IDPhongBan, DateTime? begind, DateTime? endd)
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
                string fileNamemau = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\BM_ThongKeGiaTien.xlsx";
                string fileNamemaunew = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\BM_ThongKeGiaTien_Temp.xlsx";
                XLWorkbook Workbook = new XLWorkbook(fileNamemau);
                IXLWorksheet Worksheet = Workbook.Worksheet("TK");
                List<PeriodicalperiodDetaiValidation> Data = GetDemarcation(Convert.ToInt32(PhongBanID), startDate, endDate);
                List<int> al = new List<int>();
                foreach (var item in Data)
                {
                    al.Add((int)item.BHLDID);
                }
                List<int> distinct = al.Distinct().ToList();
                int row = 6, stt = 0, icol = 1;
                if (Data.Count > 0)
                {
                    foreach (var dis in distinct)
                    {
                        var TenTB = db_context.ThoiHanBHLDDKCTs.Where(x => x.BHLDID == dis).FirstOrDefault();
                        var sum = Data.Where(x => x.BHLDID == dis).Sum(x => x.SoLuong);
                        if (TenTB != null)
                        {
                            row++; stt++; icol = 1;

                            var TenBHLD = db_context.TrangBiDKs.Where(x => x.IDTBDK == dis).FirstOrDefault();
                            Worksheet.Cell(row, icol).Value = stt;
                            Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
 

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

                            int sl = sum;
                            int gt = Convert.ToInt32(TenBHLD.GiaTien);
                            int GiaTri = sl * gt;

                            icol++;
                            Worksheet.Cell(row, icol).Value = GiaTri.ToString("#,##0 VNĐ");
                            Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                            Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                            Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                        }


                    }

                    Worksheet.Range("A7:E" + (row)).Style.Font.SetFontName("Times New Roman");
                    Worksheet.Range("A7:E" + (row)).Style.Font.SetFontSize(13);
                    Worksheet.Range("A7:E" + (row)).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    Worksheet.Range("A7:E" + (row)).Style.Border.InsideBorder = XLBorderStyleValues.Thin;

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
                return RedirectToAction("Price", "CompleteapprovalTH", new { begind = begind, endd = endd, IDPhongBan = IDPhongBan });
            }
        }
    }
}