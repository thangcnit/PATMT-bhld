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

namespace QLNT.Controllers
{
    public class ConsumptionperiodController : Controller
    {
        QLNhaThauEntities db_context = new QLNhaThauEntities();
        // GET: Consumptionperiod
        public ActionResult Index(int? page, int? IDPhongBan, DateTime? begind, DateTime? endd)
        {
            List<PhongBan> pb1 = db_context.PhongBans.ToList();
            if (IDPhongBan == null) IDPhongBan = 0;
            ViewBag.PBList = new SelectList(pb1, "IDPhongBan", "TenPhongBan", IDPhongBan);

            var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).SingleOrDefault();
            var pbt = db_context.PhongBans.Where(x => x.IDPhongBan == nd.NhanVien.IDPhongBan).SingleOrDefault();
            DateTime Shear = DateTime.Parse("1/1/0001");

            var res = (from a in db_context.ThoiHanBHLĐ_T.Where(x => x.PheDuyetID == 1)
                       join ct in db_context.ThoiHanBHLĐ_T_CT on a.IDTHT equals ct.THTID into ulist1
                       from ct in ulist1.DefaultIfEmpty()
                       join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                       join to in db_context.ToTheoDinhBiens on a.ToID equals to.IDT into ulist2
                       from to in ulist2.DefaultIfEmpty()
                       join px in db_context.PhanXuongTheoDinhBiens on a.PhanXuongID equals px.IDPX into ulist3
                       from px in ulist3.DefaultIfEmpty()
                       where (begind == Shear ? (ct.ThoiHanNT == null && ct.ThoiHanNTT == null) : (ct.ThoiHanNTT >= begind && ct.ThoiHanNTT <= endd))
                       select new ConsumptionperiodValidation()
                       {
                           IDTHT = a.IDTHT,
                           PhongBanID = (int)a.PhongBanID,
                           TenPhongBan = pb.TenPhongBan,
                           PhanXuongID = (int)a.PhanXuongID,
                           TenPhanXuong = px.TenPhanXuong,
                           ToID = (int?)a.ToID ?? default,
                           TenTo = to.TenTo,
                           FullName = px.TenPhanXuong + "-" + to.TenTo,
                           ThoiHanNTT = (DateTime?)ct.ThoiHanNTT ?? default,
                           ThoiHanNT = (DateTime?)ct.ThoiHanNT ?? default
                       }).Distinct().ToList();
            if (nd.IDQuyen == 1 || nd.IDQuyen == 8)
            {
                res = res.Where(x => x.PhongBanID == IDPhongBan).Distinct().ToList();
            }
            else
            {
                if (IDPhongBan != 0)
                {
                    if (nd.BDAID == IDPhongBan)
                    {
                        res = res.Where(x => x.PhongBanID == nd.BDAID).Distinct().ToList();
                    }
                    else
                    {
                        res = res.Where(x => x.PhongBanID == pbt.IDPhongBan).Distinct().ToList();
                    }
                }
            }

            if (page == null) page = 1;
            int pageSize = 30;
            int pageNumber = ((int)(page ?? 1));
            return View(res.OrderBy(x => x.FullName).Distinct().ToList().ToPagedList(pageNumber, pageSize));
        }
        private List<ConsumptionperiodValidation> GetPeriodicalperiod(int? IDPhongBan, DateTime? begind, DateTime? endd)
        {
            List<PhongBan> pb1 = db_context.PhongBans.ToList();
            if (IDPhongBan == null) IDPhongBan = 0;

            DateTime Shear = DateTime.Parse("1/1/0001");
            var res = (from a in db_context.ThoiHanBHLĐ_T.Where(x => x.PheDuyetID == 1)
                       join ct in db_context.ThoiHanBHLĐ_T_CT on a.IDTHT equals ct.THTID into ulist1
                       from ct in ulist1.DefaultIfEmpty()
                       join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                       join to in db_context.ToTheoDinhBiens on a.ToID equals to.IDT into ulist2
                       from to in ulist2.DefaultIfEmpty()
                       join px in db_context.PhanXuongTheoDinhBiens on a.PhanXuongID equals px.IDPX into ulist3
                       from px in ulist3.DefaultIfEmpty()
                       where (begind == Shear ? (ct.ThoiHanNT == null && ct.ThoiHanNTT == null && a.PhongBanID == IDPhongBan) : (ct.ThoiHanNTT >= begind && ct.ThoiHanNTT <= endd && a.PhongBanID == IDPhongBan))
                       select new ConsumptionperiodValidation()
                       {
                           IDTHT = a.IDTHT,
                           PhongBanID = (int)a.PhongBanID,
                           TenPhongBan = pb.TenPhongBan,
                           PhanXuongID = (int)a.PhanXuongID,
                           TenPhanXuong = px.TenPhanXuong,
                           ToID = (int?)a.ToID ?? default,
                           TenTo = to.TenTo,
                           ThoiHanNTT = (DateTime?)ct.ThoiHanNTT ?? default,
                           ThoiHanNT = (DateTime?)ct.ThoiHanNT ?? default
                       });
            return res.OrderBy(x => x.ToID).ToList();

        }
        private List<ConsumptionperiodDetaiValidation> GetDetai(int id)
        {

            var res = (from a in db_context.ThoiHanBHLĐ_T_CT.Where(x => x.THTID == id)
                       join s in db_context.Sizes on a.SizeID equals s.IDSize
                       join bh in db_context.TrangBiDKs on a.BHLDID equals bh.IDTBDK
                       select new ConsumptionperiodDetaiValidation()
                       {
                           IDTHT_CT = a.IDTHT_CT,
                           THTID = (int)a.THTID,
                           BHLDID = (int)a.BHLDID,
                           SizeID = (int?)a.SizeID ?? default,
                           TenSize = s.TenSize ?? default,
                           TenBHLD = bh.TenTrangBi,
                           ThoiHan = (int)a.ThoiHan,
                           ThoiHanNT = (DateTime?)a.ThoiHanNT ?? default,
                           ThoiHanNTT = (DateTime?)a.ThoiHanNTT ?? default,
                           SoLuong = (int)a.SoLuong,
                           GhiChu = a.GhiChu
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

                //string fileNamemau = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\BM_EX_BP.xlsx";
                //string fileNamemaunew = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\BM_EX_BP_Temp.xlsx";
                string fileNamemau = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "App_Data", "BM_EX_BP.xlsx");
                string fileNamemaunew = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "App_Data", "BM_EX_BP_Temp.xlsx");
                XLWorkbook Workbook = new XLWorkbook(fileNamemau);
                IXLWorksheet Worksheet = Workbook.Worksheet("BP");
                List<ConsumptionperiodValidation> Data = GetPeriodicalperiod(IDPhongBan, begind, endd);
                List<ConsumptionperiodDetaiValidation> Detai = null;
                List<PeriodicequipmentValidation> Equipment = GetEquipment();
                int row = 6, stt = 0, icol = 1;
                List<int> al = new List<int>();
                var Data_List = Data.OrderBy(x => x.ToID).ToList();
                foreach (var tb in Data_List)
                {
                    al.Add((int)tb.IDTHT);
                }
                List<int> distinct = al.Distinct().ToList();
                if (distinct.Count > 0)
                {
                    foreach (var id in distinct)
                    {
                        var item = db_context.ThoiHanBHLĐ_T.Where(x => x.IDTHT == id).FirstOrDefault();
                        if (item != null)
                        {
                            stt++; icol = 1;
                            var ID_PB = db_context.PhongBans.Where(x => x.IDPhongBan == item.PhongBanID).FirstOrDefault();
                            Worksheet.Cell(row, icol).Value = ID_PB.TenPhongBan;
                            Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                            Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;

                            //Worksheet.Range("C7", "D7").Merge();

                            icol++;
                            var ID_PX = db_context.PhanXuongTheoDinhBiens.Where(x => x.IDPX == item.PhanXuongID).FirstOrDefault();
                            Worksheet.Cell(row, icol).Value = ID_PX.TenPhanXuong;
                            Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                            Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                            Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                            //Worksheet.Range(row, icol, (row + ChiTiet.Count), icol).Merge();

                            icol++;
                            var ID_T = db_context.ToTheoDinhBiens.Where(x => x.IDT == item.ToID).FirstOrDefault();
                            Worksheet.Cell(row, icol).Value = ID_T.TenTo;
                            Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                            Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                            Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                            //Worksheet.Range(row, icol, (row + ChiTiet.Count), icol).Merge();

                            icol++;
                            Worksheet.Cell(row, icol).Value = "Không vị trí làm việc";
                            Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                            Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                            Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;

                            if (DateTime.Parse("1/1/0001") == startDate && DateTime.Parse("1/1/0001") == endDate)
                            {
                                var Detai_T = db_context.ThoiHanBHLĐ_T_CT.Where(x => x.THTID == item.IDTHT && (x.ThoiHanNTT == startDate || x.ThoiHanNTT == null)).ToList();
                                foreach (var item1 in Detai_T)
                                {
                                    int icol1 = 1; icol1++;

                                    if (item.IDTHT == item1.THTID)
                                    {
                                        icol++;
                                        var ID_TB = db_context.TrangBiDKs.Where(x => x.IDTBDK == item1.BHLDID).FirstOrDefault();
                                        Worksheet.Cell(row, (icol1 + 3)).Value = ID_TB.TenTrangBi;
                                        Worksheet.Cell(row, (icol1 + 3)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                                        Worksheet.Cell(row, (icol1 + 3)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 3)).Style.Alignment.WrapText = true;

                                        var DVT = db_context.TrangBiDKs.Where(x => x.IDTBDK == item1.BHLDID).FirstOrDefault();
                                        if (DVT.DonViTinh == null)
                                        {
                                            icol++;
                                            Worksheet.Cell(row, (icol1 + 4)).Value = "";
                                            Worksheet.Cell(row, (icol1 + 4)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 4)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 4)).Style.Alignment.WrapText = true;
                                        }
                                        else
                                        {
                                            icol++;
                                            Worksheet.Cell(row, (icol1 + 4)).Value = DVT.DonViTinh;
                                            Worksheet.Cell(row, (icol1 + 4)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 4)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 4)).Style.Alignment.WrapText = true;
                                        }


                                        icol++;
                                        Worksheet.Cell(row, (icol1 + 5)).Value = item1.SoLuong;
                                        Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.WrapText = true;

                                        icol++;
                                        if (item1.ThoiHanNT == DateTime.Parse("0001/01/01"))
                                        {
                                            Worksheet.Cell(row, (icol1 + 6)).Value = "";
                                        }
                                        else
                                        {
                                            Worksheet.Cell(row, (icol1 + 6)).Value = item1.ThoiHanNT;
                                        }
                                        Worksheet.Cell(row, (icol1 + 6)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 6)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 6)).Style.Alignment.WrapText = true;
                                        Worksheet.Cell(row, (icol1 + 6)).Style.DateFormat.Format = "dd-MM-yyyy";

                                        icol++;
                                        Worksheet.Cell(row, (icol1 + 7)).Value = item1.ThoiHan;
                                        Worksheet.Cell(row, (icol1 + 7)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 7)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 7)).Style.Alignment.WrapText = true;

                                        icol++;
                                        if (item1.ThoiHanNTT == DateTime.Parse("0001/01/01"))
                                        {
                                            Worksheet.Cell(row, (icol1 + 8)).Value = "";
                                        }
                                        else
                                        {
                                            Worksheet.Cell(row, (icol1 + 8)).Value = item1.ThoiHanNTT;
                                        }
                                        Worksheet.Cell(row, (icol1 + 8)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 8)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 8)).Style.Alignment.WrapText = true;
                                        Worksheet.Cell(row, (icol1 + 8)).Style.DateFormat.Format = "dd-MM-yyyy";

                                        icol++;
                                        Worksheet.Cell(row, (icol1 + 9)).Value = item1.GhiChu;
                                        Worksheet.Cell(row, (icol1 + 9)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 9)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 9)).Style.Alignment.WrapText = true;
                                        row++;
                                    }
                                }
                            }
                            else
                            {

                                var Detai_T = db_context.ThoiHanBHLĐ_T_CT.Where(x => x.THTID == item.IDTHT && x.ThoiHanNTT >= startDate && x.ThoiHanNTT <= endDate).ToList();

                                foreach (var item1 in Detai_T)
                                {
                                    int icol1 = 1; icol1++;

                                    if (item.IDTHT == item1.THTID)
                                    {
                                        icol++;
                                        var ID_TB = db_context.TrangBiDKs.Where(x => x.IDTBDK == item1.BHLDID).FirstOrDefault();
                                        Worksheet.Cell(row, (icol1 + 3)).Value = ID_TB.TenTrangBi;
                                        Worksheet.Cell(row, (icol1 + 3)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                                        Worksheet.Cell(row, (icol1 + 3)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 3)).Style.Alignment.WrapText = true;

                                        var DVT = db_context.TrangBiDKs.Where(x => x.IDTBDK == item1.BHLDID).FirstOrDefault();
                                        if (DVT.DonViTinh == null)
                                        {
                                            icol++;
                                            Worksheet.Cell(row, (icol1 + 4)).Value = "";
                                            Worksheet.Cell(row, (icol1 + 4)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 4)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 4)).Style.Alignment.WrapText = true;
                                        }
                                        else
                                        {
                                            icol++;
                                            Worksheet.Cell(row, (icol1 + 4)).Value = DVT.DonViTinh;
                                            Worksheet.Cell(row, (icol1 + 4)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 4)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 4)).Style.Alignment.WrapText = true;
                                        }


                                        icol++;
                                        Worksheet.Cell(row, (icol1 + 5)).Value = item1.SoLuong;
                                        Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.WrapText = true;

                                        icol++;
                                        if (item1.ThoiHanNT == DateTime.Parse("0001/01/01"))
                                        {
                                            Worksheet.Cell(row, (icol1 + 6)).Value = "";
                                        }
                                        else
                                        {
                                            Worksheet.Cell(row, (icol1 + 6)).Value = item1.ThoiHanNT;
                                        }
                                        Worksheet.Cell(row, (icol1 + 6)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 6)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 6)).Style.Alignment.WrapText = true;
                                        Worksheet.Cell(row, (icol1 + 6)).Style.DateFormat.Format = "dd-MM-yyyy";

                                        icol++;
                                        Worksheet.Cell(row, (icol1 + 7)).Value = item1.ThoiHan;
                                        Worksheet.Cell(row, (icol1 + 7)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 7)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 7)).Style.Alignment.WrapText = true;

                                        icol++;
                                        if (item1.ThoiHanNTT == DateTime.Parse("0001/01/01"))
                                        {
                                            Worksheet.Cell(row, (icol1 + 8)).Value = "";
                                        }
                                        else
                                        {
                                            Worksheet.Cell(row, (icol1 + 8)).Value = item1.ThoiHanNTT;
                                        }
                                        Worksheet.Cell(row, (icol1 + 8)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 8)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 8)).Style.Alignment.WrapText = true;
                                        Worksheet.Cell(row, (icol1 + 8)).Style.DateFormat.Format = "dd-MM-yyyy";

                                        icol++;
                                        Worksheet.Cell(row, (icol1 + 9)).Value = item1.GhiChu;
                                        Worksheet.Cell(row, (icol1 + 9)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 9)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 9)).Style.Alignment.WrapText = true;
                                        row++;
                                    }
                                }
                            }

                        }

                    }
                    //row = row - 2;
                    Worksheet.Range("A6:K" + (row)).Style.Font.SetFontName("Times New Roman");
                    Worksheet.Range("A7:K" + (row)).Style.Font.SetFontSize(13);
                    Worksheet.Range("A6:K" + row).Style.Border.OutsideBorder = ClosedXML.Excel.XLBorderStyleValues.Thin;
                    Worksheet.Range("A6:K" + row).Style.Border.InsideBorder = ClosedXML.Excel.XLBorderStyleValues.Thin;

                    //Worksheet.Cell("A3").Value = "Ngày xuất file: " + DateTime.Now.Date.ToString("dd/MM/yyyy");
                    Workbook.SaveAs(fileNamemaunew);
                    var IDPB = db_context.PhongBans.Where(x => x.IDPhongBan == IDPhongBan).FirstOrDefault();
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                    string fileName = "Danh sách tổ " + IDPB.TenPhongBan + ".xlsx";
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
                }
                else
                {

                    //Worksheet.Cell("A1").Value = "Ngày xuất file: " + DateTime.Now.Date.ToString("dd/MM/yyyy");
                    Workbook.SaveAs(fileNamemaunew);
                    var IDPB = db_context.PhongBans.Where(x => x.IDPhongBan == IDPhongBan).FirstOrDefault();
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                    string fileName = "Danh sách tổ " + IDPB.TenPhongBan + ".xlsx";
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
                }
            }
            catch (Exception ex)
            {
                TempData["msg"] = "<script>alert('" + ex + "');window.location.href = '/Everyday/'</script>";
                return View(TempData);
            }
        }



        //public ActionResult ExportToExcel(int? IDPhongBan, DateTime? begind, DateTime? endd)
        //{
        //    try
        //    {
        //        // ===== 1. Validate user =====
        //        var nd = db_context.NguoiDungs
        //            .FirstOrDefault(x => x.IDNguoiDung == MyAuthentication.IDNguoidung);

        //        if (nd?.NhanVien == null)
        //            return Content("Không tìm thấy người dùng");

        //        var pbt = db_context.PhongBans
        //            .FirstOrDefault(x => x.IDPhongBan == nd.NhanVien.IDPhongBan);

        //        if (pbt == null)
        //            return Content("Không tìm thấy phòng ban");

        //        // ===== 2. Xử lý ngày =====
        //        DateTime now = DateTime.Now;
        //        DateTime startDate = new DateTime(now.Year, now.Month, 1);
        //        DateTime endDate = startDate.AddMonths(1).AddDays(-1);

        //        string phongBanId;

        //        if (IDPhongBan.HasValue)
        //        {
        //            if (!begind.HasValue || !endd.HasValue)
        //                return Content("Thiếu ngày");

        //            phongBanId = IDPhongBan.Value.ToString();
        //            startDate = begind.Value;
        //            endDate = endd.Value;
        //        }
        //        else
        //        {
        //            phongBanId = pbt.IDPhongBan.ToString();
        //        }

        //        // ===== 3. Load Excel =====
        //        string fileTemplate = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "App_Data", "BM_EX_BP.xlsx");
        //        string fileOutput = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "App_Data", "BM_EX_BP_Temp.xlsx");

        //        var workbook = new ClosedXML.Excel.XLWorkbook(fileTemplate);
        //        var ws = workbook.Worksheet("BP");

        //        // ===== 4. Load data =====
        //        var data = GetPeriodicalperiod(IDPhongBan, begind, endd) ?? new List<ConsumptionperiodValidation>();
        //        var distinctIds = data.Select(x => x.IDTHT).Distinct().ToList();

        //        int row = 6;

        //        foreach (var id in distinctIds)
        //        {
        //            var item = db_context.ThoiHanBHLĐ_T.FirstOrDefault(x => x.IDTHT == id);
        //            if (item == null) continue;

        //            var pb = db_context.PhongBans.FirstOrDefault(x => x.IDPhongBan == item.PhongBanID);
        //            var px = db_context.PhanXuongTheoDinhBiens.FirstOrDefault(x => x.IDPX == item.PhanXuongID);
        //            var to = db_context.ToTheoDinhBiens.FirstOrDefault(x => x.IDT == item.ToID);

        //            // ===== Header info =====
        //            ws.Cell(row, 1).Value = pb?.TenPhongBan ?? "";
        //            ws.Cell(row, 2).Value = px?.TenPhanXuong ?? "";
        //            ws.Cell(row, 3).Value = to?.TenTo ?? "";
        //            ws.Cell(row, 4).Value = "Không vị trí làm việc";

        //            // ===== Detail =====
        //            var details = db_context.ThoiHanBHLĐ_T_CT
        //                .Where(x => x.THTID == item.IDTHT &&
        //                           x.ThoiHanNTT >= startDate &&
        //                           x.ThoiHanNTT <= endDate)
        //                .ToList();

        //            foreach (var d in details)
        //            {
        //                var tb = db_context.TrangBiDKs.FirstOrDefault(x => x.IDTBDK == d.BHLDID);

        //                ws.Cell(row, 5).Value = tb?.TenTrangBi ?? "";
        //                ws.Cell(row, 6).Value = tb?.DonViTinh ?? "";
        //                ws.Cell(row, 7).Value = d.SoLuong;

        //                // ===== Date xử lý KHÔNG lỗi C# 7.3 =====
        //                if (d.ThoiHanNT != DateTime.MinValue)
        //                {
        //                    ws.Cell(row, 8).Value = d.ThoiHanNT;
        //                    ws.Cell(row, 8).Style.DateFormat.Format = "dd-MM-yyyy";
        //                }
        //                else
        //                {
        //                    ws.Cell(row, 8).Value = "";
        //                }

        //                ws.Cell(row, 9).Value = d.ThoiHan;

        //                if (d.ThoiHanNTT != DateTime.MinValue)
        //                {
        //                    ws.Cell(row, 10).Value = d.ThoiHanNTT;
        //                    ws.Cell(row, 10).Style.DateFormat.Format = "dd-MM-yyyy";
        //                }
        //                else
        //                {
        //                    ws.Cell(row, 10).Value = "";
        //                }

        //                ws.Cell(row, 11).Value = d.GhiChu ?? "";

        //                row++;
        //            }
        //        }

        //        // ===== 5. Style =====
        //        ws.Range("A6:K" + row).Style.Font.SetFontName("Times New Roman");
        //        ws.Range("A6:K" + row).Style.Font.SetFontSize(13);
        //        ws.Range("A6:K" + row).Style.Border.OutsideBorder = ClosedXML.Excel.XLBorderStyleValues.Thin;
        //        ws.Range("A6:K" + row).Style.Border.InsideBorder = ClosedXML.Excel.XLBorderStyleValues.Thin;

        //        // ===== 6. Save =====
        //        workbook.SaveAs(fileOutput);

        //        var pbExport = db_context.PhongBans.FirstOrDefault(x => x.IDPhongBan.ToString() == phongBanId);
        //        string tenPB = pbExport?.TenPhongBan ?? "Unknown";

        //        byte[] fileBytes = System.IO.File.ReadAllBytes(fileOutput);
        //        string fileName = $"Danh sách tổ {tenPB}.xlsx";

        //        return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Content("Lỗi: " + ex.Message);
        //    }
        //}


        public ActionResult ExportToData(int? IDPhongBan, DateTime? begind, DateTime? endd)
        {
            var PhongBanID = "";
            DateTime NgayXuatDS = DateTime.Now;
            DateTime Shear = DateTime.Parse("1/1/0001");
            DateTime now = DateTime.Now;
            var startDate = new DateTime(now.Year, now.Month, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);
            if (endd > endDate)
            {
                TempData["msgError"] = "<script>alert('Vui lòng kiểm tra lại thời gian chuyển dữ liệu');</script>";
                return RedirectToAction("Index", "Consumptionperiod");
            }


            DateTime now1 = DateTime.Now.AddMonths(-1);
            var startDate1 = new DateTime(now1.Year, now1.Month, 1);
            var endDate1 = startDate1.AddMonths(1).AddDays(-1);
            var Thang = now1.ToString().Substring(3, 2);

            var CheckTH = db_context.DinhBienDKs.Where(x => x.PhongBanID == IDPhongBan && x.NgayXuat >= startDate1 && x.NgayXuat <= endDate1 && x.TinhTrangID == 0).ToList();
            if (endd > endDate)
            {
                TempData["msgSuccess"] = "<script>alert('Chuyển dữ liệu không đúng thời hạn');</script>";

                return RedirectToAction("Index", "Periodicalperiod");
            }
            var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).SingleOrDefault();
            var pbt = db_context.PhongBans.Where(x => x.IDPhongBan == nd.NhanVien.IDPhongBan).SingleOrDefault();
            if (IDPhongBan == null && begind == Shear && endd == Shear)
            {
                PhongBanID = pbt.IDPhongBan.ToString();
            }
            else if (IDPhongBan == null && begind != Shear && endd != Shear)
            {
                PhongBanID = pbt.IDPhongBan.ToString();
            }
            else if (IDPhongBan != null)
            {
                PhongBanID = IDPhongBan.ToString();
            }
            try
            {

                List<ConsumptionperiodValidation> Data = GetPeriodicalperiod(Convert.ToInt32(PhongBanID), begind, endd);
                string ID = "";
                List<int> al = new List<int>();
                foreach (var data in Data)
                {
                    al.Add((int)data.IDTHT);
                }
                List<int> distinct = al.Distinct().ToList();

                if (Data.Count > 0)
                {
                    foreach (var dis in distinct)
                    {
                        var id = db_context.ThoiHanBHLĐ_T.Where(x => x.IDTHT == dis).FirstOrDefault();
                        var nvdk = db_context.DinhBien_T.Where(x => x.ToID == id.ToID && x.NgayXuat >= startDate && x.NgayXuat <= endDate && x.PhongBanID == id.PhongBanID && x.PhanXuongID == id.PhanXuongID).FirstOrDefault();

                        if (nvdk != null && nvdk.TinhTrangID == 0 && nvdk.PheDuyetID == 0)
                        {

                            var iddk = db_context.DinhBien_T.Where(x => x.IDDB_T == nvdk.IDDB_T).FirstOrDefault();
                            var idct = db_context.ThoiHanBHLĐ_T_CT.Where(x => x.THTID == dis && x.ThoiHanNTT >= begind && x.ThoiHanNTT <= endd).ToList();
                            int IDDB_T = (int)iddk.IDDB_T;
                            foreach (var ct in idct)
                            {
                                var check_ = db_context.BHLD_T.Where(x => x.DB_T_ID == IDDB_T && x.BHLDID == ct.BHLDID).FirstOrDefault();
                                if (check_ == null)
                                {
                                    db_context.BHLD_T_insert(Convert.ToInt32(iddk.IDDB_T), ct.BHLDID, ct.SoLuong, 28, ct.GhiChu);

                                }

                            }
                        }
                        else
                        {
                            System.Data.Entity.Core.Objects.ObjectParameter returnIDDB_T = new System.Data.Entity.Core.Objects.ObjectParameter("IDDB_T", typeof(int));
                            db_context.DinhBien_T_insertDS(id.PhongBanID, id.PhanXuongID, id.ToID, NgayXuatDS, 0, 0, returnIDDB_T);
                            int IDDBDK = Convert.ToInt32(returnIDDB_T.Value);
                            ID = returnIDDB_T.Value.ToString();

                            if (begind == DateTime.Parse("1/1/0001"))
                            {
                                var idct = db_context.ThoiHanBHLĐ_T_CT.Where(x => x.THTID == dis && x.ThoiHanNT == null).ToList();
                                foreach (var ct in idct)
                                {
                                    var check_ = db_context.BHLD_T.Where(x => x.DB_T_ID == IDDBDK && x.BHLDID == ct.BHLDID).FirstOrDefault();
                                    if (check_ == null)
                                    {
                                        db_context.BHLD_T_insert(Convert.ToInt32(ID), ct.BHLDID, ct.SoLuong, 28, ct.GhiChu);
                                    }
                                }
                            }
                            else
                            {
                                var idct = db_context.ThoiHanBHLĐ_T_CT.Where(x => x.THTID == dis && x.ThoiHanNTT >= begind && x.ThoiHanNTT <= endd).ToList();

                                foreach (var ct in idct)
                                {
                                    var check_ = db_context.BHLD_T.Where(x => x.DB_T_ID == IDDBDK && x.BHLDID == ct.BHLDID).FirstOrDefault();
                                    if (check_ == null)
                                    {
                                        db_context.BHLD_T_insert(Convert.ToInt32(ID), ct.BHLDID, ct.SoLuong, 28, ct.GhiChu);
                                    }
                                }
                            }
                        }
                    }
                    TempData["msgSuccess"] = "<script>alert('Chuyển dữ liệu thành công');</script>";
                }
            }
            catch (Exception ex)
            {
                TempData["msgSuccess"] = "<script>alert('Chuyển dữ liệu không thành công');</script>";

            }
            return RedirectToAction("Index", "Consumptionperiod");
        }
    }
}