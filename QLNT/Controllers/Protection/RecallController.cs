using ClosedXML.Excel;
using DocumentFormat.OpenXml.Office2010.Excel;
using ExcelDataReader;
using PagedList;
using QLNT.Models;
using QLNT.Models.Protection;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity.Migrations;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QLNHATHAU.Controllers
{
    public class RecallController : Controller
    {
        QLNhaThauEntities db_context = new QLNhaThauEntities();
        // GET: Recall
        public ActionResult Index(int? page, string search, DateTime? begind, DateTime? endd, int? IDPhongBan)
        {
            List<PhongBan> pb1 = db_context.PhongBans.ToList();
            if (IDPhongBan == null) IDPhongBan = 0;
            ViewBag.PBList = new SelectList(pb1, "IDPhongBan", "TenPhongBan", IDPhongBan);

            var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).SingleOrDefault();

            var pbt = db_context.PhongBans.Where(x => x.IDPhongBan == nd.NhanVien.IDPhongBan).SingleOrDefault();
            if (IDPhongBan == null || IDPhongBan == 0)
            {
                var res = (from a in db_context.ThoiHanBHLDDKs
                           join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                           join ns in db_context.NhanViens on a.NhanSuID equals ns.ID into ulist1
                           from ns in ulist1.DefaultIfEmpty()
                           where (ns.NgayCapNhat >= begind && ns.NgayCapNhat <= endd)
                           select new PeriodicalperiodValidation()
                           {
                               IDTHDK = a.IDTHDK,
                               NhanSuID = (int)a.NhanSuID,
                               MaNV = ns.MaNV,
                               HoTen = ns.HoTen,
                               IDTinhTrangLV = (int?)ns.IDTinhTrangLV ?? default,
                               NgayCapNhat = (DateTime?)ns.NgayCapNhat ?? default,
                               PhongBanID = (int)a.PhongBanID,
                               TenPhongBan = pb.TenPhongBan,
                               VTLVID = (int?)a.VTLVID ?? default
                           }).OrderByDescending(x => x.NhanSuID).ToList();
                if (search != null)
                {
                    res = res.Where(x => (x.MaNV.Contains(search) || x.HoTen.Contains(search))).ToList();
                }

                if (page == null) page = 1;
                int pageSize = 30;
                int pageNumber = ((int)(page ?? 1));
                return View(res.ToList().ToPagedList(pageNumber, pageSize));
            }
            else
            {
                var res = (from a in db_context.ThoiHanBHLDDKs
                           join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                           join ns in db_context.NhanViens on a.NhanSuID equals ns.ID into ulist1
                           from ns in ulist1.DefaultIfEmpty()
                           where (a.PhongBanID == IDPhongBan && ns.NgayCapNhat >= begind && ns.NgayCapNhat <= endd)
                           select new PeriodicalperiodValidation()
                           {
                               IDTHDK = a.IDTHDK,
                               NhanSuID = (int)a.NhanSuID,
                               MaNV = ns.MaNV,
                               HoTen = ns.HoTen,
                               IDTinhTrangLV = (int?)ns.IDTinhTrangLV ?? default,
                               NgayCapNhat = (DateTime?)ns.NgayCapNhat ?? default,
                               PhongBanID = (int)a.PhongBanID,
                               TenPhongBan = pb.TenPhongBan,
                               VTLVID = (int?)a.VTLVID ?? default
                           }).OrderByDescending(x => x.NhanSuID).ToList();
                if (search != null)
                {      
                        res = res.Where(x => (x.MaNV.Contains(search) || x.HoTen.Contains(search))).ToList();
                }

                if (page == null) page = 1;
                int pageSize = 30;
                int pageNumber = ((int)(page ?? 1));
                return View(res.ToList().ToPagedList(pageNumber, pageSize));
            }

               

        }
        //public ActionResult Delete(int id)
        //{
        //    try
        //    {
        //        db_context.ThoiHanBHLDDK_delete(id);
        //    }
        //    catch (Exception e)
        //    {
        //        TempData["msgError"] = "<script>alert('Xóa dữ liệu thất bại: Vui lòng xóa chi tiết trang bị BHLĐ');</script>";
        //    }
        //    return RedirectToAction("Index", "Recall");
        //}
        /// Xuất thông kê theo biểu mẫu 10.08

        private List<PeriodicalperiodValidation> GetPeriodicalperiodMonth(int? ID, DateTime? begind, DateTime? endd, int? IDPhongBan)
        {
            var NhanVien = (from nv in db_context.NhanViens
                            select new NhanVienValidation
                            {
                                ID = (int)nv.ID,
                                HoTen = nv.MaNV + " : " + nv.HoTen
                            }).ToList();
            if (ID == null) ID = 0;
            ViewBag.NVList = new SelectList(NhanVien, "ID", "HoTen", ID);
            if (IDPhongBan == null || IDPhongBan == 0)
            {
                var res = (from a in db_context.ThoiHanBHLDDKs.Where(x => x.NhanVien.IDTinhTrangLV == 0)
                           join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                           join ns in db_context.NhanViens on a.NhanSuID equals ns.ID
                           join vt in db_context.ViTriTheoDinhBiens on a.VTLVID equals vt.IDVT into ulist1
                           from vt in ulist1.DefaultIfEmpty()
                           join to in db_context.ToTheoDinhBiens on a.ToID equals to.IDT into ulist2
                           from to in ulist2.DefaultIfEmpty()
                           join px in db_context.PhanXuongTheoDinhBiens on a.PhanXuongID equals px.IDPX into ulist3
                           from px in ulist3.DefaultIfEmpty()
                           where (ns.IDTinhTrangLV == 0 && ns.NgayCapNhat >= begind && ns.NgayCapNhat <= endd )
                           select new PeriodicalperiodValidation()
                           {
                               IDTHDK = a.IDTHDK,
                               NhanSuID = (int)a.NhanSuID,
                               MaNV = ns.MaNV,
                               HoTen = ns.HoTen,
                               NgayVaoLam = (DateTime?)a.NgayNhanViec ?? default,
                               NgayCapNhat = (DateTime?)ns.NgayCapNhat ?? default,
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
                           }).ToList();

                return res.ToList();
            }
            else
            {

                var res = (from a in db_context.ThoiHanBHLDDKs.Where(x => x.NhanVien.IDTinhTrangLV == 0)
                           join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                           join ns in db_context.NhanViens on a.NhanSuID equals ns.ID
                           join vt in db_context.ViTriTheoDinhBiens on a.VTLVID equals vt.IDVT into ulist1
                           from vt in ulist1.DefaultIfEmpty()
                           join to in db_context.ToTheoDinhBiens on a.ToID equals to.IDT into ulist2
                           from to in ulist2.DefaultIfEmpty()
                           join px in db_context.PhanXuongTheoDinhBiens on a.PhanXuongID equals px.IDPX into ulist3
                           from px in ulist3.DefaultIfEmpty()
                           where (ns.IDTinhTrangLV == 0 && ns.NgayCapNhat >= begind && ns.NgayCapNhat <= endd && a.PhongBanID == IDPhongBan)
                           select new PeriodicalperiodValidation()
                           {
                               IDTHDK = a.IDTHDK,
                               NhanSuID = (int)a.NhanSuID,
                               MaNV = ns.MaNV,
                               HoTen = ns.HoTen,
                               NgayVaoLam = (DateTime?)a.NgayNhanViec ?? default,
                               NgayCapNhat = (DateTime?)ns.NgayCapNhat ?? default,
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
                           }).ToList();

                return res.ToList();
            }
        }
        private List<PeriodicalperiodDetaiValidation> GetDetaiMonth(int? id)
        {

            var res = (from a in db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == id)
                       join dk in db_context.ThoiHanBHLDDKs on a.THDKID equals dk.IDTHDK
                       join pb in db_context.PhongBans on dk.PhongBanID equals pb.IDPhongBan
                       join bh in db_context.TrangBiDKs on a.BHLDID equals bh.IDTBDK
                       join s in db_context.Sizes on a.Size equals s.IDSize into ulist1                    
                       from s in ulist1.DefaultIfEmpty()
                       join vt in db_context.MaVatTus on a.VatTuID equals vt.IDVatTu into ulist2
                       from vt in ulist2.DefaultIfEmpty()
                       join sd in db_context.TinhTrangSDs on a.IDSD equals sd.IDSD into ulist3
                       from sd in ulist3.DefaultIfEmpty()
                       where (bh.Loai_ThuHoi == 1)
                       select new PeriodicalperiodDetaiValidation()
                       {
                           IDTHDDKCT = a.IDTHDDKCT,
                           THDKID = (int)a.THDKID,
                           PhongBanID = (int)dk.PhongBanID,
                           TenPhongBan = pb.TenPhongBan,
                           BHLDID = (int)a.BHLDID,
                           TenBHLD = bh.TenTrangBi,
                           ThoiHan = (int)a.ThoiHan,
                           NgayNV = (DateTime?)a.NgayNV ?? default,
                           ThoiHanNTT = (DateTime?)a.ThoiHanNTT ?? default,
                           SoLuong = (int)a.SoLuong,
                           Size = (int?)a.Size ?? default,
                           TenSize = s.TenSize,
                           GhiChu = a.GhiChu, 
                           VatTuID = (int?)a.VatTuID??default,
                           TenVatTu = vt.TenVatTu ?? default,
                           MaVatTu = vt.MaVatTu1 ?? default,
                           SoLuongThuHoi = (int?)a.SoLuongThuHoi ?? default,
                           ThuHoiTaiChe = (int?)a.ThuHoiTaiChe ?? default,
                           ThuHoiTieuHuy = (int?)a.ThuHoiTieuHuy ?? default,
                           Loai_ThuHoi = (int?)bh.Loai_ThuHoi?? default,
                           IDSD = (int?)a.IDSD ?? default,
                           Tentinhtrang = sd.Tentinhtrang
                       }).ToList();
            if (id != null || id != 0)
            {
                res = res.ToList();
            }
            return res;

        }



        private List<PeriodicalperiodDetaiValidation> GetDetaiMonthNew(int? id)
        {

            var res = (from a in db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == id)
                       join dk in db_context.ThoiHanBHLDDKs on a.THDKID equals dk.IDTHDK
                       join pb in db_context.PhongBans on dk.PhongBanID equals pb.IDPhongBan
                       join bh in db_context.TrangBiDKs on a.BHLDID equals bh.IDTBDK
                       join s in db_context.Sizes on a.Size equals s.IDSize into ulist1
                       from s in ulist1.DefaultIfEmpty()
                       where (a.IDSD == 2 && bh.Loai_ThuHoi == 1)
                       select new PeriodicalperiodDetaiValidation()
                       {
                           IDTHDDKCT = a.IDTHDDKCT,
                           THDKID = (int)a.THDKID,
                           PhongBanID = (int)dk.PhongBanID,
                           TenPhongBan = pb.TenPhongBan,
                           BHLDID = (int)a.BHLDID,
                           TenBHLD = bh.TenTrangBi,
                           ThoiHan = (int)a.ThoiHan,
                           NgayNV = (DateTime?)a.NgayNV ?? default,
                           ThoiHanNTT = (DateTime?)a.ThoiHanNTT ?? default,
                           SoLuong = (int)a.SoLuong,
                           Size = (int?)a.Size ?? default,
                           TenSize = s.TenSize,
                           GhiChu = a.GhiChu,
                           SoLuongThuHoi = (int?)a.SoLuongThuHoi ?? default,
                           ThuHoiTaiChe = (int?)a.ThuHoiTaiChe ?? default,
                           ThuHoiTieuHuy = (int?)a.ThuHoiTieuHuy ?? default
                       }).ToList();
            if (id != null || id != 0)
            {
                res = res.ToList();
            }
            return res;

        }
        private List<PeriodicequipmentValidation> GetEquipmentMonth()
        {
            var res = (from a in db_context.TrangBiDKs
                       select new PeriodicequipmentValidation()
                       {
                           IDTBDK = a.IDTBDK,
                           TenTrangBi = a.TenTrangBi,
                           DonViTinh = a.DonViTinh
                       }).ToList();

            return res;
        }
        private List<MaterialcodeValidation> GetMaterialcode()
        {
            var res = (from a in db_context.MaVatTus
                       select new MaterialcodeValidation()
                       {
                           IDVatTu = a.IDVatTu,
                           TenVatTu = a.TenVatTu,
                           MaVatTu = a.MaVatTu1
                       }).ToList();

            return res;
        }
        public ActionResult ExportToExcel(int? ID,DateTime? begind, DateTime? endd, int? IDPhongBan)
        {
            try
            {

                string fileNamemau = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\BM_TheoDoiThuHoi.xlsx";
                string fileNamemaunew = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\BM_TheoDoiThuHoi_Temp.xlsx";
                XLWorkbook Workbook = new XLWorkbook(fileNamemau);
                IXLWorksheet Worksheet = Workbook.Worksheet("TH");
                List<PeriodicalperiodValidation> Data = GetPeriodicalperiodMonth(ID, begind,endd, IDPhongBan);
                List<PeriodicalperiodDetaiValidation> Detai = null;
                List<PeriodicequipmentValidation> Equipment = GetEquipmentMonth();
                int row = 6, stt = 0, icol = 1;
                var Data_List = Data.OrderBy(x => x.MaNV).ToList();
                if (Data_List.Count > 0)
                {
                    string MNV = "";
                    foreach (var item in Data_List)
                    {
                        for (var i = 0; i < 1; i++)
                        {
                            Detai = GetDetaiMonth(item.IDTHDK).ToList();

                            foreach (var item1 in Detai)
                            {
                                if(item1.ThoiHanNTT != DateTime.Parse("0001/01/01"))
                                {
                                    if (MNV != item.MaNV || MNV == "")
                                    {
                                        row++; stt++; icol = 1;
                                        Worksheet.Cell(row, icol).Value = item.MaNV;
                                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                                        MNV = item.MaNV;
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

                                        if (item.IDTHDK == item1.THDKID)
                                        {
                                            icol++;
                                            if (item1.BHLDID == 10 || item1.BHLDID == 11)
                                            {
                                                Worksheet.Cell(row, (icol1 + 5)).Value = item1.TenBHLD + " " + "( " + item.TenPhongBan + " )";

                                            }
                                            else
                                            {
                                                Worksheet.Cell(row, (icol1 + 5)).Value = item1.TenBHLD;
                                            }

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
                                            if (item1.NgayNV == DateTime.Parse("0001/01/01"))
                                            {
                                                Worksheet.Cell(row, (icol1 + 8)).Value = "";
                                            }
                                            else
                                            {
                                                Worksheet.Cell(row, (icol1 + 8)).Value = item1.ThoiHanNTT.AddMonths(-(item1.ThoiHan));
                                            }
                                            Worksheet.Cell(row, (icol1 + 8)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 8)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 8)).Style.Alignment.WrapText = true;
                                            Worksheet.Cell(row, (icol1 + 8)).Style.DateFormat.Format = "dd/MM/yyyy";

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
                                                Worksheet.Cell(row, (icol1 + 10)).Value = item1.ThoiHanNTT;
                                            }
                                            Worksheet.Cell(row, (icol1 + 10)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 10)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 10)).Style.Alignment.WrapText = true;
                                            Worksheet.Cell(row, (icol1 + 10)).Style.DateFormat.Format = "dd/MM/yyyy";


                                            icol++;
                                            if (item1.NgayNV == DateTime.Parse("0001/01/01"))
                                            {
                                                Worksheet.Cell(row, (icol1 + 11)).Value = "";
                                            }
                                            else
                                            {
                                                DateTime ngayHienTai = DateTime.Now;
                                                DateTime ngayTru = (DateTime)item1.NgayNV;
                                                TimeSpan khoangThoiGian = ngayHienTai - ngayTru;
                                                double thang = khoangThoiGian.TotalDays / 30.0;
                                                double soChan = thang % 2 == 0 ? thang : Math.Ceiling(thang);

                                                Worksheet.Cell(row, (icol1 + 11)).Value = soChan;
                                            }
                                            Worksheet.Cell(row, (icol1 + 11)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 11)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 11)).Style.Alignment.WrapText = true;

                                            icol++;
                                           
                                            Worksheet.Cell(row, (icol1 + 12)).Value = item1.ThuHoiTieuHuy;
                                            Worksheet.Cell(row, (icol1 + 12)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 12)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 12)).Style.Alignment.WrapText = true;

                                            icol++;
                                            Worksheet.Cell(row, (icol1 + 13)).Value = item1.ThuHoiTaiChe;
                                            Worksheet.Cell(row, (icol1 + 13)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 13)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 13)).Style.Alignment.WrapText = true;

                                            icol++;
                                            Worksheet.Cell(row, (icol1 + 14)).Value = item1.GhiChu;
                                            Worksheet.Cell(row, (icol1 + 14)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 14)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 14)).Style.Alignment.WrapText = true;
                                        }
                                    }
                                    else
                                    {
                                        row++; stt++; icol = 1;
                                        int icol1 = 1; icol1++;
                                        if (item.IDTHDK == item1.THDKID)
                                        {
                                            icol++;
                                            if (item1.BHLDID == 10 || item1.BHLDID == 11)
                                            {
                                                Worksheet.Cell(row, (icol1 + 5)).Value = item1.TenBHLD + " " + "( " + item.TenPhongBan + " )";

                                            }
                                            else
                                            {
                                                Worksheet.Cell(row, (icol1 + 5)).Value = item1.TenBHLD;
                                            }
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
                                            if (item1.NgayNV == DateTime.Parse("0001/01/01"))
                                            {
                                                Worksheet.Cell(row, (icol1 + 8)).Value = "";
                                            }
                                            else
                                            {
                                                Worksheet.Cell(row, (icol1 + 8)).Value = item1.ThoiHanNTT.AddMonths(-(item1.ThoiHan));
                                            }
                                            Worksheet.Cell(row, (icol1 + 8)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 8)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 8)).Style.Alignment.WrapText = true;
                                            Worksheet.Cell(row, (icol1 + 8)).Style.DateFormat.Format = "dd/MM/yyyy";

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
                                                Worksheet.Cell(row, (icol1 + 10)).Value = item1.ThoiHanNTT;
                                            }
                                            Worksheet.Cell(row, (icol1 + 10)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 10)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 10)).Style.Alignment.WrapText = true;
                                            Worksheet.Cell(row, (icol1 + 10)).Style.DateFormat.Format = "dd/MM/yyyy";


                                            icol++;
                                            if (item1.NgayNV == DateTime.Parse("0001/01/01"))
                                            {
                                                Worksheet.Cell(row, (icol1 + 11)).Value = "";
                                            }
                                            else
                                            {
                                                DateTime ngayHienTai = DateTime.Now;
                                                DateTime ngayTru = (DateTime)item1.NgayNV;
                                                TimeSpan khoangThoiGian = ngayHienTai - ngayTru;
                                                double thang = khoangThoiGian.TotalDays / 30.0;
                                                double soChan = thang % 2 == 0 ? thang : Math.Ceiling(thang);

                                                Worksheet.Cell(row, (icol1 + 11)).Value = soChan;

                                            }

                                            Worksheet.Cell(row, (icol1 + 11)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 11)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 11)).Style.Alignment.WrapText = true;


                                            icol++;
                                          
                                            Worksheet.Cell(row, (icol1 + 12)).Value = item1.ThuHoiTieuHuy;
                                            
                                            Worksheet.Cell(row, (icol1 + 12)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 12)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 12)).Style.Alignment.WrapText = true;

                                            icol++;
                                            Worksheet.Cell(row, (icol1 + 13)).Value = item1.ThuHoiTaiChe;
                                            Worksheet.Cell(row, (icol1 + 13)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 13)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 13)).Style.Alignment.WrapText = true;

                                            icol++;
                                            Worksheet.Cell(row, (icol1 + 14)).Value = item1.GhiChu;
                                            Worksheet.Cell(row, (icol1 + 14)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 14)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 14)).Style.Alignment.WrapText = true;
                                        }
                                    }
                                }

                                

                            }

                        }
                    }
                    //row = row - 2;
                    Worksheet.Range("A7:P" + (row)).Style.Font.SetFontName("Times New Roman");
                    Worksheet.Range("A7:P" + (row)).Style.Font.SetFontSize(13);
                    Worksheet.Range("A7:P" + (row)).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    Worksheet.Range("A7:P" + (row)).Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                    Worksheet.Cell("A3").Value = "Ngày xuất file: " + DateTime.Now.Date.ToString("dd/MM/yyyy");
                    Workbook.SaveAs(fileNamemaunew);
                    //var IDPB = db_context.PhongBans.Where(x => x.IDPhongBan == IDPhongBan).FirstOrDefault();
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                    //string fileName = IDPB.TenPhongBan + ".xlsx";
                    string fileName = "Danh sách thu hồi" + ".xlsx";
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
                }
                else
                {

                    Worksheet.Cell("A1").Value = "Ngày xuất file: " + DateTime.Now.Date.ToString("dd/MM/yyyy");
                    Workbook.SaveAs(fileNamemaunew);
                    //var IDPB = db_context.PhongBans.Where(x => x.IDPhongBan == IDPhongBan).FirstOrDefault();
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                    string fileName = "Danh sách thu hồi" + ".xlsx";
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
                }
            }
            catch (Exception ex)
            {
                TempData["msg"] = "<script>alert('" + ex + "');window.location.href = '/Everyday/'</script>";
                return View(TempData);
            }
        }


        
        public ActionResult ExportToExcelNew(int? ID, DateTime? begind, DateTime? endd, int? IDPhongBan)
        {
            try
            {

                string fileNamemau = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\BM_TheoDoiThuHoi.xlsx";
                string fileNamemaunew = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\BM_TheoDoiThuHoi_Temp.xlsx";
                XLWorkbook Workbook = new XLWorkbook(fileNamemau);
                IXLWorksheet Worksheet = Workbook.Worksheet("TH");
                List<PeriodicalperiodValidation> Data = GetPeriodicalperiodMonthNew(ID, begind, endd, IDPhongBan);
                List<PeriodicalperiodDetaiValidation> Detai = null;
                List<PeriodicequipmentValidation> Equipment = GetEquipmentMonth();
                int row = 6, stt = 0, icol = 1;
                var Data_List = Data.OrderBy(x => x.MaNV).ToList();
                if (Data_List.Count > 0)
                {
                    string MNV = "";
                    foreach (var item in Data_List)
                    {
                        for (var i = 0; i < 1; i++)
                        {
                            Detai = GetDetaiMonthNew(item.IDTHDK).ToList();

                            foreach (var item1 in Detai)
                            {
                                if (item1.ThoiHanNTT != DateTime.Parse("0001/01/01"))
                                {

                                    if (MNV != item.MaNV || MNV == "")
                                    {
                                        row++; stt++; icol = 1;
                                        Worksheet.Cell(row, icol).Value = item.MaNV;
                                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                                        MNV = item.MaNV;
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

                                        if (item.IDTHDK == item1.THDKID)
                                        {
                                            icol++;
                                            if (item1.BHLDID == 10 || item1.BHLDID == 11)
                                            {
                                                Worksheet.Cell(row, (icol1 + 5)).Value = item1.TenBHLD + " " + "( " + item.TenPhongBan + " )";

                                            }
                                            else
                                            {
                                                Worksheet.Cell(row, (icol1 + 5)).Value = item1.TenBHLD;
                                            }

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
                                            if (item1.NgayNV == DateTime.Parse("0001/01/01"))
                                            {
                                                Worksheet.Cell(row, (icol1 + 8)).Value = "";
                                            }
                                            else
                                            {
                                                Worksheet.Cell(row, (icol1 + 8)).Value = item1.ThoiHanNTT.AddMonths(-(item1.ThoiHan));
                                            }
                                            Worksheet.Cell(row, (icol1 + 8)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 8)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 8)).Style.Alignment.WrapText = true;
                                            Worksheet.Cell(row, (icol1 + 8)).Style.DateFormat.Format = "dd/MM/yyyy";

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
                                                Worksheet.Cell(row, (icol1 + 10)).Value = item1.ThoiHanNTT;
                                            }
                                            Worksheet.Cell(row, (icol1 + 10)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 10)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 10)).Style.Alignment.WrapText = true;
                                            Worksheet.Cell(row, (icol1 + 10)).Style.DateFormat.Format = "dd/MM/yyyy";


                                            icol++;
                                            if (item1.NgayNV == DateTime.Parse("0001/01/01"))
                                            {
                                                Worksheet.Cell(row, (icol1 + 11)).Value = "";
                                            }
                                            else
                                            {
                                                DateTime ngayHienTai = DateTime.Now;
                                                DateTime ngayTru = (DateTime)item1.NgayNV;
                                                TimeSpan khoangThoiGian = ngayHienTai - ngayTru;
                                                double thang = khoangThoiGian.TotalDays / 30.0;
                                                double soChan = thang % 2 == 0 ? thang : Math.Ceiling(thang);

                                                Worksheet.Cell(row, (icol1 + 11)).Value = soChan;
                                            }
                                            Worksheet.Cell(row, (icol1 + 11)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 11)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 11)).Style.Alignment.WrapText = true;

                                            icol++;
                                            int ThuHoi = item1.SoLuong - item1.ThuHoiTaiChe;
                                            Worksheet.Cell(row, (icol1 + 12)).Value = ThuHoi;
                                            Worksheet.Cell(row, (icol1 + 12)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 12)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 12)).Style.Alignment.WrapText = true;

                                            icol++;
                                            Worksheet.Cell(row, (icol1 + 13)).Value = item1.ThuHoiTaiChe;
                                            Worksheet.Cell(row, (icol1 + 13)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 13)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 13)).Style.Alignment.WrapText = true;

                                            icol++;
                                            Worksheet.Cell(row, (icol1 + 14)).Value = item1.GhiChu;
                                            Worksheet.Cell(row, (icol1 + 14)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 14)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 14)).Style.Alignment.WrapText = true;
                                        }
                                    }
                                    else
                                    {
                                        row++; stt++; icol = 1;
                                        int icol1 = 1; icol1++;
                                        if (item.IDTHDK == item1.THDKID)
                                        {
                                            icol++;
                                            if (item1.BHLDID == 10 || item1.BHLDID == 11)
                                            {
                                                Worksheet.Cell(row, (icol1 + 5)).Value = item1.TenBHLD + " " + "( " + item.TenPhongBan + " )";

                                            }
                                            else
                                            {
                                                Worksheet.Cell(row, (icol1 + 5)).Value = item1.TenBHLD;
                                            }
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
                                            if (item1.NgayNV == DateTime.Parse("0001/01/01"))
                                            {
                                                Worksheet.Cell(row, (icol1 + 8)).Value = "";
                                            }
                                            else
                                            {
                                                Worksheet.Cell(row, (icol1 + 8)).Value = item1.ThoiHanNTT.AddMonths(-(item1.ThoiHan));
                                            }
                                            Worksheet.Cell(row, (icol1 + 8)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 8)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 8)).Style.Alignment.WrapText = true;
                                            Worksheet.Cell(row, (icol1 + 8)).Style.DateFormat.Format = "dd/MM/yyyy";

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
                                                Worksheet.Cell(row, (icol1 + 10)).Value = item1.ThoiHanNTT;
                                            }
                                            Worksheet.Cell(row, (icol1 + 10)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 10)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 10)).Style.Alignment.WrapText = true;
                                            Worksheet.Cell(row, (icol1 + 10)).Style.DateFormat.Format = "dd/MM/yyyy";


                                            icol++;
                                            if (item1.NgayNV == DateTime.Parse("0001/01/01"))
                                            {
                                                Worksheet.Cell(row, (icol1 + 11)).Value = "";
                                            }
                                            else
                                            {
                                                DateTime ngayHienTai = DateTime.Now;
                                                DateTime ngayTru = (DateTime)item1.NgayNV;
                                                TimeSpan khoangThoiGian = ngayHienTai - ngayTru;
                                                double thang = khoangThoiGian.TotalDays / 30.0;
                                                double soChan = thang % 2 == 0 ? thang : Math.Ceiling(thang);

                                                Worksheet.Cell(row, (icol1 + 11)).Value = soChan;

                                            }

                                            Worksheet.Cell(row, (icol1 + 11)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 11)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 11)).Style.Alignment.WrapText = true;


                                            icol++;
                                            int ThuHoi = item1.SoLuong - item1.ThuHoiTaiChe;
                                            Worksheet.Cell(row, (icol1 + 12)).Value = ThuHoi;
                                            Worksheet.Cell(row, (icol1 + 12)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 12)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 12)).Style.Alignment.WrapText = true;

                                            icol++;
                                            Worksheet.Cell(row, (icol1 + 13)).Value = item1.ThuHoiTaiChe;
                                            Worksheet.Cell(row, (icol1 + 13)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 13)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 13)).Style.Alignment.WrapText = true;

                                            icol++;
                                            Worksheet.Cell(row, (icol1 + 14)).Value = item1.GhiChu;
                                            Worksheet.Cell(row, (icol1 + 14)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 14)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 14)).Style.Alignment.WrapText = true;
                                        }
                                    }
                                }


                            }

                        }
                    }
                    //row = row - 2;
                    Worksheet.Range("A7:P" + (row)).Style.Font.SetFontName("Times New Roman");
                    Worksheet.Range("A7:P" + (row)).Style.Font.SetFontSize(13);
                    Worksheet.Range("A7:P" + (row)).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    Worksheet.Range("A7:P" + (row)).Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                    Worksheet.Cell("A3").Value = "Ngày xuất file: " + DateTime.Now.Date.ToString("dd/MM/yyyy");
                    Workbook.SaveAs(fileNamemaunew);
                    //var IDPB = db_context.PhongBans.Where(x => x.IDPhongBan == IDPhongBan).FirstOrDefault();
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                    //string fileName = IDPB.TenPhongBan + ".xlsx";
                    string fileName = "Danh sách thu hồi" + ".xlsx";
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
                }
                else
                {

                    Worksheet.Cell("A1").Value = "Ngày xuất file: " + DateTime.Now.Date.ToString("dd/MM/yyyy");
                    Workbook.SaveAs(fileNamemaunew);
                    //var IDPB = db_context.PhongBans.Where(x => x.IDPhongBan == IDPhongBan).FirstOrDefault();
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                    string fileName = "Danh sách thu hồi" + ".xlsx";
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
                }
            }
            catch (Exception ex)
            {
                TempData["msg"] = "<script>alert('" + ex + "');window.location.href = '/Everyday/'</script>";
                return View(TempData);
            }
        }

        private List<PeriodicalperiodValidation> GetPeriodicalperiodMonthNew(int? ID, DateTime? begind, DateTime? endd, int? IDPhongBan)
        {
            var NhanVien = (from nv in db_context.NhanViens
                            select new NhanVienValidation
                            {
                                ID = (int)nv.ID,
                                HoTen = nv.MaNV + " : " + nv.HoTen
                            }).ToList();
            if (ID == null) ID = 0;
            ViewBag.NVList = new SelectList(NhanVien, "ID", "HoTen", ID);
            if (IDPhongBan == null)
            {
                IDPhongBan = 0;
            }
            if(IDPhongBan == 0)
            {
                var res = (from a in db_context.ThoiHanBHLDDKs
                           join ct in db_context.ThoiHanBHLDDKCTs on a.IDTHDK equals ct.THDKID into ulist2
                           from ct in ulist2.DefaultIfEmpty()
                           join bh in db_context.TrangBiDKs on ct.BHLDID equals bh.IDTBDK into ulist3
                           from bh in ulist3.DefaultIfEmpty()
                           join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                           join ns in db_context.NhanViens on a.NhanSuID equals ns.ID into ulist1
                           from ns in ulist1.DefaultIfEmpty()
                           join vt in db_context.ViTriTheoDinhBiens on a.VTLVID equals vt.IDVT into ulist4
                           from vt in ulist4.DefaultIfEmpty()
                           where (ct.IDSD == 2 && bh.Loai_ThuHoi == 1)
                           select new PeriodicalperiodValidation()
                           {
                               IDTHDK = a.IDTHDK,
                               NhanSuID = (int)a.NhanSuID,
                               MaNV = ns.MaNV,
                               HoTen = ns.HoTen,
                               PhongBanID = (int)a.PhongBanID,
                               TenPhongBan = pb.TenPhongBan,
                               VTLVID = (int?)a.VTLVID ?? default,
                               TenVTLV = vt.TenViTri
                           }).OrderByDescending(x => x.NhanSuID).Distinct().ToList();
                return res;
            }
            else
            {
                var res = (from a in db_context.ThoiHanBHLDDKs
                           join ct in db_context.ThoiHanBHLDDKCTs on a.IDTHDK equals ct.THDKID into ulist2
                           from ct in ulist2.DefaultIfEmpty()
                           join bh in db_context.TrangBiDKs on ct.BHLDID equals bh.IDTBDK into ulist3
                           from bh in ulist3.DefaultIfEmpty()
                           join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                           join ns in db_context.NhanViens on a.NhanSuID equals ns.ID into ulist1
                           from ns in ulist1.DefaultIfEmpty()
                           join vt in db_context.ViTriTheoDinhBiens on a.VTLVID equals vt.IDVT into ulist4
                           from vt in ulist4.DefaultIfEmpty()
                           where (ct.IDSD == 2 && bh.Loai_ThuHoi == 1 && a.PhongBanID == IDPhongBan)
                           select new PeriodicalperiodValidation()
                           {
                               IDTHDK = a.IDTHDK,
                               NhanSuID = (int)a.NhanSuID,
                               MaNV = ns.MaNV,
                               HoTen = ns.HoTen,
                               PhongBanID = (int)a.PhongBanID,
                               TenPhongBan = pb.TenPhongBan,
                               VTLVID = (int?)a.VTLVID ?? default,
                               TenVTLV = vt.TenViTri
                           }).OrderByDescending(x => x.NhanSuID).Distinct().ToList();
                return res;
            }
            //if (IDPhongBan == 0)
            //{
            //    var res = (from a in db_context.ThoiHanBHLDDKs
            //               join ct in db_context.ThoiHanBHLDDKCTs on a.IDTHDK equals ct.THDKID into ulist2
            //               from ct in ulist2.DefaultIfEmpty()
            //               join bh in db_context.TrangBiDKs on ct.BHLDID equals bh.IDTBDK into ulist3
            //               from bh in ulist3.DefaultIfEmpty()
            //               join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
            //               join ns in db_context.NhanViens on a.NhanSuID equals ns.ID into ulist1
            //               from ns in ulist1.DefaultIfEmpty()
            //               join to in db_context.ToTheoDinhBiens on a.ToID equals to.IDT into ulist5
            //               from to in ulist5.DefaultIfEmpty()
            //               join vt in db_context.ViTriTheoDinhBiens on a.VTLVID equals vt.IDVT into ulist4
            //               from vt in ulist4.DefaultIfEmpty()
            //               join px in db_context.PhanXuongTheoDinhBiens on a.PhanXuongID equals px.IDPX into ulist6
            //               from px in ulist6.DefaultIfEmpty()
            //               where (ct.IDSD == 2 && bh.Loai_ThuHoi == 1)
            //               select new PeriodicalperiodValidation()
            //               {
            //                   IDTHDK = a.IDTHDK,
            //                   NhanSuID = (int)a.NhanSuID,
            //                   MaNV = ns.MaNV,
            //                   HoTen = ns.HoTen,
            //                   NgayVaoLam = (DateTime?)a.NgayNhanViec ?? default,
            //                   NgayCapNhat = (DateTime?)ns.NgayCapNhat ?? default,
            //                   PhongBanID = (int)a.PhongBanID,
            //                   TenPhongBan = pb.TenPhongBan,
            //                   VTLVID = (int)a.VTLVID,
            //                   TenVTLV = vt.TenViTri ?? default,
            //                   ToID = (int?)a.ToID ?? default,
            //                   TenTo = to.TenTo ?? default,
            //                   PhanXuongID = (int?)a.PhanXuongID ?? default,
            //                   TenPhanXuong = px.TenPhanXuong ?? default,
            //                   PheDuyetID = (int?)a.PheDuyetID ?? default,
            //                   DBDKID = (int?)a.DBDKID ?? default,
            //               }).ToList();

            //    return res.ToList();
            //}
            //else
            //{

            //    var res = (from a in db_context.ThoiHanBHLDDKs
            //               join ct in db_context.ThoiHanBHLDDKCTs on a.IDTHDK equals ct.THDKID into ulist2
            //               from ct in ulist2.DefaultIfEmpty()
            //               join bh in db_context.TrangBiDKs on ct.BHLDID equals bh.IDTBDK into ulist3
            //               from bh in ulist3.DefaultIfEmpty()
            //               join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
            //               join ns in db_context.NhanViens on a.NhanSuID equals ns.ID into ulist1
            //               from ns in ulist1.DefaultIfEmpty()
            //               join to in db_context.ToTheoDinhBiens on a.ToID equals to.IDT into ulist5
            //               from to in ulist5.DefaultIfEmpty()
            //               join vt in db_context.ViTriTheoDinhBiens on a.VTLVID equals vt.IDVT into ulist4
            //               from vt in ulist4.DefaultIfEmpty()
            //               join px in db_context.PhanXuongTheoDinhBiens on a.PhanXuongID equals px.IDPX into ulist6
            //               from px in ulist6.DefaultIfEmpty()
            //               where (ct.IDSD == 2 && bh.Loai_ThuHoi == 1 && a.PhongBanID == IDPhongBan)
            //               select new PeriodicalperiodValidation()
            //               {
            //                   IDTHDK = a.IDTHDK,
            //                   NhanSuID = (int)a.NhanSuID,
            //                   MaNV = ns.MaNV,
            //                   HoTen = ns.HoTen,
            //                   NgayVaoLam = (DateTime?)a.NgayNhanViec ?? default,
            //                   NgayCapNhat = (DateTime?)ns.NgayCapNhat ?? default,
            //                   PhongBanID = (int)a.PhongBanID,
            //                   TenPhongBan = pb.TenPhongBan,
            //                   VTLVID = (int)a.VTLVID,
            //                   TenVTLV = vt.TenViTri ?? default,
            //                   ToID = (int?)a.ToID ?? default,
            //                   TenTo = to.TenTo ?? default,
            //                   PhanXuongID = (int?)a.PhanXuongID ?? default,
            //                   TenPhanXuong = px.TenPhanXuong ?? default,
            //                   PheDuyetID = (int?)a.PheDuyetID ?? default,
            //                   DBDKID = (int?)a.DBDKID ?? default,
            //               }).ToList();

            //    return res.ToList();
            //}
        }

        //public ActionResult Indes(int? page, string search,int? IDPhongBan)
        //{
        //    var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).SingleOrDefault();

        //    var pbt = db_context.PhongBans.Where(x => x.IDPhongBan == nd.NhanVien.IDPhongBan).SingleOrDefault();

        //    List<PhongBan> pb1 = db_context.PhongBans.ToList();
        //    if (IDPhongBan == null) IDPhongBan = 0;
        //    ViewBag.PBList = new SelectList(pb1, "IDPhongBan", "TenPhongBan", IDPhongBan);
        //    if(IDPhongBan == 0)
        //    {
        //        var res = (from a in db_context.ThoiHanBHLDDKs
        //                   join ct in db_context.ThoiHanBHLDDKCTs on a.IDTHDK equals ct.THDKID into ulist2
        //                   from ct in ulist2.DefaultIfEmpty()
        //                   join bh in db_context.TrangBiDKs on ct.BHLDID equals bh.IDTBDK into ulist3
        //                   from bh in ulist3.DefaultIfEmpty()
        //                   join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
        //                   join ns in db_context.NhanViens on a.NhanSuID equals ns.ID into ulist1
        //                   from ns in ulist1.DefaultIfEmpty()
        //                   join vt in db_context.ViTriTheoDinhBiens on a.VTLVID equals vt.IDVT into ulist4
        //                   from vt in ulist4.DefaultIfEmpty()
        //                   where (ct.IDSD == 2 && bh.Loai_ThuHoi == 1)
        //                   select new PeriodicalperiodValidation()
        //                   {
        //                       IDTHDK = a.IDTHDK,
        //                       NhanSuID = (int)a.NhanSuID,
        //                       MaNV = ns.MaNV,
        //                       HoTen = ns.HoTen,
        //                       PhongBanID = (int)a.PhongBanID,
        //                       TenPhongBan = pb.TenPhongBan,
        //                       VTLVID = (int?)a.VTLVID ?? default,
        //                       TenVTLV = vt.TenViTri
        //                   }).OrderByDescending(x => x.NhanSuID).Distinct().ToList();
        //        if (search != null)
        //        {
        //            res = res.Where(x => x.MaNV.Contains(search) || x.HoTen.Contains(search)).ToList();
        //        }

        //        if (page == null) page = 1;
        //        int pageSize = 30;
        //        int pageNumber = ((int)(page ?? 1));
        //        return View(res.OrderByDescending(x => x.NhanSuID).Distinct().ToList().ToPagedList(pageNumber, pageSize));
        //    }
        //    else
        //    {
        //        var res = (from a in db_context.ThoiHanBHLDDKs
        //                   join ct in db_context.ThoiHanBHLDDKCTs on a.IDTHDK equals ct.THDKID into ulist2
        //                   from ct in ulist2.DefaultIfEmpty()
        //                   join bh in db_context.TrangBiDKs on ct.BHLDID equals bh.IDTBDK into ulist3
        //                   from bh in ulist3.DefaultIfEmpty()
        //                   join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
        //                   join ns in db_context.NhanViens on a.NhanSuID equals ns.ID into ulist1
        //                   from ns in ulist1.DefaultIfEmpty()
        //                   join vt in db_context.ViTriTheoDinhBiens on a.VTLVID equals vt.IDVT into ulist4
        //                   from vt in ulist4.DefaultIfEmpty()
        //                   where (ct.IDSD == 2 && bh.Loai_ThuHoi == 1 && a.PhongBanID == IDPhongBan)
        //                   select new PeriodicalperiodValidation()
        //                   {
        //                       IDTHDK = a.IDTHDK,
        //                       NhanSuID = (int)a.NhanSuID,
        //                       MaNV = ns.MaNV,
        //                       HoTen = ns.HoTen,
        //                       PhongBanID = (int)a.PhongBanID,
        //                       TenPhongBan = pb.TenPhongBan,
        //                       VTLVID = (int?)a.VTLVID ?? default,
        //                       TenVTLV = vt.TenViTri
        //                   }).OrderByDescending(x => x.NhanSuID).Distinct().ToList();
        //        if (search != null)
        //        {
        //            res = res.Where(x => x.MaNV.Contains(search) || x.HoTen.Contains(search)).ToList();
        //        }

        //        if (page == null) page = 1;
        //        int pageSize = 30;
        //        int pageNumber = ((int)(page ?? 1));
        //        return View(res.OrderByDescending(x => x.NhanSuID).Distinct().ToList().ToPagedList(pageNumber, pageSize));
        //    }
            

        //}


        public ActionResult ExportToExcelNVM(int? ID, DateTime? begind, DateTime? endd, int? IDPhongBan)
        {
            try
            {

                string fileNamemau = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\BM_TheoDoiThuHoi.xlsx";
                string fileNamemaunew = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\BM_TheoDoiThuHoi_Temp.xlsx";
                XLWorkbook Workbook = new XLWorkbook(fileNamemau);
                IXLWorksheet Worksheet = Workbook.Worksheet("TH");
                List<PeriodicalperiodValidation> Data = GetPeriodicalperiodMonthNVM(ID, begind, endd, IDPhongBan);
                List<PeriodicalperiodDetaiValidation> Detai = null;
                List<PeriodicequipmentValidation> Equipment = GetEquipmentMonth();
                int row = 6, stt = 0, icol = 1;
                var Data_List = Data.OrderBy(x => x.MaNV).ToList();
                if (Data_List.Count > 0)
                {
                    string MNV = "";
                    foreach (var item in Data_List)
                    {
                        for (var i = 0; i < 1; i++)
                        {
                            Detai = GetDetaiMonth(item.IDTHDK).ToList();

                            foreach (var item1 in Detai)
                            {

                                if (MNV != item.MaNV || MNV == "")
                                {
                                    row++; stt++; icol = 1;
                                    Worksheet.Cell(row, icol).Value = item.MaNV;
                                    Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                    Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                    Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                                    MNV = item.MaNV;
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

                                    if (item.IDTHDK == item1.THDKID)
                                    {
                                        icol++;
                                        if (item1.BHLDID == 10 || item1.BHLDID == 11)
                                        {
                                            Worksheet.Cell(row, (icol1 + 5)).Value = item1.TenBHLD + " " + "( " + item.TenPhongBan + " )";

                                        }
                                        else
                                        {
                                            Worksheet.Cell(row, (icol1 + 5)).Value = item1.TenBHLD;
                                        }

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
                                        if (item1.NgayNV == DateTime.Parse("0001/01/01"))
                                        {
                                            Worksheet.Cell(row, (icol1 + 8)).Value = "";
                                        }
                                        else
                                        {
                                            Worksheet.Cell(row, (icol1 + 8)).Value = item1.ThoiHanNTT.AddMonths(-(item1.ThoiHan));
                                        }
                                        Worksheet.Cell(row, (icol1 + 8)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 8)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 8)).Style.Alignment.WrapText = true;
                                        Worksheet.Cell(row, (icol1 + 8)).Style.DateFormat.Format = "dd/MM/yyyy";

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
                                            Worksheet.Cell(row, (icol1 + 10)).Value = item1.ThoiHanNTT;
                                        }
                                        Worksheet.Cell(row, (icol1 + 10)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 10)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 10)).Style.Alignment.WrapText = true;
                                        Worksheet.Cell(row, (icol1 + 10)).Style.DateFormat.Format = "dd/MM/yyyy";


                                        icol++;
                                        if (item1.NgayNV == DateTime.Parse("0001/01/01"))
                                        {
                                            Worksheet.Cell(row, (icol1 + 11)).Value = "";
                                        }
                                        else
                                        {
                                            DateTime ngayHienTai = DateTime.Now;
                                            DateTime ngayTru = (DateTime)item1.NgayNV;
                                            TimeSpan khoangThoiGian = ngayHienTai - ngayTru;
                                            double thang = khoangThoiGian.TotalDays / 30.0;
                                            double soChan = thang % 2 == 0 ? thang : Math.Ceiling(thang);

                                            Worksheet.Cell(row, (icol1 + 11)).Value = soChan;
                                        }
                                        Worksheet.Cell(row, (icol1 + 11)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 11)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 11)).Style.Alignment.WrapText = true;

                                        icol++;
                                        
                                        Worksheet.Cell(row, (icol1 + 12)).Value = item1.ThuHoiTieuHuy;
                                        Worksheet.Cell(row, (icol1 + 12)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 12)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 12)).Style.Alignment.WrapText = true;

                                        icol++;
                                        Worksheet.Cell(row, (icol1 + 13)).Value = item1.ThuHoiTaiChe;
                                        Worksheet.Cell(row, (icol1 + 13)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 13)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 13)).Style.Alignment.WrapText = true;

                                        icol++;
                                        Worksheet.Cell(row, (icol1 + 14)).Value = item1.GhiChu;
                                        Worksheet.Cell(row, (icol1 + 14)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 14)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 14)).Style.Alignment.WrapText = true;
                                    }
                                }
                                else
                                {
                                    row++; stt++; icol = 1;
                                    int icol1 = 1; icol1++;
                                    if (item.IDTHDK == item1.THDKID)
                                    {
                                        icol++;
                                        if (item1.BHLDID == 10 || item1.BHLDID == 11)
                                        {
                                            Worksheet.Cell(row, (icol1 + 5)).Value = item1.TenBHLD + " " + "( " + item.TenPhongBan + " )";

                                        }
                                        else
                                        {
                                            Worksheet.Cell(row, (icol1 + 5)).Value = item1.TenBHLD;
                                        }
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
                                        if (item1.NgayNV == DateTime.Parse("0001/01/01"))
                                        {
                                            Worksheet.Cell(row, (icol1 + 8)).Value = "";
                                        }
                                        else
                                        {
                                            Worksheet.Cell(row, (icol1 + 8)).Value = item1.ThoiHanNTT.AddMonths(-(item1.ThoiHan));
                                        }
                                        Worksheet.Cell(row, (icol1 + 8)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 8)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 8)).Style.Alignment.WrapText = true;
                                        Worksheet.Cell(row, (icol1 + 8)).Style.DateFormat.Format = "dd/MM/yyyy";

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
                                            Worksheet.Cell(row, (icol1 + 10)).Value = item1.ThoiHanNTT;
                                        }
                                        Worksheet.Cell(row, (icol1 + 10)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 10)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 10)).Style.Alignment.WrapText = true;
                                        Worksheet.Cell(row, (icol1 + 10)).Style.DateFormat.Format = "dd/MM/yyyy";


                                        icol++;
                                        if (item1.NgayNV == DateTime.Parse("0001/01/01"))
                                        {
                                            Worksheet.Cell(row, (icol1 + 11)).Value = "";
                                        }
                                        else
                                        {
                                            DateTime ngayHienTai = DateTime.Now;
                                            DateTime ngayTru = (DateTime)item1.NgayNV;
                                            TimeSpan khoangThoiGian = ngayHienTai - ngayTru;
                                            double thang = khoangThoiGian.TotalDays / 30.0;
                                            double soChan = thang % 2 == 0 ? thang : Math.Ceiling(thang);

                                            Worksheet.Cell(row, (icol1 + 11)).Value = soChan;

                                        }

                                        Worksheet.Cell(row, (icol1 + 11)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 11)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 11)).Style.Alignment.WrapText = true;


                                        icol++;
                                        Worksheet.Cell(row, (icol1 + 12)).Value = item1.ThuHoiTieuHuy;
                                        Worksheet.Cell(row, (icol1 + 12)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 12)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 12)).Style.Alignment.WrapText = true;

                                        icol++;
                                        Worksheet.Cell(row, (icol1 + 13)).Value = item1.ThuHoiTaiChe;
                                        Worksheet.Cell(row, (icol1 + 13)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 13)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 13)).Style.Alignment.WrapText = true;

                                        icol++;
                                        Worksheet.Cell(row, (icol1 + 14)).Value = item1.GhiChu;
                                        Worksheet.Cell(row, (icol1 + 14)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 14)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 14)).Style.Alignment.WrapText = true;
                                    }
                                }

                            }

                        }
                    }
                    //row = row - 2;
                    Worksheet.Range("A7:P" + (row)).Style.Font.SetFontName("Times New Roman");
                    Worksheet.Range("A7:P" + (row)).Style.Font.SetFontSize(13);
                    Worksheet.Range("A7:P" + (row)).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    Worksheet.Range("A7:P" + (row)).Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                    Worksheet.Cell("A3").Value = "Ngày xuất file: " + DateTime.Now.Date.ToString("dd/MM/yyyy");
                    Workbook.SaveAs(fileNamemaunew);
                    //var IDPB = db_context.PhongBans.Where(x => x.IDPhongBan == IDPhongBan).FirstOrDefault();
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                    //string fileName = IDPB.TenPhongBan + ".xlsx";
                    string fileName = "Danh sách thu hồi" + ".xlsx";
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
                }
                else
                {

                    Worksheet.Cell("A1").Value = "Ngày xuất file: " + DateTime.Now.Date.ToString("dd/MM/yyyy");
                    Workbook.SaveAs(fileNamemaunew);
                    //var IDPB = db_context.PhongBans.Where(x => x.IDPhongBan == IDPhongBan).FirstOrDefault();
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                    string fileName = "Danh sách thu hồi" + ".xlsx";
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
                }
            }
            catch (Exception ex)
            {
                TempData["msg"] = "<script>alert('" + ex + "');window.location.href = '/Everyday/'</script>";
                return View(TempData);
            }
        }


        private List<PeriodicalperiodValidation> GetPeriodicalperiodMonthNVM(int? ID, DateTime? begind, DateTime? endd, int? IDPhongBan)
        {
            // Ensure ID is not null
            ID = ID ?? 0;

            // Get the list of employees
            var NhanVien = db_context.NhanViens
                .Select(nv => new NhanVienValidation
                {
                    ID = (int)nv.ID,
                    HoTen = nv.MaNV + " : " + nv.HoTen
                }).ToList();

            ViewBag.NVList = new SelectList(NhanVien, "ID", "HoTen", ID);


            string HPDQ = "HPDQ";
            if (IDPhongBan == null || IDPhongBan == 0)
            {
                var res = (from a in db_context.DinhBienNVs.Where(x => x.MaNV.Contains(HPDQ))
                           join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                           where (a.TinhTrangID == 3 && a.NgayXuat >= begind && a.NgayXuat <= endd)
                           select new PeriodicalperiodValidation()
                           {
                               IDTHDK = a.IDBDNV,
                               MaNV = a.MaNV,
                               HoTen = a.HoTen,
                               PhongBanID = (int?)a.PhongBanID ?? default,
                               TenPhongBan = pb.TenPhongBan,
                               VTLVID = (int?)a.VTLVID ?? default,
                               NgayNV = (DateTime?)a.NgayXuat ?? default,
                               IDTinhTrangLV = (int?)a.TinhTrangID ?? default
                           }).ToList();


                return res;
            }
            else
            {
                var res = (from a in db_context.DinhBienNVs.Where(x => x.MaNV.Contains(HPDQ))
                           join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                           where (a.TinhTrangID == 3 && a.PhongBanID == IDPhongBan && a.NgayXuat >= begind && a.NgayXuat <= endd)
                           select new PeriodicalperiodValidation()
                           {
                               IDTHDK = a.IDBDNV,
                               MaNV = a.MaNV,
                               HoTen = a.HoTen,
                               PhongBanID = (int?)a.PhongBanID ?? default,
                               TenPhongBan = pb.TenPhongBan,
                               VTLVID = (int?)a.VTLVID ?? default,
                               NgayNV = (DateTime?)a.NgayXuat ?? default,
                               IDTinhTrangLV = (int?)a.TinhTrangID ?? default
                           }).ToList();


                return res;
            }

            
        }


        public ActionResult Index_TH_NVM(int? page, string search, DateTime? begind, DateTime? endd, int? IDPhongBan)
        {
            List<PhongBan> pb1 = db_context.PhongBans.ToList();
            if (IDPhongBan == null) IDPhongBan = 0;
            ViewBag.PBList = new SelectList(pb1, "IDPhongBan", "TenPhongBan", IDPhongBan);

            if (search == null) search = "";
            ViewBag.search = search;
            string HPDQ = "HPDQ";
            
            var res = IDPhongBan ==0? (from a in db_context.DinhBienNVs.Where(x=>x.MaNV.Contains(HPDQ))
                       join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                       where (a.TinhTrangID == 3 && a.NgayXuat >= begind && a.NgayXuat <= endd)
                       select new StaffingValidation()
                       {
                           IDBDNV = a.IDBDNV,
                           MaNV = a.MaNV,
                           HoTen = a.HoTen,
                           NgaySinh = (DateTime?)a.NgaySinh ?? default,
                           PhongBanID = (int?)a.PhongBanID ?? default,
                           TenPhongBan = pb.TenPhongBan,
                           VTLVID = (int?)a.VTLVID ?? default,
                           NgayXuat = (DateTime?)a.NgayXuat ?? default,
                           TinhTrangID = (int?)a.TinhTrangID ?? default
                       }).ToList():
                       (from a in db_context.DinhBienNVs.Where(x => x.MaNV.Contains(HPDQ))
                        join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                        where (a.TinhTrangID == 3 && a.NgayXuat >= begind && a.NgayXuat <= endd && a.PhongBanID == IDPhongBan)
                        select new StaffingValidation()
                        {
                            IDBDNV = a.IDBDNV,
                            MaNV = a.MaNV,
                            HoTen = a.HoTen,
                            NgaySinh = (DateTime?)a.NgaySinh ?? default,
                            PhongBanID = (int?)a.PhongBanID ?? default,
                            TenPhongBan = pb.TenPhongBan,
                            VTLVID = (int?)a.VTLVID ?? default,
                            NgayXuat = (DateTime?)a.NgayXuat ?? default,
                            TinhTrangID = (int?)a.TinhTrangID ?? default
                        }).ToList();
            if (search != null)
            {
                res = res.Where(x => x.MaNV.Contains(search) || x.HoTen.Contains(search)).ToList();
            }
            if (page == null) page = 1;
            int pageSize = 20;
            int pageNumber = ((int)(page ?? 1));

            return View(res.OrderBy(x => x.IDBDNV).ToList().ToPagedList(pageNumber, pageSize));
        }

        //public ActionResult Index_TH_SVTT(int? page, string search)
        //{

        //    if (search == null) search = "";
        //    ViewBag.search = search;
        //    string SVTT = "SVTT";

        //    var res = (from a in db_context.DinhBienNVs.Where(x=>x.MaNV.Contains(SVTT))
        //               join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
        //               where (a.TinhTrangID == 3)
        //               select new StaffingValidation()
        //               {
        //                   IDBDNV = a.IDBDNV,
        //                   MaNV = a.MaNV,
        //                   HoTen = a.HoTen,
        //                   NgaySinh = (DateTime?)a.NgaySinh ?? default,
        //                   PhongBanID = (int?)a.PhongBanID ?? default,
        //                   TenPhongBan = pb.TenPhongBan,
        //                   VTLVID = (int?)a.VTLVID ?? default,
        //                   NgayXuat = (DateTime?)a.NgayXuat ?? default,
        //                   TinhTrangID = (int?)a.TinhTrangID ?? default
        //               }).ToList();
        //    if (search != null)
        //    {
        //        res = res.Where(x => x.MaNV.Contains(search) || x.HoTen.Contains(search)).ToList();
        //    }
        //    if (page == null) page = 1;
        //    int pageSize = 20;
        //    int pageNumber = ((int)(page ?? 1));

        //    return View(res.OrderBy(x => x.IDBDNV).ToList().ToPagedList(pageNumber, pageSize));
        //}

        public ActionResult ImportExcel()
        {
            return PartialView();
        }

        [HttpPost]
        public ActionResult ImportExcel(PeriodicalperiodValidation _DO)
        {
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
                    int dtc = 6;
                    try
                    {
                            for (int i = 6; i < dt.Rows.Count; i++)
                            {
                                dtc++;
                                string NhanVien = dt.Rows[i][0].ToString().Trim();
                                var NV = db_context.NhanViens.Where(x => x.MaNV == NhanVien).FirstOrDefault();
                                if (NV == null)
                                {
                                    TempData["msgError"] = "<script>alert('Có lỗi khi import: Vui lòng kiểm tra thông tin CBNV: " + NhanVien + ". Tại dòng " + (i + 1) + "');</script>";
                                    return RedirectToAction("Indes", "Recall");
                                }
                                string tenBHLD = dt.Rows[i][5].ToString().Trim();
                                var bhld = db_context.TrangBiDKs.Where(x => x.TenTrangBi == tenBHLD).FirstOrDefault();
                                if (bhld == null)
                                {
                                    TempData["msgError"] = "<script>alert('Có lỗi khi import: Vui lòng kiểm tra thông tin BHLĐ: " + tenBHLD + ". Tại dòng " + (i + 1) + "');</script>";
                                    return RedirectToAction("Indes", "Recall");
                                }
                            string tenSize = dt.Rows[i][6].ToString().Trim();
                            var size = db_context.Sizes.Where(x => x.TenSize == tenSize).FirstOrDefault();
                            if (bhld == null)
                            {
                                TempData["msgError"] = "<script>alert('Có lỗi khi import: Vui lòng kiểm tra thông tin size: " + tenSize + ". Tại dòng " + (i + 1) + "');</script>";
                                return RedirectToAction("Indes", "Recall");
                            }

                            string dateString = dt.Rows[i][4].ToString().Trim();
                                string format = "dd-MM-yyyy";
                                DateTime ngayTra = DateTime.ParseExact(dateString, format, null);
                                int soLuong = int.Parse(dt.Rows[i][7].ToString().Trim());
                                int soLuongTH = int.Parse(dt.Rows[i][8].ToString().Trim());
                                int soLuongTC = int.Parse(dt.Rows[i][9].ToString().Trim());
                                string ghiChu = dt.Rows[i][10].ToString().Trim();

                            if(soLuong!= soLuongTC+ soLuongTH)
                            {
                                TempData["msgError"] = "<script>alert('Có lỗi khi import: Vui lòng kiểm tra thông tin số lượng. Tại dòng " + (i + 1) + "');</script>";
                                return RedirectToAction("Indes", "Recall");
                            }

                            CapNhatThuHoi capNhatThuHoi = new CapNhatThuHoi();
                                capNhatThuHoi.id = 0;
                                capNhatThuHoi.id_bhld = bhld.IDTBDK;
                                capNhatThuHoi.ngay_cap_nhat = ngayTra;
                                capNhatThuHoi.so_luong = soLuong;
                                capNhatThuHoi.so_luong_tieu_huy = soLuongTH;
                                capNhatThuHoi.so_luong_tai_che = soLuongTC;
                                capNhatThuHoi.ghi_chu = ghiChu;
                                capNhatThuHoi.thoi_gian_cap_nhat = DateTime.Now;
                                capNhatThuHoi.thoi_gian_khoi_tao = DateTime.Now;
                                capNhatThuHoi.loai_thu_hoi = 1;
                                capNhatThuHoi.id_nhan_vien = NV.ID;
                                capNhatThuHoi.size = size.TBID;
                                db_context.CapNhatThuHois.Add(capNhatThuHoi);
                                db_context.SaveChanges();
                                TempData["msgSuccess"] = "<script>alert('Import dữ liệu thành công " + dtc + " dòng');</script>";

                            }
                    }
                    catch (Exception ex)
                    {
                        TempData["msgError"] = "<script>alert('Có lỗi khi import: Vui lòng kiểm tra lại dòng " + dtc + "');</script>";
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

            return RedirectToAction("Indes", "Recall");
        }

  
        public ActionResult Indes(int? page, string search, DateTime? begind, DateTime? endd, int? IDPhongBan)
        {
            List<PhongBan> pb1 = db_context.PhongBans.ToList();
            if (IDPhongBan == null) IDPhongBan = 0;
            ViewBag.PBList = new SelectList(pb1, "IDPhongBan", "TenPhongBan", IDPhongBan);

            var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).SingleOrDefault();

            var pbt = db_context.PhongBans.Where(x => x.IDPhongBan == nd.NhanVien.IDPhongBan).SingleOrDefault();
            if(begind == null || endd == null)
            {

                var res = (from a in db_context.CapNhatThuHois
                           join ns in db_context.NhanViens on a.id_nhan_vien equals ns.ID into ulist1
                           from ns in ulist1.DefaultIfEmpty()
                           join pb in db_context.PhongBans on ns.IDPhongBan equals pb.IDPhongBan into ulist2
                           from pb in ulist2.DefaultIfEmpty()
                           join bhld in db_context.TrangBiDKs on a.id_bhld equals bhld.IDTBDK into ulist3
                           from bhld in ulist3.DefaultIfEmpty()
                           join size in db_context.Sizes on a.size equals size.IDSize into ulist4
                           from size in ulist4.DefaultIfEmpty()
                           where (a.loai_thu_hoi == 1 && a.ngay_cap_nhat >= DateTime.Today && a.ngay_cap_nhat <= DateTime.Today)
                           select new GetCapNhatThuHoiModel()
                           {
                               id = a.id,
                               id_nhan_vien = a.id_nhan_vien ?? default,
                               ma_nhan_vien = ns.MaNV,
                               ho_ten = ns.HoTen,
                               phong_ban = pb.TenPhongBan ?? default,
                               id_bhld = a.id_bhld ?? default,
                               ten_bhld = bhld.TenTrangBi,
                               ngay_cap_nhat = a.ngay_cap_nhat ?? default,
                               ghi_chu = a.ghi_chu,
                               so_luong = a.so_luong ?? 0,
                               so_luong_tai_che = a.so_luong_tai_che ?? 0,
                               so_luong_tieu_huy = a.so_luong_tieu_huy ?? 0,
                               size = size == null ? "" : size.TenSize,



                           }).OrderByDescending(x => x.ma_nhan_vien).ToList();
                if (search != null)
                {
                    res = res.Where(x => (x.ma_nhan_vien.Contains(search) || x.ho_ten.Contains(search))).ToList();
                }

                if (page == null) page = 1;
                int pageSize = 30;
                int pageNumber = ((int)(page ?? 1));
                return View(res.ToList().ToPagedList(pageNumber, pageSize));
            }
            else {
                if (IDPhongBan == null || IDPhongBan == 0)
                {
                    var res = (from a in db_context.CapNhatThuHois
                               join ns in db_context.NhanViens on a.id_nhan_vien equals ns.ID into ulist1
                               from ns in ulist1.DefaultIfEmpty()
                               join pb in db_context.PhongBans on ns.IDPhongBan equals pb.IDPhongBan into ulist2
                               from pb in ulist2.DefaultIfEmpty()
                               join bhld in db_context.TrangBiDKs on a.id_bhld equals bhld.IDTBDK into ulist3
                               from bhld in ulist3.DefaultIfEmpty()
                               join size in db_context.Sizes on a.size equals size.IDSize into ulist4
                               from size in ulist4.DefaultIfEmpty()
                               where (a.ngay_cap_nhat >= begind && a.ngay_cap_nhat <= endd && a.loai_thu_hoi == 1)
                               select new GetCapNhatThuHoiModel()
                               {
                                   id = a.id,
                                   id_nhan_vien = a.id_nhan_vien ?? default,
                                   ma_nhan_vien = ns.MaNV,
                                   ho_ten = ns.HoTen,
                                   phong_ban = pb.TenPhongBan ?? default,
                                   id_bhld = a.id_bhld ?? default,
                                   ten_bhld = bhld.TenTrangBi,
                                   ngay_cap_nhat = a.ngay_cap_nhat ?? default,
                                   ghi_chu = a.ghi_chu,
                                   so_luong = a.so_luong ?? 0,
                                   so_luong_tai_che = a.so_luong_tai_che ?? 0,
                                   so_luong_tieu_huy = a.so_luong_tieu_huy ?? 0,
                                   size = size == null ? "" : size.TenSize,



                               }).OrderByDescending(x => x.ma_nhan_vien).ToList();
                    if (search != null)
                    {
                        res = res.Where(x => (x.ma_nhan_vien.Contains(search) || x.ho_ten.Contains(search))).ToList();
                    }

                    if (page == null) page = 1;
                    int pageSize = 30;
                    int pageNumber = ((int)(page ?? 1));
                    return View(res.ToList().ToPagedList(pageNumber, pageSize));
                }
                else
                {

                    var res = (from a in db_context.CapNhatThuHois
                               join ns in db_context.NhanViens on a.id_nhan_vien equals ns.ID into ulist1
                               from ns in ulist1.DefaultIfEmpty()
                               join pb in db_context.PhongBans on ns.IDPhongBan equals pb.IDPhongBan into ulist2
                               from pb in ulist2.DefaultIfEmpty()
                               join bhld in db_context.TrangBiDKs on a.id_bhld equals bhld.IDTBDK into ulist3
                               from bhld in ulist3.DefaultIfEmpty()
                               join size in db_context.Sizes on a.size equals size.IDSize into ulist4
                               from size in ulist4.DefaultIfEmpty()
                               where (a.ngay_cap_nhat >= begind && a.ngay_cap_nhat <= endd && ns.IDPhongBan == IDPhongBan && a.loai_thu_hoi == 1)
                               select new GetCapNhatThuHoiModel()
                               {
                                   id = a.id,
                                   id_nhan_vien = a.id_nhan_vien ?? default,
                                   ma_nhan_vien = ns.MaNV,
                                   ho_ten = ns.HoTen,
                                   phong_ban = pb.TenPhongBan ?? default,
                                   id_bhld = a.id_bhld ?? default,
                                   ten_bhld = bhld.TenTrangBi,
                                   ngay_cap_nhat = a.ngay_cap_nhat ?? default,
                                   ghi_chu = a.ghi_chu,
                                   so_luong = a.so_luong ?? 0,
                                   so_luong_tai_che = a.so_luong_tai_che ?? 0,
                                   so_luong_tieu_huy = a.so_luong_tieu_huy ?? 0,
                                   size = size == null ? "" : size.TenSize,
                               }).OrderByDescending(x => x.ma_nhan_vien).ToList();
                    if (search != null)
                    {
                        res = res.Where(x => (x.ma_nhan_vien.Contains(search) || x.ho_ten.Contains(search))).ToList();
                    }

                    if (page == null) page = 1;
                    int pageSize = 30;
                    int pageNumber = ((int)(page ?? 1));
                    return View(res.ToList().ToPagedList(pageNumber, pageSize));
                }
            }
            



        }

        public ActionResult Delete(int id, int? page, DateTime? begind, DateTime? endd, int? PhongBanID)
        {
            
            try
            {

                var capPhat = db_context.CapNhatThuHois.Where(x => x.id == id).FirstOrDefault();
                if(capPhat != null)
                {
                    db_context.CapNhatThuHois.Remove(capPhat);
                    db_context.SaveChanges();
                    TempData["msgError"] = "<script>alert('Xóa dữ liệu thành công');</script>";
                }
                else
                {
                    TempData["msgError"] = "<script>alert('Xóa dữ liệu thất bại');</script>";
                }

                
            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Xóa dữ liệu thất bại');</script>";
            }
            return RedirectToAction("Indes", "Recall", new { page = page, begind = begind, endd = endd, IDPhongBan = PhongBanID });
        }
        public ActionResult Update(int id)
        {
            var res = db_context.CapNhatThuHois.FirstOrDefault(x => x.id == id);
            PeriodicalperiodDetaiValidation DO = new PeriodicalperiodDetaiValidation();
            DO.IDTHDDKCT = res.id;
            DO.THDKID = 11;
            DO.BHLDID = 1;
            DO.ThoiHan = 1;
            DO.NgayNV = (DateTime?)res.ngay_cap_nhat ?? default;
            DO.ThoiHanNTT = (DateTime?)res.ngay_cap_nhat ?? default;
            DO.SoLuong = (int)res.so_luong;
            DO.Size = 1;
            DO.GhiChu = res.ghi_chu;
            DO.VatTuID = 1;
            DO.SoLuongThuHoi = (int?)res.so_luong ?? default;
            DO.ThuHoiTaiChe = (int?)res.so_luong_tai_che ?? default;
            DO.ThuHoiTieuHuy = (int?)res.so_luong_tieu_huy ?? default;

            return PartialView(DO);
        }

        [HttpPost]
        public ActionResult Update(PeriodicalperiodDetaiValidation _DO, int id)
        {

            try
            {
                var res = db_context.CapNhatThuHois.FirstOrDefault(x => x.id == id);
                if (res != null)
                {
                    int check = _DO.ThuHoiTaiChe + _DO.ThuHoiTieuHuy;
                    int sl = _DO.SoLuongThuHoi;

                    
                        res.so_luong = sl;
                        res.so_luong_tai_che = _DO.ThuHoiTaiChe;
                        res.so_luong_tieu_huy = _DO.ThuHoiTieuHuy;
                        res.ghi_chu = _DO.GhiChu;
                        db_context.CapNhatThuHois.AddOrUpdate(res);
                        db_context.SaveChanges();
                        TempData["msgSuccess"] = "<script>alert('Cập nhập thành công');</script>";
                    
                }
                else
                {
                    TempData["msgSuccess"] = "<script>alert('Cập nhập thất bại');</script>";
                }


            }
            catch (Exception e)
            {
                TempData["msgSuccess"] = "<script>alert('Cập nhập thất bại " + e.Message + " ');</script>";
            }
            return RedirectToAction("Indes", "Recall");
        }


        public ActionResult ExportToExcelThuHoi(int? ID, DateTime? begind, DateTime? endd, int? IDPhongBan)
        {
            try
            {

                string fileNamemau = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\BM_TheoDoiThuHoi.xlsx";
                string fileNamemaunew = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\BM_TheoDoiThuHoi_Temp.xlsx";
                XLWorkbook Workbook = new XLWorkbook(fileNamemau);
                IXLWorksheet Worksheet = Workbook.Worksheet("TH");


                var res = (begind == null || endd == null) ? (from a in db_context.CapNhatThuHois
                           join ns in db_context.NhanViens on a.id_nhan_vien equals ns.ID into ulist1
                           from ns in ulist1.DefaultIfEmpty()
                           join pb in db_context.PhongBans on ns.IDPhongBan equals pb.IDPhongBan into ulist2
                           from pb in ulist2.DefaultIfEmpty()
                           join bhld in db_context.TrangBiDKs on a.id_bhld equals bhld.IDTBDK into ulist3
                           from bhld in ulist3.DefaultIfEmpty()
                           join size in db_context.Sizes on a.size equals size.IDSize into ulist4
                           from size in ulist4.DefaultIfEmpty()
                           where (a.loai_thu_hoi == 1)
                           select new GetCapNhatThuHoiModel()
                           {
                               id = a.id,
                               id_nhan_vien = a.id_nhan_vien ?? default,
                               ma_nhan_vien = ns.MaNV,
                               ho_ten = ns.HoTen,
                               phong_ban = pb.TenPhongBan ?? default,
                               id_bhld = a.id_bhld ?? default,
                               ten_bhld = bhld.TenTrangBi,
                               ngay_cap_nhat = a.ngay_cap_nhat ?? default,
                               ghi_chu = a.ghi_chu,
                               so_luong = a.so_luong ?? 0,
                               so_luong_tai_che = a.so_luong_tai_che ?? 0,
                               so_luong_tieu_huy = a.so_luong_tieu_huy ?? 0,
                               size = size == null ? "" : size.TenSize,



                           }).OrderByDescending(x => x.ma_nhan_vien).ToList():
                           (IDPhongBan == null || IDPhongBan == 0)?
                           (from a in db_context.CapNhatThuHois
                            join ns in db_context.NhanViens on a.id_nhan_vien equals ns.ID into ulist1
                            from ns in ulist1.DefaultIfEmpty()
                            join pb in db_context.PhongBans on ns.IDPhongBan equals pb.IDPhongBan into ulist2
                            from pb in ulist2.DefaultIfEmpty()
                            join bhld in db_context.TrangBiDKs on a.id_bhld equals bhld.IDTBDK into ulist3
                            from bhld in ulist3.DefaultIfEmpty()
                            join size in db_context.Sizes on a.size equals size.IDSize into ulist4
                            from size in ulist4.DefaultIfEmpty()
                            where (a.ngay_cap_nhat >= begind && a.ngay_cap_nhat <= endd && a.loai_thu_hoi == 1)
                            select new GetCapNhatThuHoiModel()
                            {
                                id = a.id,
                                id_nhan_vien = a.id_nhan_vien ?? default,
                                ma_nhan_vien = ns.MaNV,
                                ho_ten = ns.HoTen,
                                phong_ban = pb.TenPhongBan ?? default,
                                id_bhld = a.id_bhld ?? default,
                                ten_bhld = bhld.TenTrangBi,
                                ngay_cap_nhat = a.ngay_cap_nhat ?? default,
                                ghi_chu = a.ghi_chu,
                                so_luong = a.so_luong ?? 0,
                                so_luong_tai_che = a.so_luong_tai_che ?? 0,
                                so_luong_tieu_huy = a.so_luong_tieu_huy ?? 0,
                                size = size == null ? "" : size.TenSize,



                            }).OrderByDescending(x => x.ma_nhan_vien).ToList():
                              (from a in db_context.CapNhatThuHois
                                        join ns in db_context.NhanViens on a.id_nhan_vien equals ns.ID into ulist1
                                        from ns in ulist1.DefaultIfEmpty()
                                        join pb in db_context.PhongBans on ns.IDPhongBan equals pb.IDPhongBan into ulist2
                                        from pb in ulist2.DefaultIfEmpty()
                                        join bhld in db_context.TrangBiDKs on a.id_bhld equals bhld.IDTBDK into ulist3
                                        from bhld in ulist3.DefaultIfEmpty()
                                       join size in db_context.Sizes on a.size equals size.IDSize into ulist4
                                       from size in ulist4.DefaultIfEmpty()
                                       where (a.ngay_cap_nhat >= begind && a.ngay_cap_nhat <= endd && ns.IDPhongBan == IDPhongBan && a.loai_thu_hoi == 1)
                                        select new GetCapNhatThuHoiModel()
                                        {
                                            id = a.id,
                                            id_nhan_vien = a.id_nhan_vien ?? default,
                                            ma_nhan_vien = ns.MaNV,
                                            ho_ten = ns.HoTen,
                                            phong_ban = pb.TenPhongBan ?? default,
                                            id_bhld = a.id_bhld ?? default,
                                            ten_bhld = bhld.TenTrangBi,
                                            ngay_cap_nhat = a.ngay_cap_nhat ?? default,
                                            ghi_chu = a.ghi_chu,
                                            so_luong = a.so_luong ?? 0,
                                            so_luong_tai_che = a.so_luong_tai_che ?? 0,
                                            so_luong_tieu_huy = a.so_luong_tieu_huy ?? 0,
                                            size = size == null ? "" : size.TenSize,
                                        }).OrderByDescending(x => x.ma_nhan_vien).ToList();

              
            
                   int row = 6, stt = 0, icol = 1;
                var Data_List = res.OrderBy(x => x.ma_nhan_vien).ToList();
                if (res.Count > 0)
                {
                    Worksheet.Cell(4,12).Value = "Thời gian trả đồ";
                       foreach (var item in Data_List)
                    {
                        
                        row++; stt++; icol = 1;
                        Worksheet.Cell(row, icol).Value = item.ma_nhan_vien;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;


                        icol++;
                        Worksheet.Cell(row, icol).Value = item.ho_ten;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                        //Worksheet.Range(row, icol, (row + ChiTiet.Count), icol).Merge();

                        icol++;
                        Worksheet.Cell(row, icol).Value = item.phong_ban;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                        //Worksheet.Range(row, icol, (row + ChiTiet.Count), icol).Merge();

                        icol++;
                        Worksheet.Cell(row, icol).Value = "";
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                        //Worksheet.Range(row, icol, (row + ChiTiet.Count), icol).Merge();

                        icol++;
                        Worksheet.Cell(row, icol).Value = "";
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                        //Worksheet.Range(row, icol, (row + ChiTiet.Count), icol).Merge();

                        icol++;
                        Worksheet.Cell(row, icol).Value = "";
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                        //Worksheet.Range(row, icol, (row + ChiTiet.Count), icol).Merge();
                        //}
                        icol++;
                        Worksheet.Cell(row, icol).Value = item.ten_bhld;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                        //Worksheet.Range(row, icol, (row + ChiTiet.Count), icol).Merge();
                        icol++;
                        Worksheet.Cell(row, icol).Value = item.so_luong.ToString();
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                        //Worksheet.Range(row, icol, (row + ChiTiet.Count), icol).Merge();
                        icol++;
                        Worksheet.Cell(row, icol).Value = item.size ;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                        //Worksheet.Range(row, icol, (row + ChiTiet.Count), icol).Merge();
                        icol++;
                        Worksheet.Cell(row, icol).Value = "";
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                        icol++;
                        Worksheet.Cell(row, icol).Value = "";
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                        //Worksheet.Range(row, icol, (row + ChiTiet.Count), icol).Merge();
                        icol++;
                        Worksheet.Cell(row, icol).Value = item.ngay_cap_nhat.ToString("dd-MM-yyyy");
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                        //Worksheet.Range(row, icol, (row + ChiTiet.Count), icol).Merge();
                        icol++;
                        Worksheet.Cell(row, icol).Value = "";
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                        icol++;
                        Worksheet.Cell(row, icol).Value = item.so_luong_tieu_huy.ToString();
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                        //Worksheet.Range(row, icol, (row + ChiTiet.Count), icol).Merge();
                        icol++;
                        Worksheet.Cell(row, icol).Value = item.so_luong_tai_che.ToString();
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                        //Worksheet.Range(row, icol, (row + ChiTiet.Count), icol).Merge();
                        icol++;
                        Worksheet.Cell(row, icol).Value = item.ghi_chu;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                        //Worksheet.Range(row, icol, (row + ChiTiet.Count), icol).Merge();

                    }
                    //row = row - 2;
                    Worksheet.Range("A7:P" + (row)).Style.Font.SetFontName("Times New Roman");
                    Worksheet.Range("A7:P" + (row)).Style.Font.SetFontSize(13);
                    Worksheet.Range("A7:P" + (row)).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    Worksheet.Range("A7:P" + (row)).Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                    Worksheet.Cell("A3").Value = "Ngày xuất file: " + DateTime.Now.Date.ToString("dd/MM/yyyy");
                    Workbook.SaveAs(fileNamemaunew);
                    //var IDPB = db_context.PhongBans.Where(x => x.IDPhongBan == IDPhongBan).FirstOrDefault();
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                    //string fileName = IDPB.TenPhongBan + ".xlsx";
                    string fileName = "Danh sách thu hồi" + ".xlsx";
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
                }
                else
                {

                    Worksheet.Cell("A1").Value = "Ngày xuất file: " + DateTime.Now.Date.ToString("dd/MM/yyyy");
                    Workbook.SaveAs(fileNamemaunew);
                    //var IDPB = db_context.PhongBans.Where(x => x.IDPhongBan == IDPhongBan).FirstOrDefault();
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                    string fileName = "Danh sách thu hồi" + ".xlsx";
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
                }
            }
            catch (Exception ex)
            {
                TempData["msg"] = "<script>alert('" + ex + "');window.location.href = '/Everyday/'</script>";
                return View(TempData);
            }
        }


        public ActionResult ImportExcel_SVTT()
        {
            return PartialView();
        }

        [HttpPost]
        public ActionResult ImportExcelSVTT(PeriodicalperiodValidation _DO)
        {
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
                    int dtc = 6;
                    try
                    {
                        for (int i = 6; i < dt.Rows.Count; i++)
                        {
                            dtc++;
                            
                            string tenBP = dt.Rows[i][2].ToString().Trim();
                            var pb = db_context.PhongBans.Where(x => x.TenPhongBan == tenBP).FirstOrDefault();
                            if (pb == null)
                            {
                                TempData["msgError"] = "<script>alert('Có lỗi khi import: Vui lòng kiểm tra thông tin phòng ban: " + tenBP + ". Tại dòng " + (i + 1) + "');</script>";
                                return RedirectToAction("Indes", "Recall");
                            }
                            string tenBHLD = dt.Rows[i][5].ToString().Trim();
                            var bhld = db_context.TrangBiDKs.Where(x => x.TenTrangBi == tenBHLD).FirstOrDefault();
                            if (bhld == null)
                            {
                                TempData["msgError"] = "<script>alert('Có lỗi khi import: Vui lòng kiểm tra thông tin BHLĐ: " + tenBHLD + ". Tại dòng " + (i + 1) + "');</script>";
                                return RedirectToAction("Indes", "Recall");
                            }
                            string tenSize = dt.Rows[i][6].ToString().Trim();
                            var size = db_context.Sizes.Where(x => x.TenSize == tenSize).FirstOrDefault();
                            if (bhld == null)
                            {
                                TempData["msgError"] = "<script>alert('Có lỗi khi import: Vui lòng kiểm tra thông tin size: " + tenSize + ". Tại dòng " + (i + 1) + "');</script>";
                                return RedirectToAction("Indes", "Recall");
                            }

                            string dateString = dt.Rows[i][4].ToString().Trim();
                            string format = "dd-MM-yyyy";
                            DateTime ngayTra = DateTime.ParseExact(dateString, format, null);
                            int soLuong = int.Parse(dt.Rows[i][7].ToString().Trim());
                            
                            int soLuongTH = int.Parse(dt.Rows[i][8].ToString().Trim());
                            int soLuongTC = int.Parse(dt.Rows[i][9].ToString().Trim());
                            string ghiChu = dt.Rows[i][10].ToString().Trim();
                            string maNV = dt.Rows[i][0].ToString().Trim();
                            string hoTen = dt.Rows[i][1].ToString().Trim();

                            if (soLuong != soLuongTC + soLuongTH)
                            {
                                TempData["msgError"] = "<script>alert('Có lỗi khi import: Vui lòng kiểm tra thông tin số lượng. Tại dòng " + (i + 1) + "');</script>";
                                return RedirectToAction("Indes", "Recall");
                            }

                            CapNhatThuHoiSVTT capNhatThuHoi = new CapNhatThuHoiSVTT();
                            capNhatThuHoi.id = 0;
                            capNhatThuHoi.id_bhld = bhld.IDTBDK;
                            capNhatThuHoi.ngay_cap_nhat = ngayTra;
                            capNhatThuHoi.so_luong = soLuong;
                            capNhatThuHoi.so_luong_tieu_huy = soLuongTH;
                            capNhatThuHoi.so_luong_tai_che = soLuongTC;
                            capNhatThuHoi.ghi_chu = ghiChu;
                            capNhatThuHoi.thoi_gian_cap_nhat = DateTime.Now;
                            capNhatThuHoi.thoi_gian_khoi_tao = DateTime.Now;
                            capNhatThuHoi.loai_thu_hoi = 1;
                            capNhatThuHoi.ma_nhan_vien = maNV;
                            capNhatThuHoi.phong_ban = pb.IDPhongBan;
                            capNhatThuHoi.ho_ten_nhan_vien = hoTen;
                            capNhatThuHoi.size = size.TBID;

                            db_context.CapNhatThuHoiSVTTs.Add(capNhatThuHoi);
                            db_context.SaveChanges();
                            TempData["msgSuccess"] = "<script>alert('Import dữ liệu thành công " + dtc + " dòng');</script>";

                        }
                    }
                    catch (Exception ex)
                    {
                        TempData["msgError"] = "<script>alert('Có lỗi khi import: Vui lòng kiểm tra lại dòng " + dtc + "');</script>";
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

            return RedirectToAction("Index_TH_SVTT", "Recall");
        }



        public ActionResult Index_TH_SVTT(int? page, string search, DateTime? begind, DateTime? endd, int? IDPhongBan)
        {
            List<PhongBan> pb1 = db_context.PhongBans.ToList();
            if (IDPhongBan == null) IDPhongBan = 0;
            ViewBag.PBList = new SelectList(pb1, "IDPhongBan", "TenPhongBan", IDPhongBan);

            var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).SingleOrDefault();

            var pbt = db_context.PhongBans.Where(x => x.IDPhongBan == nd.NhanVien.IDPhongBan).SingleOrDefault();
            if (begind == null || endd == null)
            {

                var res = (from a in db_context.CapNhatThuHoiSVTTs
                           join pb in db_context.PhongBans on a.phong_ban equals pb.IDPhongBan into ulist2
                           from pb in ulist2.DefaultIfEmpty()
                           join bhld in db_context.TrangBiDKs on a.id_bhld equals bhld.IDTBDK into ulist3
                           from bhld in ulist3.DefaultIfEmpty()
                           join size in db_context.Sizes on a.size equals size.IDSize into ulist4
                           from size in ulist4.DefaultIfEmpty()
                           where (a.loai_thu_hoi == 1 && a.ngay_cap_nhat >= DateTime.Today && a.ngay_cap_nhat <= DateTime.Today)
                           select new GetCapNhatThuHoiModel()
                           {
                               id = a.id,
                               id_nhan_vien = 0,
                               ma_nhan_vien = a.ma_nhan_vien,
                               ho_ten = a.ho_ten_nhan_vien,
                               phong_ban = pb.TenPhongBan ?? default,
                               id_bhld = a.id_bhld ?? default,
                               ten_bhld = bhld.TenTrangBi,
                               ngay_cap_nhat = a.ngay_cap_nhat ?? default,
                               ghi_chu = a.ghi_chu,
                               so_luong = a.so_luong ?? 0,
                               so_luong_tai_che = a.so_luong_tai_che ?? 0,
                               so_luong_tieu_huy = a.so_luong_tieu_huy ?? 0,
                               size = size == null ? "": size.TenSize,


                           }).OrderByDescending(x => x.ma_nhan_vien).ToList();
                if (search != null)
                {
                    res = res.Where(x => (x.ma_nhan_vien.Contains(search) || x.ho_ten.Contains(search))).ToList();
                }

                if (page == null) page = 1;
                int pageSize = 30;
                int pageNumber = ((int)(page ?? 1));
                return View(res.ToList().ToPagedList(pageNumber, pageSize));
            }
            else
            {
                if (IDPhongBan == null || IDPhongBan == 0)
                {
                    var res = (from a in db_context.CapNhatThuHoiSVTTs
                               join pb in db_context.PhongBans on a.phong_ban equals pb.IDPhongBan into ulist2
                               from pb in ulist2.DefaultIfEmpty()
                               join bhld in db_context.TrangBiDKs on a.id_bhld equals bhld.IDTBDK into ulist3
                               from bhld in ulist3.DefaultIfEmpty()
                               join size in db_context.Sizes on a.size equals size.IDSize into ulist4
                               from size in ulist4.DefaultIfEmpty()
                               where (a.ngay_cap_nhat >= begind && a.ngay_cap_nhat <= endd && a.loai_thu_hoi == 1)
                               select new GetCapNhatThuHoiModel()
                               {
                                   id = a.id,
                                   id_nhan_vien = 0,
                                   ma_nhan_vien = a.ma_nhan_vien,
                                   ho_ten = a.ho_ten_nhan_vien,
                                   phong_ban = pb.TenPhongBan ?? default,
                                   id_bhld = a.id_bhld ?? default,
                                   ten_bhld = bhld.TenTrangBi,
                                   ngay_cap_nhat = a.ngay_cap_nhat ?? default,
                                   ghi_chu = a.ghi_chu,
                                   so_luong = a.so_luong ?? 0,
                                   so_luong_tai_che = a.so_luong_tai_che ?? 0,
                                   so_luong_tieu_huy = a.so_luong_tieu_huy ?? 0,
                                   size = size == null ? "" : size.TenSize,

                               }).OrderByDescending(x => x.ma_nhan_vien).ToList();
                    if (search != null)
                    {
                        res = res.Where(x => (x.ma_nhan_vien.Contains(search) || x.ho_ten.Contains(search))).ToList();
                    }

                    if (page == null) page = 1;
                    int pageSize = 30;
                    int pageNumber = ((int)(page ?? 1));
                    return View(res.ToList().ToPagedList(pageNumber, pageSize));
                }
                else
                {

                    var res = (from a in db_context.CapNhatThuHoiSVTTs
                               join pb in db_context.PhongBans on a.phong_ban equals pb.IDPhongBan into ulist2
                               from pb in ulist2.DefaultIfEmpty()
                               join bhld in db_context.TrangBiDKs on a.id_bhld equals bhld.IDTBDK into ulist3
                               from bhld in ulist3.DefaultIfEmpty()
                               join size in db_context.Sizes on a.size equals size.IDSize into ulist4
                               from size in ulist4.DefaultIfEmpty()
                               where (a.ngay_cap_nhat >= begind && a.ngay_cap_nhat <= endd && a.phong_ban == IDPhongBan && a.loai_thu_hoi == 1)
                               select new GetCapNhatThuHoiModel()
                               {
                                   id = a.id,
                                   id_nhan_vien = 0,
                                   ma_nhan_vien = a.ma_nhan_vien,
                                   ho_ten = a.ho_ten_nhan_vien,
                                   phong_ban = pb.TenPhongBan ?? default,
                                   id_bhld = a.id_bhld ?? default,
                                   ten_bhld = bhld.TenTrangBi,
                                   ngay_cap_nhat = a.ngay_cap_nhat ?? default,
                                   ghi_chu = a.ghi_chu,
                                   so_luong = a.so_luong ?? 0,
                                   so_luong_tai_che = a.so_luong_tai_che ?? 0,
                                   so_luong_tieu_huy = a.so_luong_tieu_huy ?? 0,
                                   size = size == null ? "" : size.TenSize,
                               }).OrderByDescending(x => x.ma_nhan_vien).ToList();
                    if (search != null)
                    {
                        res = res.Where(x => (x.ma_nhan_vien.Contains(search) || x.ho_ten.Contains(search))).ToList();
                    }

                    if (page == null) page = 1;
                    int pageSize = 30;
                    int pageNumber = ((int)(page ?? 1));
                    return View(res.ToList().ToPagedList(pageNumber, pageSize));
                }
            }


        }

        public ActionResult DeleteSVTT(int id, int? page, DateTime? begind, DateTime? endd, int? PhongBanID)
        {

            try
            {

                var capPhat = db_context.CapNhatThuHoiSVTTs.Where(x => x.id == id).FirstOrDefault();
                if (capPhat != null)
                {
                    db_context.CapNhatThuHoiSVTTs.Remove(capPhat);
                    db_context.SaveChanges();
                    TempData["msgError"] = "<script>alert('Xóa dữ liệu thành công');</script>";
                }
                else
                {
                    TempData["msgError"] = "<script>alert('Xóa dữ liệu thất bại');</script>";
                }

            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Xóa dữ liệu thất bại');</script>";
            }
            return RedirectToAction("Index_TH_SVTT", "Recall", new { page = page, begind = begind, endd = endd, IDPhongBan = PhongBanID });
        }


        public ActionResult UpdateSVTT(int id)
        {
            var res = db_context.CapNhatThuHoiSVTTs.FirstOrDefault(x => x.id == id);
            PeriodicalperiodDetaiValidation DO = new PeriodicalperiodDetaiValidation();
            DO.IDTHDDKCT = res.id;
            DO.THDKID = 11;
            DO.BHLDID = 1;
            DO.ThoiHan = 1;
            DO.NgayNV = (DateTime?)res.ngay_cap_nhat ?? default;
            DO.ThoiHanNTT = (DateTime?)res.ngay_cap_nhat ?? default;
            DO.SoLuong = (int)res.so_luong;
            DO.Size = 1;
            DO.GhiChu = res.ghi_chu;
            DO.VatTuID = 1;
            DO.SoLuongThuHoi = (int?)res.so_luong ?? default;
            DO.ThuHoiTaiChe = (int?)res.so_luong_tai_che ?? default;
            DO.ThuHoiTieuHuy = (int?)res.so_luong_tieu_huy ?? default;

            return PartialView(DO);
        }

        [HttpPost]
        public ActionResult UpdateSVTT(PeriodicalperiodDetaiValidation _DO, int id)
        {

            try
            {
                var res = db_context.CapNhatThuHoiSVTTs.FirstOrDefault(x => x.id == id);
                if (res != null)
                {
                    
                        res.so_luong = _DO.ThuHoiTaiChe + _DO.ThuHoiTieuHuy;
                        res.so_luong_tai_che = _DO.ThuHoiTaiChe;
                        res.so_luong_tieu_huy = _DO.ThuHoiTieuHuy;
                        res.ghi_chu = _DO.GhiChu;
                        db_context.CapNhatThuHoiSVTTs.AddOrUpdate(res);
                        db_context.SaveChanges();
                        TempData["msgSuccess"] = "<script>alert('Cập nhập thành công');</script>";
                    
                }
                else
                {
                    TempData["msgSuccess"] = "<script>alert('Cập nhập thất bại');</script>";
                }


            }
            catch (Exception e)
            {
                TempData["msgSuccess"] = "<script>alert('Cập nhập thất bại " + e.Message + " ');</script>";
            }
            return RedirectToAction("Index_TH_SVTT", "Recall");
        }


        public ActionResult ExportToExcelThuHoiSVTT(int? ID, DateTime? begind, DateTime? endd, int? IDPhongBan)
        {
            try
            {

                string fileNamemau = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\BM_TheoDoiThuHoi.xlsx";
                string fileNamemaunew = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\BM_TheoDoiThuHoi_Temp.xlsx";
                XLWorkbook Workbook = new XLWorkbook(fileNamemau);
                IXLWorksheet Worksheet = Workbook.Worksheet("TH");


                var res = (begind == null || endd == null) ? (from a in db_context.CapNhatThuHoiSVTTs
                                                              join pb in db_context.PhongBans on a.phong_ban equals pb.IDPhongBan into ulist2
                                                              from pb in ulist2.DefaultIfEmpty()
                                                              join bhld in db_context.TrangBiDKs on a.id_bhld equals bhld.IDTBDK into ulist3
                                                              from bhld in ulist3.DefaultIfEmpty()
                                                              join size in db_context.Sizes on a.size equals size.IDSize into ulist4
                                                              from size in ulist4.DefaultIfEmpty()
                                                              where (a.loai_thu_hoi == 1)
                                                              select new GetCapNhatThuHoiModel()
                                                              {
                                                                  id = a.id,
                                                                  id_nhan_vien = 0,
                                                                  ma_nhan_vien = a.ma_nhan_vien,
                                                                  ho_ten = a.ho_ten_nhan_vien,
                                                                  phong_ban = pb.TenPhongBan ?? default,
                                                                  id_bhld = a.id_bhld ?? default,
                                                                  ten_bhld = bhld.TenTrangBi,
                                                                  ngay_cap_nhat = a.ngay_cap_nhat ?? default,
                                                                  ghi_chu = a.ghi_chu,
                                                                  so_luong = a.so_luong ?? 0,
                                                                  so_luong_tai_che = a.so_luong_tai_che ?? 0,
                                                                  so_luong_tieu_huy = a.so_luong_tieu_huy ?? 0,
                                                                  size = size == null ? "" : size.TenSize,


                                                              }).OrderByDescending(x => x.ma_nhan_vien).ToList() :
                           (IDPhongBan == null || IDPhongBan == 0) ?
                           (from a in db_context.CapNhatThuHoiSVTTs
                            join pb in db_context.PhongBans on a.phong_ban equals pb.IDPhongBan into ulist2
                            from pb in ulist2.DefaultIfEmpty()
                            join bhld in db_context.TrangBiDKs on a.id_bhld equals bhld.IDTBDK into ulist3
                            from bhld in ulist3.DefaultIfEmpty()
                            join size in db_context.Sizes on a.size equals size.IDSize into ulist4
                            from size in ulist4.DefaultIfEmpty()
                            where (a.ngay_cap_nhat >= begind && a.ngay_cap_nhat <= endd && a.loai_thu_hoi == 1)
                            select new GetCapNhatThuHoiModel()
                            {
                                id = a.id,
                                id_nhan_vien = 0,
                                ma_nhan_vien = a.ma_nhan_vien,
                                ho_ten = a.ho_ten_nhan_vien,
                                phong_ban = pb.TenPhongBan ?? default,
                                id_bhld = a.id_bhld ?? default,
                                ten_bhld = bhld.TenTrangBi,
                                ngay_cap_nhat = a.ngay_cap_nhat ?? default,
                                ghi_chu = a.ghi_chu,
                                so_luong = a.so_luong ?? 0,
                                so_luong_tai_che = a.so_luong_tai_che ?? 0,
                                so_luong_tieu_huy = a.so_luong_tieu_huy ?? 0,
                                size = size == null ? "" : size.TenSize,


                            }).OrderByDescending(x => x.ma_nhan_vien).ToList() :
                              (from a in db_context.CapNhatThuHoiSVTTs
                               join pb in db_context.PhongBans on a.phong_ban equals pb.IDPhongBan into ulist2
                               from pb in ulist2.DefaultIfEmpty()
                               join bhld in db_context.TrangBiDKs on a.id_bhld equals bhld.IDTBDK into ulist3
                               from bhld in ulist3.DefaultIfEmpty()
                               join size in db_context.Sizes on a.size equals size.IDSize into ulist4
                               from size in ulist4.DefaultIfEmpty()
                               where (a.ngay_cap_nhat >= begind && a.ngay_cap_nhat <= endd && a.phong_ban == IDPhongBan && a.loai_thu_hoi == 1)
                               select new GetCapNhatThuHoiModel()
                               {
                                   id = a.id,
                                   id_nhan_vien = 0,
                                   ma_nhan_vien = a.ma_nhan_vien,
                                   ho_ten = a.ho_ten_nhan_vien,
                                   phong_ban = pb.TenPhongBan ?? default,
                                   id_bhld = a.id_bhld ?? default,
                                   ten_bhld = bhld.TenTrangBi,
                                   ngay_cap_nhat = a.ngay_cap_nhat ?? default,
                                   ghi_chu = a.ghi_chu,
                                   so_luong = a.so_luong ?? 0,
                                   so_luong_tai_che = a.so_luong_tai_che ?? 0,
                                   so_luong_tieu_huy = a.so_luong_tieu_huy ?? 0,
                                   size = size == null ? "" : size.TenSize,
                               }).OrderByDescending(x => x.ma_nhan_vien).ToList();



                int row = 6, stt = 0, icol = 1;
                var Data_List = res.OrderBy(x => x.ma_nhan_vien).ToList();
                if (res.Count > 0)
                {
                    Worksheet.Cell(4, 12).Value = "Thời gian trả đồ";
                    foreach (var item in Data_List)
                    {

                        row++; stt++; icol = 1;
                        Worksheet.Cell(row, icol).Value = item.ma_nhan_vien;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;


                        icol++;
                        Worksheet.Cell(row, icol).Value = item.ho_ten;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                        //Worksheet.Range(row, icol, (row + ChiTiet.Count), icol).Merge();

                        icol++;
                        Worksheet.Cell(row, icol).Value = item.phong_ban;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                        //Worksheet.Range(row, icol, (row + ChiTiet.Count), icol).Merge();

                        icol++;
                        Worksheet.Cell(row, icol).Value = "";
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                        //Worksheet.Range(row, icol, (row + ChiTiet.Count), icol).Merge();

                        icol++;
                        Worksheet.Cell(row, icol).Value = "";
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                        //Worksheet.Range(row, icol, (row + ChiTiet.Count), icol).Merge();

                        icol++;
                        Worksheet.Cell(row, icol).Value = "";
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                        //Worksheet.Range(row, icol, (row + ChiTiet.Count), icol).Merge();
                        //}
                        icol++;
                        Worksheet.Cell(row, icol).Value = item.ten_bhld;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                        //Worksheet.Range(row, icol, (row + ChiTiet.Count), icol).Merge();
                        icol++;
                        Worksheet.Cell(row, icol).Value = item.so_luong.ToString();
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                        //Worksheet.Range(row, icol, (row + ChiTiet.Count), icol).Merge();
                        icol++;
                        Worksheet.Cell(row, icol).Value = item.size;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                        //Worksheet.Range(row, icol, (row + ChiTiet.Count), icol).Merge();
                        icol++;
                        Worksheet.Cell(row, icol).Value = "";
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                        icol++;
                        Worksheet.Cell(row, icol).Value = "";
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                        //Worksheet.Range(row, icol, (row + ChiTiet.Count), icol).Merge();
                        icol++;
                        Worksheet.Cell(row, icol).Value = item.ngay_cap_nhat.ToString("dd-MM-yyyy");
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                        //Worksheet.Range(row, icol, (row + ChiTiet.Count), icol).Merge();
                        icol++;
                        Worksheet.Cell(row, icol).Value = "";
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                        icol++;
                        Worksheet.Cell(row, icol).Value = item.so_luong_tieu_huy.ToString();
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                        //Worksheet.Range(row, icol, (row + ChiTiet.Count), icol).Merge();
                        icol++;
                        Worksheet.Cell(row, icol).Value = item.so_luong_tai_che.ToString();
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                        //Worksheet.Range(row, icol, (row + ChiTiet.Count), icol).Merge();
                        icol++;
                        Worksheet.Cell(row, icol).Value = item.ghi_chu;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                        //Worksheet.Range(row, icol, (row + ChiTiet.Count), icol).Merge();

                    }
                    //row = row - 2;
                    Worksheet.Range("A7:P" + (row)).Style.Font.SetFontName("Times New Roman");
                    Worksheet.Range("A7:P" + (row)).Style.Font.SetFontSize(13);
                    Worksheet.Range("A7:P" + (row)).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    Worksheet.Range("A7:P" + (row)).Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                    Worksheet.Cell("A3").Value = "Ngày xuất file: " + DateTime.Now.Date.ToString("dd/MM/yyyy");
                    Workbook.SaveAs(fileNamemaunew);
                    //var IDPB = db_context.PhongBans.Where(x => x.IDPhongBan == IDPhongBan).FirstOrDefault();
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                    //string fileName = IDPB.TenPhongBan + ".xlsx";
                    string fileName = "Danh sách thu hồi" + ".xlsx";
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
                }
                else
                {

                    Worksheet.Cell("A1").Value = "Ngày xuất file: " + DateTime.Now.Date.ToString("dd/MM/yyyy");
                    Workbook.SaveAs(fileNamemaunew);
                    //var IDPB = db_context.PhongBans.Where(x => x.IDPhongBan == IDPhongBan).FirstOrDefault();
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                    string fileName = "Danh sách thu hồi" + ".xlsx";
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