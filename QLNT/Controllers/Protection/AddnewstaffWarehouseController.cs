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
    public class AddnewstaffWarehouseController : Controller
    {
        QLNhaThauEntities db_context = new QLNhaThauEntities();
        // GET: AddnewstaffWarehouse
        public ActionResult Index(int? page, DateTime? begind, DateTime? endd, int? IDPhongBan, int? IDLoaiBS)
        {
            List<PhongBan> pb1 = db_context.PhongBans.ToList();
            if (IDPhongBan == null) IDPhongBan = 0;
            ViewBag.PBList = new SelectList(pb1, "IDPhongBan", "TenPhongBan", IDPhongBan);

            List<LoaiBoSung> l = db_context.LoaiBoSungs.ToList();
            if (IDLoaiBS == null) IDLoaiBS = 0;
            ViewBag.LBSList = new SelectList(l, "IDLoaiBS", "TenLoai", IDLoaiBS);

            var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).SingleOrDefault();

            var pbt = db_context.PhongBans.Where(x => x.IDPhongBan == nd.NhanVien.IDPhongBan).SingleOrDefault();

            if (nd.IDQuyen == 1 || nd.IDQuyen == 8 || nd.IDQuyen == 4)
            {
                var res = (from a in db_context.DinhBienBS.Where(x => x.PheDuyetID == 1)
                           join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                           join ns in db_context.NhanViens on a.NhanSuID equals ns.ID
                           join vt in db_context.ViTriLamViecs on a.VTLVID equals vt.IDViTri
                           join tt in db_context.TinhTrangNBHLDs on a.TinhTrangID equals tt.IDNBHLD
                           join to in db_context.ToLamViecs on a.ToID equals to.IDTo into ulist1
                           from to in ulist1.DefaultIfEmpty()
                           where (IDLoaiBS == 0 ? (a.PhongBanID == IDPhongBan && a.NgayXuat >= begind && a.NgayXuat <= endd) : (a.PhongBanID == IDPhongBan && a.NgayXuat >= begind && a.NgayXuat <= endd && a.LoaiBSID == IDLoaiBS))
                           select new AddnewstaffValidation()
                           {
                               IDBS = a.IDBS,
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
                var res = (from a in db_context.DinhBienBS.Where(x => x.PheDuyetID == 1 && x.PhongBanID == pbt.IDPhongBan)
                           join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                           join ns in db_context.NhanViens on a.NhanSuID equals ns.ID
                           join vt in db_context.ViTriLamViecs on a.VTLVID equals vt.IDViTri
                           join tt in db_context.TinhTrangNBHLDs on a.TinhTrangID equals tt.IDNBHLD
                           join to in db_context.ToLamViecs on a.ToID equals to.IDTo into ulist1
                           from to in ulist1.DefaultIfEmpty()
                           where (IDLoaiBS == 0 ? (a.PhongBanID == IDPhongBan && a.NgayXuat >= begind && a.NgayXuat <= endd) : (a.PhongBanID == IDPhongBan && a.NgayXuat >= begind && a.NgayXuat <= endd && a.LoaiBSID == IDLoaiBS))
                           select new AddnewstaffValidation()
                           {
                               IDBS = a.IDBS,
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
                           }).OrderByDescending(x => x.ToID).ToList();

                if (page == null) page = 1;
                int pageSize = 20;
                int pageNumber = ((int)(page ?? 1));
                return View(res.ToList().ToPagedList(pageNumber, pageSize));
            }    

               
            
        }
        public ActionResult Save(List<AddnewstaffValidation> data)
        {

            try
            {
                foreach (var i in data)
                {
                    var NgayNT = DateTime.Now;

                    var dk = db_context.DinhBienBS.Where(x => x.IDBS == i.IDBS).SingleOrDefault();

                    if (i.TinhTrangID == 1)
                    {
                        db_context.DinhBienBS_save(i.IDBS, i.TinhTrangID, NgayNT);

                    }
                    else if (i.TinhTrangID == 0)
                    {
                        db_context.DinhBienBS_save(i.IDBS, i.TinhTrangID, dk.NgayXuat);

                    }
                    TempData["msgSuccess"] = "<script>alert('Cập nhật thành công');</script>";
                }
            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Có lỗi khi thêm mới hợp đồng');</script>";
            }
            return RedirectToAction("Index", "AddnewstaffWarehouse");
        }
        public ActionResult UpdateBulk(string data)
        {
            List<PhongBan> pb = db_context.PhongBans.ToList();
            ViewBag.PBList = new SelectList(pb, "IDPhongBan", "TenPhongBan");

            List<NhanVien> ns = db_context.NhanViens.ToList();
            ViewBag.NSList = new SelectList(ns, "ID", "MaNV");


            return PartialView();
        }
        [HttpPost]
        public ActionResult UpdateBulk(List<AddnewstaffValidation> data, DateTime NgayXuat, int PhongBanID)
        {

            var NgayX = db_context.DinhBienBS.Where(x => x.NgayXuat == NgayXuat && x.PhongBanID == PhongBanID).ToList();
            try
            {
                foreach (var i in NgayX)
                {
                    var NgayTN = DateTime.Now;

                    var dk = db_context.DinhBienBS.Where(x => x.IDBS == i.IDBS).SingleOrDefault();

                    if (i.TinhTrangID == 0)
                    {
                        db_context.DinhBienBS_saveALL(i.IDBS, 1, NgayTN);
                    }
                    else if (i.TinhTrangID == 1)
                    {
                        db_context.DinhBienBS_saveALL(i.IDBS, 0, dk.NgayXuat);
                    }

                    TempData["msgSuccess"] = "<script>alert('Cập nhật thành công');</script>";

                }

            }

            catch
            {
                TempData["msgError"] = "<script>alert('Có lỗi khi cập nhật');</script>";
            }
            return RedirectToAction("Index", "AddnewstaffWarehouse");
        }
        private List<AddnewstaffValidation> GetDemarcation(int? IDPhongBan, DateTime? begind, DateTime? endd)
        {
            List<PhongBan> pb1 = db_context.PhongBans.ToList();
            if (IDPhongBan == null) IDPhongBan = 0;
            ViewBag.PBList = new SelectList(pb1, "IDPhongBan", "TenPhongBan", IDPhongBan);

            var res = (from a in db_context.DinhBienBS
                       join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                       join ns in db_context.NhanViens on a.NhanSuID equals ns.ID
                       join vt in db_context.ViTriLamViecs on a.VTLVID equals vt.IDViTri
                       join tt in db_context.TinhTrangNBHLDs on a.TinhTrangID equals tt.IDNBHLD
                       join to in db_context.ToLamViecs on a.ToID equals to.IDTo into ulist1
                       from to in ulist1.DefaultIfEmpty()
                       where (a.PhongBanID == IDPhongBan && a.NgayXuat >= begind && a.NgayXuat <= endd)
                       select new AddnewstaffValidation()
                       {
                           IDBS = a.IDBS,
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
                           ToID = (int?)a.ToID ?? default,
                           TenTo = to.TenTo ?? default
                       }).OrderByDescending(x => x.ToID).ToList();

            return res;
        }
        private List<AddnewstaffDetailsValidation> GetDetai(int id)
        {

            var res = (from a in db_context.BHLDBS.Where(x => x.BSID == id)
                       join db in db_context.DinhBienBS on a.BSID equals db.IDBS
                       join s in db_context.Sizes on a.Size equals s.IDSize into ulist1
                       from s in ulist1.DefaultIfEmpty()
                       join dk in db_context.TrangBiDKs on a.BHLDID equals dk.IDTBDK
                       select new AddnewstaffDetailsValidation()
                       {
                           IDBHLDBS = a.IDBHLDBS,
                           BSID = (int)a.BSID,
                           BHLDID = (int)a.BHLDID,
                           TenBHLD = dk.TenTrangBi,
                           Soluong = (int)a.Soluong,
                           Size = (int)a.Size,
                           TenSize = s.TenSize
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
            try
            {

                string fileNamemau = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\DinhKy.xlsx";
                string fileNamemaunew = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\DinhKy_Temp.xlsx";
                XLWorkbook Workbook = new XLWorkbook(fileNamemau);
                IXLWorksheet Worksheet = Workbook.Worksheet("DK");
                List<AddnewstaffValidation> Data = GetDemarcation(IDPhongBan, begind, endd);
                List<AddnewstaffDetailsValidation> Detai = null;
                List<PeriodicequipmentValidation> Equipment = GetEquipment();

                List<int> al = new List<int>();

                var CheckDBDK = db_context.DinhBienBS.Where(x => x.PhongBanID == IDPhongBan && x.NgayXuat >= begind && x.NgayXuat <= endd).ToList();
                foreach (var dbdk in CheckDBDK)
                {
                    var TB = db_context.BHLDBS.Where(x => x.BSID == dbdk.IDBS).ToList();

                    foreach (var tb in TB)
                    {
                        var CheckTB = db_context.BHLDBS.Where(x => x.BHLDID == tb.BHLDID && x.BSID == tb.BSID).SingleOrDefault();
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
                                Worksheet.Cell(row = 5, (icol + 5)).Value = item2.TenTrangBi;
                                Worksheet.Cell(row = 5, (icol + 5)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row = 5, (icol + 5)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                Worksheet.Cell(row = 5, (icol + 5)).Style.Alignment.WrapText = true;
                                Worksheet.Range("G5", "H5").Merge();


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

                        Detai = GetDetai(item.IDBS);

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
                                icol1++;

                                if (res == item1.TenBHLD)
                                {
                                    if (item1.TenBHLD != null && item1.Size != null)
                                    {
                                        //icol++;
                                        Worksheet.Cell(row, (icol1 + 5)).Value = item1.Soluong;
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
                                        Worksheet.Cell(row, (icol1 + 5)).Value = item1.Soluong;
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

                    Worksheet.Range("A7:Q" + (row)).Style.Font.SetFontName("Times New Roman");
                    Worksheet.Range("A7:Q" + (row)).Style.Font.SetFontSize(13);
                    Worksheet.Range("A7:Q" + (row)).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    Worksheet.Range("A7:Q" + (row)).Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                    Worksheet.Cell("A3").Value = "Ngày xuất file: " + DateTime.Now.Date.ToString("dd/MM/yyyy");
                    Workbook.SaveAs(fileNamemaunew);
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                    string fileName = "Danh sách Định kỳ - " + DateTime.Now.Date.ToString("dd/MM/yyyy") + ".xlsx";
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
                }
                else
                {

                    Worksheet.Cell("A3").Value = "Ngày xuất file: " + DateTime.Now.Date.ToString("dd/MM/yyyy");
                    Workbook.SaveAs(fileNamemaunew);
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                    string fileName = "Danh sách Định kỳ - " + DateTime.Now.Date.ToString("dd/MM/yyyy") + ".xlsx";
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