using ClosedXML.Excel;
using PagedList;
using QLNT.Models;
using QLNT.Models.Protection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QLNT.Controllers
{
    public class NewstaffWarehouseController : Controller
    {
        QLNhaThauEntities db_context = new QLNhaThauEntities();
        // GET: NewstaffWarehouse
        public ActionResult Index(int? page, DateTime? begind, DateTime? endd, int? IDPhongBan)
        {
            List<PhongBan> pb1 = db_context.PhongBans.ToList();
            if (IDPhongBan == null) IDPhongBan = 0;
            ViewBag.PBList = new SelectList(pb1, "IDPhongBan", "TenPhongBan", IDPhongBan);

            var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).SingleOrDefault();

            var pbt = db_context.PhongBans.Where(x => x.IDPhongBan == nd.NhanVien.IDPhongBan).SingleOrDefault();
            if (nd.IDQuyen == 1 || nd.IDQuyen == 8 || nd.IDQuyen == 4)
            {
                var res = (from a in db_context.DinhBienNVs
                           join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                           join vt in db_context.ViTriLamViecs on a.VTLVID equals vt.IDViTri
                           join tt in db_context.TinhTrangNBHLDs on a.TinhTrangID equals tt.IDNBHLD
                           where (IDPhongBan == 0 ? (a.NgayXuat >= begind && a.NgayXuat <= endd) : (a.PhongBanID == IDPhongBan && a.NgayXuat >= begind && a.NgayXuat <= endd))
                           select new StaffingValidation()
                           {
                               IDBDNV = a.IDBDNV,
                               MaNV = a.MaNV,
                               HoTen = a.HoTen,
                               PhongBanID = (int)a.PhongBanID,
                               TenPhongBan = pb.TenPhongBan,
                               VTLVID = (int)a.VTLVID,
                               TenVTLV = vt.TenViTri,
                               NgayXuat = (DateTime)a.NgayXuat,
                               TinhTrangID = (int)a.TinhTrangID,
                               TenTT = tt.TenTT
                           }).OrderByDescending(x => x.NgayXuat).ToList();

                if (page == null) page = 1;
                int pageSize = 20;
                int pageNumber = ((int)(page ?? 1));
                return View(res.ToList().ToPagedList(pageNumber, pageSize));
            } 
            else
            {
                var res = (from a in db_context.DinhBienNVs.Where(x => x.PhongBanID == pbt.IDPhongBan)
                           join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                           join vt in db_context.ViTriLamViecs on a.VTLVID equals vt.IDViTri
                           join tt in db_context.TinhTrangNBHLDs on a.TinhTrangID equals tt.IDNBHLD
                           where (IDPhongBan == 0 ? (a.NgayXuat >= begind && a.NgayXuat <= endd) : (a.PhongBanID == IDPhongBan && a.NgayXuat >= begind && a.NgayXuat <= endd))
                           select new StaffingValidation()
                           {
                               IDBDNV = a.IDBDNV,
                               MaNV = a.MaNV,
                               HoTen = a.HoTen,
                               PhongBanID = (int)a.PhongBanID,
                               TenPhongBan = pb.TenPhongBan,
                               VTLVID = (int)a.VTLVID,
                               TenVTLV = vt.TenViTri,
                               NgayXuat = (DateTime)a.NgayXuat,
                               TinhTrangID = (int)a.TinhTrangID,
                               TenTT = tt.TenTT
                           }).OrderByDescending(x => x.NgayXuat).ToList();

                if (page == null) page = 1;
                int pageSize = 20;
                int pageNumber = ((int)(page ?? 1));
                return View(res.ToList().ToPagedList(pageNumber, pageSize));
            }    
          
        }

        public ActionResult _ToolSearch(StaffingValidation DO)
        {
            return PartialView(DO);
        }
        // Select one
        [HttpPost]
        public ActionResult Save(List<StaffingAfterChange> data)
        {
            try
            {
                foreach (var i in data)
                {


                    var NgayNT = DateTime.Now.AddMonths(1);

                    var dk = db_context.DinhBienNVs.Where(x => x.IDBDNV == i.IDBDNV).FirstOrDefault();

                    var manv = db_context.DinhBienNVs.Where(x => x.MaNV == dk.MaNV).FirstOrDefault();

                    var nhanvien = db_context.NhanViens.Where(x => x.MaNV == manv.MaNV).FirstOrDefault();

                    var ns = db_context.NhanViens.Where(x => x.ID == nhanvien.ID).FirstOrDefault();

                    var th = db_context.ThoiHanBHLDDKs.Where(x => x.NhanSuID == ns.ID).FirstOrDefault();


                    string ID = "";

                    if (i.TinhTrangID == 1)
                    {
                        if(th != null)
                        {
                            db_context.DinhBienNV_save(i.IDBDNV, i.TinhTrangID);

                            var id = db_context.ThoiHanBHLDDKs.Where(x => x.IDTHDK == th.IDTHDK).FirstOrDefault();

                            var dkct = db_context.BHLĐXuat.Where(x => x.BDNVID == manv.IDBDNV).ToList();

                            var thct = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == id.IDTHDK).ToList();

                            foreach (var ctdk in dkct)
                            {
                                foreach (var ctth in thct)
                                {
                                    if (ctdk.Soluong != ctth.SoLuong && ctdk.BHLDID == ctth.BHLDID)
                                    {
                                        var nvbs = db_context.DinhBienBS.Where(x => x.NhanSuID == ns.ID && x.NgayXuat == x.NgayTN).Count();
                                        if (nvbs == 0)
                                        {
                                            // insert ds bổ sung
                                            var SLBS = (ctth.SoLuong - ctdk.Soluong).ToString();
                                            System.Data.Entity.Core.Objects.ObjectParameter returnIDBS = new System.Data.Entity.Core.Objects.ObjectParameter("IDBS", typeof(int));
                                            db_context.DinhBienBS_insertDS(ns.ID, dk.PhongBanID, id.ToID, dk.VTLVID, NgayNT, 0, 0, NgayNT, 1, returnIDBS);
                                            int IDBS = Convert.ToInt32(returnIDBS.Value);
                                            ID = returnIDBS.Value.ToString();
                                            // insert ds bổ sung chi tiết

                                            db_context.BHLDBS_insertDS(IDBS, ctdk.BHLDID, Convert.ToInt32(SLBS), ctdk.Size);
                                        }
                                        else
                                        {
                                            var SLBS = (ctth.SoLuong - ctdk.Soluong).ToString();
                                            db_context.BHLDBS_insertDS(Convert.ToInt32(ID), ctdk.BHLDID, Convert.ToInt32(SLBS), ctdk.Size);

                                        }

                                    }

                                }
                            }
                        }    
                       
                    }
                    else
                    {
                        db_context.DinhBienNV_save(i.IDBDNV, i.TinhTrangID);
                        var nvbs = db_context.DinhBienBS.Where(x => x.NhanSuID == ns.ID).FirstOrDefault();
                        if (nvbs != null)
                        {
                            var idbs = db_context.DinhBienBS.Where(x => x.IDBS == nvbs.IDBS).FirstOrDefault();
                            var idbsct = db_context.BHLDBS.Where(x => x.BSID == idbs.IDBS).ToList();
                            foreach (var delete in idbsct)
                            {
                                db_context.BHLDBS_delete(delete.IDBHLDBS);
                            }

                            db_context.DinhBienBS_delete(idbs.IDBS);

                        }

                    }

                }
                TempData["msgSuccess"] = "<script>alert('Cập nhật thành công');</script>"; 
            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Có lỗi khi cập nhật');</script>";
            }
            return RedirectToAction("Index", "NewstaffWarehouse");
        }

        // Select All
        public ActionResult UpdateBulk(string data)
        {

            return PartialView();
        }
        [HttpPost]
        public ActionResult UpdateBulk(List<StaffingValidation> data, StaffingValidation _DO)
        {
            var NgayX = db_context.DinhBienNVs.Where(x => x.NgayXuat >= _DO.Begind && x.NgayXuat <= _DO.Endd).ToList();
            try
            {
                foreach (var i in NgayX)
                {
                    var NgayNT = DateTime.Now.AddMonths(1);

                    var dk = db_context.DinhBienNVs.Where(x => x.IDBDNV == i.IDBDNV).FirstOrDefault();

                    var manv = db_context.DinhBienNVs.Where(x => x.MaNV == dk.MaNV).FirstOrDefault();

                    var nhanvien = db_context.NhanViens.Where(x => x.MaNV == manv.MaNV).FirstOrDefault();

                    var ns = db_context.NhanViens.Where(x => x.ID == nhanvien.ID).FirstOrDefault();

                    var th = db_context.ThoiHanBHLDDKs.Where(x => x.NhanSuID == ns.ID).FirstOrDefault();

                    var id = db_context.ThoiHanBHLDDKs.Where(x => x.IDTHDK == th.IDTHDK).FirstOrDefault();

                    var dkct = db_context.BHLĐXuat.Where(x => x.BDNVID == manv.IDBDNV).ToList();

                    var thct = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == id.IDTHDK).ToList();

                    string ID = "";

                    if (i.TinhTrangID == 0)
                    {
                        db_context.DinhBienNV_saveAll(i.IDBDNV, 1);

                        foreach (var ctdk in dkct)
                        {
                            foreach (var ctth in thct)
                            {
                                if (ctdk.Soluong != ctth.SoLuong && ctdk.BHLDID == ctth.BHLDID)
                                {
                                    var nvbs = db_context.DinhBienBS.Where(x => x.NhanSuID == ns.ID && x.NgayXuat == x.NgayTN).Count();
                                    if (nvbs == 0)
                                    {
                                        // insert ds bổ sung
                                        var SLBS = (ctth.SoLuong - ctdk.Soluong).ToString();
                                        System.Data.Entity.Core.Objects.ObjectParameter returnIDBS = new System.Data.Entity.Core.Objects.ObjectParameter("IDBS", typeof(int));
                                        db_context.DinhBienBS_insertDS(ns.ID, dk.PhongBanID, id.ToID , dk.VTLVID, NgayNT, 0, 0, NgayNT,1, returnIDBS);
                                        int IDBS = Convert.ToInt32(returnIDBS.Value);
                                        ID = returnIDBS.Value.ToString();
                                        // insert ds bổ sung chi tiết

                                        db_context.BHLDBS_insertDS(IDBS, ctdk.BHLDID, Convert.ToInt32(SLBS), ctdk.Size);
                                    }
                                    else
                                    {
                                        var SLBS = (ctth.SoLuong - ctdk.Soluong).ToString();
                                        db_context.BHLDBS_insertDS(Convert.ToInt32(ID), ctdk.BHLDID, Convert.ToInt32(SLBS), ctdk.Size);

                                    }

                                }

                            }
                        }

                    }
                    else if (i.TinhTrangID == 1)
                    {
                        db_context.DinhBienNV_saveAll(i.IDBDNV, 0);
                        var nvbs = db_context.DinhBienBS.Where(x => x.NhanSuID == ns.ID).FirstOrDefault();
                        if (nvbs != null)
                        {
                            var idbs = db_context.DinhBienBS.Where(x => x.IDBS == nvbs.IDBS).FirstOrDefault();
                            var idbsct = db_context.BHLDBS.Where(x => x.BSID == idbs.IDBS).ToList();
                            foreach (var delete in idbsct)
                            {
                                db_context.BHLDBS_delete(delete.IDBHLDBS);
                            }

                            db_context.DinhBienBS_delete(idbs.IDBS);

                        }
                    }

                }



                TempData["msgSuccess"] = "<script>alert('Cập nhật thành công');</script>";
            }
            catch
            {
                TempData["msgError"] = "<script>alert('Có lỗi khi cập nhật');</script>";
            }
            return RedirectToAction("Index", "NewstaffWarehouse");
        }

        private List<StaffingValidation> GetStaffing(DateTime? begind, DateTime? endd, int? IDPhongBan)
        {
            var res = (from a in db_context.DinhBienNVs
                       join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                       join vt in db_context.ViTriLamViecs on a.VTLVID equals vt.IDViTri
                       join tt in db_context.TinhTrangNBHLDs on a.TinhTrangID equals tt.IDNBHLD
                       where (IDPhongBan == null ? (a.NgayXuat >= begind && a.NgayXuat <= endd) : (a.PhongBanID == IDPhongBan && a.NgayXuat >= begind && a.NgayXuat <= endd))
                       select new StaffingValidation()
                       {
                           IDBDNV = a.IDBDNV,
                           MaNV = a.MaNV,
                           HoTen = a.HoTen,
                           PhongBanID = (int)a.PhongBanID,
                           TenPhongBan = pb.TenPhongBan,
                           VTLVID = (int)a.VTLVID,
                           TenVTLV = vt.TenViTri,
                           NgayXuat = (DateTime)a.NgayXuat,
                           TinhTrangID = (int)a.TinhTrangID,
                           TenTT = tt.TenTT
                       }).OrderByDescending(x => x.NgayXuat).ToList();
            return res;
        }
        private List<ExportprotectionValidation> GetDetai(int id)
        {
            var res = (from a in db_context.BHLĐXuat.Where(x => x.BDNVID == id)
                       join db in db_context.DinhBienNVs on a.BDNVID equals db.IDBDNV
                       join dk in db_context.TrangBiDKs on a.BHLDID equals dk.IDTBDK
                       join s in db_context.Sizes on a.Size equals s.IDSize into ulist1
                       from s in ulist1.DefaultIfEmpty()
                       select new ExportprotectionValidation()
                       {
                           IDBHLDX = a.IDBHLDX,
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

                string fileNamemau = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\NhanVienMoi.xlsx";
                string fileNamemaunew = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\NhanVienMoi_Temp.xlsx";
                XLWorkbook Workbook = new XLWorkbook(fileNamemau);
                IXLWorksheet Worksheet = Workbook.Worksheet("NVM");
                List<StaffingValidation> Data = GetStaffing(begind, endd, IDPhongBan);
                List<ExportprotectionValidation> Detai = null;
                List<PeriodicequipmentValidation> Equipment = GetEquipment();
                List<int> al = new List<int>();

                var CheckDBDK = db_context.DinhBienNVs.Where(x => x.NgayXuat >= begind && x.NgayXuat <= endd).ToList();
                foreach (var dbdk in CheckDBDK)
                {
                    var TB = db_context.BHLĐXuat.Where(x => x.BDNVID == dbdk.IDBDNV).ToList();

                    foreach (var tb in TB)
                    {
                        var CheckTB = db_context.BHLĐXuat.Where(x => x.BHLDID == tb.BHLDID && x.BDNVID == tb.BDNVID).SingleOrDefault();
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
                                Worksheet.Cell(row = 5, (icol + 4)).Value = item2.TenTrangBi;
                                Worksheet.Cell(row = 5, (icol + 4)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row = 5, (icol + 4)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                Worksheet.Cell(row = 5, (icol + 4)).Style.Alignment.WrapText = true;
                                Worksheet.Range("H5", "I5").Merge();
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
                                //row++;
                            }
                        }
                    }

                    foreach (var item in Data)
                    {

                        row++; stt++; icol = 1;

                        Detai = GetDetai(item.IDBDNV);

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

                        //icol++;
                        //Worksheet.Cell(row, icol).Value = item.ToLV;
                        //Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        //Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        //Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;

                        //icol++;
                        //Worksheet.Cell(row, icol).Value = item.PhanXuong;
                        //Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        //Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        //Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;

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

                                var res = Worksheet.Cell(5, (icol1 + 3)).Value.ToString();
                                icol1++;

                                if (res == item1.TenBHLD)
                                {
                                    if (item1.TenBHLD != null && item1.Size != null)
                                    {
                                        //icol++;
                                        Worksheet.Cell(row, (icol1 + 2)).Value = item1.Soluong;
                                        Worksheet.Cell(row, (icol1 + 2)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 2)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 2)).Style.Alignment.WrapText = true;

                                        icol++;
                                        Worksheet.Cell(row, (icol1 + 3)).Value = item1.TenSize;
                                        Worksheet.Cell(row, (icol1 + 3)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 3)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 3)).Style.Alignment.WrapText = true;
                                        icol++;
                                    }
                                    else
                                    {
                                        icol++;
                                        Worksheet.Cell(row, (icol1 + 2)).Value = item1.Soluong;
                                        Worksheet.Cell(row, (icol1 + 2)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 2)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 2)).Style.Alignment.WrapText = true;
                                        icol++;
                                    }
                                    break;
                                }
                                icol1++;

                            }

                        }

                    }

                    Worksheet.Range("A7:S" + (row)).Style.Font.SetFontName("Times New Roman");
                    Worksheet.Range("A7:S" + (row)).Style.Font.SetFontSize(13);
                    Worksheet.Range("A7:S" + (row)).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    Worksheet.Range("A7:S" + (row)).Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                    Worksheet.Cell("A3").Value = "Ngày xuất file: " + DateTime.Now.Date.ToString("dd/MM/yyyy");
                    Workbook.SaveAs(fileNamemaunew);
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                    string fileName = "Danh sách Nhân viên mới - " + DateTime.Now.Date.ToString("dd/MM/yyyy") + ".xlsx";
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
                }
                else
                {

                    Worksheet.Cell("A3").Value = "Ngày xuất file: " + DateTime.Now.Date.ToString("dd/MM/yyyy");
                    Workbook.SaveAs(fileNamemaunew);
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                    string fileName = "Danh sách Nhân viên mới - " + DateTime.Now.Date.ToString("dd/MM/yyyy") + ".xlsx";
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
                }
            }
            catch (Exception ex)
            {
                TempData["msg"] = "<script>alert('" + ex + "');window.location.href = '/Everyday/'</script>";
                return View(TempData);
            }
        }

        // Xuất thẻ xanh

        private List<StaffingValidation> GetCard(DateTime? begind, DateTime? endd, int? IDPhongBan)
        {
            var res = (from a in db_context.DinhBienNVs
                      join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                      join vt in db_context.ViTriLamViecs on a.VTLVID equals vt.IDViTri
                      join tt in db_context.TinhTrangNBHLDs on a.TinhTrangID equals tt.IDNBHLD
                      where (IDPhongBan == null ? (a.NgayXuat >= begind && a.NgayXuat <= endd) : (a.PhongBanID == IDPhongBan && a.NgayXuat >= begind && a.NgayXuat <= endd))
                      select new StaffingValidation()
                      {
                          IDBDNV = a.IDBDNV,
                          MaNV = a.MaNV,
                          HoTen = a.HoTen,
                          PhongBanID = (int)a.PhongBanID,
                          TenPhongBan = pb.TenPhongBan,
                          VTLVID = (int)a.VTLVID,
                          TenVTLV = vt.TenViTri,
                          NgayXuat = (DateTime)a.NgayXuat,
                          TinhTrangID = (int)a.TinhTrangID,
                          TenTT = tt.TenTT,
                          NgaySinh = (DateTime)a.NgaySinh
                      }).OrderByDescending(x => x.NgayXuat).ToList();
            return res;
        }

        private List<PeriodicalperiodValidation> GetPeriodicalperiod()
        {
            var res = (from a in db_context.ThoiHanBHLDDKs
                       join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                       join ns in db_context.NhanViens on a.NhanSuID equals ns.ID
                       join vt in db_context.ViTriLamViecs on a.VTLVID equals vt.IDViTri

                       select new PeriodicalperiodValidation()
                       {
                           IDTHDK = a.IDTHDK,
                           NhanSuID = (int)a.NhanSuID,
                           MaNV = ns.MaNV,
                           HoTen = ns.HoTen,
                           PhongBanID = (int)a.PhongBanID,
                           TenPhongBan = pb.TenPhongBan,
                           VTLVID = (int)a.VTLVID,
                           TenVTLV = vt.TenViTri
                       }).ToList();
            return res;
        }
        private List<NhanVienValidation> GetStaff()
        {
            var res = (from a in db_context.NhanViens
                       join pb in db_context.PhongBans on a.IDPhongBan equals pb.IDPhongBan
                       join vt in db_context.Vitris on a.IDViTri equals vt.IDViTri
                       join lv in db_context.TinhTrangLVs on a.IDTinhTrangLV equals lv.ID
                       join q in db_context.Quyens on a.IDQuyen equals q.IDQuyen into ulist1
                       from q in ulist1.DefaultIfEmpty()
                       select new NhanVienValidation()
                       {
                           ID = a.ID,
                           MaNV = a.MaNV,
                           HoTen = a.HoTen,
                           IDPhongBan = (int)a.IDPhongBan,
                           TenPB = pb.TenPhongBan,
                           IDViTri = (int)a.IDViTri,
                           TenVT = vt.TenViTri,
                           IDTinhTrangLV = (int)a.IDTinhTrangLV,
                           TenTT = lv.TinhTrangLV1,
                           NgayVaoLam = (DateTime?)a.NgayVaoLam?? default

                       }).ToList();
            return res;
        }
        public ActionResult ExportToExcelCard(DateTime? begind, DateTime? endd, int? IDPhongBan)
        {
            try
            {

                string fileNamemau = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\CapPhatTX.xlsx";
                string fileNamemaunew = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\CapPhatTX_Temp.xlsx";
                XLWorkbook Workbook = new XLWorkbook(fileNamemau);
                IXLWorksheet Worksheet = Workbook.Worksheet("TX");
                List<StaffingValidation> Card = GetCard(begind, endd, IDPhongBan);
                List<PeriodicalperiodValidation> Periodicalperiod = GetPeriodicalperiod();
                List<NhanVienValidation> Staffode = GetStaff();
                int row = 1, stt = 0, icol = 1;
              
                if (Card.Count > 0)
                {
                    foreach(var item in Card)
                    {
                        row++; stt++; icol = 1;
                        Worksheet.Cell(row, icol).Value = stt;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                        icol++;
                        Worksheet.Cell(row, icol).Value = item.NgayXuat;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                        Worksheet.Cell(row, icol).Style.DateFormat.Format = "dd.mm.yyyy";

                        icol++;
                        Worksheet.Cell(row, icol).Value = item.MaNV;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;

                        icol++;
                        Worksheet.Cell(row, icol).Value = item.HoTen;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;

                        icol++;
                        Worksheet.Cell(row, icol).Value = item.NgaySinh;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                        Worksheet.Cell(row, icol).Style.DateFormat.Format = "dd.mm.yyyy";

                        icol++;
                        Worksheet.Cell(row, icol).Value = item.TenPhongBan;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;

                        icol++;
                        Worksheet.Cell(row, icol).Value = item.TenVTLV;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;

                        icol++;
                        Worksheet.Cell(row, icol).Value = item.NgayXuat;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                        Worksheet.Cell(row, icol).Style.DateFormat.Format = "dd.mm.yyyy";

                    }

                   
                    Workbook.SaveAs(fileNamemaunew);
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                    string fileName = "Mẫu in BHLĐ - " + DateTime.Now.Date.ToString("dd/MM/yyyy") + ".xlsx";
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
                }
                else
                {

                   
                    Workbook.SaveAs(fileNamemaunew);
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                    string fileName = "Mẫu in BHLĐ - " + DateTime.Now.Date.ToString("dd/MM/yyyy") + ".xlsx";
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