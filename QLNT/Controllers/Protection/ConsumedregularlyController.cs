using ClosedXML.Excel;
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
    public class ConsumedregularlyController : Controller
    {
        QLNhaThauEntities db_context = new QLNhaThauEntities();
        // GET: Consumedregularly
        public ActionResult Index(int? page, int? IDPhongBan, DateTime? begind, DateTime? endd)
        {
            List<PhongBan> pb1 = db_context.PhongBans.ToList();
            if (IDPhongBan == null) IDPhongBan = 0;
            ViewBag.PBList = new SelectList(pb1, "IDPhongBan", "TenPhongBan", IDPhongBan);


            DateTime Now = DateTime.Now;
            DateTime startDay = new DateTime(Now.Year, Now.Month, 1);
            DateTime endDay = startDay.AddMonths(1).AddDays(-1);

            var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).SingleOrDefault();
            var pbt = db_context.PhongBans.Where(x => x.IDPhongBan == nd.NhanVien.IDPhongBan).SingleOrDefault();

            var res = (from a in db_context.DinhBien_T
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
                           PhanXuongID = (int?)a.PhanXuongID??default,
                           TenPhanXuong = px.TenPhanXuong??default,
                           ToID = (int)a.ToID,
                           TenTo = to.TenTo,
                           NgayXuat = (DateTime?)a.NgayXuat??default,
                           NgayThucNhan = (DateTime?)a.NgayThucNhan??default,
                           TinhTrangID = (int?)a.TinhTrangID??default,
                           PheDuyetID = (int?)a.PheDuyetID??default
                       }).ToList();
            if (nd.IDQuyen == 1 || nd.IDQuyen == 8)
            {
                if(IDPhongBan==0)
                {
                    res = res.Where(x => x.PhongBanID == pbt.IDPhongBan && x.NgayXuat >= begind && x.NgayXuat <= endd).ToList();
                }   
                else
                {
                    res = res.Where(x => x.PhongBanID == IDPhongBan && x.NgayXuat >= begind && x.NgayXuat <= endd).ToList();
                }    
            }
            else
            {
                if (nd.BDAID == IDPhongBan)
                {
                    res = res.Where(x => x.PhongBanID == nd.BDAID && x.NgayXuat >= begind && x.NgayXuat <= endd).ToList();
                }
                else
                {
                    res = res.Where(x => x.PhongBanID == IDPhongBan && x.NgayXuat >= begind && x.NgayXuat <= endd).ToList();
                }
            }
            var check = res.Where(x => x.PheDuyetID != 0).Count();
            ViewBag.Check = check;
            if (page == null) page = 1;
            int pageSize = 20;
            int pageNumber = ((int)(page ?? 1));
            return View(res.ToList().ToPagedList(pageNumber, pageSize));



        }
        public ActionResult Delete(int id, DateTime? begind, DateTime? endd, int? IDPhongBan)
        {
            var ct = db_context.BHLD_T.Where(x => x.DB_T_ID == id).ToList();
            try
            {
                foreach (var delete in ct)
                {
                    db_context.BHLD_T_delete(delete.IDDBT_CT);
                }

                db_context.DinhBien_T_delete(id);
            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Xóa dữ liệu thất bại: Vui lòng xóa chi tiết trang bị BHLĐ');</script>";
            }
            return RedirectToAction("Index", "Consumedregularly", new { begind = begind, endd = endd, IDPhongBan = IDPhongBan });
        }
        public ActionResult Edit(int id)
        {
            var res = (from a in db_context.DinhBien_T.Where(x=>x.IDDB_T == id)
                       select new ConsumedregularlyValidation()
                       {
                           IDDB_T = a.IDDB_T,
                           PhongBanID = (int)a.PhongBanID,
                           PhanXuongID = (int?)a.PhanXuongID ?? default,
                           ToID = (int)a.ToID,
                           NgayXuat = (DateTime?)a.NgayXuat ?? default,
                           NgayThucNhan = (DateTime?)a.NgayThucNhan ?? default,
                           TinhTrangID = (int?)a.TinhTrangID ?? default,
                           PheDuyetID = (int?)a.PheDuyetID ?? default
                       }).ToList();
            ConsumedregularlyValidation DO = new ConsumedregularlyValidation();

            if (res.Count > 0)
            {
                foreach (var a in res)
                {
                    DO.IDDB_T = a.IDDB_T;
                    DO.PhongBanID = (int)a.PhongBanID;
                    DO.PhanXuongID = (int?)a.PhanXuongID ?? default;
                    DO.ToID = (int)a.ToID;
                    DO.NgayXuat = (DateTime?)a.NgayXuat ?? default;
                    DO.NgayThucNhan = (DateTime?)a.NgayThucNhan ?? default;
                    DO.TinhTrangID = (int?)a.TinhTrangID ?? default;
                    DO.PheDuyetID = (int?)a.PheDuyetID ?? default;
                }
                List<PhongBan> pb = db_context.PhongBans.ToList();
                ViewBag.PBList = new SelectList(pb, "IDPhongBan", "TenPhongBan");

                List<ToTheoDinhBien> to = db_context.ToTheoDinhBiens.ToList();
                ViewBag.TList = new SelectList(to, "IDT", "TenTo");

                List<PhanXuongTheoDinhBien> px = db_context.PhanXuongTheoDinhBiens.ToList();
                ViewBag.PXList = new SelectList(px, "IDPX", "TenPhanXuong");

                ViewBag.NXBHLD = DO.NgayXuat.ToString("yyyy-MM-dd");
            }
            else
            {
                return HttpNotFound();
            }
            return PartialView(DO);
        }
        [HttpPost]
        public ActionResult Edit(ConsumedregularlyValidation _DO)
        {
            try
            {

                db_context.DinhBien_T_update(_DO.IDDB_T,_DO.PhongBanID,_DO.PhanXuongID,_DO.ToID,_DO.NgayXuat);

                TempData["msgSuccess"] = "<script>alert('Cập nhập thành công');</script>";
            }
            catch (Exception e)
            {
                TempData["msgSuccess"] = "<script>alert('Cập nhập thất bại " + e.Message + " ');</script>";
            }

            return RedirectToAction("Index", "Consumedregularly");
        }

        public ActionResult Update()
        {
            List<PhongBan> pb = db_context.PhongBans.ToList();
            ViewBag.PBList = new SelectList(pb, "IDPhongBan", "TenPhongBan");
            return PartialView();
        }
        [HttpPost]
        public ActionResult Update(ConsumedregularlyValidation _DO, DateTime NgayXuat, int? PhongBanID, DateTime? Begind, DateTime? Endd)
        {
            int dtc = 0;
            try
            {
                var DK = db_context.DinhBien_T.Where(x => x.NgayXuat >= Begind && x.NgayXuat <= Endd && x.PhongBanID == PhongBanID).ToList();
                foreach (var item in DK)
                {
                    db_context.DinhBien_T_update(item.IDDB_T,item.PhongBanID,item.PhanXuongID, item.ToID, NgayXuat);
                    dtc++;
                }
                TempData["msgError"] = "<script>alert('Cập nhật thành công: " + dtc + " dòng');</script>";
            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Có lỗi khi cập nhật: " + e.Message + "');</script>";
            }

            return RedirectToAction("Index", "Consumedregularly", new { begind = NgayXuat, endd = NgayXuat, IDPhongBan = PhongBanID });
        }
        public ActionResult DeleteAll()
        {
            List<PhongBan> pb = db_context.PhongBans.ToList();
            ViewBag.PBList = new SelectList(pb, "IDPhongBan", "TenPhongBan");
            return PartialView();
        }
        [HttpPost]
        public ActionResult DeleteAll(ConsumedregularlyValidation _DO, DateTime NgayXuat, int? PhongBanID)
        {
            try
            {
                var Delete = db_context.DinhBien_T.Where(x => x.NgayXuat == NgayXuat && x.PhongBanID == PhongBanID).ToList();

                foreach (var delete in Delete)
                {
                    var Detai = db_context.BHLD_T.Where(x => x.DB_T_ID == delete.IDDB_T).ToList();
                    foreach(var detai in Detai)
                    {
                        db_context.BHLD_T_delete(detai.IDDBT_CT);
                    }
                    db_context.DinhBien_T_delete(delete.IDDB_T);
                }

              
                TempData["msgError"] = "<script>alert('Xóa thành công');</script>";
            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Có lỗi khi thêm mới: " + e.Message + "');</script>";
            }

            return RedirectToAction("Index", "Consumedregularly");
        }
        public ActionResult ImportExcel()
        {
            return PartialView();
        }
        [HttpPost]
        public ActionResult ImportExcel(ConsumedregularlyValidation _DO)
        {
            string filePath = string.Empty;
            DateTime Now = DateTime.Now;
            DateTime startDay = new DateTime(Now.Year, Now.Month, 1);
            DateTime endDay = startDay.AddMonths(1).AddDays(-1);
            int ID_PhongBan = 0;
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
    
                    try
                    {
                        for (int i = 2; i < dt.Rows.Count; i++)
                        {
                            string PhongBan = dt.Rows[i][0].ToString().Trim();
                            var CheckPB = db_context.PhongBans.Where(x => x.TenPhongBan == PhongBan).FirstOrDefault();
                            if (CheckPB == null)
                            {
                                TempData["msgSuccess"] = "<script>alert('Vui kiểm tra BP/NM tại dòng : " + i + " ');</script>";

                                return RedirectToAction("Index", "Consumedregularly");
                            }
                            ID_PhongBan = CheckPB.IDPhongBan;
                            string PhanXuong = dt.Rows[i][1].ToString();
                            var CheckPX = db_context.PhanXuongTheoDinhBiens.Where(x => x.TenPhanXuong == PhanXuong).FirstOrDefault();
                            if (CheckPX == null)
                            {
                                TempData["msgSuccess"] = "<script>alert('Vui kiểm tra Phân xưởng tại dòng : " + i + " ');</script>";

                                return RedirectToAction("Index", "Consumedregularly");
                            }


                            string To = dt.Rows[i][2].ToString();
                            var CheckT = db_context.ToTheoDinhBiens.Where(x => x.TenTo == To).FirstOrDefault();
                            if (CheckT == null)
                            {
                                TempData["msgSuccess"] = "<script>alert('Vui kiểm tra Tổ tại dòng : " + i + " ');</script>";

                                return RedirectToAction("Index", "Consumedregularly");
                            }

                            var check_th_t = db_context.DinhBien_T.Where(x => x.PhongBanID == CheckPB.IDPhongBan && x.PhanXuongID == CheckPX.IDPX && x.ToID == CheckT.IDT && x.NgayXuat >= startDay && x.NgayXuat <= endDay).FirstOrDefault();
                            if(check_th_t == null)
                            {
                                System.Data.Entity.Core.Objects.ObjectParameter returnIDDB_T = new System.Data.Entity.Core.Objects.ObjectParameter("IDDB_T", typeof(int));
                                db_context.DinhBien_T_insertDS(CheckPB.IDPhongBan, CheckPX.IDPX, CheckT.IDT, DateTime.Now, 0, 0, returnIDDB_T);
                                int IDDB_T = Convert.ToInt32(returnIDDB_T.Value);

                                string LoaiBH = dt.Rows[i][3].ToString().Trim();
                                var CheckLBHLĐ = db_context.TrangBiDKs.Where(x => x.TenTrangBi == LoaiBH).FirstOrDefault();
                                if (CheckLBHLĐ == null)
                                {
                                    TempData["msgSuccess"] = "<script>alert('Vui kiểm tra tên trang bị BHLĐ');</script>";

                                    return RedirectToAction("Index", "Consumedregularly");
                                }

                                string S_SL = dt.Rows[i][4].ToString().Trim();
                                string Size = dt.Rows[i][5].ToString().Trim();
                                string GhiChu = dt.Rows[i][6].ToString().Trim();

                                db_context.BHLD_T_insert(IDDB_T, CheckLBHLĐ.IDTBDK, Convert.ToInt32(S_SL), null, GhiChu);
                            }
                            else
                            {
                                string LoaiBH = dt.Rows[i][3].ToString().Trim();
                                var CheckLBHLĐ = db_context.TrangBiDKs.Where(x => x.TenTrangBi == LoaiBH).FirstOrDefault();
                                if (CheckLBHLĐ == null)
                                {
                                    TempData["msgSuccess"] = "<script>alert('Vui kiểm tra tên trang bị BHLĐ');</script>";

                                    return RedirectToAction("Index", "Consumedregularly");
                                }

                                string S_SL = dt.Rows[i][4].ToString().Trim();
                                string Size = dt.Rows[i][5].ToString().Trim();
                                string GhiChu = dt.Rows[i][6].ToString().Trim();

                                db_context.BHLD_T_insert(check_th_t.IDDB_T, CheckLBHLĐ.IDTBDK, Convert.ToInt32(S_SL), null, GhiChu);
                            }    


                        }
                        TempData["msgSuccess"] = "<script>alert('Import dữ liệu thành công');</script>";

                    }
                    catch (Exception ex)
                    {
                        TempData["msgSuccess"] = "<script>alert('Có lỗi khi import: " + ex + "');</script>";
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

            return RedirectToAction("Index", "Consumedregularly", new {IDPhongBan = ID_PhongBan,begind = startDay,endd = endDay });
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
                       join px in db_context.PhanXuongTheoDinhBiens on a.PhanXuongID equals px.IDPX into ulist3
                       from px in ulist3.DefaultIfEmpty()
                       where(a.PhongBanID == IDPhongBan && a.NgayXuat >= begind && a.NgayXuat <= endd)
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
            var PhongBanID = "";
            var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).SingleOrDefault();
            var pbt = db_context.PhongBans.Where(x => x.IDPhongBan == nd.NhanVien.IDPhongBan).SingleOrDefault();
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
            int IDCT = 0;
            try
            {
                string fileNamemau = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\DinhBienTo.xlsx";
                string fileNamemaunew = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\DinhBienTo_Temp.xlsx";
                XLWorkbook Workbook = new XLWorkbook(fileNamemau);
                IXLWorksheet Worksheet = Workbook.Worksheet("To");
                List<ConsumedregularlyValidation> Data = GetDemarcation(Convert.ToInt32(PhongBanID), startDate, endDate);
                List<ConsumedregularlyDetaiValidation> Detai = null;
                List<PeriodicequipmentValidation> Equipment = GetEquipment();

                List<int> al = new List<int>();
                int IDPB = Convert.ToInt32(PhongBanID);
                var CheckDBDK = db_context.DinhBien_T.Where(x => x.PhongBanID == IDPB && x.NgayXuat >= startDate && x.NgayXuat <= endDate).OrderBy(x => x.ToID).ToList();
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
                                Worksheet.Cell(row = 5, (icol + 5)).Value = item2.TenTrangBi;
                                Worksheet.Cell(row = 5, (icol + 5)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row = 5, (icol + 5)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                Worksheet.Cell(row = 5, (icol + 5)).Style.Alignment.WrapText = true;


                                //icol++;
                                Worksheet.Cell(row = 6, (icol + 5)).Value = "Số lượng";
                                Worksheet.Cell(row = 6, (icol + 5)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row = 6, (icol + 5)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                Worksheet.Cell(row = 6, (icol + 5)).Style.Alignment.WrapText = true;
                                //icol++;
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
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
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
                                    if (item1.TenBHLD != null && item1.SizeID != null || item1.TenBHLD != null && item1.SizeID != 0)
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
                                //icol1++;

                            }

                        }

                    }

                    Worksheet.Range("A7:Z" + (row)).Style.Font.SetFontName("Times New Roman");
                    Worksheet.Range("A7:Z" + (row)).Style.Font.SetFontSize(13);
                    Worksheet.Range("A7:Z" + (row)).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    Worksheet.Range("A7:Z" + (row)).Style.Border.InsideBorder = XLBorderStyleValues.Thin;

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

                return RedirectToAction("Index", "Consumedregularly");
            }
        }

        public ActionResult Update_TK()
        {
            List<PhongBan> pb = db_context.PhongBans.ToList();
            ViewBag.PBList = new SelectList(pb, "IDPhongBan", "TenPhongBan");
            return PartialView();
        }
        [HttpPost]
        public ActionResult Update_TK(ConsumedregularlyDetaiValidation _DO, DateTime NgayXuat, int? PhongBanID, int? IDLoai)
        {
            var update = db_context.DinhBien_T.Where(x => x.PhongBanID == PhongBanID && x.NgayXuat == NgayXuat).ToList();
            try
            {
                if (IDLoai == 1)
                {
                    foreach (var item in update)
                    {
                        db_context.DinhBien_T_saveALLds(item.IDDB_T, 2);
                    }
                }
                else if (IDLoai == 2)
                {
                    foreach (var item in update)
                    {
                        db_context.DinhBien_T_save(item.IDDB_T, 1, DateTime.Now);
                    }
                }
                else if (IDLoai == 3)
                {
                    foreach (var item in update)
                    {
                        db_context.DinhBien_T_saveALLds(item.IDDB_T, 2);
                        db_context.DinhBien_T_save(item.IDDB_T, 1, DateTime.Now);
                    }
                }

                TempData["msgSuccess"] = "<script>alert('Cập nhập thành công');</script>";
            }
            catch (Exception e)
            {
                TempData["msgSuccess"] = "<script>alert('Cập nhập thất bại " + e.Message + " ');</script>";
            }

            return RedirectToAction("Index", "Consumedregularly", new { begind = NgayXuat, endd = NgayXuat, IDPhongBan = PhongBanID });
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
        public ActionResult Delete_TB(ConsumedregularlyDetaiValidation _DO, DateTime NgayXuat, int? PhongBanID, int? BHLDID)
        {
            try
            {
                var Delete = db_context.DinhBien_T.Where(x => x.NgayXuat == NgayXuat && x.PhongBanID == PhongBanID).ToList();

                foreach (var delte in Delete)
                {
                    var Delete_Detail = db_context.BHLD_T.Where(x => x.DB_T_ID == delte.IDDB_T && x.BHLDID == BHLDID).ToList();
                    foreach (var item in Delete_Detail)
                    {
                        db_context.BHLD_T_delete(item.IDDBT_CT);
                    }
                    var Check_Detail = db_context.BHLD_T.Where(x => x.DB_T_ID == delte.IDDB_T).Count();
                    if (Check_Detail == 0)
                    {
                        db_context.DinhBien_T_delete(delte.IDDB_T);
                    }

                }
                TempData["msgError"] = "<script>alert('Xóa thành công');</script>";
            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Có lỗi khi thêm mới: " + e.Message + "');</script>";
            }

            return RedirectToAction("Index", "Consumedregularly", new { begind = NgayXuat, endd = NgayXuat, IDPhongBan = PhongBanID });
        }
    }
}