using ClosedXML.Excel;
using DocumentFormat.OpenXml.Office2010.Excel;
using PagedList;
using QLNT.Models;
using QLNT.Models.Protection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QLNT.Models
{
    public class Detail_FilenewstaffController : Controller
    {
        QLNhaThauEntities db_context = new QLNhaThauEntities();
        // GET: Detail_Filenewstaff
        public ActionResult Index(int? page, int? id,int? idpb,int? idl)
        {

            var DateTime = db_context.Uploads.Where(x => x.IDUpload == id).FirstOrDefault();

            var res = (from a in db_context.DinhBienDKs
                       join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                       join ns in db_context.NhanViens on a.NhanSuID equals ns.ID
                       join vt in db_context.ViTriTheoDinhBiens on a.VTLVID equals vt.IDVT into ulist4
                       from vt in ulist4.DefaultIfEmpty()
                       join to in db_context.ToTheoDinhBiens on a.ToID equals to.IDT into ulist2
                       from to in ulist2.DefaultIfEmpty()
                       join tt in db_context.TinhTrangNBHLDs on a.TinhTrangID equals tt.IDNBHLD
                       where (a.PhongBanID == idpb && a.NgayXuat == DateTime.NgayTK)
                       select new DemarcationValidation()
                       {
                           IDDBDK = a.IDDBDK,
                           NhanSuID = (int)a.NhanSuID,
                           MaNV = ns.MaNV,
                           HoTen = ns.HoTen,
                           PhongBanID = (int)a.PhongBanID,
                           TenPhongBan = pb.TenPhongBan,
                           VTLVID = (int)a.VTLVID,
                           TenVTLV = vt.TenViTri,
                           NgayXuat = (DateTime)a.NgayXuat,
                           TinhTrangID = (int)a.TinhTrangID,
                           TenTT = tt.TenTT,
                           PheDuyetID = (int)a.PheDuyetID,
                           NgayTN = (DateTime?)a.NgayTN ?? default,
                           ToID = (int?)a.ToID ?? default,
                           TenTo = to.TenTo ?? default
                       }).ToList();
            ViewBag.IDUpload = id;
            ViewBag.IDPhongBan = idpb;

            if (page == null) page = 1;
            int pageSize = 1000;
            int pageNumber = ((int)(page ?? 1));
            return View(res.OrderBy(x => x.NhanSuID).ToList().ToPagedList(pageNumber, pageSize));
        }
        public ActionResult Indes(int? page, int? id, int? idpb, int? idl)
        {
            var DateTime = db_context.Uploads.Where(x => x.IDUpload == id).FirstOrDefault();
            var res = (from a in db_context.DinhBien_T
                       join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                       join to in db_context.ToTheoDinhBiens on a.ToID equals to.IDT into ulist2
                       from to in ulist2.DefaultIfEmpty()
                       join px in db_context.PhanXuongTheoDinhBiens on a.PhanXuongID equals px.IDPX into ulist3
                       from px in ulist3.DefaultIfEmpty()
                       where (a.PhongBanID == idpb && a.NgayXuat == DateTime.NgayTK)
                       select new ConsumedregularlyValidation()
                       {
                           IDDB_T = a.IDDB_T,
                           PhongBanID = (int)a.PhongBanID,
                           TenPhongBan = pb.TenPhongBan,
                           PhanXuongID = (int?)a.PhanXuongID??default,
                           TenPhanXuong = px.TenPhanXuong??default,
                           ToID = (int)a.ToID,
                           TenTo = to.TenTo,
                           NgayXuat = (DateTime?)a.NgayXuat ?? default,
                           NgayThucNhan = (DateTime?)a.NgayThucNhan ?? default,
                           TinhTrangID = (int?)a.TinhTrangID ?? default,
                           PheDuyetID = (int?)a.PheDuyetID ?? default
                       }).ToList();
            ViewBag.IDUpload = id;
            ViewBag.IDPhongBan = idpb;
            if (page == null) page = 1;
            int pageSize = 1000;
            int pageNumber = ((int)(page ?? 1));
            return View(res.OrderBy(x => x.ToID).ToList().ToPagedList(pageNumber, pageSize));
        }
        private List<ConsumedregularlyValidation> GetDemarcation(int? IDPhongBan, DateTime? begind, DateTime? endd)
        {
            List<PhongBan> pb1 = db_context.PhongBans.ToList();
            if (IDPhongBan == null) IDPhongBan = 0;
            ViewBag.PBList = new SelectList(pb1, "IDPhongBan", "TenPhongBan", IDPhongBan);

            var res = (from a in db_context.DinhBien_T
                       join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                       join to in db_context.ToTheoDinhBiens on a.ToID equals to.IDT into ulist2
                       from to in ulist2.DefaultIfEmpty()
                       where (a.PhongBanID == IDPhongBan && a.NgayXuat >= begind && a.NgayXuat <= endd)
                       select new ConsumedregularlyValidation()
                       {
                           IDDB_T = a.IDDB_T,
                           PhongBanID = (int)a.PhongBanID,
                           TenPhongBan = pb.TenPhongBan,
                           ToID = (int)a.ToID,
                           TenTo = to.TenTo,
                           NgayXuat = (DateTime?)a.NgayXuat ?? default,
                           NgayThucNhan = (DateTime?)a.NgayThucNhan ?? default,
                           TinhTrangID = (int?)a.TinhTrangID ?? default,
                           PheDuyetID = (int?)a.PheDuyetID ?? default
                       }).ToList();

            return res;
        }
        private List<ConsumedregularlyDetaiValidation> GetDetai(int id)
        {

            var res = (from a in db_context.BHLD_T.Where(x => x.DB_T_ID == id)
                       join s in db_context.Sizes on a.SizeID equals s.IDSize into ulist1
                       from s in ulist1.DefaultIfEmpty()
                       join dk in db_context.TrangBiDKs on a.BHLDID equals dk.IDTBDK
                       join db in db_context.DinhBien_T on a.DB_T_ID equals db.IDDB_T
                       select new ConsumedregularlyDetaiValidation()
                       {
                           IDDBT_CT = a.IDDBT_CT,
                           BHLDID = (int)a.BHLDID,
                           TenBHLD = dk.TenTrangBi,
                           DB_T_ID = (int)a.DB_T_ID,
                           SizeID = (int?)a.SizeID ?? default,
                           TenSize = s.TenSize ?? default,
                           SoLuong = (int)a.Soluong,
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
        public ActionResult ExportToExcel(int? IDPhongBan, DateTime? begind, DateTime? endd, int? IDUpload)
        {
            var IDUpLoad = db_context.Uploads.Where(x => x.IDUpload == IDUpload).FirstOrDefault();
            int IDCT = 0;
            try
            {
                string fileNamemau = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\DinhBienTo.xlsx";
                string fileNamemaunew = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\DinhBienTo_Temp.xlsx";
                XLWorkbook Workbook = new XLWorkbook(fileNamemau);
                IXLWorksheet Worksheet = Workbook.Worksheet("To");
                List<ConsumedregularlyValidation> Data = GetDemarcation(IDUpLoad.PhongBanID, IDUpLoad.NgayTK, IDUpLoad.NgayTK);
                List<ConsumedregularlyDetaiValidation> Detai = null;
                List<PeriodicequipmentValidation> Equipment = GetEquipment();

                List<int> al = new List<int>();
                int IDPB = (int)IDUpLoad.PhongBanID;
                var CheckDBDK = db_context.DinhBien_T.Where(x => x.PhongBanID == IDPB && x.NgayXuat == IDUpLoad.NgayTK).OrderBy(x => x.ToID).ToList();
                foreach (var dbdk in CheckDBDK)
                {
                    var TB = db_context.BHLD_T.Where(x => x.DB_T_ID == dbdk.IDDB_T).ToList();
                    foreach (var tb in TB)
                    {
                        IDCT = tb.IDDBT_CT;
                        var CheckTB = db_context.BHLD_T.Where(x => x.BHLDID == tb.BHLDID && x.DB_T_ID == tb.DB_T_ID).SingleOrDefault();
                        al.Add((int)CheckTB.BHLDID);
                    }
                }

                int row = 6, stt = 0, icol = 1;
                if (Data.Count > 0)
                {
                    List<int> distinct = al.Distinct().ToList();
                    foreach (var check in distinct)
                    {
                        foreach (var item2 in Equipment)
                        {
                            if (item2.IDTBDK == check)
                            {
                                icol++;
                                //Worksheet.Range("E5", "F5").Merge();
                                Worksheet.Cell(row = 5, (icol + 5)).Value = item2.TenTrangBi;
                                Worksheet.Cell(row = 5, (icol + 5)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row = 5, (icol + 5)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                Worksheet.Cell(row = 5, (icol + 5)).Style.Alignment.WrapText = true;


                                //icol++;
                                Worksheet.Cell(row = 6, (icol + 5)).Value = "Số lượng";
                                Worksheet.Cell(row = 6, (icol + 5)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row = 6, (icol + 5)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                Worksheet.Cell(row = 6, (icol + 5)).Style.Alignment.WrapText = true;

                                ////////////icol++;
                                Worksheet.Cell(row = 6, (icol + 6)).Value = "Size";
                                Worksheet.Cell(row = 6, (icol + 6)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row = 6, (icol + 6)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                Worksheet.Cell(row = 6, (icol + 6)).Style.Alignment.WrapText = true;

                                icol++;
                                //row++;
                            }
                        }
                    }

                    foreach (var item in Data)
                    {

                        row++; stt++; icol = 1;

                        Detai = GetDetai(item.IDDB_T);

                        Worksheet.Cell(row, icol).Value = stt;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                        icol++;

                        Worksheet.Cell(row, icol).Value = item.TenPhongBan;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;


                        icol++;
                        Worksheet.Cell(row, icol).Value = item.TenPhanXuong;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;


                        icol++;
                        Worksheet.Cell(row, icol).Value = item.TenTo;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;


                        foreach (var item1 in Detai)
                        {
                            int icol1 = 1;

                            foreach (var item2 in Equipment)
                            {

                                var res = Worksheet.Cell(5, (icol1 + 6)).Value.ToString();
                                icol1++;

                                if (res == item1.TenBHLD)
                                {
                                    if (item1.TenBHLD != null && item1.SizeID != null)
                                    {
                                        //icol++;
                                        Worksheet.Cell(row, (icol1 + 5)).Value = item1.SoLuong;
                                        Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.WrapText = true;

                                        icol++;
                                        Worksheet.Cell(row, (icol1 + 6)).Value = item1.TenSize;
                                        Worksheet.Cell(row, (icol1 + 6)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 6)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 6)).Style.Alignment.WrapText = true;
                                        icol++;
                                    }
                                    else
                                    {
                                        icol++;
                                        Worksheet.Cell(row, (icol1 + 5)).Value = item1.SoLuong;
                                        Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.WrapText = true;

                                        icol++;
                                        Worksheet.Cell(row, (icol1 + 6)).Value = "Không size";
                                        Worksheet.Cell(row, (icol1 + 6)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 6)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 6)).Style.Alignment.WrapText = true;
                                        icol++;
                                    }
                                    break;
                                }
                                icol1++;

                            }

                        }

                    }

                    Worksheet.Range("A7:Y" + (row)).Style.Font.SetFontName("Times New Roman");
                    Worksheet.Range("A7:Y" + (row)).Style.Font.SetFontSize(13);
                    Worksheet.Range("A7:Y" + (row)).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    Worksheet.Range("A7:Y" + (row)).Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                    Worksheet.Cell("A3").Value = "Ngày: " + DateTime.Now.Date.ToString("dd/MM/yyyy");
                    Workbook.SaveAs(fileNamemaunew);
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                    string fileName = "Danh sách Định kỳ theo Tổ - " + DateTime.Now.Date.ToString("dd/MM/yyyy") + ".xlsx";
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
                }
                else
                {

                    Worksheet.Cell("A3").Value = "Ngày: " + DateTime.Now.Date.ToString("dd/MM/yyyy");
                    Workbook.SaveAs(fileNamemaunew);
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                    string fileName = "Danh sách Định kỳ theo Tổ - " + DateTime.Now.Date.ToString("dd/MM/yyyy") + ".xlsx";
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
                }
            }
            catch (Exception ex)
            {
                var CT = db_context.BHLD_T.Where(x => x.IDDBT_CT == IDCT).FirstOrDefault();
                var DK = db_context.DinhBien_T.Where(x => x.IDDB_T == CT.DB_T_ID).FirstOrDefault();
                var ID = db_context.ToTheoDinhBiens.Where(x => x.IDT == DK.ToID).FirstOrDefault();
                TempData["msgSuccess"] = "<script>alert('Cập nhập thất bại ở tổ:  " + ID.TenTo + " ');</script>";

                return RedirectToAction("Index", "Detail_Filenewstaff");
            }
        }

        public ActionResult ExportToExcelData(int? IDUpload)
        {
            var IDUpLoad = db_context.Uploads.Where(x => x.IDUpload == IDUpload).FirstOrDefault();
            try
            {

                string fileNamemau = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\DinhBienTo.xlsx";
                string fileNamemaunew = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\DinhBienTo_Temp.xlsx";
                XLWorkbook Workbook = new XLWorkbook(fileNamemau);
                IXLWorksheet Worksheet = Workbook.Worksheet("To");
                List<ConsumedregularlyValidation> Data = GetDemarcation(IDUpLoad.PhongBanID, IDUpLoad.NgayTK, IDUpLoad.NgayTK);
                List<ConsumedregularlyDetaiValidation> Detai = null;
                List<PeriodicequipmentValidation> Equipment = GetEquipment();
                List<int> al = new List<int>();
                List<int> dk = new List<int>();
                var CheckDBDK = db_context.DinhBien_T.Where(x => x.PhongBanID == IDUpLoad.PhongBanID && x.NgayXuat == IDUpLoad.NgayTK).OrderBy(x => x.ToID).ToList();
                foreach (var dbdk in CheckDBDK)
                {
                    var idnv = db_context.ThoiHanBHLĐ_T.Where(x => x.PhanXuongID == dbdk.PhanXuongID && x.ToID == dbdk.ToID && x.PhongBanID == dbdk.PhongBanID).FirstOrDefault();
                    var idct = db_context.ThoiHanBHLĐ_T_CT.Where(x => x.THTID == idnv.IDTHT).ToList();
                    var TB = db_context.BHLD_T.Where(x => x.DB_T_ID == dbdk.IDDB_T).ToList();

                    foreach (var tb in TB)
                    {
                        foreach (var ct in idct)
                        {
                            if (tb.BHLDID == ct.BHLDID && tb.Soluong != ct.SoLuong)
                            {
                                al.Add((int)tb.BHLDID);
                                dk.Add((int)dbdk.IDDB_T);
                            }

                        }
                    }

                }
             int row = 6, stt = 0, icol = 1;
                if (Data.Count > 0)
                {
                    List<int> distinct = al.Distinct().ToList();
                    if (distinct.Count <= 0)
                    {
                        TempData["msgError"] = "<script>alert('Không có số lượng thiếu tồn');</script>";
                        return RedirectToAction("Index", "Detail_Filenewstaff", new { id = IDUpload, idpb = IDUpLoad.PhongBanID, idl = IDUpLoad.TenFile });
                    }
                    List<int> distinct_dk = dk.Distinct().ToList();
                    if (distinct_dk.Count <= 0)
                    {
                        TempData["msgError"] = "<script>alert('Không có số lượng thiếu tồn');</script>";
                        return RedirectToAction("Index", "Detail_Filenewstaff", new { id = IDUpload, idpb = IDUpLoad.PhongBanID, idl = IDUpLoad.TenFile });
                    }
                    foreach (var check in distinct)
                    {
                        foreach (var item2 in Equipment)
                        {
                            if (item2.IDTBDK == check)
                            {
                                icol++;
                                //Worksheet.Range("D5", "E5").Merge();
                                Worksheet.Cell(row = 5, (icol + 4)).Value = item2.TenTrangBi;
                                Worksheet.Cell(row = 5, (icol + 4)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row = 5, (icol + 4)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                Worksheet.Cell(row = 5, (icol + 4)).Style.Alignment.WrapText = true;


                                //icol++;
                                Worksheet.Cell(row = 6, (icol + 4)).Value = "Số lượng";
                                Worksheet.Cell(row = 6, (icol + 4)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row = 6, (icol + 4)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                Worksheet.Cell(row = 6, (icol + 4)).Style.Alignment.WrapText = true;

                                ////////////icol++;
                                Worksheet.Cell(row = 6, (icol + 5)).Value = "Size";
                                Worksheet.Cell(row = 6, (icol + 5)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row = 6, (icol + 5)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                Worksheet.Cell(row = 6, (icol + 5)).Style.Alignment.WrapText = true;

                                icol++;
                            }


                        }
                    }
                    foreach (var item in distinct_dk)
                    {

                        var check_ = (from a in db_context.DinhBien_T
                                   join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                                   join to in db_context.ToTheoDinhBiens on a.ToID equals to.IDT into ulist2
                                   from to in ulist2.DefaultIfEmpty()
                                   join px in db_context.PhanXuongTheoDinhBiens on a.PhanXuongID equals px.IDPX into ulist3
                                   from px in ulist3.DefaultIfEmpty()
                                   select new ConsumedregularlyValidation()
                                   {
                                       IDDB_T = a.IDDB_T,
                                       PhongBanID = (int)a.PhongBanID,
                                       TenPhongBan = pb.TenPhongBan,
                                       PhanXuongID = (int?)a.PhanXuongID ?? default,
                                       TenPhanXuong = px.TenPhanXuong ?? default,
                                       ToID = (int)a.ToID,
                                       TenTo = to.TenTo,
                                       NgayXuat = (DateTime?)a.NgayXuat ?? default,
                                       NgayThucNhan = (DateTime?)a.NgayThucNhan ?? default,
                                       TinhTrangID = (int?)a.TinhTrangID ?? default,
                                       PheDuyetID = (int?)a.PheDuyetID ?? default
                                   }).FirstOrDefault();
                        row++; stt++; icol = 1;

                        Detai = GetDetai(check_.IDDB_T);

                        Worksheet.Cell(row, icol).Value = stt;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                        icol++;

                        Worksheet.Cell(row, icol).Value = check_.TenPhongBan;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;

                        icol++;
                        Worksheet.Cell(row, icol).Value = check_.TenTo;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;


                        foreach (var item1 in Detai)
                        {
                            int icol1 = 1;

                            foreach (var item2 in Equipment)
                            {

                                var res = Worksheet.Cell(5, (icol1 + 5)).Value.ToString();
                                icol1++;

                                if (res == item1.TenBHLD)
                                {
                                    if (item1.TenBHLD != null && item1.SizeID != null)
                                    {
                                        //icol++;
                                        Worksheet.Cell(row, (icol1 + 4)).Value = item1.SoLuong;
                                        Worksheet.Cell(row, (icol1 + 4)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 4)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 4)).Style.Alignment.WrapText = true;

                                        icol++;
                                        Worksheet.Cell(row, (icol1 + 5)).Value = item1.TenSize;
                                        Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.WrapText = true;
                                        icol++;
                                    }
                                    else
                                    {
                                        icol++;
                                        Worksheet.Cell(row, (icol1 + 4)).Value = item1.SoLuong;
                                        Worksheet.Cell(row, (icol1 + 4)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 4)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 4)).Style.Alignment.WrapText = true;

                                        icol++;
                                        Worksheet.Cell(row, (icol1 + 5)).Value = "Không size";
                                        Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.WrapText = true;
                                        icol++;
                                    }
                                    break;
                                }
                                icol1++;

                            }

                        }

                    }
                    Worksheet.Range("A7:Y" + (row)).Style.Font.SetFontName("Times New Roman");
                    Worksheet.Range("A7:Y" + (row)).Style.Font.SetFontSize(13);
                    Worksheet.Range("A7:Y" + (row)).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    Worksheet.Range("A7:Y" + (row)).Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                    Worksheet.Cell("A3").Value = "Ngày: " + DateTime.Now.Date.ToString("dd/MM/yyyy");
                    Workbook.SaveAs(fileNamemaunew);
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                    string fileName = "Danh sách Định kỳ theo Tổ - " + DateTime.Now.Date.ToString("dd/MM/yyyy") + ".xlsx";
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
                }
                else
                {

                    Worksheet.Cell("A3").Value = "Ngày: " + DateTime.Now.Date.ToString("dd/MM/yyyy");
                    Workbook.SaveAs(fileNamemaunew);
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                    string fileName = "Danh sách Định kỳ theo Tổ - " + DateTime.Now.Date.ToString("dd/MM/yyyy") + ".xlsx";
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
                }
            }
            catch (Exception ex)
            {
                TempData["msg"] = "<script>alert('" + ex + "');window.location.href = '/Everyday/'</script>";
                return View(TempData);
            }
        }

        public ActionResult Edit(int? id, int? idpb, int? idup, int? idl)
        {

            var res = (from a in db_context.BHLD_T.Where(x => x.IDDBT_CT == id)
                       select new ConsumedregularlyDetaiValidation()
                       {
                           IDDBT_CT = a.IDDBT_CT,
                           BHLDID = (int)a.BHLDID,
                           DB_T_ID = (int)a.DB_T_ID,
                           SizeID = (int?)a.SizeID ?? default,
                           SoLuong = (int)a.Soluong,
                           GhiChu = a.GhiChu,
                           PhongBanID = (int?)idpb ?? default,
                           IDUpload = (int?)idup ?? default,
                           IDLoai = (int?)idl ?? default,
                       }).ToList();
            ConsumedregularlyDetaiValidation DO = new ConsumedregularlyDetaiValidation();

            if (res.Count > 0)
            {
                foreach (var a in res)
                {
                    DO.IDDBT_CT = a.IDDBT_CT;
                    DO.BHLDID = (int)a.BHLDID;
                    DO.DB_T_ID = (int)a.DB_T_ID;
                    DO.SizeID = (int?)a.SizeID ?? default;
                    DO.SoLuong = (int)a.SoLuong;
                    DO.GhiChu = a.GhiChu;
                    DO.PhongBanID = (int?)idpb ?? default;
                    DO.IDUpload = (int?)idup ?? default;
                    DO.IDLoai = (int?)idl ?? default;
                }
                List<TrangBiDK> dk = db_context.TrangBiDKs.ToList();
                ViewBag.BHLDList = new SelectList(dk, "IDTBDK", "TenTrangBi");

                List<Size> s = db_context.Sizes.ToList();
                ViewBag.SList = new SelectList(s, "IDSize", "TenSize");
            }
            else
            {
                return HttpNotFound();
            }
            return PartialView(DO);
        }
        [HttpPost]
        public ActionResult Edit(ConsumedregularlyDetaiValidation _DO, int id)
        {
            try
            {
                var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).SingleOrDefault();

                if (nd.IDQuyen == 1 || nd.IDQuyen == 4 || nd.IDQuyen == 8 || nd.IDQuyen == 15)
                {
                    db_context.BHLD_T_update(_DO.IDDBT_CT, _DO.BHLDID, _DO.SoLuong, _DO.SizeID, _DO.GhiChu);             
                }
                var IDDBDKCT = db_context.BHLD_T.Where(x => x.IDDBT_CT == _DO.IDDBT_CT).FirstOrDefault();
                var IDDBT = db_context.DinhBien_T.Where(x => x.IDDB_T == IDDBDKCT.DB_T_ID).FirstOrDefault();


                DateTime Day = (DateTime)IDDBT.NgayXuat;
                DateTime Now = Day.AddMonths(1);
                DateTime startDay = new DateTime(Now.Year, Now.Month, 1);
                DateTime endDay = startDay.AddMonths(1).AddDays(-1);


                var KT = db_context.DinhBien_T.Where(x => x.ToID == IDDBT.ToID && x.PhanXuongID == IDDBT.PhanXuongID && x.NgayXuat >= startDay && x.NgayXuat <= endDay).FirstOrDefault();
                if (_DO.SoLuong != 0)
                {
                  
               
                    if (KT != null)
                    {
                        var ID_CT_DK = db_context.BHLD_T.Where(x => x.DB_T_ID == KT.IDDB_T && x.BHLDID == _DO.BHLDID).FirstOrDefault();
                        if (ID_CT_DK != null)
                        {
                            db_context.BHLD_T_delete(ID_CT_DK.IDDBT_CT);
                        }

                        var Check_ = db_context.BHLD_T.Where(x => x.DB_T_ID == KT.IDDB_T).Count();
                        if (Check_ == 0)
                        {
                            db_context.DinhBien_T_delete(KT.IDDB_T);
                        }
                    }
                }   
                else
                {
                    var IDTHDK = db_context.ThoiHanBHLĐ_T.Where(x => x.ToID == IDDBT.ToID && x.PhanXuongID == IDDBT.PhanXuongID && x.PhongBanID == IDDBT.PhongBanID).FirstOrDefault();
                    var IDTHDKCT = db_context.ThoiHanBHLĐ_T_CT.Where(x => x.THTID == IDTHDK.IDTHT && x.BHLDID == IDDBDKCT.BHLDID).FirstOrDefault();
                    if (KT == null)
                    {
                        DateTime NgayXuat = (DateTime)IDDBT.NgayXuat;
                        DateTime NgayBS = NgayXuat.AddMonths(1);
                        System.Data.Entity.Core.Objects.ObjectParameter returnIDDB_T = new System.Data.Entity.Core.Objects.ObjectParameter("IDDB_T", typeof(int));
                        db_context.DinhBien_T_insertDS(IDDBT.PhongBanID, IDDBT.PhanXuongID, IDDBT.ToID, NgayBS, 0, 0, returnIDDB_T);
                        int IDDB_To = Convert.ToInt32(returnIDDB_T.Value);

                        db_context.BHLD_T_insert(IDDB_To, IDDBDKCT.BHLDID, IDTHDKCT.SoLuong, null, "1");
                    }
                    else
                    {
                        db_context.BHLD_T_insert(KT.IDDB_T, IDDBDKCT.BHLDID, IDTHDKCT.SoLuong, null, "1");
                    }
                }

                TempData["msgSuccess"] = "<script>alert('Cập nhập thành công');</script>";
            }
            catch (Exception e)
            {
                TempData["msgSuccess"] = "<script>alert('Cập nhập thất bại " + e.Message + " ');</script>";
            }

            return RedirectToAction("Indes", "Detail_Filenewstaff", new { id = _DO.IDUpload, idpb = _DO.PhongBanID });
        }
    }
}