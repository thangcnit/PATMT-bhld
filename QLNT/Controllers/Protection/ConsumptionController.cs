using ClosedXML.Excel;
using DocumentFormat.OpenXml.ExtendedProperties;
using DocumentFormat.OpenXml.Office2010.Excel;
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
    public class ConsumptionController : Controller
    {
        QLNhaThauEntities db_context = new QLNhaThauEntities();
        // GET: Consumption
        public ActionResult Index(int? page, DateTime? begind, DateTime? endd, int? IDPhongBan, int? ID)
        {
            List<PhongBan> pb1 = db_context.PhongBans.ToList();
            if (IDPhongBan == null) IDPhongBan = 0;
            ViewBag.PBList = new SelectList(pb1, "IDPhongBan", "TenPhongBan", IDPhongBan);

            DateTime Now = DateTime.Now;
            DateTime startDay = new DateTime(Now.Year, Now.Month, 1);
            DateTime endDay = startDay.AddMonths(1).AddDays(-1);

            var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).SingleOrDefault();
            var pbt = db_context.PhongBans.Where(x => x.IDPhongBan == nd.NhanVien.IDPhongBan).SingleOrDefault();

            var res = (from a in db_context.DinhBienTHs
                       join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                       join ns in db_context.NhanViens on a.NhanSuID equals ns.ID
                       join vt in db_context.ViTriTheoDinhBiens on a.VTLVID equals vt.IDVT into ulist4
                       from vt in ulist4.DefaultIfEmpty()
                       join to in db_context.ToTheoDinhBiens on a.ToID equals to.IDT into ulist2
                       from to in ulist2.DefaultIfEmpty()
                       join tt in db_context.TinhTrangNBHLDs on a.TinhTrangID equals tt.IDNBHLD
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
                           PheDuyetID = (int)a.PheDuyetID,
                           NgayTN = (DateTime?)a.NgayTN ?? default,
                           ToID = (int?)a.ToID ?? default,
                           TenTo = to.TenTo ?? default
                       });
            if (nd.IDQuyen == 1 || nd.IDQuyen == 8)
            {
                if (IDPhongBan == 0 && begind == null && endd == null)
                {
                    res = res.Where(x => x.PhongBanID == pbt.IDPhongBan && x.NgayXuat >= startDay && x.NgayXuat <= endDay);
                }
                else
                {
                    res = res.Where(x => x.PhongBanID == IDPhongBan && x.NgayXuat >= begind && x.NgayXuat <= endd);
                }
            }
            else
            {
                if (IDPhongBan == 0 && begind == null && endd == null)
                {
                    res = res.Where(x => x.PhongBanID == pbt.IDPhongBan && x.NgayXuat >= startDay && x.NgayXuat <= endDay);
                }
                else
                {
                    if (nd.BDAID == IDPhongBan)
                    {
                        res = res.Where(x => x.PhongBanID == nd.BDAID && x.NgayXuat >= begind && x.NgayXuat <= endd);
                    }
                    else
                    {
                        res = res.Where(x => x.PhongBanID == IDPhongBan && x.NgayXuat >= begind && x.NgayXuat <= endd);
                    }

                }
            }
            var check = res.Where(x => x.PheDuyetID != 0).Count();
            ViewBag.Check = check;
            if (page == null) page = 1;
            int pageSize = 20;
            int pageNumber = ((int)(page ?? 1));
            return View(res.OrderBy(x => x.NhanSuID).ToList().ToPagedList(pageNumber, pageSize));
        }
        public ActionResult Delete(int id, DateTime? begind, DateTime? endd)
        {
            var idth = db_context.DinhBienTHs.Where(x => x.IDDBTH == id).FirstOrDefault();
            int IDPhongBan = Convert.ToInt32(idth.PhongBanID);
            var ct = db_context.BHLDTHs.Where(x => x.DBTHID == id).ToList();
            try
            {
                foreach (var delete in ct)
                {
                    db_context.BHLDTH_deleteAll(id);
                }
                db_context.DinhBienTH_delete(id);
            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Xóa dữ liệu thất bại: Vui lòng xóa chi tiết trang bị BHLĐ');</script>";
            }
            return RedirectToAction("Index", "Consumption", new { begind = begind, endd = endd, IDPhongBan = IDPhongBan });
        }

        public ActionResult Edit(int id, DateTime? begind, DateTime? endd)
        {
            var res = (from a in db_context.DinhBienTH_searchByID(id)
                       select new ConsumptionValidation()
                       {
                           IDDBTH = a.IDDBTH,
                           NhanSuID = (int)a.NhanSuID,
                           PhongBanID = (int)a.PhongBanID,
                           VTLVID = (int)a.VTLVID,
                           NgayXuat = (DateTime)a.NgayXuat,
                           TinhTrangID = (int)a.TinhTrangID,
                           ToID = (int)a.ToID,
                           Begind = (DateTime)begind,
                           Endd = (DateTime)endd
                       }).ToList();
            ConsumptionValidation DO = new ConsumptionValidation();

            if (res.Count > 0)
            {
                foreach (var a in res)
                {
                    DO.IDDBTH = a.IDDBTH;
                    DO.NhanSuID = (int)a.NhanSuID;
                    DO.DBTHID = (int)a.DBTHID;
                    DO.PhongBanID = (int)a.PhongBanID;
                    DO.VTLVID = (int)a.VTLVID;
                    DO.NgayXuat = (DateTime)a.NgayXuat;
                    DO.TinhTrangID = (int)a.TinhTrangID;
                    DO.ToID = (int)a.ToID;
                    DO.Begind = (DateTime)begind;
                    DO.Endd = (DateTime)endd;
                }

                List<PhongBan> pb = db_context.PhongBans.ToList();
                ViewBag.PhongBanID = new SelectList(pb, "IDPhongBan", "TenPhongBan", DO.PhongBanID);

                List<NhanVien> ns = db_context.NhanViens.Where(x => x.IDPhongBan == DO.PhongBanID).ToList();
                ViewBag.NhanSuID = new SelectList(ns, "ID", "HoTen", DO.NhanSuID);

                List<ViTriTheoDinhBien> vt = db_context.ViTriTheoDinhBiens.ToList();
                ViewBag.VTLVID = new SelectList(vt, "IDVT", "TenViTri", DO.VTLVID);

                List<ToTheoDinhBien> to = db_context.ToTheoDinhBiens.ToList();
                ViewBag.ToID = new SelectList(to, "IDT", "TenTo", DO.ToID);

                List<TinhTrangNBHLD> tt = db_context.TinhTrangNBHLDs.ToList();
                ViewBag.TinhTrangID = new SelectList(tt, "IDNBHLD", "TenTT", DO.TinhTrangID);

                ViewBag.NXBHLD = DO.NgayXuat.ToString("yyyy-MM-dd");

            }
            else
            {
                return HttpNotFound();
            }
            return PartialView(DO);
        }
        [HttpPost]
        public ActionResult Edit(ConsumptionValidation _DO)
        {
            var idth = db_context.DinhBienTHs.Where(x => x.IDDBTH == _DO.IDDBTH).FirstOrDefault();
            int IDPhongBan = Convert.ToInt32(idth.PhongBanID);
            try
            {

                db_context.DinhBienTH_update(_DO.IDDBTH, _DO.NhanSuID, _DO.PhongBanID, _DO.ToID, _DO.VTLVID, _DO.NgayXuat, _DO.TinhTrangID);

                TempData["msgSuccess"] = "<script>alert('Cập nhập thành công');</script>";
            }
            catch (Exception e)
            {

                TempData["msgSuccess"] = "<script>alert('Cập nhập thất bại " + e.Message + " ');</script>";
            }

            return RedirectToAction("Index", "Consumption", new { begind = _DO.Begind, endd = _DO.Endd, IDPhongBan = IDPhongBan });
        }

        public ActionResult ImportExcel()
        {
            return PartialView();
        }
        [HttpPost]
        public ActionResult ImportExcel(ConsumptionValidation _DO)
        {
            DateTime Now = _DO.NgayXuat;
            DateTime startDay = new DateTime(Now.Year, Now.Month, 1);
            DateTime endDay = startDay.AddMonths(1).AddDays(-1);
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
                    string MaNV = "";
                    string HoTen = "";
                    string ID = "";
                    string CheckMNV = "";
                    try
                    {
                        for (int i = 2; i < dt.Rows.Count; i++)
                        {
                            MaNV = dt.Rows[i][0].ToString();
                            if (MaNV != "")
                            {
                                HoTen = dt.Rows[i][1].ToString();

                                string PhongBan = dt.Rows[i][2].ToString();
                                var CheckPB = db_context.PhongBans.Where(x => x.TenPhongBan == PhongBan).FirstOrDefault();

                                string ToLV = dt.Rows[i][3].ToString();

                                var CheckTo = db_context.ToTheoDinhBiens.Where(x => x.TenTo.Contains(ToLV)).FirstOrDefault();
                                if (CheckTo == null)
                                {
                                    TempData["msgError"] = "<script>alert('Có lỗi khi import: Vui lòng kiểm tra tổ" + ToLV + "');</script>";
                                    return RedirectToAction("Index", "Demarcation");
                                }

                                string ViTri = dt.Rows[i][4].ToString();
                                var CheckVT = db_context.ViTriTheoDinhBiens.Where(x => x.TenViTri.Contains(ViTri)).FirstOrDefault();

                                if (CheckVT == null)
                                {
                                    TempData["msgError"] = "<script>alert('Có lỗi khi import: Vui lòng kiểm vị trí" + ViTri + "');</script>";
                                    return RedirectToAction("Index", "Demarcation");
                                }
                                var NhanSuID = db_context.NhanViens.Where(x => x.MaNV == MaNV).FirstOrDefault();
                                var CheckNV = db_context.DinhBienTHs.Where(x => x.NhanSuID == NhanSuID.ID && x.NgayXuat == Now).FirstOrDefault();
                                if (CheckNV == null)
                                {
                                    System.Data.Entity.Core.Objects.ObjectParameter returnIDDBTH = new System.Data.Entity.Core.Objects.ObjectParameter("IDDBTH", typeof(int));
                                    db_context.DinhBienTH_insertDS(NhanSuID.ID, CheckPB.IDPhongBan, CheckTo.IDT, CheckVT.IDVT, _DO.NgayXuat, 0, 0, null, returnIDDBTH);

                                    int IDDBTH = Convert.ToInt32(returnIDDBTH.Value);
                                    ID = returnIDDBTH.Value.ToString();

                                    string LoaiBHLD = dt.Rows[i][5].ToString();
                                    var CheckLBH = db_context.TrangBiDKs.Where(x => x.TenTrangBi == LoaiBHLD).FirstOrDefault();

                                    string SoLuong = dt.Rows[i][6].ToString();

                                    string GhiChu = dt.Rows[i][7].ToString();

                                    db_context.BHLDTH_insertDS(IDDBTH, CheckLBH.IDTBDK, Convert.ToInt32(SoLuong), GhiChu);

                                    CheckMNV = "";
                                }
                                else
                                {
                                    string LoaiBHLD = dt.Rows[i][5].ToString();
                                    var CheckLBH = db_context.TrangBiDKs.Where(x => x.TenTrangBi == LoaiBHLD).FirstOrDefault();

                                    string SoLuong = dt.Rows[i][6].ToString();

                                    string GhiChu = dt.Rows[i][7].ToString();

                                    db_context.BHLDTH_insertDS(CheckNV.IDDBTH, CheckLBH.IDTBDK, Convert.ToInt32(SoLuong), GhiChu);
                                }

                            }

                        }
                        TempData["msgSuccess"] = "<script>alert('Import dữ liệu thành công');</script>";
                    }
                    catch (Exception ex)
                    {
                        TempData["msgError"] = "<script>alert('Có lỗi khi import');</script>";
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

            return RedirectToAction("Index", "Consumption");
        }


        public ActionResult ExportExcel()
        {
            List<PhongBan> pb1 = db_context.PhongBans.ToList();
            ViewBag.PBList = new SelectList(pb1, "IDPhongBan", "TenPhongBan");
            return PartialView();
        }

        public ActionResult ExportExcelNew(int? IDPhongBan)
        {
            try
            {

                string fileNamemau = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\ThoiHanDK.xlsx";
                string fileNamemaunew = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\ThoiHanDK_Temp.xlsx";
                XLWorkbook Workbook = new XLWorkbook(fileNamemau);
                IXLWorksheet Worksheet = Workbook.Worksheet("DK");

                if (IDPhongBan == null || IDPhongBan == 0)
                {
                    TempData["msg"] = "<script>alert('Vui lòng chọn phòng ban');window.location.href = '/Everyday/'</script>";
                    return View(TempData);
                }

                var danhSachNhanVienIds = db_context.NhanViens.Where(x => x.IDPhongBan == IDPhongBan && x.ID == 33739).OrderBy(x => x.MaNV).Select(x => x.ID).ToList();


                var res = (from a in db_context.DinhBienTHs.Where(x => danhSachNhanVienIds.Contains((int)x.NhanSuID))
                           join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                           join ns in db_context.NhanViens on a.NhanSuID equals ns.ID
                           join vt in db_context.ViTriTheoDinhBiens on a.VTLVID equals vt.IDVT into ulist4
                           from vt in ulist4.DefaultIfEmpty()
                           join to in db_context.ToTheoDinhBiens on a.ToID equals to.IDT into ulist2
                           from to in ulist2.DefaultIfEmpty()
                           join tt in db_context.TinhTrangNBHLDs on a.TinhTrangID equals tt.IDNBHLD

                           select new Demarcation_WarehouseValidation()
                           {
                               IDDSTK = a.IDDBTH,
                               NhanSuID = (int)a.NhanSuID,
                               MaNV = ns.MaNV,
                               HoTen = ns.HoTen,
                               PhongBanID = (int)a.PhongBanID,
                               TenPhongBan = pb.TenPhongBan,
                               VTLVID = (int?)a.VTLVID ?? default,
                               TenVTLV = vt.TenViTri ?? default,
                               NgayXuat = a.NgayTN ?? (a.NgayXuat ?? DateTime.MinValue),
                               TinhTrangID = (int?)a.TinhTrangID ?? 1,
                               TinhTrangNĐ = (int?)a.TinhTrangID ?? 1,
                               TenTT = tt.TenTT,
                               ToID = (int?)a.ToID ?? default,
                               TenTo = to.TenTo ?? default,


                           }).ToList();

                List<PeriodicalperiodValidation> data = new List<PeriodicalperiodValidation>();

                foreach (var lsNhan in res)
                {
                    List<PeriodicalperiodValidation> danhSachNhanCT = (from a in db_context.BHLDTHs.Where(x => x.DBTHID == lsNhan.IDDSTK)
                                                                       join dk in db_context.TrangBiDKs on a.BHLDID equals dk.IDTBDK
                                                                       select new PeriodicalperiodValidation()
                                                                       {
                                                                           IDTHDK = (int?)a.DBTHID ?? 1,
                                                                           NhanSuID = (int)lsNhan.NhanSuID,
                                                                           MaNV = lsNhan.MaNV,
                                                                           HoTen = lsNhan.HoTen,
                                                                           NgayVaoLam = lsNhan.NgayXuat,
                                                                           PhongBanID = (int)lsNhan.PhongBanID,
                                                                           TenPhongBan = lsNhan.TenPhongBan,
                                                                           VTLVID = (int)lsNhan.VTLVID,
                                                                           TenVTLV = lsNhan.TenVTLV ?? default,
                                                                           ToID = (int?)lsNhan.ToID ?? default,
                                                                           TenTo = lsNhan.TenTT ?? "",
                                                                           PhanXuongID = 1,
                                                                           TenPhanXuong = "Không Size",
                                                                           PheDuyetID = a.Soluong ?? 0,
                                                                           DBDKID = 1,
                                                                           TenVTBHLD = dk.TenTrangBi,

                                                                       }).ToList();
                    data.AddRange(danhSachNhanCT);

                }
                if (data.Count > 0)
                {
                    int row = 6;
                    Worksheet.Cell(4, 10).Value = "Ngày Nhận";

                    Worksheet.Cell(4, 11).Value = "Tình Trạng";

                    Worksheet.Cell(4, 12).Value = "";

                    Worksheet.Cell(4, 13).Value = "";
                    Worksheet.Cell(4, 14).Value = "";


                    foreach (var item in data)
                    {
                        row++;
                        Worksheet.Cell(row, 1).Value = item.MaNV;
                        Worksheet.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        Worksheet.Cell(row, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, 1).Style.Alignment.WrapText = true;


                        Worksheet.Cell(row, 2).Value = item.HoTen;
                        Worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        Worksheet.Cell(row, 2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, 2).Style.Alignment.WrapText = true;

                        Worksheet.Cell(row, 3).Value = item.TenPhongBan;
                        Worksheet.Cell(row, 3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        Worksheet.Cell(row, 3).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, 3).Style.Alignment.WrapText = true;

                        Worksheet.Cell(row, 4).Value = "";
                        Worksheet.Cell(row, 4).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        Worksheet.Cell(row, 4).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, 4).Style.Alignment.WrapText = true;

                        Worksheet.Cell(row, 5).Value = "";
                        Worksheet.Cell(row, 5).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        Worksheet.Cell(row, 5).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, 5).Style.Alignment.WrapText = true;

                        Worksheet.Cell(row, 6).Value = item.TenVTLV;
                        Worksheet.Cell(row, 6).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        Worksheet.Cell(row, 6).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, 6).Style.Alignment.WrapText = true;

                        Worksheet.Cell(row, 7).Value = item.TenVTBHLD;
                        Worksheet.Cell(row, 7).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        Worksheet.Cell(row, 7).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, 7).Style.Alignment.WrapText = true;

                        Worksheet.Cell(row, 8).Value = item.PheDuyetID;
                        Worksheet.Cell(row, 8).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        Worksheet.Cell(row, 8).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, 8).Style.Alignment.WrapText = true;

                        Worksheet.Cell(row, 9).Value = item.TenPhanXuong;
                        Worksheet.Cell(row, 9).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        Worksheet.Cell(row, 9).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, 9).Style.Alignment.WrapText = true;

                        Worksheet.Cell(row, 10).Value = item.NgayVaoLam;
                        Worksheet.Cell(row, 10).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        Worksheet.Cell(row, 10).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, 10).Style.Alignment.WrapText = true;
                        Worksheet.Cell(row, 10).Style.DateFormat.Format = "dd/MM/yyyy";

                        Worksheet.Cell(row, 11).Value = item.TenTo;
                        Worksheet.Cell(row, 11).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        Worksheet.Cell(row, 11).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, 11).Style.Alignment.WrapText = true;

                    }
                    Worksheet.Range("A7:N" + (row)).Style.Font.SetFontName("Times New Roman");
                    Worksheet.Range("A7:N" + (row)).Style.Font.SetFontSize(13);
                    Worksheet.Range("A7:N" + (row)).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    Worksheet.Range("A7:N" + (row)).Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                    Worksheet.Cell("A3").Value = "Ngày xuất file: " + DateTime.Now.Date.ToString("dd/MM/yyyy");
                    Workbook.SaveAs(fileNamemaunew);
                    var IDPB = db_context.PhongBans.Where(x => x.IDPhongBan == IDPhongBan).FirstOrDefault();
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                    //string fileName = IDPB.TenPhongBan + ".xlsx";
                    string fileName = "BP/NM" + ".xlsx";
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);

                }
                else
                {

                    Worksheet.Cell("A1").Value = "Ngày xuất file: " + DateTime.Now.Date.ToString("dd/MM/yyyy");
                    Workbook.SaveAs(fileNamemaunew);
                    var IDPB = db_context.PhongBans.Where(x => x.IDPhongBan == IDPhongBan).FirstOrDefault();
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                    string fileName = "BP/NM" + ".xlsx";
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
                }
            }
            catch (Exception ex)
            {
                TempData["msg"] = "<script>alert('" + ex + "');window.location.href = '/Everyday/'</script>";
                return View(TempData);
            }
        }



        private bool SL(string Soluong)
        {
            if (Soluong != "")
                return true;
            else
                return false;
        }
        public void DownExcelFile(object sender, EventArgs e)
        {

            string filePath = Server.MapPath("~/Form files/Biểu mẫu bảo hộ lao động Tiêu hao.xlsx");
            FileInfo file = new FileInfo(filePath);
            if (file.Exists)
            {
                // Clear Rsponse reference  
                Response.Clear();
                // Add header by specifying file name  
                Response.AddHeader("Content-Disposition", "attachment; filename=" + file.Name);
                // Add header for content length  
                Response.AddHeader("Content-Length", file.Length.ToString());
                // Specify content type  
                Response.ContentType = "text/plain";
                // Clearing flush  
                Response.Flush();
                // Transimiting file  
                Response.TransmitFile(file.FullName);
                Response.End();
            }
        }
        private List<ConsumptionValidation> GetConsumption(int? IDPhongBan, DateTime? begind, DateTime? endd)
        {
            List<PhongBan> pb1 = db_context.PhongBans.ToList();
            if (IDPhongBan == null) IDPhongBan = 0;
            ViewBag.PBList = new SelectList(pb1, "IDPhongBan", "TenPhongBan", IDPhongBan);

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
                       join dk in db_context.TrangBiDKs on a.BHLDID equals dk.IDTBDK
                       select new ConsumabledetailsValidation()
                       {
                           IDBHLDTH = a.IDBHLDTH,
                           DBTHID = (int)a.DBTHID,
                           BHLDID = (int)a.BHLDID,
                           TenBHLD = dk.TenTrangBi,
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
        public ActionResult ExportToExcel(int? IDPhongBan, DateTime? begind, DateTime? endd, int? IDUpload)
        {
            try
            {
                var PhongBanID = "";
                DateTime now = DateTime.Now;
                var startDate = new DateTime(now.Year, now.Month, 1);
                var endDate = startDate.AddMonths(1).AddDays(-1);
                if (IDUpload != null)
                {
                    var dateTime = db_context.Uploads.Where(x => x.IDUpload == IDUpload).FirstOrDefault();
                    startDate = (DateTime)dateTime.NgayTK;
                    endDate = (DateTime)dateTime.NgayTK;
                    PhongBanID = dateTime.PhongBanID.ToString();
                }
                else
                {
                    PhongBanID = IDPhongBan.ToString();
                    startDate = (DateTime)begind;
                    endDate = (DateTime)endd;
                }

                string fileNamemau = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\TieuHao.xlsx";
                string fileNamemaunew = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\TieuHao_Temp.xlsx";
                XLWorkbook Workbook = new XLWorkbook(fileNamemau);
                IXLWorksheet Worksheet = Workbook.Worksheet("TH");
                List<ConsumptionValidation> Data = GetConsumption(Convert.ToInt32(PhongBanID), startDate, endDate);
                List<ConsumabledetailsValidation> Detai = null;
                List<PeriodicequipmentValidation> Equipment = GetEquipment();

                int ID_PhongBan = Convert.ToInt32(PhongBanID);
                List<int> al = new List<int>();
                var CheckDBDK = db_context.DinhBienTHs.Where(x => x.PhongBanID == ID_PhongBan && x.NgayXuat >= startDate && x.NgayXuat <= endDate).OrderBy(x => x.NhanSuID).ToList();
                foreach (var dbdk in CheckDBDK)
                {
                    var TB = db_context.BHLDTHs.Where(x => x.DBTHID == dbdk.IDDBTH).ToList();

                    foreach (var tb in TB)
                    {
                        var CheckTB = db_context.BHLDTHs.Where(x => x.BHLDID == tb.BHLDID && x.DBTHID == tb.DBTHID).SingleOrDefault();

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

                        Detai = GetDetai(item.IDDBTH);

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

                    Worksheet.Range("A7:Z" + (row)).Style.Font.SetFontName("Times New Roman");
                    Worksheet.Range("A7:Z" + (row)).Style.Font.SetFontSize(13);
                    Worksheet.Range("A7:Z" + (row)).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    Worksheet.Range("A7:Z" + (row)).Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                    var ID_PB = db_context.PhongBans.Where(x => x.IDPhongBan == IDPhongBan).FirstOrDefault();
                    Worksheet.Cell("A3").Value = "Bộ phận: " + ID_PB.TenPhongBan;
                    Workbook.SaveAs(fileNamemaunew);
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                    string fileName = "Danh sách Tiêu hao - " + DateTime.Now.Date.ToString("dd/MM/yyyy") + ".xlsx";
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
                }
                else
                {

                    var ID_PB = db_context.PhongBans.Where(x => x.IDPhongBan == IDPhongBan).FirstOrDefault();
                    Worksheet.Cell("A3").Value = "Bộ phận: " + ID_PB.TenPhongBan;
                    Workbook.SaveAs(fileNamemaunew);
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                    string fileName = "Danh sách Tiêu hao - " + DateTime.Now.Date.ToString("dd/MM/yyyy") + ".xlsx";
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
                }
            }
            catch (Exception ex)
            {
                TempData["msg"] = "<script>alert('" + ex + "');window.location.href = '/Everyday/'</script>";
                return View(TempData);
            }
        }

        public ActionResult UpDay()
        {
            List<PhongBan> pb = db_context.PhongBans.ToList();
            ViewBag.PBList = new SelectList(pb, "IDPhongBan", "TenPhongBan");
            return PartialView();
        }
        [HttpPost]
        public ActionResult UpDay(ConsumptionValidation _DO, DateTime? Begind, DateTime? Endd, int? PhongBanID, DateTime? NgayCapNhat)
        {
            try
            {
                DateTime Now = DateTime.Now;
                DateTime startDay = new DateTime(Now.Year, Now.Month, 1);
                DateTime endDay = startDay.AddMonths(1).AddDays(-1);
                if (startDay >= NgayCapNhat || endDay >= NgayCapNhat)
                {
                    TempData["msgError"] = "<script>alert('Vui lòng kiểm tra là khoảng thời gian cập nhật');</script>";
                    return RedirectToAction("Index", "Consumption", new { begind = Begind, endd = Endd, IDPhongBan = PhongBanID });
                }

                var Up = db_context.DinhBienTHs.Where(x => x.NgayXuat >= Begind && x.NgayXuat <= Endd && x.PhongBanID == PhongBanID).ToList();

                foreach (var t in Up)
                {
                    db_context.DinhBienTH_update(t.IDDBTH, t.NhanSuID, t.PhongBanID, t.ToID, t.VTLVID, NgayCapNhat, t.TinhTrangID);
                }

                TempData["msgError"] = "<script>alert('Cập nhật thành công');</script>";
            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Có lỗi khi thêm mới: " + e.Message + "');</script>";
            }

            return RedirectToAction("Index", "Consumption", new { begind = Begind, endd = Endd, IDPhongBan = PhongBanID });
        }


        public ActionResult DeleteAll()
        {
            List<PhongBan> pb = db_context.PhongBans.ToList();
            ViewBag.PBList = new SelectList(pb, "IDPhongBan", "TenPhongBan");
            return PartialView();
        }
        [HttpPost]
        public ActionResult DeleteAll(ConsumptionValidation _DO, DateTime NgayXuat, int? PhongBanID, int? IDDelete)
        {
            try
            {
                var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).SingleOrDefault();
                var pbt = db_context.PhongBans.Where(x => x.IDPhongBan == nd.NhanVien.IDPhongBan).SingleOrDefault();
                if (nd.IDQuyen == 1 && nd.IDQuyen == 8)
                {
                    if (pbt.IDPhongBan != PhongBanID || nd.BDAID != PhongBanID)
                    {
                        TempData["msgError"] = "<script>alert('Không đúng BP/NM kiêm nhiệm');</script>";
                        return RedirectToAction("Index", "Consumption");
                    }
                }
                if (IDDelete == 1)
                {
                    var Delete = db_context.DinhBienTHs.Where(x => x.NgayXuat == NgayXuat && x.PhongBanID == PhongBanID).ToList();

                    foreach (var delte in Delete)
                    {
                        var Delete_Detail = db_context.BHLDTHs.Where(x => x.DBTHID == delte.IDDBTH).ToList();
                        foreach (var item in Delete_Detail)
                        {
                            if (item.GhiChu == null || item.GhiChu == "")
                            {
                                db_context.BHLDTH_delete(item.IDBHLDTH);
                            }
                        }
                        var Delete_Check = db_context.BHLDTHs.Where(x => x.DBTHID == delte.IDDBTH && x.GhiChu != null || x.DBTHID == delte.IDDBTH && x.GhiChu != "").Count();
                        if (Delete_Check <= 0)
                        {
                            db_context.DinhBienTH_delete(delte.IDDBTH);
                        }

                    }
                    TempData["msgError"] = "<script>alert('Xóa thành công');</script>";
                }
                else if (IDDelete == 2)
                {
                    var Delete = db_context.DinhBienTHs.Where(x => x.NgayXuat == NgayXuat && x.PhongBanID == PhongBanID).ToList();

                    int check_ = 0;
                    foreach (var item in Delete)
                    {
                        var Detail = db_context.BHLDTHs.Where(x => x.DBTHID == item.IDDBTH).OrderByDescending(x => x.BHLDID).ToList();
                        foreach (var item1 in Detail)
                        {

                            if (item1.BHLDID == check_)
                            {

                                db_context.BHLDTH_delete(item1.IDBHLDTH);
                            }
                            check_ = (int)item1.BHLDID;
                        }
                        check_ = 0;
                    }
                    TempData["msgError"] = "<script>alert('Xóa thành công');</script>";
                }
                else if (IDDelete == 3)
                {
                    var Delete = db_context.DinhBienTHs.Where(x => x.NgayXuat == NgayXuat && x.PhongBanID == PhongBanID).ToList();

                    foreach (var delte in Delete)
                    {
                        var Delete_Detail = db_context.BHLDTHs.Where(x => x.DBTHID == delte.IDDBTH).ToList();
                        foreach (var item in Delete_Detail)
                        {
                            db_context.BHLDTH_delete(item.IDBHLDTH);
                        }

                        db_context.DinhBienTH_delete(delte.IDDBTH);
                    }
                    TempData["msgError"] = "<script>alert('Xóa thành công');</script>";
                }
            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Có lỗi khi thêm mới: " + e.Message + "');</script>";
            }

            return RedirectToAction("Index", "Consumption", new { begind = NgayXuat, endd = NgayXuat, IDPhongBan = PhongBanID });
        }

        public ActionResult Save(List<ConsumptionValidation> data)
        {
            try
            {
                foreach (var i in data)
                {
                    db_context.DinhBienTH_Saveds(i.IDDBTH, i.PheDuyetID);

                    TempData["msgSuccess"] = "<script>alert('Cập nhật thành công');</script>";
                }
            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Có lỗi khi thêm mới hợp đồng');</script>";
            }
            return RedirectToAction("Index", "Consumption");
        }
        public ActionResult UpdateBulk(string data)
        {
            List<PhongBan> pb = db_context.PhongBans.ToList();
            ViewBag.PBList = new SelectList(pb, "IDPhongBan", "TenPhongBan");
            return PartialView();
        }
        [HttpPost]
        public ActionResult UpdateBulk(ConsumptionValidation _DO, DateTime NgayXuat, int TinhTrangID)
        {
            var DK = db_context.DinhBienTHs.Where(x => x.NgayXuat == NgayXuat && x.PhongBanID == _DO.PhongBanID && x.NgayXuat == _DO.NgayXuat).ToList();
            try
            {
                foreach (var i in DK)
                {
                    if (TinhTrangID == 1)
                    {
                        db_context.DinhBienTH_saveAllds(i.IDDBTH, 2);
                    }
                    else if (TinhTrangID == 2)
                    {
                        db_context.DinhBienTH_save(i.IDDBTH, 1, _DO.NgayTN);
                    }
                    else if (TinhTrangID == 3)
                    {
                        db_context.DinhBienTH_saveAllds(i.IDDBTH, 2);

                        db_context.DinhBienTH_save(i.IDDBTH, 1, _DO.NgayTN);
                    }


                }

                TempData["msgSuccess"] = "<script>alert('Cập nhật thành công');</script>";
            }
            catch
            {
                TempData["msgError"] = "<script>alert('Có lỗi khi cập nhật');</script>";
            }
            return RedirectToAction("Index", "Consumption");
        }

        public ActionResult Delete_TB()
        {
            List<TrangBiDK> dk = db_context.TrangBiDKs.ToList();
            ViewBag.BHLDList = new SelectList(dk, "IDTBDK", "TenTrangBi");

            List<PhongBan> pb = db_context.PhongBans.ToList();
            ViewBag.PBList = new SelectList(pb, "IDPhongBan", "TenPhongBan");
            return PartialView();
        }
        [HttpPost]
        public ActionResult Delete_TB(ConsumptionValidation _DO, DateTime NgayXuat, int? PhongBanID, int? DBTHID)
        {
            try
            {
                var Delete = db_context.DinhBienTHs.Where(x => x.NgayXuat == NgayXuat && x.PhongBanID == PhongBanID).ToList();
                foreach (var delte in Delete)
                {
                    var Delete_Detail = db_context.BHLDTHs.Where(x => x.DBTHID == delte.IDDBTH && x.BHLDID == DBTHID).ToList();
                    foreach (var item in Delete_Detail)
                    {
                        db_context.BHLDTH_delete(item.IDBHLDTH);
                    }
                    var Check_Detail = db_context.BHLDTHs.Where(x => x.DBTHID == delte.IDDBTH).Count();
                    if (Check_Detail == 0)
                    {
                        db_context.DinhBienTH_delete(delte.IDDBTH);
                    }

                }
                TempData["msgError"] = "<script>alert('Xóa thành công');</script>";
            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Có lỗi khi thêm mới: " + e.Message + "');</script>";
            }

            return RedirectToAction("Index", "Consumption", new { begind = NgayXuat, endd = NgayXuat, IDPhongBan = PhongBanID });
        }

        public ActionResult History(int? page, string search)
        {
            var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).SingleOrDefault();
            var pbt = db_context.PhongBans.Where(x => x.IDPhongBan == nd.NhanVien.IDPhongBan).SingleOrDefault();

            var res = (from a in db_context.DinhBienTHs
                       join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                       join ns in db_context.NhanViens on a.NhanSuID equals ns.ID
                       join vt in db_context.ViTriTheoDinhBiens on a.VTLVID equals vt.IDVT into ulist4
                       from vt in ulist4.DefaultIfEmpty()
                       join to in db_context.ToTheoDinhBiens on a.ToID equals to.IDT into ulist2
                       from to in ulist2.DefaultIfEmpty()
                       join tt in db_context.TinhTrangNBHLDs on a.TinhTrangID equals tt.IDNBHLD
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
                           PheDuyetID = (int)a.PheDuyetID,
                           NgayTN = (DateTime?)a.NgayTN ?? default,
                           ToID = (int?)a.ToID ?? default,
                           TenTo = to.TenTo ?? default
                       }).ToList();

            if (search != null)
            {
                res = res.Where(x => x.MaNV.Contains(search) || x.HoTen.Contains(search)).ToList();
            }
            else
            {
                res = res.Where(x => x.NhanSuID == null).ToList();
            }

            var check = res.Where(x => x.PheDuyetID != 0).Count();
            ViewBag.Check = check;
            if (page == null) page = 1;
            int pageSize = 20;
            int pageNumber = ((int)(page ?? 1));
            return View(res.OrderBy(x => x.NhanSuID).ToList().ToPagedList(pageNumber, pageSize));
        }

        public ActionResult Up_Timeout()
        {
            return PartialView();
        }
        [HttpPost]
        public ActionResult Up_Timeout(PeriodicalperiodValidation _DO, DateTime? Begind, DateTime? Endd, int? LoạiCN)
        {
            try
            {
                var Th = db_context.DinhBienTHs.Where(x => x.NgayXuat >= Begind && x.NgayXuat <= Endd && x.TinhTrangID == 1).ToList();
                foreach (var item in Th)
                {
                    var th = db_context.ThoiHanBHLDDKs.Where(x => x.NhanSuID == item.NhanSuID).FirstOrDefault();
                    var Dk_ct = db_context.BHLDTHs.Where(x => x.DBTHID == item.IDDBTH && x.GhiChu == null || x.DBTHID == item.IDDBTH && x.GhiChu == "").ToList();
                    if (Dk_ct.Count() > 0)
                    {
                        foreach (var item1 in Dk_ct)
                        {
                            if (th != null)
                            {
                                var Th_ct = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == th.IDTHDK && x.BHLDID == item1.BHLDID).FirstOrDefault();
                                if (Th_ct != null)
                                {
                                    DateTime THN = (DateTime)item.NgayXuat;

                                    DateTime THNTT = THN.AddMonths((int)Th_ct.ThoiHan);

                                    db_context.ThoiHanBHLDDKCT_updateTHNTT(Th_ct.IDTHDDKCT, THN, THNTT);
                                }

                            }

                        }
                    }

                }

                TempData["msgError"] = "<script>alert('Cập nhật thành công');</script>";
            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Có lỗi khi thêm mới: " + e.Message + "');</script>";
            }

            return RedirectToAction("History", "Consumption");
        }
    }
}