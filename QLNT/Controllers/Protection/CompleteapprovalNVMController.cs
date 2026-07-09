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

namespace QLNT.Controllers.Protection
{
    public class CompleteapprovalNVMController : Controller
    {
        QLNhaThauEntities db_context = new QLNhaThauEntities();
        // GET: CompleteapprovalNVM
        public ActionResult Index(int? page, DateTime? begind, DateTime? endd, int? IDPhongBan)
        {
            List<PhongBan> pb1 = db_context.PhongBans.ToList();
            if (IDPhongBan == null) IDPhongBan = 0;
            ViewBag.PBList = new SelectList(pb1, "IDPhongBan", "TenPhongBan", IDPhongBan);


            var res = (from a in db_context.ThoiHanBHLDDKCTs.Where(x => x.ThoiHanBHLDDK.NhanVien.IDTinhTrangLV == 0)
                       join dk in db_context.ThoiHanBHLDDKs on a.THDKID equals dk.IDTHDK
                       join ns in db_context.NhanViens on dk.NhanSuID equals ns.ID into ulist2
                       from ns in ulist2.DefaultIfEmpty()
                       join bh in db_context.TrangBiDKs on a.BHLDID equals bh.IDTBDK
                       join s in db_context.Sizes on a.Size equals s.IDSize into ulist1
                       from s in ulist1.DefaultIfEmpty()
                       where (bh.Loai_ThuHoi == 1)
                       select new PeriodicalperiodDetaiValidation()
                        {
                            IDTHDDKCT = a.IDTHDDKCT,
                            THDKID = (int)a.THDKID,
                            PhongBanID = (int?)dk.PhongBanID??default,
                            BHLDID = (int)a.BHLDID,
                            TenBHLD = bh.TenTrangBi,
                            ThoiHan = (int)a.ThoiHan,
                            NgayNV = (DateTime?)a.NgayNV ?? default,
                            NgayCN = (DateTime?)ns.NgayCapNhat?? default,
                            ThoiHanNTT = (DateTime?)a.ThoiHanNTT ?? default,
                            SoLuong = (int)a.SoLuong,
                            Size = (int?)a.Size ?? default,
                            TenSize = s.TenSize,
                            GhiChu = a.GhiChu,
                            SoLuongThuHoi = (int?)a.SoLuongThuHoi ?? default,
                            ThuHoiTieuHuy = (int?)a.ThuHoiTieuHuy ?? default,
                            ThuHoiTaiChe = (int?)a.ThuHoiTaiChe ?? default,
                            IDSD = (int?)a.IDSD??default
                        }).ToList();
            if (IDPhongBan == 0)
            {
                res = res.Where(x => x.NgayCN >= begind && x.NgayCN <= endd && x.IDSD == 1).ToList();
            }
            else
            {
                res = res.Where(x => x.NgayCN >= begind && x.NgayCN <= endd && x.IDSD == 1 && x.PhongBanID == IDPhongBan).ToList();
            }

            if (page == null) page = 1;
            int pageSize = 1000;
            int pageNumber = ((int)(page ?? 1));
            return View(res.ToList().ToPagedList(pageNumber, pageSize));
        }
        private List<PeriodicalperiodDetaiValidation> GetDetai(DateTime? begind, DateTime? endd, int? IDPhongBan)
        {
            if (IDPhongBan == null) IDPhongBan = 0;

            var res = (from a in db_context.ThoiHanBHLDDKCTs.Where(x => x.ThoiHanBHLDDK.NhanVien.IDTinhTrangLV == 0)
                       join dk in db_context.ThoiHanBHLDDKs on a.THDKID equals dk.IDTHDK
                       join ns in db_context.NhanViens on dk.NhanSuID equals ns.ID into ulist2
                       from ns in ulist2.DefaultIfEmpty()
                       join bh in db_context.TrangBiDKs on a.BHLDID equals bh.IDTBDK
                       join s in db_context.Sizes on a.Size equals s.IDSize into ulist1
                       from s in ulist1.DefaultIfEmpty()
                       where (bh.Loai_ThuHoi == 1)
                       select new PeriodicalperiodDetaiValidation()
                       {
                           IDTHDDKCT = a.IDTHDDKCT,
                           THDKID = (int)a.THDKID,
                           PhongBanID = (int?)dk.PhongBanID ?? default,
                           BHLDID = (int)a.BHLDID,
                           TenBHLD = bh.TenTrangBi,
                           ThoiHan = (int)a.ThoiHan,
                           NgayNV = (DateTime?)a.NgayNV ?? default,
                           NgayCN = (DateTime?)ns.NgayCapNhat ?? default,
                           ThoiHanNTT = (DateTime?)a.ThoiHanNTT ?? default,
                           SoLuong = (int)a.SoLuong,
                           Size = (int?)a.Size ?? default,
                           TenSize = s.TenSize,
                           GhiChu = a.GhiChu,
                           SoLuongThuHoi = (int?)a.SoLuongThuHoi ?? default,
                           ThuHoiTieuHuy = (int?)a.ThuHoiTieuHuy ?? default,
                           ThuHoiTaiChe = (int?)a.ThuHoiTaiChe ?? default,
                           IDSD = (int?)a.IDSD ?? default
                       }).ToList();
            if (IDPhongBan == 0)
            {
                res = res.Where(x => x.NgayCN >= begind && x.NgayCN <= endd && x.IDSD == 1).ToList();
            }
            else
            {
                res = res.Where(x => x.NgayCN >= begind && x.NgayCN <= endd && x.IDSD == 1 && x.PhongBanID == IDPhongBan).ToList();
            }
            return res;

        }
        public ActionResult ExportToExcelMonth(DateTime? begind, DateTime? endd, int? IDPhongBan)
        {
            try
            {

                string fileNamemau = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\BM_ThongKeThHoi.xlsx";
                string fileNamemaunew = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\BM_ThongKeThHoi_Temp.xlsx";
                XLWorkbook Workbook = new XLWorkbook(fileNamemau);
                IXLWorksheet Worksheet = Workbook.Worksheet("TH");
                List<PeriodicalperiodDetaiValidation> DetaiMonth = GetDetai(begind, endd, IDPhongBan);
                List<int> al = new List<int>();
                List<int> Sz = new List<int>();
                foreach (var item in DetaiMonth)
                {
                    al.Add((int)item.BHLDID);
                    Sz.Add((int)item.Size);

                }
                List<int> dissize = Sz.Distinct().ToList();
                List<int> distinct = al.Distinct().ToList();
                int row = 6, stt = 0, icol = 1;

                if (DetaiMonth.Count > 0)
                {
                    foreach (var dis in distinct)
                    {
                        foreach (var size in dissize)
                        {
                            var sum = DetaiMonth.Where(x => x.BHLDID == dis && x.Size == size).Sum(x => x.SoLuong);
                            var sum_tc = DetaiMonth.Where(x => x.BHLDID == dis && x.Size == size).Sum(x => x.ThuHoiTaiChe);
                            if(sum != 0)
                            {
                                row++; stt++; icol = 1;

                                var TenBHLD = db_context.TrangBiDKs.Where(x => x.IDTBDK == dis).FirstOrDefault();
                                Worksheet.Cell(row, icol).Value = stt;
                                Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                //Worksheet.Range("A7","B7").Merge();

                                icol++;
                                var ID = db_context.PhongBans.Where(x => x.IDPhongBan == IDPhongBan).FirstOrDefault();

                                if(dis == 11 || dis == 10 || dis == 12 || dis == 13 || dis == 92)
                                {
                                    Worksheet.Cell(row, icol).Value = TenBHLD.TenTrangBi + "  " + "(" + ID.TenPhongBan +")";
                                    Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                                    Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                    Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;

                                }
                                else
                                {
                                    Worksheet.Cell(row, icol).Value = TenBHLD.TenTrangBi;
                                    Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                                    Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                    Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                                }    




                                icol++;
                                Worksheet.Cell(row, icol).Value = sum;
                                Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                                //Worksheet.Range(row, icol, (row + ChiTiet.Count), icol).Merge();

                                icol++;
                                Worksheet.Cell(row, icol).Value = sum_tc;
                                Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;

                                int sum_th = sum - sum_tc;

                                icol++;
                                Worksheet.Cell(row, icol).Value = sum_th;
                                Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;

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

                    Worksheet.Range("A7:F" + (row)).Style.Font.SetFontName("Times New Roman");
                    Worksheet.Range("A7:F" + (row)).Style.Font.SetFontSize(13);
                    Worksheet.Range("A7:F" + (row)).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    Worksheet.Range("A7:F" + (row)).Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                    Worksheet.Cell("A3").Value = "Ngày: " + DateTime.Now.Date.ToString("dd/MM/yyyy");
                    Workbook.SaveAs(fileNamemaunew);
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                    string fileName = "Danh sách thống kê thu hồi - " + DateTime.Now.Date.ToString("dd/MM/yyyy") + ".xlsx";
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
                }
                else
                {

                    //Worksheet.Cell("A3").Value = "Ngày xuất file: " + DateTime.Now.Date.ToString("dd/MM/yyyy");
                    Workbook.SaveAs(fileNamemaunew);
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                    string fileName = "Danh sách thống kê thu hồi - " + DateTime.Now.Date.ToString("dd/MM/yyyy") + ".xlsx";
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
                }
            }
            catch (Exception ex)
            {
                TempData["msg"] = "<script>alert('" + ex + "');window.location.href = '/Everyday/'</script>";
                return View(TempData);
            }
        }
    }
}