using ClosedXML.Excel;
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
    public class ConsumablewarehouseController : Controller
    {
        QLNhaThauEntities db_context = new QLNhaThauEntities();
        // GET: Consumablewarehouse
        public ActionResult Index(int? page, DateTime? begind, DateTime? endd, int? id, int? idpb, int? idl, int? IDNV, int? IDPhongBan, int? IDL)
        {
            var DateTime = db_context.Uploads.Where(x => x.IDUpload == id).FirstOrDefault();
            var res = (from a in db_context.DinhBienTHs
                       join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                       join ns in db_context.NhanViens on a.NhanSuID equals ns.ID
                       join vt in db_context.ViTriTheoDinhBiens on a.VTLVID equals vt.IDVT into ulist4
                       from vt in ulist4.DefaultIfEmpty()
                       join to in db_context.ToTheoDinhBiens on a.ToID equals to.IDT into ulist2
                       from to in ulist2.DefaultIfEmpty()
                       join tt in db_context.TinhTrangNBHLDs on a.TinhTrangID equals tt.IDNBHLD
                       where (a.PhongBanID == idpb && a.NgayXuat == DateTime.NgayTK)
                       select new ConsumptionValidation()
                       {
                           IDDBTH = a.IDDBTH,
                           NhanSuID = (int)a.NhanSuID,
                           MaNV = ns.MaNV,
                           HoTen = ns.HoTen,
                           PhongBanID = (int)a.PhongBanID,
                           TenPhongBan = pb.TenPhongBan,
                           VTLVID = (int?)a.VTLVID??default,
                           TenVTLV = vt.TenViTri,
                           NgayXuat = (DateTime)a.NgayXuat,
                           TinhTrangID = (int)a.TinhTrangID,
                           TenTT = tt.TenTT,
                           ToID = (int?)a.ToID ?? default,
                           TenTo = to.TenTo ?? default
                       }).OrderBy(x => x.NhanSuID).ToList();
            ViewBag.IDUpload = id;
            ViewBag.IDPhongBan = idpb;
            if (page == null) page = 1;
            int pageSize = 3000;
            int pageNumber = ((int)(page ?? 1));
            return View(res.ToList().ToPagedList(pageNumber, pageSize));

        }
        private List<ConsumptionValidation> GetConsumption(int? IDPhongBan, DateTime? begind, DateTime? endd)
        {
            var res = (from a in db_context.DinhBienTHs
                       join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                       join ns in db_context.NhanViens on a.NhanSuID equals ns.ID
                       join vt in db_context.ViTriTheoDinhBiens on a.VTLVID equals vt.IDVT into ulist4
                       from vt in ulist4.DefaultIfEmpty()
                       join to in db_context.ToTheoDinhBiens on a.ToID equals to.IDT into ulist2
                       from to in ulist2.DefaultIfEmpty()
                       join tt in db_context.TinhTrangNBHLDs on a.TinhTrangID equals tt.IDNBHLD
                       where (a.PhongBanID == IDPhongBan && a.NgayXuat >= begind && a.NgayXuat <= endd)
                       select new ConsumptionValidation()
                       {
                           IDDBTH = a.IDDBTH,
                           NhanSuID = (int)a.NhanSuID,
                           MaNV = ns.MaNV,
                           HoTen = ns.HoTen,
                           PhongBanID = (int)a.PhongBanID,
                           TenPhongBan = pb.TenPhongBan,
                           VTLVID = (int?)a.VTLVID ?? default,
                           TenVTLV = vt.TenViTri,
                           NgayXuat = (DateTime)a.NgayXuat,
                           TinhTrangID = (int)a.TinhTrangID,
                           TenTT = tt.TenTT,
                           ToID = (int?)a.ToID ?? default,
                           TenTo = to.TenTo ?? default
                       }).OrderBy(x => x.NhanSuID).ToList();

            return res;
        }

        private List<ConsumabledetailsValidation> GetDetai(int id)
        {

            var res = (from a in db_context.BHLDTHs.Where(x => x.DBTHID == id)
                       join db in db_context.DinhBienTHs on a.DBTHID equals db.IDDBTH
                       join th in db_context.TrangBiDKs on a.BHLDID equals th.IDTBDK
                       select new ConsumabledetailsValidation()
                       {
                           IDBHLDTH = a.IDBHLDTH,
                           DBTHID = (int)a.DBTHID,
                           BHLDID = (int)a.BHLDID,
                           TenBHLD = th.TenTrangBi,
                           Soluong = (int)a.Soluong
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
        public ActionResult ExportToExcelData(int? IDUpload)
        {
            var IDUpLoad = db_context.Uploads.Where(x => x.IDUpload == IDUpload).FirstOrDefault();
            int IDPhongBan = Convert.ToInt32(IDUpLoad.PhongBanID);
            try
            {

                string fileNamemau = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\TieuHao.xlsx";
                string fileNamemaunew = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\TieuHao_Temp.xlsx";
                XLWorkbook Workbook = new XLWorkbook(fileNamemau);
                IXLWorksheet Worksheet = Workbook.Worksheet("TH");
                List<ConsumptionValidation> Data = GetConsumption(IDPhongBan, IDUpLoad.NgayTK, IDUpLoad.NgayTK);
                List<ConsumabledetailsValidation> Detai = null;
                List<PeriodicequipmentValidation> Equipment = GetEquipment();
                List<int> al = new List<int>();
                List<int> dk = new List<int>();
                var CheckDBDK = db_context.DinhBienTHs.Where(x => x.PhongBanID == IDPhongBan && x.NgayXuat >= IDUpLoad.NgayTK && x.NgayXuat <= IDUpLoad.NgayTK).OrderBy(x => x.NhanSuID).ToList();
                foreach (var dbdk in CheckDBDK)
                {
                    var TB = db_context.BHLDTHs.Where(x => x.DBTHID == dbdk.IDDBTH).ToList();

                    foreach (var tb in TB)
                    {
                        if (tb.Soluong == 0)
                        {
                            al.Add((int)tb.BHLDID);
                            dk.Add((int)dbdk.IDDBTH);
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
                        return RedirectToAction("Index", "Consumablewarehouse", new { id = IDUpload, idpb = IDPhongBan, idl = IDUpLoad.TenFile });
                    }
                    List<int> distinct_dk = dk.Distinct().ToList();
                    if (distinct_dk.Count <= 0)
                    {
                        TempData["msgError"] = "<script>alert('Không có số lượng thiếu tồn');</script>";
                        return RedirectToAction("Index", "Consumablewarehouse", new { id = IDUpload, idpb = IDPhongBan, idl = IDUpLoad.TenFile });
                    }
                    foreach (var check in distinct)
                    {
                        foreach (var item2 in Equipment)
                        {
                            if (item2.IDTBDK == check)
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

                    foreach (var item in distinct_dk)
                    {
                        var DinhKy = db_context.DinhBienTHs.Where(x => x.IDDBTH == item).FirstOrDefault();
                        var IDNhanVien = db_context.NhanViens.Where(x => x.ID == DinhKy.NhanSuID).FirstOrDefault();
                        var ID_TH = db_context.ThoiHanBHLDDKs.Where(x => x.NhanSuID == IDNhanVien.ID).FirstOrDefault();
                        row++; stt++; icol = 1;

                        Detai = GetDetai(DinhKy.IDDBTH);

                        Worksheet.Cell(row, icol).Value = stt;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        //Worksheet.Range("A7","B7").Merge();

                        icol++;

                        Worksheet.Cell(row, icol).Value = DinhKy.NhanVien.MaNV;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                        //Worksheet.Range("C7", "D7").Merge();

                        icol++;
                        Worksheet.Cell(row, icol).Value = DinhKy.NhanVien.HoTen;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                        //Worksheet.Range(row, icol, (row + ChiTiet.Count), icol).Merge();

                        icol++;
                        Worksheet.Cell(row, icol).Value = DinhKy.NhanVien.PhongBan.TenPhongBan;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                        //Worksheet.Range(row, icol, (row + ChiTiet.Count), icol).Merge();

                        icol++;
                        var ToLV = db_context.ToTheoDinhBiens.Where(x => x.IDT == DinhKy.ToID).FirstOrDefault();
                        if(ToLV != null)
                        {
                            Worksheet.Cell(row, icol).Value = ToLV.TenTo;
                            Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                            Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                            Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                        }    


                        icol++;
                        var VTLV = db_context.ViTriTheoDinhBiens.Where(x => x.IDVT == DinhKy.VTLVID).FirstOrDefault();
                        if(VTLV != null)
                        {
                            Worksheet.Cell(row, icol).Value = VTLV.TenViTri;
                            Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                            Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                            Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                            //Worksheet.Range(row, icol, (row + ChiTiet.Count), icol).Merge();
                        }


                        foreach (var item1 in Detai)
                        {
                            int icol1 = 1;

                            foreach (var item2 in Equipment)
                            {

                                var res = Worksheet.Cell(5, (icol1 + 6)).Value.ToString();
                                if (res == item1.TenBHLD && item1.Soluong == 0) 
                                {
                                    var TH_CT = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == ID_TH.IDTHDK && x.BHLDID == item1.BHLDID).FirstOrDefault();
                                    if (TH_CT != null)
                                    {
                                        icol++;
                                        Worksheet.Cell(row, (icol1 + 6)).Value = TH_CT.SoLuong;
                                        Worksheet.Cell(row, (icol1 + 6)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 6)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 6)).Style.Alignment.WrapText = true;

                                        icol++;
                                        break;
                                    }
                                  
                                }
                                icol1++;

                            }

                        }

                    }

                    Worksheet.Range("A7:Q" + (row)).Style.Font.SetFontName("Times New Roman");
                    Worksheet.Range("A7:Q" + (row)).Style.Font.SetFontSize(13);
                    Worksheet.Range("A7:Q" + (row)).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    Worksheet.Range("A7:Q" + (row)).Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                    Worksheet.Cell("A3").Value = "Ngày xuất file: " + DateTime.Now.Date.ToString("dd/MM/yyyy");
                    Workbook.SaveAs(fileNamemaunew);
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                    string fileName = "Danh sách Thiếu tồn" + DateTime.Now.Date.ToString("dd/MM/yyyy") + ".xlsx";
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
                }
                else
                {

                    Worksheet.Cell("A3").Value = "Ngày xuất file: " + DateTime.Now.Date.ToString("dd/MM/yyyy");
                    Workbook.SaveAs(fileNamemaunew);
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                    string fileName = "Danh sách Thiếu tồn" + DateTime.Now.Date.ToString("dd/MM/yyyy") + ".xlsx";
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
                }
            }
            catch (Exception ex)
            {
                TempData["msg"] = "<script>alert('" + ex + "');window.location.href = '/Everyday/'</script>";
                return View(TempData);
            }
        }
        public ActionResult Edit(int? id, int? idup)
        {
            var res = (from a in db_context.BHLDTHs.Where(x=>x.IDBHLDTH == id)
                       select new ConsumabledetailsValidation
                       {
                           IDBHLDTH = a.IDBHLDTH,
                           DBTHID = (int)a.DBTHID,
                           BHLDID = (int)a.BHLDID,
                           Soluong = (int)a.Soluong,
                           IDUpload = (int?)idup ?? default

                       }).ToList();
            ConsumabledetailsValidation DO = new ConsumabledetailsValidation();

            if (res.Count > 0)
            {
                foreach (var a in res)
                {
                    DO.IDBHLDTH = a.IDBHLDTH;
                    DO.DBTHID = (int)a.DBTHID;
                    DO.BHLDID = (int)a.BHLDID;
                    DO.Soluong = (int)a.Soluong;
                    DO.IDUpload = (int?)idup ?? default;

                }
               
            }
            else
            {
                return HttpNotFound();
            }

            List<TrangBiDK> dk = db_context.TrangBiDKs.ToList();
            ViewBag.BHLDList = new SelectList(dk, "IDTBDK", "TenTrangBi", DO.BHLDID);

            return PartialView(DO);
        }
        [HttpPost]
        public ActionResult Edit(ConsumabledetailsValidation _DO)
        {
            var DO = db_context.Uploads.Where(x => x.IDUpload == _DO.IDUpload).FirstOrDefault();
            try
            {
                db_context.BHLDTH_update(_DO.IDBHLDTH, _DO.BHLDID, _DO.Soluong);
                TempData["msgSuccess"] = "<script>alert('Cập nhập thành công');</script>";

            }
            catch (Exception e)
            {
                TempData["msgSuccess"] = "<script>alert('Cập nhập thất bại " + e.Message + " ');</script>";
            }

            return RedirectToAction("Index", "Consumablewarehouse", new { id = DO.IDUpload, idpb = DO.PhongBanID });
        }
    }
}