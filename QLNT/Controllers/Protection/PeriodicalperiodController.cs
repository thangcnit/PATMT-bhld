using ClosedXML.Excel;
using DocumentFormat.OpenXml.Office2010.Excel;
using ExcelDataReader;
using Org.BouncyCastle.Crypto;
using PagedList;
using QLNT.Models;
using QLNT.Models.Protection;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QLNT.Controllers
{
    public class PeriodicalperiodController : Controller
    {
        QLNhaThauEntities db_context = new QLNhaThauEntities();
        // GET: Periodicalperiod

        public ActionResult Index(int? page, int? IDPhongBan, DateTime? begind, DateTime? endd, int? IDLCP, int? IDTo, int? IDViTri)
        {

            List<PhongBan> pb1 = db_context.PhongBans.ToList();
            if (IDPhongBan == null) IDPhongBan = 0;
            ViewBag.PBList = new SelectList(pb1, "IDPhongBan", "TenPhongBan", IDPhongBan);

            List<ToTheoDinhBien> to1 = db_context.ToTheoDinhBiens.ToList();
            if (IDTo == null) IDTo = 0;
            ViewBag.TList = new SelectList(to1, "IDT", "TenTo", IDTo);

            List<ViTriTheoDinhBien> vt1 = db_context.ViTriTheoDinhBiens.ToList();
            if (IDViTri == null) IDViTri = 0;
            ViewBag.VTList = new SelectList(vt1, "IDVT", "TenViTri", IDViTri);

            List<LoaiCapPhat> l = db_context.LoaiCapPhats.ToList();
            if (IDLCP == null) IDLCP = 0;
            ViewBag.LList = new SelectList(l, "IDLCP", "TenLoai", IDLCP);

            DateTime Now = DateTime.Now;
            DateTime startDay = new DateTime(Now.Year, Now.Month, 1);
            DateTime endDay = startDay.AddMonths(1).AddDays(-1);

            var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).SingleOrDefault();
            var pbt = db_context.PhongBans.Where(x => x.IDPhongBan == nd.NhanVien.IDPhongBan).SingleOrDefault();

            DateTime Shear = DateTime.Parse("1/1/0001");

            var res = (from a in db_context.ThoiHanBHLDDKs.Where(x => x.NhanVien.IDTinhTrangLV == 1 && x.PheDuyetID == 1)
                       join ct in db_context.ThoiHanBHLDDKCTs on a.IDTHDK equals ct.THDKID into ulist1
                       from ct in ulist1.DefaultIfEmpty()
                       join dk in db_context.TrangBiDKs on ct.BHLDID equals dk.IDTBDK
                       join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                       join ns in db_context.NhanViens on a.NhanSuID equals ns.ID
                       join vt in db_context.ViTriTheoDinhBiens on a.VTLVID equals vt.IDVT into ulist4
                       from vt in ulist4.DefaultIfEmpty()
                       join to in db_context.ToTheoDinhBiens on a.ToID equals to.IDT into ulist2
                       from to in ulist2.DefaultIfEmpty()
                       join px in db_context.PhanXuongTheoDinhBiens on a.PhanXuongID equals px.IDPX into ulist3
                       from px in ulist3.DefaultIfEmpty()
                       where (begind == Shear ? (ct.NgayNV == null && ct.ThoiHanNTT == null && a.PhongBanID == IDPhongBan && ct.IDSD == 1) :
                                                (ct.ThoiHanNTT >= begind && ct.ThoiHanNTT <= endd && ct.IDSD == 1))
                       select new PeriodicalperiodValidation()
                       {
                           IDTHDK = a.IDTHDK,
                           NhanSuID = (int)a.NhanSuID,
                           MaNV = ns.MaNV,
                           HoTen = ns.HoTen,
                           NgayVaoLam = (DateTime?)a.NgayNhanViec ?? default,
                           PhongBanID = (int)a.PhongBanID,
                           TenPhongBan = pb.TenPhongBan,
                           VTLVID = (int)a.VTLVID,
                           TenVTLV = vt.TenViTri ?? default,
                           ToID = (int?)a.ToID ?? default,
                           TenTo = to.TenTo ?? default,
                           PhanXuongID = (int?)a.PhanXuongID ?? default,
                           TenPhanXuong = px.TenPhanXuong ?? default,
                           PheDuyetID = (int?)a.PheDuyetID ?? default,
                           DBDKID = (int?)a.DBDKID ?? default,
                           THNTT = (DateTime?)ct.ThoiHanNTT ?? default,
                           NgayNV = (DateTime?)ct.NgayNV ?? default,
                           LoạiTB = (int?)dk.TBID ?? default,
                           IDSD = (int?)ct.IDSD ?? default

                       }).ToList();
            if (nd.IDQuyen == 1 || nd.IDQuyen == 8)
            {
                if (IDTo == 0 && IDViTri == 0)
                {
                    res = res.Where(x => x.PhongBanID == IDPhongBan && x.THNTT >= begind && x.THNTT <= endd && x.LoạiTB == IDLCP).ToList();
                }
                if (IDTo != 0 && IDViTri == 0)
                {
                    res = res.Where(x => x.PhongBanID == IDPhongBan && x.THNTT >= begind && x.THNTT <= endd && x.LoạiTB == IDLCP && x.ToID == IDTo).ToList();
                }
                if (IDTo != 0 && IDViTri != 0)
                {
                    res = res.Where(x => x.PhongBanID == IDPhongBan && x.THNTT >= begind && x.THNTT <= endd && x.LoạiTB == IDLCP && x.ToID == IDTo && x.VTLVID == IDViTri).ToList();
                }
            }
            else
            {
                if (nd.BDAID == IDPhongBan)
                {
                    if (IDTo == 0 && IDViTri == 0)
                    {
                        res = res.Where(x => x.PhongBanID == nd.BDAID && x.THNTT >= begind && x.THNTT <= endd && x.LoạiTB == IDLCP).ToList();
                    }
                    if (IDTo != 0 && IDViTri == 0)
                    {
                        res = res.Where(x => x.PhongBanID == nd.BDAID && x.THNTT >= begind && x.THNTT <= endd && x.LoạiTB == IDLCP && x.ToID == IDTo).ToList();
                    }
                    if (IDTo != 0 && IDViTri != 0)
                    {
                        res = res.Where(x => x.PhongBanID == nd.BDAID && x.THNTT >= begind && x.THNTT <= endd && x.LoạiTB == IDLCP && x.ToID == IDTo && x.VTLVID == IDViTri).ToList();
                    }

                }
                else
                {
                    if (IDTo == 0 && IDViTri == 0)
                    {
                        res = res.Where(x => x.PhongBanID == pbt.IDPhongBan && x.THNTT >= begind && x.THNTT <= endd && x.LoạiTB == IDLCP && x.IDSD == 1).ToList();
                    }
                    if (IDTo != 0 && IDViTri == 0)
                    {
                        res = res.Where(x => x.PhongBanID == pbt.IDPhongBan && x.THNTT >= begind && x.THNTT <= endd && x.LoạiTB == IDLCP && x.ToID == IDTo).ToList();
                    }
                    if (IDTo != 0 && IDViTri != 0)
                    {
                        res = res.Where(x => x.PhongBanID == pbt.IDPhongBan && x.THNTT >= begind && x.THNTT <= endd && x.LoạiTB == IDLCP && x.ToID == IDTo && x.VTLVID == IDViTri).ToList();
                    }

                }
            }

            if (page == null) page = 1;
            int pageSize = 10000;
            int pageNumber = ((int)(page ?? 1));
            return View(res.OrderBy(x => x.NhanSuID).Distinct().ToList().ToPagedList(pageNumber, pageSize));

        }

        // get phòng ban vị trí làm việc theo nhân viên
        public JsonResult GetNhanvien(string search)
        {
            var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).SingleOrDefault();

            var pbt = db_context.PhongBans.Where(x => x.IDPhongBan == nd.NhanVien.IDPhongBan).SingleOrDefault();

            var result = (from a in db_context.NhanVien_search_THDK(search).Where(x => x.IDPhongBan == pbt.IDPhongBan)
                          select new PeriodicalperiodValidation
                          {
                              NhanSuID = a.ID,
                              MaNV = a.MaNV,
                              HoTen = a.HoTen,
                              PhongBanID = (int)a.IDPhongBan
                          }).ToList();
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult Create()
        {
            List<PhongBan> pb = db_context.PhongBans.ToList();
            ViewBag.PBList = new SelectList(pb, "IDPhongBan", "TenPhongBan");

            List<NhanVien> ns = db_context.NhanViens.ToList();
            ViewBag.NSList = new SelectList(ns, "ID", "HoTen");

            List<ViTriLamViec> vt = db_context.ViTriLamViecs.ToList();
            ViewBag.VTList = new SelectList(vt, "IDViTri", "TenViTri");

            List<ToLamViec> to = db_context.ToLamViecs.ToList();
            ViewBag.TLVList = new SelectList(to, "IDTo", "TenTo");

            return PartialView();
        }
        [HttpPost]
        public ActionResult Create(PeriodicalperiodValidation _DO)
        {
            try
            {
                var nv = db_context.NhanViens.Where(x => x.MaNV == _DO.MaNV).SingleOrDefault();
                var idnv = db_context.NhanViens.Where(x => x.ID == nv.ID).SingleOrDefault();
                if (nv != null)
                {
                    var vt = db_context.ViTriLamViecs.Where(x => x.IDViTri == nv.IDViTri).SingleOrDefault();
                    if (vt != null)
                    {
                        var pb = db_context.PhongBans.Where(x => x.IDPhongBan == nv.IDPhongBan).SingleOrDefault();
                        if (pb != null)
                        {

                            //db_context.ThoiHanBHLDDK_insert(idnv.ID, _DO.NgayVaoLam, pb.IDPhongBan, _DO.ToID, vt.IDViTri, 0);
                            TempData["msgSuccess"] = "<script>alert('Thêm mới thành công');</script>";

                        }
                    }
                }

            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Có lỗi khi thêm mới: " + e.Message + "');</script>";
            }

            return RedirectToAction("Index", "Periodicalperiod");
        }
        public ActionResult Delete(int id)
        {
            var ct = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == id).ToList();
            try
            {

                foreach (var delete in ct)
                {
                    db_context.ThoiHanBHLDDKCT_delete(delete.IDTHDDKCT);

                }
                db_context.ThoiHanBHLDDK_delete(id);
            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Xóa dữ liệu thất bại: Vui lòng xóa chi tiết trang bị BHLĐ');</script>";
            }
            return RedirectToAction("Index", "Periodicalperiod");
        }

        public ActionResult Edit(int id)
        {
            var res = (from a in db_context.ThoiHanBHLDDK_searchByID(id)
                       select new PeriodicalperiodValidation
                       {
                           IDTHDK = a.IDTHDK,
                           NhanSuID = (int)a.NhanSuID,
                           NgayVaoLam = (DateTime)a.NgayNhanViec,
                           PhongBanID = (int)a.PhongBanID,
                           ToID = (int)a.ToID,
                           VTLVID = (int)a.VTLVID,
                           PheDuyetID = (int)a.PheDuyetID
                       }).ToList();
            PeriodicalperiodValidation DO = new PeriodicalperiodValidation();

            if (res.Count > 0)
            {
                foreach (var a in res)
                {
                    DO.IDTHDK = a.IDTHDK;
                    DO.NhanSuID = (int)a.NhanSuID;
                    DO.NgayVaoLam = (DateTime)a.NgayVaoLam;
                    DO.PhongBanID = (int)a.PhongBanID;
                    DO.ToID = (int)a.ToID;
                    DO.VTLVID = (int)a.VTLVID;
                    DO.PheDuyetID = (int)a.PheDuyetID;
                }

                List<PhongBan> pb = db_context.PhongBans.ToList();
                ViewBag.PhongBanID = new SelectList(pb, "IDPhongBan", "TenPhongBan", DO.PhongBanID);

                List<NhanVien> ns = db_context.NhanViens.Where(x => x.IDPhongBan == DO.PhongBanID).ToList();
                ViewBag.NhanSuID = new SelectList(ns, "ID", "HoTen", DO.NhanSuID);

                List<ViTriLamViec> vt = db_context.ViTriLamViecs.ToList();
                ViewBag.VTLVID = new SelectList(vt, "IDViTri", "TenViTri", DO.VTLVID);

                List<ToLamViec> to = db_context.ToLamViecs.ToList();
                ViewBag.ToID = new SelectList(to, "IDTo", "TenTo", DO.ToID);

                ViewBag.NVL = DO.NgayVaoLam.ToString("yyyy-MM-dd");
            }
            else
            {
                return HttpNotFound();
            }
            return PartialView(DO);
        }
        [HttpPost]
        public ActionResult Edit(PeriodicalperiodValidation _DO)
        {
            try
            {

                TempData["msgSuccess"] = "<script>alert('Cập nhập thành công');</script>";
            }
            catch (Exception e)
            {

                TempData["msgSuccess"] = "<script>alert('Cập nhập thất bại " + e.Message + " ');</script>";
            }

            return RedirectToAction("Index", "Periodicalperiod");
        }
        public void DownExcelFile(object sender, EventArgs e)
        {

            string filePath = Server.MapPath("~/Form files/Biểu mẫu thời hạn Định kỳ.xlsx");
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

        private List<PeriodicalperiodValidation> GetPeriodicalperiod(int? IDPhongBan, DateTime? begind, DateTime? endd, int? IDLCP, int? IDTo, int? IDViTri)
        {
            List<PhongBan> pb1 = db_context.PhongBans.ToList();
            if (IDPhongBan == null) IDPhongBan = 0;
            ViewBag.PBList = new SelectList(pb1, "IDPhongBan", "TenPhongBan", IDPhongBan);

            List<ToTheoDinhBien> to1 = db_context.ToTheoDinhBiens.ToList();
            if (IDTo == null) IDTo = 0;
            ViewBag.TList = new SelectList(to1, "IDT", "TenTo", IDTo);

            List<ViTriTheoDinhBien> vt1 = db_context.ViTriTheoDinhBiens.ToList();
            if (IDViTri == null) IDViTri = 0;
            ViewBag.VTList = new SelectList(vt1, "IDVT", "TenViTri", IDViTri);

            DateTime Shear = DateTime.Parse("1/1/0001");
            var res = (from a in db_context.ThoiHanBHLDDKs.Where(x => x.NhanVien.IDTinhTrangLV == 1 && x.PheDuyetID == 1)
                       join ct in db_context.ThoiHanBHLDDKCTs on a.IDTHDK equals ct.THDKID into ulist1
                       from ct in ulist1.DefaultIfEmpty()
                       join dk in db_context.TrangBiDKs on ct.BHLDID equals dk.IDTBDK
                       join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                       join ns in db_context.NhanViens on a.NhanSuID equals ns.ID
                       join vt in db_context.ViTriTheoDinhBiens on a.VTLVID equals vt.IDVT into ulist4
                       from vt in ulist4.DefaultIfEmpty()
                       join to in db_context.ToTheoDinhBiens on a.ToID equals to.IDT into ulist2
                       from to in ulist2.DefaultIfEmpty()
                       join px in db_context.PhanXuongTheoDinhBiens on a.PhanXuongID equals px.IDPX into ulist3
                       from px in ulist3.DefaultIfEmpty()
                       where (begind == Shear ? (ct.NgayNV == null && a.PhongBanID == IDPhongBan && ct.ThoiHanNTT == null && ct.IDSD == 1) :
                         (a.PhongBanID == IDPhongBan && ct.ThoiHanNTT >= begind && ct.ThoiHanNTT <= endd && ct.IDSD == 1))
                       select new PeriodicalperiodValidation()
                       {
                           IDTHDK = a.IDTHDK,
                           NhanSuID = (int)a.NhanSuID,
                           MaNV = ns.MaNV,
                           HoTen = ns.HoTen,
                           NgayVaoLam = (DateTime?)a.NgayNhanViec ?? default,
                           PhongBanID = (int)a.PhongBanID,
                           TenPhongBan = pb.TenPhongBan,
                           VTLVID = (int)a.VTLVID,
                           TenVTLV = vt.TenViTri ?? default,
                           ToID = (int?)a.ToID ?? default,
                           TenTo = to.TenTo ?? default,
                           PhanXuongID = (int?)a.PhanXuongID ?? default,
                           TenPhanXuong = px.TenPhanXuong ?? default,
                           PheDuyetID = (int?)a.PheDuyetID ?? default,
                           DBDKID = (int?)a.DBDKID ?? default,
                           THNTT = (DateTime?)ct.ThoiHanNTT ?? default,
                           NgayNV = (DateTime?)ct.NgayNV ?? default,
                           LoạiTB = (int?)dk.TBID ?? default
                       }).ToList();
            if (IDTo == 0 && IDViTri == 0)
            {
                res = res.Where(x => x.PhongBanID == IDPhongBan && x.THNTT >= begind && x.THNTT <= endd && x.LoạiTB == IDLCP).ToList();
            }
            if (IDTo != 0 && IDViTri == 0)
            {
                res = res.Where(x => x.PhongBanID == IDPhongBan && x.THNTT >= begind && x.THNTT <= endd && x.LoạiTB == IDLCP && x.ToID == IDTo).ToList();
            }
            if (IDTo != 0 && IDViTri != 0)
            {
                res = res.Where(x => x.PhongBanID == IDPhongBan && x.THNTT >= begind && x.THNTT <= endd && x.LoạiTB == IDLCP && x.ToID == IDTo && x.VTLVID == IDViTri).ToList();
            }
            return res.OrderBy(x => x.MaNV).ToList();
        }
        private List<PeriodicalperiodDetaiValidation> GetDetai(int id)
        {

            var res = (from a in db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == id && x.IDSD == 1)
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
                           LoaiTB = (int?)bh.TBID ?? default,
                           ThoiHan = (int)a.ThoiHan,
                           NgayNV = (DateTime?)a.NgayNV ?? default,
                           ThoiHanNTT = (DateTime?)a.ThoiHanNTT ?? default,
                           SoLuong = (int)a.SoLuong,
                           Size = (int?)a.Size ?? default,
                           TenSize = s.TenSize,
                           IDSD = (int?)a.IDSD ?? default,
                           Tentinhtrang = sd.Tentinhtrang,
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
        public ActionResult ExportToExcel(int? IDPhongBan, DateTime? begind, DateTime? endd, int? IDLCP, int? IDTo, int? IDViTri)
        {
            var PhongBanID = "";
            DateTime Shear = DateTime.Parse("1/1/0001");
            DateTime now = DateTime.Now;
            var startDate = new DateTime(now.Year, now.Month, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);

            var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).SingleOrDefault();
            var pbt = db_context.PhongBans.Where(x => x.IDPhongBan == nd.NhanVien.IDPhongBan).SingleOrDefault();
            if (IDPhongBan == null && begind == Shear && endd == Shear)
            {
                PhongBanID = pbt.IDPhongBan.ToString();
                startDate = Shear;
                endDate = Shear;
            }
            else if (IDPhongBan == null && begind != Shear && endd != Shear)
            {
                PhongBanID = pbt.IDPhongBan.ToString();
                startDate = (DateTime)begind;
                endDate = (DateTime)endd;
            }
            else if (IDPhongBan != null)
            {
                PhongBanID = IDPhongBan.ToString();
                startDate = (DateTime)begind;
                endDate = (DateTime)endd;
            }
            try
            {

                string fileNamemau = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\ThoiHanDK.xlsx";
                string fileNamemaunew = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\ThoiHanDK_Temp.xlsx";
                XLWorkbook Workbook = new XLWorkbook(fileNamemau);
                IXLWorksheet Worksheet = Workbook.Worksheet("DK");
                List<PeriodicalperiodValidation> Data = GetPeriodicalperiod(Convert.ToInt32(PhongBanID), startDate, endDate, IDLCP, IDTo, IDViTri);
                List<PeriodicalperiodDetaiValidation> Detai = null;
                List<PeriodicequipmentValidation> Equipment = GetEquipment();
                int row = 6, stt = 0, icol = 1;
                string CheckMNV = "";
                if (Data.Count > 0)
                {
                    foreach (var item in Data)
                    {
                        var Time = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == item.IDTHDK && x.ThoiHanNTT >= startDate && x.ThoiHanNTT <= endDate && x.IDSD == 1).ToList();
                        for (var i = 0; i < 1; i++)
                        {

                            Detai = GetDetai(item.IDTHDK).Where(x => x.ThoiHanNTT >= startDate && x.ThoiHanNTT <= endDate && x.LoaiTB == IDLCP).ToList();
                            var res = Worksheet.Cell(row - 1, 1).Value.ToString();
                            if (res == "")
                            {
                                foreach (var item1 in Detai)
                                {
                                    DateTime begindd = DateTime.Now;
                                    DateTime endind = DateTime.Now.AddDays(40);
                                    if (item1.ThoiHanNTT >= startDate && item1.ThoiHanNTT <= endDate)
                                    {
                                        row++; stt++; icol = 1;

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
                                        Worksheet.Cell(row, icol).Value = item.TenPhanXuong;
                                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                                        //Worksheet.Range(row, icol, (row + ChiTiet.Count), icol).Merge();

                                        icol++;
                                        Worksheet.Cell(row, icol).Value = item.TenTo;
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
                                        //}
                                        int icol1 = 1; icol1++;

                                        if (item.IDTHDK == item1.THDKID && item1.ThoiHanNTT >= startDate && item1.ThoiHanNTT <= endDate)
                                        {
                                            icol++;
                                            Worksheet.Cell(row, (icol1 + 5)).Value = item1.TenBHLD;
                                            Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                                            Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.WrapText = true;

                                            icol++;
                                            Worksheet.Cell(row, (icol1 + 6)).Value = item1.SoLuong;
                                            Worksheet.Cell(row, (icol1 + 6)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 6)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 6)).Style.Alignment.WrapText = true;

                                            icol++;
                                            Worksheet.Cell(row, (icol1 + 7)).Value = item1.TenSize;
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
                                            Worksheet.Cell(row, (icol1 + 8)).Style.DateFormat.Format = "MM-yyyy";

                                            icol++;
                                            Worksheet.Cell(row, (icol1 + 9)).Value = item1.ThoiHan;
                                            Worksheet.Cell(row, (icol1 + 9)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 9)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 9)).Style.Alignment.WrapText = true;
                                            icol++;
                                            if (item1.ThoiHanNTT == DateTime.Parse("0001/01/01"))
                                            {
                                                Worksheet.Cell(row, (icol1 + 10)).Value = "";
                                            }
                                            else
                                            {
                                                DateTime newDate = item1.ThoiHanNTT.AddMonths(item1.ThoiHan);
                                                Worksheet.Cell(row, (icol1 + 10)).Value = newDate;
                                            }
                                            Worksheet.Cell(row, (icol1 + 10)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 10)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 10)).Style.Alignment.WrapText = true;
                                            Worksheet.Cell(row, (icol1 + 10)).Style.DateFormat.Format = "MM-yyyy";

                                            icol++;
                                            Worksheet.Cell(row, (icol1 + 11)).Value = item1.GhiChu;
                                            Worksheet.Cell(row, (icol1 + 11)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 11)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 11)).Style.Alignment.WrapText = true;

                                        }

                                    }

                                }
                                //row++;

                            }
                            else if (res != item.MaNV)
                            {
                                foreach (var item1 in Detai)
                                {
                                    DateTime begindd = DateTime.Now;
                                    DateTime endind = DateTime.Now.AddDays(40);
                                    if (item1.ThoiHanNTT >= startDate && item1.ThoiHanNTT <= endDate)
                                    {
                                        row++; stt++; icol = 1;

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
                                        Worksheet.Cell(row, icol).Value = item.TenPhanXuong;
                                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                                        //Worksheet.Range(row, icol, (row + ChiTiet.Count), icol).Merge();

                                        icol++;
                                        Worksheet.Cell(row, icol).Value = item.TenTo;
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
                                        //}
                                        int icol1 = 1; icol1++;

                                        if (item.IDTHDK == item1.THDKID && item1.ThoiHanNTT >= startDate && item1.ThoiHanNTT <= endDate)
                                        {
                                            icol++;
                                            Worksheet.Cell(row, (icol1 + 5)).Value = item1.TenBHLD;
                                            Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                                            Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.WrapText = true;

                                            icol++;
                                            Worksheet.Cell(row, (icol1 + 6)).Value = item1.SoLuong;
                                            Worksheet.Cell(row, (icol1 + 6)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 6)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 6)).Style.Alignment.WrapText = true;

                                            icol++;
                                            Worksheet.Cell(row, (icol1 + 7)).Value = item1.TenSize;
                                            Worksheet.Cell(row, (icol1 + 7)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 7)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 7)).Style.Alignment.WrapText = true;

                                            icol++;
                                            Worksheet.Cell(row, (icol1 + 8)).Value = item1.ThoiHanNTT;
                                            Worksheet.Cell(row, (icol1 + 8)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 8)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 8)).Style.Alignment.WrapText = true;
                                            Worksheet.Cell(row, (icol1 + 8)).Style.DateFormat.Format = "MM-yyyy";

                                            icol++;
                                            Worksheet.Cell(row, (icol1 + 9)).Value = item1.ThoiHan;
                                            Worksheet.Cell(row, (icol1 + 9)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 9)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 9)).Style.Alignment.WrapText = true;

                                            icol++;
                                            if (item1.ThoiHanNTT == DateTime.Parse("0001/01/01"))
                                            {
                                                Worksheet.Cell(row, (icol1 + 10)).Value = "";
                                            }
                                            else
                                            {
                                                DateTime newDate = item1.ThoiHanNTT.AddMonths(item1.ThoiHan);
                                                Worksheet.Cell(row, (icol1 + 10)).Value = newDate;
                                            }
                                            Worksheet.Cell(row, (icol1 + 10)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 10)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 10)).Style.Alignment.WrapText = true;
                                            Worksheet.Cell(row, (icol1 + 10)).Style.DateFormat.Format = "MM-yyyy";

                                            icol++;
                                            Worksheet.Cell(row, (icol1 + 11)).Value = item1.GhiChu;
                                            Worksheet.Cell(row, (icol1 + 11)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 11)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 11)).Style.Alignment.WrapText = true;

                                        }


                                    }

                                }
                                //row++;
                            }

                        }
                    }
                    //row = row - 2;
                    Worksheet.Range("A7:N" + (row)).Style.Font.SetFontName("Times New Roman");
                    Worksheet.Range("A7:N" + (row)).Style.Font.SetFontSize(13);
                    Worksheet.Range("A7:N" + (row)).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    Worksheet.Range("A7:N" + (row)).Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                    Worksheet.Cell("A3").Value = "Ngày xuất file: " + DateTime.Now.Date.ToString("dd/MM/yyyy");
                    Workbook.SaveAs(fileNamemaunew);
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                    string fileName = "Danh sách Thời hạn Định kỳ - " + DateTime.Now.Date.ToString("dd/MM/yyyy") + ".xlsx";
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
                }
                else
                {

                    Worksheet.Cell("A1").Value = "Ngày xuất file: " + DateTime.Now.Date.ToString("dd/MM/yyyy");
                    Workbook.SaveAs(fileNamemaunew);
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                    string fileName = "Danh sách Thời hạn Định kỳ - " + DateTime.Now.Date.ToString("dd/MM/yyyy") + ".xlsx";
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
                }
            }
            catch (Exception ex)
            {
                TempData["msg"] = "<script>alert('" + ex + "');window.location.href = '/Everyday/'</script>";
                return View(TempData);
            }
        }
        public ActionResult ExportToData(int? IDPhongBan, DateTime? begind, DateTime? endd, int? IDLCP, int? IDTo, int? IDViTri)
        {
            if (IDLCP == null) IDLCP = 0;
            var PhongBanID = "";
            DateTime NgayXuatDS = DateTime.Now;
            DateTime Shear = DateTime.Parse("1/1/0001");
            DateTime now = DateTime.Now;
            var startDate = new DateTime(now.Year, now.Month, 1);
            var endDate = startDate.AddMonths(1);
            if (endd > endDate)
            {
                TempData["msgError"] = "<script>alert('Vui lòng kiểm tra lại thời gian chuyển dữ liệu');</script>";
                return RedirectToAction("Index", "Periodicalperiod");
            }
            DateTime now1 = DateTime.Now.AddMonths(-1);
            var startDate1 = new DateTime(now1.Year, now1.Month, 1);
            var endDate1 = startDate1.AddMonths(1).AddDays(-1);
            var Thang = now1.ToString().Substring(3, 2);

            var CheckTH = db_context.DinhBienDKs.Where(x => x.PhongBanID == IDPhongBan && x.NgayXuat >= startDate1 && x.NgayXuat <= endDate1 && x.TinhTrangID == 0).ToList();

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

                List<PeriodicalperiodValidation> Data = GetPeriodicalperiod(Convert.ToInt32(PhongBanID), begind, endd, IDLCP, IDTo, IDViTri);
                string ID = "";
                List<int> al = new List<int>();
                foreach (var data in Data)
                {
                    al.Add((int)data.IDTHDK);
                }
                List<int> distinct = al.Distinct().ToList();

                if (Data.Count > 0)
                {
                    foreach (var dis in distinct)
                    {
                        var id = db_context.ThoiHanBHLDDKs.Where(x => x.IDTHDK == dis).FirstOrDefault();
                        if (IDLCP == 1)
                        {
                            var nvdk = db_context.DinhBienDKs.Where(x => x.NhanSuID == id.NhanSuID && x.NgayXuat >= startDate && x.NgayXuat <= endDate && x.PhongBanID == id.PhongBanID).FirstOrDefault();

                            if (nvdk != null && nvdk.TinhTrangID == 0 && nvdk.PheDuyetID == 0)
                            {
                                var iddk = db_context.DinhBienDKs.Where(x => x.IDDBDK == nvdk.IDDBDK).FirstOrDefault();
                                int IDDBDK = (int)iddk.IDDBDK;
                                if (begind == DateTime.Parse("1/1/0001"))
                                {
                                    var idct = (from a in db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == dis && x.ThoiHanNTT == null && x.IDSD == 1)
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
                                                    LoaiTB = (int?)bh.TBID ?? default,
                                                    ThoiHan = (int)a.ThoiHan,
                                                    NgayNV = (DateTime?)a.NgayNV ?? default,
                                                    ThoiHanNTT = (DateTime?)a.ThoiHanNTT ?? default,
                                                    SoLuong = (int)a.SoLuong,
                                                    Size = (int?)a.Size ?? default,
                                                    TenSize = s.TenSize,
                                                    IDSD = (int?)a.IDSD ?? default,
                                                    Tentinhtrang = sd.Tentinhtrang,
                                                    GhiChu = a.GhiChu
                                                }).ToList();
                                    if (IDLCP != 0)
                                    {
                                        idct = idct.Where(x => x.LoaiTB == IDLCP).ToList();
                                    }

                                    foreach (var ct in idct)
                                    {
                                        var check_ = db_context.BHLDDKs.Where(x => x.BHLDID == ct.BHLDID && x.DBDKID == IDDBDK).FirstOrDefault();
                                        if (check_ == null)
                                        {
                                            db_context.BHLDDK_insertDS(Convert.ToInt32(iddk.IDDBDK), ct.BHLDID, ct.SoLuong, ct.Size, null);
                                        }
                                    }
                                }
                                else
                                {
                                    var idct = (from a in db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == dis && x.ThoiHanNTT >= begind && x.ThoiHanNTT <= endd && x.IDSD == 1)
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
                                                    LoaiTB = (int?)bh.TBID ?? default,
                                                    ThoiHan = (int)a.ThoiHan,
                                                    NgayNV = (DateTime?)a.NgayNV ?? default,
                                                    ThoiHanNTT = (DateTime?)a.ThoiHanNTT ?? default,
                                                    SoLuong = (int)a.SoLuong,
                                                    Size = (int?)a.Size ?? default,
                                                    TenSize = s.TenSize,
                                                    IDSD = (int?)a.IDSD ?? default,
                                                    Tentinhtrang = sd.Tentinhtrang,
                                                    GhiChu = a.GhiChu
                                                }).ToList();
                                    if (IDLCP != 0)
                                    {
                                        idct = idct.Where(x => x.LoaiTB == IDLCP).ToList();
                                    }

                                    foreach (var ct in idct)
                                    {
                                        var check_ = db_context.BHLDDKs.Where(x => x.BHLDID == ct.BHLDID && x.DBDKID == IDDBDK).FirstOrDefault();
                                        if (check_ == null)
                                        {
                                            db_context.BHLDDK_insertDS(Convert.ToInt32(iddk.IDDBDK), ct.BHLDID, ct.SoLuong, ct.Size, null);
                                        }

                                    }
                                }

                            }
                            else
                            {
                                System.Data.Entity.Core.Objects.ObjectParameter returnIDDBDK = new System.Data.Entity.Core.Objects.ObjectParameter("IDDBDK", typeof(int));
                                db_context.DinhBienDK_insertDS(id.NhanSuID, id.PhongBanID, id.ToID, id.VTLVID, NgayXuatDS, 0, 0, null, returnIDDBDK);
                                int IDDBDK = Convert.ToInt32(returnIDDBDK.Value);
                                ID = returnIDDBDK.Value.ToString();
                                int DBDKID = Convert.ToInt32(ID);
                                if (begind == DateTime.Parse("1/1/0001"))
                                {
                                    var idct = (from a in db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == dis && x.ThoiHanNTT == null && x.IDSD == 1)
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
                                                    LoaiTB = (int?)bh.TBID ?? default,
                                                    ThoiHan = (int)a.ThoiHan,
                                                    NgayNV = (DateTime?)a.NgayNV ?? default,
                                                    ThoiHanNTT = (DateTime?)a.ThoiHanNTT ?? default,
                                                    SoLuong = (int)a.SoLuong,
                                                    Size = (int?)a.Size ?? default,
                                                    TenSize = s.TenSize,
                                                    IDSD = (int?)a.IDSD ?? default,
                                                    Tentinhtrang = sd.Tentinhtrang,
                                                    GhiChu = a.GhiChu
                                                }).ToList();
                                    if (IDLCP != 0)
                                    {
                                        idct = idct.Where(x => x.LoaiTB == IDLCP).ToList();
                                    }
                                    foreach (var ct in idct)
                                    {
                                        var check_ = db_context.BHLDDKs.Where(x => x.BHLDID == ct.BHLDID && x.DBDKID == IDDBDK).FirstOrDefault();
                                        if (check_ == null)
                                        {
                                            db_context.BHLDDK_insertDS(Convert.ToInt32(ID), ct.BHLDID, ct.SoLuong, ct.Size, null);
                                        }
                                    }
                                }
                                else
                                {
                                    var idct = (from a in db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == dis && x.ThoiHanNTT >= begind && x.ThoiHanNTT <= endd && x.IDSD == 1)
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
                                                    LoaiTB = (int?)bh.TBID ?? default,
                                                    ThoiHan = (int)a.ThoiHan,
                                                    NgayNV = (DateTime?)a.NgayNV ?? default,
                                                    ThoiHanNTT = (DateTime?)a.ThoiHanNTT ?? default,
                                                    SoLuong = (int)a.SoLuong,
                                                    Size = (int?)a.Size ?? default,
                                                    TenSize = s.TenSize,
                                                    IDSD = (int?)a.IDSD ?? default,
                                                    Tentinhtrang = sd.Tentinhtrang,
                                                    GhiChu = a.GhiChu
                                                }).ToList();
                                    if (IDLCP != 0)
                                    {
                                        idct = idct.Where(x => x.LoaiTB == IDLCP).ToList();
                                    }
                                    foreach (var ct in idct)
                                    {
                                        var check_ = db_context.BHLDDKs.Where(x => x.BHLDID == ct.BHLDID && x.DBDKID == IDDBDK).FirstOrDefault();
                                        if (check_ == null)
                                        {
                                            db_context.BHLDDK_insertDS(Convert.ToInt32(ID), ct.BHLDID, ct.SoLuong, ct.Size, null);
                                        }

                                    }
                                }
                            }
                        }
                        else if (IDLCP == 2)
                        {
                            var nvth = db_context.DinhBienTHs.Where(x => x.NhanSuID == id.NhanSuID && x.NgayXuat >= startDate && x.NgayXuat <= endDate && x.PhongBanID == id.PhongBanID).FirstOrDefault();

                            if (nvth != null && nvth.TinhTrangID == 0 && nvth.PheDuyetID == 0)
                            {
                                var idth = db_context.DinhBienTHs.Where(x => x.IDDBTH == nvth.IDDBTH).FirstOrDefault();
                                int DBTHID = (int)idth.IDDBTH;
                                if (begind == DateTime.Parse("1/1/0001"))
                                {
                                    var idct = (from a in db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == dis && x.ThoiHanNTT == null && x.IDSD == 1)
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
                                                    LoaiTB = (int?)bh.TBID ?? default,
                                                    ThoiHan = (int)a.ThoiHan,
                                                    NgayNV = (DateTime?)a.NgayNV ?? default,
                                                    ThoiHanNTT = (DateTime?)a.ThoiHanNTT ?? default,
                                                    SoLuong = (int)a.SoLuong,
                                                    Size = (int?)a.Size ?? default,
                                                    TenSize = s.TenSize,
                                                    IDSD = (int?)a.IDSD ?? default,
                                                    Tentinhtrang = sd.Tentinhtrang,
                                                    GhiChu = a.GhiChu
                                                }).ToList();
                                    if (IDLCP != 0)
                                    {
                                        idct = idct.Where(x => x.LoaiTB == IDLCP).ToList();
                                    }

                                    foreach (var ct in idct)
                                    {
                                        var check_ = db_context.BHLDTHs.Where(x => x.BHLDID == ct.BHLDID && x.DBTHID == DBTHID).FirstOrDefault();
                                        if (check_ == null)
                                        {
                                            db_context.BHLDTH_insertDS(Convert.ToInt32(idth.IDDBTH), ct.BHLDID, ct.SoLuong, null);
                                        }
                                    }
                                }
                                else
                                {
                                    var idct = (from a in db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == dis && x.ThoiHanNTT >= begind && x.ThoiHanNTT <= endd && x.IDSD == 1)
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
                                                    LoaiTB = (int?)bh.TBID ?? default,
                                                    ThoiHan = (int)a.ThoiHan,
                                                    NgayNV = (DateTime?)a.NgayNV ?? default,
                                                    ThoiHanNTT = (DateTime?)a.ThoiHanNTT ?? default,
                                                    SoLuong = (int)a.SoLuong,
                                                    Size = (int?)a.Size ?? default,
                                                    TenSize = s.TenSize,
                                                    IDSD = (int?)a.IDSD ?? default,
                                                    Tentinhtrang = sd.Tentinhtrang,
                                                    GhiChu = a.GhiChu
                                                }).ToList();
                                    if (IDLCP != 0)
                                    {
                                        idct = idct.Where(x => x.LoaiTB == IDLCP).ToList();
                                    }

                                    foreach (var ct in idct)
                                    {
                                        var check_ = db_context.BHLDTHs.Where(x => x.BHLDID == ct.BHLDID && x.DBTHID == DBTHID).FirstOrDefault();
                                        if (check_ == null)
                                        {
                                            db_context.BHLDTH_insertDS(Convert.ToInt32(idth.IDDBTH), ct.BHLDID, ct.SoLuong, null);
                                        }
                                    }
                                }

                            }
                            else
                            {
                                System.Data.Entity.Core.Objects.ObjectParameter returnIDDBTH = new System.Data.Entity.Core.Objects.ObjectParameter("IDDBTH", typeof(int));
                                db_context.DinhBienTH_insertDS(id.NhanSuID, id.PhongBanID, id.ToID, id.VTLVID, NgayXuatDS, 0, 0, null, returnIDDBTH);
                                int IDDBTH = Convert.ToInt32(returnIDDBTH.Value);
                                ID = returnIDDBTH.Value.ToString();
                                int DBTHID = Convert.ToInt32(ID);
                                if (begind == DateTime.Parse("1/1/0001"))
                                {
                                    var idct = (from a in db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == dis && x.ThoiHanNTT == null && x.IDSD == 1)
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
                                                    LoaiTB = (int?)bh.TBID ?? default,
                                                    ThoiHan = (int)a.ThoiHan,
                                                    NgayNV = (DateTime?)a.NgayNV ?? default,
                                                    ThoiHanNTT = (DateTime?)a.ThoiHanNTT ?? default,
                                                    SoLuong = (int)a.SoLuong,
                                                    Size = (int?)a.Size ?? default,
                                                    TenSize = s.TenSize,
                                                    IDSD = (int?)a.IDSD ?? default,
                                                    Tentinhtrang = sd.Tentinhtrang,
                                                    GhiChu = a.GhiChu
                                                }).ToList();
                                    if (IDLCP != 0)
                                    {
                                        idct = idct.Where(x => x.LoaiTB == IDLCP).ToList();
                                    }
                                    foreach (var ct in idct)
                                    {
                                        var check_ = db_context.BHLDTHs.Where(x => x.BHLDID == ct.BHLDID && x.DBTHID == DBTHID).FirstOrDefault();
                                        if (check_ == null)
                                        {
                                            db_context.BHLDTH_insertDS(Convert.ToInt32(ID), ct.BHLDID, ct.SoLuong, null);
                                        }
                                    }
                                }
                                else
                                {
                                    var idct = (from a in db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == dis && x.ThoiHanNTT >= begind && x.ThoiHanNTT <= endd && x.IDSD == 1)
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
                                                    LoaiTB = (int?)bh.TBID ?? default,
                                                    ThoiHan = (int)a.ThoiHan,
                                                    NgayNV = (DateTime?)a.NgayNV ?? default,
                                                    ThoiHanNTT = (DateTime?)a.ThoiHanNTT ?? default,
                                                    SoLuong = (int)a.SoLuong,
                                                    Size = (int?)a.Size ?? default,
                                                    TenSize = s.TenSize,
                                                    IDSD = (int?)a.IDSD ?? default,
                                                    Tentinhtrang = sd.Tentinhtrang,
                                                    GhiChu = a.GhiChu
                                                }).ToList();
                                    if (IDLCP != 0)
                                    {
                                        idct = idct.Where(x => x.LoaiTB == IDLCP).ToList();
                                    }
                                    foreach (var ct in idct)
                                    {
                                        var check_ = db_context.BHLDTHs.Where(x => x.BHLDID == ct.BHLDID && x.DBTHID == DBTHID).FirstOrDefault();
                                        if (check_ == null)
                                        {
                                            db_context.BHLDTH_insertDS(Convert.ToInt32(ID), ct.BHLDID, ct.SoLuong, null);
                                        }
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
            return RedirectToAction("Index", "Periodicalperiod");
        }
        public ActionResult DeleteAll()
        {
            List<PhongBan> pb = db_context.PhongBans.ToList();
            ViewBag.PBList = new SelectList(pb, "IDPhongBan", "TenPhongBan");
            return PartialView();
        }
        [HttpPost]
        public ActionResult DeleteAll(PeriodicalperiodValidation _DO, DateTime NgayNV, int? PhongBanID)
        {
            try
            {
                var Delete = db_context.ThoiHanBHLDDKs.Where(x => x.NgayNhanViec == NgayNV && x.PhongBanID == PhongBanID).ToList();
                foreach (var item in Delete)
                {
                    var ct = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == item.IDTHDK).ToList();
                    foreach (var delete in ct)
                    {
                        db_context.ThoiHanBHLDDKCT_delete(delete.IDTHDDKCT);

                    }
                    db_context.ThoiHanBHLDDK_delete(item.IDTHDK);
                }


                TempData["msgError"] = "<script>alert('Xóa thành công');</script>";
            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Có lỗi khi thêm mới: " + e.Message + "');</script>";
            }

            return RedirectToAction("Index", "Periodicalperiod");
        }

    }
}