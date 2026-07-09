using ClosedXML.Excel;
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
    public class AddnewConsumptionController : Controller
    {
        QLNhaThauEntities db_context = new QLNhaThauEntities();
        // GET: AddnewConsumption
        public ActionResult Index(int? page, DateTime? begind, DateTime? endd, int? IDPhongBan, int? ID)
        {
            List<PhongBan> pb1 = db_context.PhongBans.ToList();
            if (IDPhongBan == null) IDPhongBan = 0;
            ViewBag.PBList = new SelectList(pb1, "IDPhongBan", "TenPhongBan", IDPhongBan);

            var NhanVien = (from nv in db_context.NhanViens
                            select new NhanVienValidation
                            {
                                ID = (int)nv.ID,
                                HoTen = nv.MaNV + " : " + nv.HoTen
                            }).ToList();
            if (ID == null) ID = 0;
            ViewBag.NVList = new SelectList(NhanVien, "ID", "HoTen", ID);


            var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).SingleOrDefault();

            var pbt = db_context.PhongBans.Where(x => x.IDPhongBan == nd.NhanVien.IDPhongBan).SingleOrDefault();

            if (nd.IDQuyen == 1 || nd.IDQuyen == 8)
            {
                var res = (from a in db_context.DinhBienBSTHs
                           join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                           join ns in db_context.NhanViens on a.NhanSuID equals ns.ID
                           join vt in db_context.ViTriLamViecs on a.VTLVID equals vt.IDViTri
                           join tt in db_context.TinhTrangNBHLDs on a.TinhTrangID equals tt.IDNBHLD
                           join to in db_context.ToLamViecs on a.ToID equals to.IDTo into ulist1
                           from to in ulist1.DefaultIfEmpty()
                           where (a.PhongBanID == IDPhongBan && a.NgayXuat >= begind && a.NgayXuat <= endd || a.NhanSuID == ID)
                           select new AddnewConsumptionValidation()
                           {
                               IDBSTH = a.IDBSTH,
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
                               NgayTN = (DateTime?)a.NgayTN??default,
                               ToID = (int?)a.ToID ?? default,
                               TenTo = to.TenTo ?? default
                           }).OrderByDescending(x => x.ToID).ToList();

                if (page == null) page = 1;
                int pageSize = 20;
                int pageNumber = ((int)(page ?? 1));
                return View(res.ToList().ToPagedList(pageNumber, pageSize));
            }
            else
            {

                var res = (from a in db_context.DinhBienBSTHs.Where(x => x.PhongBanID == pbt.IDPhongBan)
                           join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                           join ns in db_context.NhanViens on a.NhanSuID equals ns.ID
                           join vt in db_context.ViTriLamViecs on a.VTLVID equals vt.IDViTri
                           join tt in db_context.TinhTrangNBHLDs on a.TinhTrangID equals tt.IDNBHLD
                           join to in db_context.ToLamViecs on a.ToID equals to.IDTo into ulist1
                           from to in ulist1.DefaultIfEmpty()
                           where (a.PhongBanID == IDPhongBan && a.NgayXuat >= begind && a.NgayXuat <= endd || a.NhanSuID == ID)
                           select new AddnewConsumptionValidation()
                           {
                               IDBSTH = a.IDBSTH,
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
                           }).OrderByDescending(x => x.NgayXuat).ToList();

                if (page == null) page = 1;
                int pageSize = 20;
                int pageNumber = ((int)(page ?? 1));
                return View(res.ToList().ToPagedList(pageNumber, pageSize));
            }

        }
        private List<AddnewConsumptionValidation> GetConsumption(int? IDPhongBan, DateTime? begind, DateTime? endd)
        {
            List<PhongBan> pb1 = db_context.PhongBans.ToList();
            if (IDPhongBan == null) IDPhongBan = 0;
            ViewBag.PBList = new SelectList(pb1, "IDPhongBan", "TenPhongBan", IDPhongBan);

            var res = (from a in db_context.DinhBienBSTHs
                       join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                       join ns in db_context.NhanViens on a.NhanSuID equals ns.ID
                       join vt in db_context.ViTriLamViecs on a.VTLVID equals vt.IDViTri
                       join tt in db_context.TinhTrangNBHLDs on a.TinhTrangID equals tt.IDNBHLD
                       join to in db_context.ToLamViecs on a.ToID equals to.IDTo into ulist1
                       from to in ulist1.DefaultIfEmpty()
                       where (a.PhongBanID == IDPhongBan && a.NgayXuat >= begind && a.NgayXuat <= endd)
                       select new AddnewConsumptionValidation()
                       {
                           IDBSTH = a.IDBSTH,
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
                           NgayTN = (DateTime)a.NgayTN,
                           ToID = (int?)a.ToID ?? default,
                           TenTo = to.TenTo ?? default
                       }).OrderByDescending(x => x.ToID).ToList();

            return res;
        }
        private List<AddnewConsumptionDetailValidation> GetDetai(int id)
        {

            var res = (from a in db_context.BHLDBSTHs.Where(x => x.BSTHID == id)
                       join db in db_context.DinhBienBSTHs on a.BSTHID equals db.IDBSTH
                       //join bh in db_context.LoaiBHLDs on a.BHLDID equals bh.IDBHLD
                       join th in db_context.TrangBiTHs on a.BHLDID equals th.IDTBTH
                       select new AddnewConsumptionDetailValidation()
                       {
                           IDBSTHCT = a.IDBSTHCT,
                           BSTHID = (int)a.BSTHID,
                           BHLDID = (int)a.BHLDID,
                           TenBHLD = th.TenTrangBi,
                           Soluong = (int)a.Soluong
                       }).ToList();
            return res;

        }
        private List<ConsumableequipmentValidation> GetEquipment()
        {
            var res = (from a in db_context.TrangBiTHs
                       select new ConsumableequipmentValidation()
                       {
                           IDTBTH = a.IDTBTH,
                           TenTrangBi = a.TenTrangBi
                       }).ToList();
            return res;
        }
        public ActionResult ExportToExcel(int? IDPhongBan, DateTime? begind, DateTime? endd)
        {
            try
            {

                string fileNamemau = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\TieuHao.xlsx";
                string fileNamemaunew = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\TieuHao_Temp.xlsx";
                XLWorkbook Workbook = new XLWorkbook(fileNamemau);
                IXLWorksheet Worksheet = Workbook.Worksheet("TH");
                List<AddnewConsumptionValidation> Data = GetConsumption(IDPhongBan, begind, endd);
                List<AddnewConsumptionDetailValidation> Detai = null;
                List<ConsumableequipmentValidation> Equipment = GetEquipment();

                List<int> al = new List<int>();
                var CheckDBDK = db_context.DinhBienBSTHs.Where(x => x.PhongBanID == IDPhongBan && x.NgayXuat >= begind && x.NgayXuat <= endd).ToList();
                foreach (var dbdk in CheckDBDK)
                {
                    var TB = db_context.BHLDBSTHs.Where(x => x.BSTHID == dbdk.IDBSTH).ToList();

                    foreach (var tb in TB)
                    {
                        var CheckTB = db_context.BHLDBSTHs.Where(x => x.BHLDID == tb.BHLDID && x.BSTHID == tb.BSTHID).SingleOrDefault();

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
                            if (item2.IDTBTH == check)
                            {
                                icol++;
                                Worksheet.Cell(row = 5, (icol + 5)).Value = item2.TenTrangBi;
                                Worksheet.Cell(row = 5, (icol + 5)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row = 5, (icol + 5)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                Worksheet.Cell(row = 5, (icol + 5)).Style.Alignment.WrapText = true;

                                Worksheet.Cell(row = 6, (icol + 5)).Value = "Số lượng";
                                Worksheet.Cell(row = 6, (icol + 5)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row = 6, (icol + 5)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                Worksheet.Cell(row = 6, (icol + 5)).Style.Alignment.WrapText = true;

                                //row++;
                            }


                        }

                    }
                    foreach (var item in Data)
                    {

                        row++; stt++; icol = 1;

                        Detai = GetDetai(item.IDBSTH);

                        Worksheet.Cell(row, icol).Value = stt;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        //Worksheet.Range("A7","B7").Merge();

                        icol++;

                        Worksheet.Cell(row, icol).Value = item.MaNV;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                        //Worksheet.Range("C7", "D7").Merge();

                        icol++;
                        Worksheet.Cell(row, icol).Value = item.HoTen;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                        //Worksheet.Range(row, icol, (row + ChiTiet.Count), icol).Merge();

                        icol++;
                        Worksheet.Cell(row, icol).Value = item.TenPhongBan;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                        //Worksheet.Range(row, icol, (row + ChiTiet.Count), icol).Merge();

                        icol++;
                        Worksheet.Cell(row, icol).Value = item.TenTo;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;

                        icol++;
                        Worksheet.Cell(row, icol).Value = item.TenVTLV;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                        //Worksheet.Range(row, icol, (row + ChiTiet.Count), icol).Merge();

                       

                        foreach (var item1 in Detai)
                        {
                            int icol1 = 1;

                            foreach (var item2 in Equipment)
                            {
                                var res = Worksheet.Cell(5, (icol1 + 6)).Value.ToString();

                                if (res == item1.TenBHLD)
                                {

                                    Worksheet.Cell(row, (icol1 + 6)).Value = item1.Soluong;
                                    Worksheet.Cell(row, (icol1 + 6)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                    Worksheet.Cell(row, (icol1 + 6)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                    Worksheet.Cell(row, (icol1 + 6)).Style.Alignment.WrapText = true;

                                    break;
                                }

                                icol1++;

                            }

                        }

                    }

                    Worksheet.Range("A7:O" + (row)).Style.Font.SetFontName("Times New Roman");
                    Worksheet.Range("A7:O" + (row)).Style.Font.SetFontSize(13);
                    Worksheet.Range("A7:O" + (row)).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    Worksheet.Range("A7:O" + (row)).Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                    Worksheet.Cell("A3").Value = "Ngày xuất file: " + DateTime.Now.Date.ToString("dd/MM/yyyy");
                    Workbook.SaveAs(fileNamemaunew);
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                    string fileName = "Danh sách Bổ sung Tiêu hao - " + DateTime.Now.Date.ToString("dd/MM/yyyy") + ".xlsx";
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
                }
                else
                {

                    Worksheet.Cell("A3").Value = "Ngày xuất file: " + DateTime.Now.Date.ToString("dd/MM/yyyy");
                    Workbook.SaveAs(fileNamemaunew);
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                    string fileName = "Danh sách Bổ sunng Tiêu hao - " + DateTime.Now.Date.ToString("dd/MM/yyyy") + ".xlsx";
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
                }
            }
            catch (Exception ex)
            {
                TempData["msg"] = "<script>alert('" + ex + "');window.location.href = '/Everyday/'</script>";
                return View(TempData);
            }
        }
        public ActionResult Save(List<AddnewConsumptionValidation> data)
        {

            try
            {
                foreach (var i in data)
                {
                    db_context.DinhBienBSTH_Saveds(i.IDBSTH, i.PheDuyetID);
                }

                TempData["msgSuccess"] = "<script>alert('Cập nhật thành công');</script>";
            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Có lỗi khi cập nhật');</script>";
            }
            return RedirectToAction("Index", "AddnewConsumption");
        }
        public ActionResult UpdateBulk(string data)
        {
            List<PhongBan> pb = db_context.PhongBans.ToList();
            ViewBag.PBList = new SelectList(pb, "IDPhongBan", "TenPhongBan");

            return PartialView();
        }
        [HttpPost]
        public ActionResult UpdateBulk(List<AddnewConsumptionValidation> data, DateTime NgayXuat, int PhongBanID)
        {

            var DK = db_context.DinhBienBSTHs.Where(x => x.NgayXuat == NgayXuat && x.PhongBanID == PhongBanID).ToList();
            try
            {
                foreach (var i in DK)
                {
                    if (i.PheDuyetID == 0)
                    {
                        db_context.DinhBienBSTH_Saveds(i.IDBSTH, 1);
                    }
                    else if (i.PheDuyetID == 1)
                    {
                        db_context.DinhBienBSTH_Saveds(i.IDBSTH, 0);
                    }

                }

                TempData["msgSuccess"] = "<script>alert('Cập nhật thành công');</script>";
            }
            catch
            {
                TempData["msgError"] = "<script>alert('Có lỗi khi cập nhật');</script>";
            }
            return RedirectToAction("Index", "AddnewConsumption");
        }
    }
}