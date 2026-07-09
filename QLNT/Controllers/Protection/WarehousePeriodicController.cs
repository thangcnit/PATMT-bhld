using ClosedXML.Excel;
using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Office2010.Excel;
using PagedList;
using QLNT.Models;
using QLNT.Models.Protection;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design.Serialization;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Size = QLNT.Models.Size;

namespace QLNT.Controllers.Protection
{
    public class WarehousePeriodicController : Controller
    {
        QLNhaThauEntities db_context = new QLNhaThauEntities();
        // GET: WarehousePeriodic
        public ActionResult Index(int? page, int? IDPhongBan, DateTime? begind, DateTime? endd)
        {
            List<PhongBan> pb1 = db_context.PhongBans.ToList();
            if (IDPhongBan == null) IDPhongBan = 0;
            ViewBag.PBList = new SelectList(pb1, "IDPhongBan", "TenPhongBan", IDPhongBan);

            var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).FirstOrDefault();
            var pbt = db_context.PhongBans.Where(x => x.IDPhongBan == nd.NhanVien.IDPhongBan).FirstOrDefault();

            DateTime Now = DateTime.Now;
            DateTime startDay = new DateTime(Now.Year, Now.Month, 1);
            DateTime endDay = startDay.AddMonths(1).AddDays(-1);

            var res = (from a in db_context.Uploads.Where(x=>x.TKTPBP ==1 && x.TKNVAT == 1 && x.TKTPAT == 1 && x.TenFile == 1 || x.TKTPBP == 0 && x.TKNVAT == 1 && x.TKTPAT == 1 && x.TenFile == 1 ||
                       x.TKTPBP == 1 && x.TKNVAT == 1 && x.TPAT == 0 && x.TenFile == 1 || x.TKTPBP == 0 && x.TKNVAT == 1 && x.TPAT == 0 && x.TenFile == 1
                       )

                       join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                       join t in db_context.TrangBiBHLDs on a.TenFile equals t.IDLBHLD
                       select new FilenewstaffValidation()
                       {
                           IDUpload = a.IDUpload,
                           PhongBanID = (int)a.PhongBanID,
                           TenPB = pb.TenPhongBan,
                           TenFile = (int)a.TenFile,
                           TenLBHLĐ = t.TenLoai,
                           FilePath = a.FilePath,
                           NgayTK = (DateTime)a.NgayTK,
                           GhiChu = a.GhiChu,
                           TPBP = (int)a.TPBP,
                           TKTPAT = (int)a.TKTPAT,
                           NVAT = (int)a.NVAT,
                           TKNVAT = (int)a.TKNVAT,
                           TPAT = (int)a.TPAT,
                           TKTPBP = (int)a.TKTPBP,
                       });
            if(res.Count() == 0)
            {
                TempData["msgError"] = "<script>alert('Không có dữ liệu danh sách tháng');</script>";
                return RedirectToAction("Index", "Periodicwarehouse");
            } 
            if(nd.IDQuyen == 15)
            {
                if (begind == null && endd == null)
                {
                    res = res.Where(x => x.NgayTK >= startDay && x.NgayTK <= endDay && x.PhongBanID == pbt.IDPhongBan || x.NgayTK >= startDay && x.NgayTK <= endDay && x.PhongBanID == nd.BDAID);
                }
                else
                {
                    res = res.Where(x => x.NgayTK >= begind && x.NgayTK <= endd && x.PhongBanID == pbt.IDPhongBan || x.NgayTK >= begind && x.NgayTK <= endd && x.PhongBanID == nd.BDAID);
                }
            } 
            else
            {
                if (begind == null && endd == null)
                {
                    res = res.Where(x => x.NgayTK >= startDay && x.NgayTK <= endDay);
                }
                else
                {
                    res = res.Where(x => x.NgayTK >= begind && x.NgayTK <= endd);
                }
            }

            if (page == null) page = 1;
            int pageSize = 20;
            int pageNumber = ((int)(page ?? 1));
            return View(res.ToList().ToPagedList(pageNumber, pageSize));
        }

        public ActionResult Indes(int? page, int? IDPhongBan, DateTime? begind, DateTime? endd)
        {
            List<PhongBan> pb1 = db_context.PhongBans.ToList();
            if (IDPhongBan == null) IDPhongBan = 0;
            ViewBag.PBList = new SelectList(pb1, "IDPhongBan", "TenPhongBan", IDPhongBan);

            var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).FirstOrDefault();
            var pbt = db_context.PhongBans.Where(x => x.IDPhongBan == nd.NhanVien.IDPhongBan).FirstOrDefault();

            DateTime Now = DateTime.Now;
            DateTime startDay = new DateTime(Now.Year, Now.Month, 1);
            DateTime endDay = startDay.AddMonths(1).AddDays(-1);

            var res = (from a in db_context.Uploads.Where(x => x.TKTPBP == 1 && x.TKNVAT == 1 && x.TKTPAT == 1 && x.TenFile == 2 || x.TKTPBP == 0 && x.TKNVAT == 1 && x.TKTPAT == 1 && x.TenFile == 2 ||
                       x.TKTPBP == 1 && x.TKNVAT == 1 && x.TPAT == 0 && x.TenFile == 2 || x.TKTPBP == 0 && x.TKNVAT == 1 && x.TPAT == 0 && x.TenFile == 2
                       )
                       join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                       join t in db_context.TrangBiBHLDs on a.TenFile equals t.IDLBHLD
                       select new FilenewstaffValidation()
                       {
                           IDUpload = a.IDUpload,
                           PhongBanID = (int)a.PhongBanID,
                           TenPB = pb.TenPhongBan,
                           TenFile = (int)a.TenFile,
                           TenLBHLĐ = t.TenLoai,
                           FilePath = a.FilePath,
                           NgayTK = (DateTime)a.NgayTK,
                           GhiChu = a.GhiChu,
                           TPBP = (int)a.TPBP,
                           TKTPAT = (int)a.TKTPAT,
                           NVAT = (int)a.NVAT,
                           TKNVAT = (int)a.TKNVAT,
                           TPAT = (int)a.TPAT,
                           TKTPBP = (int)a.TKTPBP,
                       });
            if (res.Count() == 0)
            {
                TempData["msgError"] = "<script>alert('Không có dữ liệu danh sách tháng');</script>";
                return RedirectToAction("Index", "Periodicwarehouse");
            }
            if (nd.IDQuyen == 15)
            {
                if (begind == null && endd == null)
                {
                    res = res.Where(x => x.NgayTK >= startDay && x.NgayTK <= endDay && x.PhongBanID == pbt.IDPhongBan || x.NgayTK >= startDay && x.NgayTK <= endDay && x.PhongBanID == nd.BDAID);
                }
                else
                {
                    res = res.Where(x => x.NgayTK >= begind && x.NgayTK <= endd && x.PhongBanID == pbt.IDPhongBan || x.NgayTK >= begind && x.NgayTK <= endd && x.PhongBanID == nd.BDAID);
                }
            }
            else
            {
                if (begind == null && endd == null)
                {
                    res = res.Where(x => x.NgayTK >= startDay && x.NgayTK <= endDay);
                }
                else
                {
                    res = res.Where(x => x.NgayTK >= begind && x.NgayTK <= endd);
                }
            }

            if (page == null) page = 1;
            int pageSize = 20;
            int pageNumber = ((int)(page ?? 1));
            return View(res.ToList().ToPagedList(pageNumber, pageSize));
        }
        public ActionResult Confirm (FilenewstaffValidation _DO, FormCollection collection, DateTime? date = null)
        {
            int ID_ = 0;
            try
            {
                foreach (var key in collection.AllKeys)
                {
                    int IDDK = Convert.ToInt32(key);
                    ID_ = Convert.ToInt32(key);
                    var IDDBDK = db_context.DinhBienTKs.Where(x => x.IDDSTK == IDDK).FirstOrDefault();
                    var IDDBDKCT = db_context.BHLDTKs.Where(x => x.DBTKID == IDDK).ToList();
                    var NhanVienID = db_context.NhanViens.Where(x => x.ID == IDDBDK.NhanSuID).FirstOrDefault();
                    if (NhanVienID.IDTinhTrangLV != 0)
                    {
                        if(IDDBDK.TinhTrangNĐ == 0)
                        {
                            db_context.DinhBienDK_save(IDDBDK.IDDSTK, 1, DateTime.Now);
                            db_context.DinhBienTK_save(IDDBDK.IDDSTK, 1);
                            foreach (var item in IDDBDKCT)
                            {
                                DateTime NgayX = (DateTime)IDDBDK.NgayXuat;
                                DateTime Now = NgayX.AddMonths(1);
                                DateTime startDay = new DateTime(Now.Year, Now.Month, 1);
                                DateTime endDay = startDay.AddMonths(1).AddDays(-1);

                                var GhiChu = "1";
                                var IDTHDK = db_context.ThoiHanBHLDDKs.Where(x => x.NhanSuID == IDDBDK.NhanSuID).FirstOrDefault();
                                var IDTHDKCT = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == IDTHDK.IDTHDK && x.BHLDID == item.BHLDID).FirstOrDefault();

                                if (IDTHDKCT != null)
                                {
                                    if (item.GhiChu == null || item.GhiChu == "")
                                    {

                                        DateTime THN = (DateTime)IDDBDK.NgayXuat;

                                        DateTime THNTT = THN.AddMonths((int)IDTHDKCT.ThoiHan);

                                        db_context.ThoiHanBHLDDKCT_updateTHNTT(IDTHDKCT.IDTHDDKCT, THN, THNTT);
                                    }
                                    // Lũy kế thời hạn trang bị BHLĐ
                                    if (item.BHLDID == 44)
                                    {
                                        //Lũy kế thời hạn dây mặt nạ lọc bụi
                                        var Check_NM = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == IDTHDK.IDTHDK && x.BHLDID == 78).FirstOrDefault();

                                        if (Check_NM != null && item.GhiChu == null || Check_NM != null && item.GhiChu == "")
                                        {
                                            DateTime THN = (DateTime)IDDBDK.NgayXuat;

                                            DateTime THNTT = THN.AddMonths((int)Check_NM.ThoiHan);

                                            db_context.ThoiHanBHLDDKCT_updateTHNTT(Check_NM.IDTHDDKCT, THN, THNTT);
                                        }

                                        //Lũy kế thời hạn mặt nạ lọc bụi

                                        if (item.GhiChu == null || item.GhiChu == "")
                                        {

                                            DateTime THN = (DateTime)IDDBDK.NgayXuat;

                                            DateTime THNTT = THN.AddMonths((int)IDTHDKCT.ThoiHan);

                                            db_context.ThoiHanBHLDDKCT_updateTHNTT(IDTHDKCT.IDTHDDKCT, THN, THNTT);


                                        }

                                    }
                                    else if (item.BHLDID == 1 || item.BHLDID == 2)
                                    {
                                        //Lũy kế thời hạn dây giày BHLĐ
                                        var Check_NM = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == IDTHDK.IDTHDK && x.BHLDID == 79).FirstOrDefault();

                                        if (Check_NM != null && item.GhiChu == null || Check_NM != null && item.GhiChu == "")
                                        {
                                            DateTime THN = (DateTime)IDDBDK.NgayXuat;

                                            DateTime THNTT = THN.AddMonths((int)Check_NM.ThoiHan);

                                            db_context.ThoiHanBHLDDKCT_updateTHNTT(Check_NM.IDTHDDKCT, THN, THNTT);
                                        }
                                        //Lũy kế thời hạn giày BHLĐ
                                        if (item.GhiChu == null || item.GhiChu == "")
                                        {

                                            DateTime THN = (DateTime)IDDBDK.NgayXuat;

                                            DateTime THNTT = THN.AddMonths((int)IDTHDKCT.ThoiHan);

                                            db_context.ThoiHanBHLDDKCT_updateTHNTT(IDTHDKCT.IDTHDDKCT, THN, THNTT);


                                        }

                                    }
                                    else if (item.BHLDID == 81 || item.BHLDID == 85 || item.BHLDID == 86 || item.BHLDID == 87 || item.BHLDID == 89 || item.BHLDID == 103)
                                    {
                                        //Lũy kế thời hạn dây mũ

                                        var Check_NM = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == IDTHDK.IDTHDK && x.BHLDID == 80).FirstOrDefault();

                                        if (Check_NM != null && item.GhiChu == null || Check_NM != null && item.GhiChu == "")
                                        {
                                            DateTime THN = (DateTime)IDDBDK.NgayXuat;

                                            DateTime THNTT = THN.AddMonths((int)Check_NM.ThoiHan);

                                            db_context.ThoiHanBHLDDKCT_updateTHNTT(Check_NM.IDTHDDKCT, THN, THNTT);
                                        }

                                        //Lũy kế thời hạn mũ
                                        if (item.GhiChu == null || item.GhiChu == "")
                                        {

                                            DateTime THN = (DateTime)IDDBDK.NgayXuat;

                                            DateTime THNTT = THN.AddMonths((int)IDTHDKCT.ThoiHan);

                                            db_context.ThoiHanBHLDDKCT_updateTHNTT(IDTHDKCT.IDTHDDKCT, THN, THNTT);


                                        }

                                    }

                                    // Cập nhật thiếu tồn
                                    if (item.Soluong == 0)
                                    {
                                        if (item.GhiChu == null || item.GhiChu == "")
                                        {
                                            int SoLuong = ((int)IDTHDKCT.SoLuong) - ((int)item.Soluong);
                                            var KT = db_context.DinhBienDKs.Where(x => x.NhanSuID == IDTHDK.NhanSuID && x.NgayXuat >= startDay && x.NgayXuat <= endDay).FirstOrDefault();
                                            if (KT == null)
                                            {
                                                DateTime NgayXuat = (DateTime)IDDBDK.NgayXuat;
                                                DateTime NgayBS = NgayXuat.AddMonths(1);
                                                System.Data.Entity.Core.Objects.ObjectParameter returnIDDBDK = new System.Data.Entity.Core.Objects.ObjectParameter("IDDBDK", typeof(int));
                                                db_context.DinhBienDK_insertDS(IDTHDK.NhanSuID, IDTHDK.PhongBanID, IDTHDK.ToID, IDTHDK.VTLVID, NgayBS, 0, 0, null, returnIDDBDK);
                                                int DBDKID = Convert.ToInt32(returnIDDBDK.Value);
                                                db_context.BHLDDK_insertDS(DBDKID, item.BHLDID, SoLuong, item.Size, GhiChu);
                                            }
                                            else
                                            {
                                                db_context.BHLDDK_insertDS(KT.IDDBDK, item.BHLDID, SoLuong, item.Size, GhiChu);
                                            }
                                        }
                                        else if (item.GhiChu == "1")
                                        {
                                            int SoLuong = ((int)IDTHDKCT.SoLuong) - ((int)item.Soluong);
                                            var KT = db_context.DinhBienDKs.Where(x => x.NhanSuID == IDTHDK.NhanSuID && x.NgayXuat >= startDay && x.NgayXuat <= endDay).FirstOrDefault();
                                            if (KT == null)
                                            {
                                                DateTime NgayXuat = (DateTime)IDDBDK.NgayXuat;
                                                DateTime NgayBS = NgayXuat.AddMonths(1);
                                                System.Data.Entity.Core.Objects.ObjectParameter returnIDDBDK = new System.Data.Entity.Core.Objects.ObjectParameter("IDDBDK", typeof(int));
                                                db_context.DinhBienDK_insertDS(IDTHDK.NhanSuID, IDTHDK.PhongBanID, IDTHDK.ToID, IDTHDK.VTLVID, NgayBS, 0, 0, null, returnIDDBDK);
                                                int DBDKID = Convert.ToInt32(returnIDDBDK.Value);
                                                db_context.BHLDDK_insertDS(DBDKID, item.BHLDID, SoLuong, item.Size, GhiChu);
                                            }
                                            else
                                            {
                                                db_context.BHLDDK_insertDS(KT.IDDBDK, item.BHLDID, SoLuong, item.Size, GhiChu);
                                            }
                                        }
                                        else if (item.GhiChu == "2")
                                        {
                                            if (IDTHDKCT.SoLuong == 4)
                                            {
                                                var KT = db_context.DinhBienDKs.Where(x => x.NhanSuID == IDTHDK.NhanSuID && x.NgayXuat >= startDay && x.NgayXuat <= endDay).FirstOrDefault();
                                                if (KT == null)
                                                {
                                                    DateTime NgayXuat = (DateTime)IDDBDK.NgayXuat;
                                                    DateTime NgayBS = NgayXuat.AddMonths(1);
                                                    System.Data.Entity.Core.Objects.ObjectParameter returnIDDBDK = new System.Data.Entity.Core.Objects.ObjectParameter("IDDBDK", typeof(int));
                                                    db_context.DinhBienDK_insertDS(IDTHDK.NhanSuID, IDTHDK.PhongBanID, IDTHDK.ToID, IDTHDK.VTLVID, NgayBS, 0, 0, null, returnIDDBDK);
                                                    int DBDKID = Convert.ToInt32(returnIDDBDK.Value);
                                                    db_context.BHLDDK_insertDS(DBDKID, item.BHLDID, 2, item.Size, GhiChu);
                                                }
                                                else
                                                {
                                                    db_context.BHLDDK_insertDS(KT.IDDBDK, item.BHLDID, 2, item.Size, GhiChu);
                                                }
                                            }
                                            else if (IDTHDKCT.SoLuong == 3)
                                            {
                                                var KT = db_context.DinhBienDKs.Where(x => x.NhanSuID == IDTHDK.NhanSuID && x.NgayXuat >= startDay && x.NgayXuat <= endDay).FirstOrDefault();
                                                if (KT == null)
                                                {
                                                    DateTime NgayXuat = (DateTime)IDDBDK.NgayXuat;
                                                    DateTime NgayBS = NgayXuat.AddMonths(1);
                                                    System.Data.Entity.Core.Objects.ObjectParameter returnIDDBDK = new System.Data.Entity.Core.Objects.ObjectParameter("IDDBDK", typeof(int));
                                                    db_context.DinhBienDK_insertDS(IDTHDK.NhanSuID, IDTHDK.PhongBanID, IDTHDK.ToID, IDTHDK.VTLVID, NgayBS, 0, 0, null, returnIDDBDK);
                                                    int DBDKID = Convert.ToInt32(returnIDDBDK.Value);
                                                    db_context.BHLDDK_insertDS(DBDKID, item.BHLDID, 1, item.Size, GhiChu);
                                                }
                                                else
                                                {
                                                    db_context.BHLDDK_insertDS(KT.IDDBDK, item.BHLDID, 1, item.Size, GhiChu);
                                                }
                                            }
                                        }

                                    }
                                }
                            }
                            TempData["msgError"] = "<script>alert('Xác nhận nhận đồ thành công');</script>";
                        }
                        else if(date != null)
                        {
                            db_context.DinhBienDK_save(IDDBDK.IDDSTK, 1, date);
                            db_context.DinhBienTK_save(IDDBDK.IDDSTK, 1);
                            foreach (var item in IDDBDKCT)
                            {
                                DateTime NgayX = (DateTime)date;
                                DateTime Now = NgayX.AddMonths(1);
                                DateTime startDay = new DateTime(Now.Year, Now.Month, 1);
                                DateTime endDay = startDay.AddMonths(1).AddDays(-1);

                                var GhiChu = "1";
                                var IDTHDK = db_context.ThoiHanBHLDDKs.Where(x => x.NhanSuID == IDDBDK.NhanSuID).FirstOrDefault();
                                var IDTHDKCT = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == IDTHDK.IDTHDK && x.BHLDID == item.BHLDID).FirstOrDefault();

                                if (IDTHDKCT != null)
                                {
                                    if (item.GhiChu == null || item.GhiChu == "")
                                    {

                                        DateTime THN = (DateTime)date;

                                        DateTime THNTT = THN.AddMonths((int)IDTHDKCT.ThoiHan);

                                        db_context.ThoiHanBHLDDKCT_updateTHNTT(IDTHDKCT.IDTHDDKCT, THN, THNTT);
                                    }
                                    // Lũy kế thời hạn trang bị BHLĐ
                                    if (item.BHLDID == 44)
                                    {
                                        //Lũy kế thời hạn dây mặt nạ lọc bụi
                                        var Check_NM = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == IDTHDK.IDTHDK && x.BHLDID == 78).FirstOrDefault();

                                        if (Check_NM != null && item.GhiChu == null || Check_NM != null && item.GhiChu == "")
                                        {
                                            DateTime THN = (DateTime)date;

                                            DateTime THNTT = THN.AddMonths((int)Check_NM.ThoiHan);

                                            db_context.ThoiHanBHLDDKCT_updateTHNTT(Check_NM.IDTHDDKCT, THN, THNTT);
                                        }

                                        //Lũy kế thời hạn mặt nạ lọc bụi

                                        if (item.GhiChu == null || item.GhiChu == "")
                                        {

                                            DateTime THN = (DateTime)date;

                                            DateTime THNTT = THN.AddMonths((int)IDTHDKCT.ThoiHan);

                                            db_context.ThoiHanBHLDDKCT_updateTHNTT(IDTHDKCT.IDTHDDKCT, THN, THNTT);


                                        }

                                    }
                                    else if (item.BHLDID == 1 || item.BHLDID == 2)
                                    {
                                        //Lũy kế thời hạn dây giày BHLĐ
                                        var Check_NM = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == IDTHDK.IDTHDK && x.BHLDID == 79).FirstOrDefault();

                                        if (Check_NM != null && item.GhiChu == null || Check_NM != null && item.GhiChu == "")
                                        {
                                            DateTime THN = (DateTime)date;

                                            DateTime THNTT = THN.AddMonths((int)Check_NM.ThoiHan);

                                            db_context.ThoiHanBHLDDKCT_updateTHNTT(Check_NM.IDTHDDKCT, THN, THNTT);
                                        }
                                        //Lũy kế thời hạn giày BHLĐ
                                        if (item.GhiChu == null || item.GhiChu == "")
                                        {

                                            DateTime THN = (DateTime)date;

                                            DateTime THNTT = THN.AddMonths((int)IDTHDKCT.ThoiHan);

                                            db_context.ThoiHanBHLDDKCT_updateTHNTT(IDTHDKCT.IDTHDDKCT, THN, THNTT);


                                        }

                                    }
                                    else if (item.BHLDID == 81 || item.BHLDID == 85 || item.BHLDID == 86 || item.BHLDID == 87 || item.BHLDID == 89 || item.BHLDID == 103)
                                    {
                                        //Lũy kế thời hạn dây mũ

                                        var Check_NM = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == IDTHDK.IDTHDK && x.BHLDID == 80).FirstOrDefault();

                                        if (Check_NM != null && item.GhiChu == null || Check_NM != null && item.GhiChu == "")
                                        {
                                            DateTime THN = (DateTime)date;

                                            DateTime THNTT = THN.AddMonths((int)Check_NM.ThoiHan);

                                            db_context.ThoiHanBHLDDKCT_updateTHNTT(Check_NM.IDTHDDKCT, THN, THNTT);
                                        }

                                        //Lũy kế thời hạn mũ
                                        if (item.GhiChu == null || item.GhiChu == "")
                                        {

                                            DateTime THN = (DateTime)date;

                                            DateTime THNTT = THN.AddMonths((int)IDTHDKCT.ThoiHan);

                                            db_context.ThoiHanBHLDDKCT_updateTHNTT(IDTHDKCT.IDTHDDKCT, THN, THNTT);


                                        }

                                    }

                                    // Cập nhật thiếu tồn
                                    if (item.Soluong == 0)
                                    {
                                        if (item.GhiChu == null || item.GhiChu == "")
                                        {
                                            int SoLuong = ((int)IDTHDKCT.SoLuong) - ((int)item.Soluong);
                                            var KT = db_context.DinhBienDKs.Where(x => x.NhanSuID == IDTHDK.NhanSuID && x.NgayXuat >= startDay && x.NgayXuat <= endDay).FirstOrDefault();
                                            if (KT == null)
                                            {
                                                DateTime NgayXuat = (DateTime)date;
                                                DateTime NgayBS = NgayXuat.AddMonths(1);
                                                System.Data.Entity.Core.Objects.ObjectParameter returnIDDBDK = new System.Data.Entity.Core.Objects.ObjectParameter("IDDBDK", typeof(int));
                                                db_context.DinhBienDK_insertDS(IDTHDK.NhanSuID, IDTHDK.PhongBanID, IDTHDK.ToID, IDTHDK.VTLVID, NgayBS, 0, 0, null, returnIDDBDK);
                                                int DBDKID = Convert.ToInt32(returnIDDBDK.Value);
                                                db_context.BHLDDK_insertDS(DBDKID, item.BHLDID, SoLuong, item.Size, GhiChu);
                                            }
                                            else
                                            {
                                                db_context.BHLDDK_insertDS(KT.IDDBDK, item.BHLDID, SoLuong, item.Size, GhiChu);
                                            }
                                        }
                                        else if (item.GhiChu == "1")
                                        {
                                            int SoLuong = ((int)IDTHDKCT.SoLuong) - ((int)item.Soluong);
                                            var KT = db_context.DinhBienDKs.Where(x => x.NhanSuID == IDTHDK.NhanSuID && x.NgayXuat >= startDay && x.NgayXuat <= endDay).FirstOrDefault();
                                            if (KT == null)
                                            {
                                                DateTime NgayXuat = (DateTime)date;
                                                DateTime NgayBS = NgayXuat.AddMonths(1);
                                                System.Data.Entity.Core.Objects.ObjectParameter returnIDDBDK = new System.Data.Entity.Core.Objects.ObjectParameter("IDDBDK", typeof(int));
                                                db_context.DinhBienDK_insertDS(IDTHDK.NhanSuID, IDTHDK.PhongBanID, IDTHDK.ToID, IDTHDK.VTLVID, NgayBS, 0, 0, null, returnIDDBDK);
                                                int DBDKID = Convert.ToInt32(returnIDDBDK.Value);
                                                db_context.BHLDDK_insertDS(DBDKID, item.BHLDID, SoLuong, item.Size, GhiChu);
                                            }
                                            else
                                            {
                                                db_context.BHLDDK_insertDS(KT.IDDBDK, item.BHLDID, SoLuong, item.Size, GhiChu);
                                            }
                                        }
                                        else if (item.GhiChu == "2")
                                        {
                                            if (IDTHDKCT.SoLuong == 4)
                                            {
                                                var KT = db_context.DinhBienDKs.Where(x => x.NhanSuID == IDTHDK.NhanSuID && x.NgayXuat >= startDay && x.NgayXuat <= endDay).FirstOrDefault();
                                                if (KT == null)
                                                {
                                                    DateTime NgayXuat = (DateTime)date;
                                                    DateTime NgayBS = NgayXuat.AddMonths(1);
                                                    System.Data.Entity.Core.Objects.ObjectParameter returnIDDBDK = new System.Data.Entity.Core.Objects.ObjectParameter("IDDBDK", typeof(int));
                                                    db_context.DinhBienDK_insertDS(IDTHDK.NhanSuID, IDTHDK.PhongBanID, IDTHDK.ToID, IDTHDK.VTLVID, NgayBS, 0, 0, null, returnIDDBDK);
                                                    int DBDKID = Convert.ToInt32(returnIDDBDK.Value);
                                                    db_context.BHLDDK_insertDS(DBDKID, item.BHLDID, 2, item.Size, GhiChu);
                                                }
                                                else
                                                {
                                                    db_context.BHLDDK_insertDS(KT.IDDBDK, item.BHLDID, 2, item.Size, GhiChu);
                                                }
                                            }
                                            else if (IDTHDKCT.SoLuong == 3)
                                            {
                                                var KT = db_context.DinhBienDKs.Where(x => x.NhanSuID == IDTHDK.NhanSuID && x.NgayXuat >= startDay && x.NgayXuat <= endDay).FirstOrDefault();
                                                if (KT == null)
                                                {
                                                    DateTime NgayXuat = (DateTime)date;
                                                    DateTime NgayBS = NgayXuat.AddMonths(1);
                                                    System.Data.Entity.Core.Objects.ObjectParameter returnIDDBDK = new System.Data.Entity.Core.Objects.ObjectParameter("IDDBDK", typeof(int));
                                                    db_context.DinhBienDK_insertDS(IDTHDK.NhanSuID, IDTHDK.PhongBanID, IDTHDK.ToID, IDTHDK.VTLVID, NgayBS, 0, 0, null, returnIDDBDK);
                                                    int DBDKID = Convert.ToInt32(returnIDDBDK.Value);
                                                    db_context.BHLDDK_insertDS(DBDKID, item.BHLDID, 1, item.Size, GhiChu);
                                                }
                                                else
                                                {
                                                    db_context.BHLDDK_insertDS(KT.IDDBDK, item.BHLDID, 1, item.Size, GhiChu);
                                                }
                                            }
                                        }

                                    }
                                }
                            }
                            TempData["msgError"] = "<script>alert('Xác nhận nhận đồ thành công');</script>";
                        }
                    }
                }
              
            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Có lỗi khi xác nhận nhận đồ: " + e.Message + "');</script>";
            }   
            //int ID = Convert.ToInt32(collection["IDUpLoad"]);
            var Check_ID = db_context.DinhBienTKs.Where(x => x.IDDSTK == ID_ ).FirstOrDefault();
            var IDUpload = db_context.Uploads.Where(x=>x.NgayTK == Check_ID.NgayXuat && x.PhongBanID == Check_ID.PhongBanID).FirstOrDefault();

            var Dk = db_context.DinhBienTKs.Where(x => x.NgayXuat >= Check_ID.NgayXuat && x.NgayXuat <= Check_ID.NgayXuat && x.PhongBanID == Check_ID.PhongBanID && x.TinhTrangID == 1).ToList();
            foreach (var item in Dk)
            {
                var th = db_context.ThoiHanBHLDDKs.Where(x => x.NhanSuID == item.NhanSuID).FirstOrDefault();
                var Dk_ct = db_context.BHLDTKs.Where(x => x.DBTKID == item.IDDSTK && x.GhiChu == null || x.DBTKID == item.IDDSTK && x.GhiChu == "").ToList();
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

            return RedirectToAction("Index", "Periodicwarehouse", new { id = IDUpload.IDUpload, idpb = IDUpload.PhongBanID, idl = 1});
        }
        public ActionResult Confirm_T(FilenewstaffValidation _DO, FormCollection collection, DateTime? date = null)
        {
            int ID_ = 0;
            try
            {
                foreach (var key in collection.AllKeys)
                {
                    int IDDB_T = Convert.ToInt32(key);
                    ID_ = Convert.ToInt32(key);
                    var IDDBT = db_context.DinhBien_T.Where(x => x.IDDB_T == IDDB_T).FirstOrDefault();
                    var IDDBDKCT = db_context.BHLD_T.Where(x => x.DB_T_ID == IDDB_T).ToList();
                    var To_ID = db_context.ToTheoDinhBiens.Where(x => x.IDT == IDDBT.ToID).FirstOrDefault();
                    if (To_ID != null)
                    {
                        if (IDDBT.TinhTrangID == 0)
                        {
                            db_context.DinhBien_T_save(IDDBT.IDDB_T, 1, DateTime.Now);
                            foreach (var item in IDDBDKCT)
                            {
                                var IDTHDK = db_context.ThoiHanBHLĐ_T.Where(x => x.ToID == IDDBT.ToID && x.PhanXuongID == IDDBT.PhanXuongID && x.PhongBanID == IDDBT.PhongBanID).FirstOrDefault();
                                var IDTHDKCT = db_context.ThoiHanBHLĐ_T_CT.Where(x => x.THTID == IDTHDK.IDTHT && x.BHLDID == item.BHLDID).FirstOrDefault();

                                if (IDTHDKCT != null)
                                {
                                    DateTime THN = (DateTime)IDDBT.NgayXuat;

                                    DateTime THNTT = THN.AddMonths((int)IDTHDKCT.ThoiHan);

                                    db_context.ThoiHanBHLĐ_T_CT_updateTHNTT(IDTHDKCT.IDTHT_CT, THN, THNTT);

                                }
                                else
                                {
                                    db_context.DinhBien_T_save(IDDBT.IDDB_T, 0, null);
                                }
                            }

                            TempData["msgError"] = "<script>alert('Xác nhận nhận đồ thành công');</script>";
                        }
                        else if (date != null)
                        {
                            db_context.DinhBien_T_save(IDDBT.IDDB_T, 1, date);
                            foreach (var item in IDDBDKCT)
                            {
                                var IDTHDK = db_context.ThoiHanBHLĐ_T.Where(x => x.ToID == IDDBT.ToID && x.PhanXuongID == IDDBT.PhanXuongID && x.PhongBanID == IDDBT.PhongBanID).FirstOrDefault();
                                var IDTHDKCT = db_context.ThoiHanBHLĐ_T_CT.Where(x => x.THTID == IDTHDK.IDTHT && x.BHLDID == item.BHLDID).FirstOrDefault();

                                if (IDTHDKCT != null)
                                {
                                    DateTime THN = (DateTime)date;

                                    DateTime THNTT = THN.AddMonths((int)IDTHDKCT.ThoiHan);

                                    db_context.ThoiHanBHLĐ_T_CT_updateTHNTT(IDTHDKCT.IDTHT_CT, THN, THNTT);

                                }
                                else
                                {
                                    db_context.DinhBien_T_save(IDDBT.IDDB_T, 0, null);
                                }
                            }

                            TempData["msgError"] = "<script>alert('Xác nhận nhận đồ thành công');</script>";
                        }
                    }
                }

            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Có lỗi khi xác nhận nhận đồ: " + e.Message + "');</script>";
            }
            //int ID = Convert.ToInt32(collection["IDUpLoad"]);
            var Check_ID = db_context.DinhBien_T.Where(x => x.IDDB_T == ID_).FirstOrDefault();
            var IDUpload = db_context.Uploads.Where(x => x.NgayTK == Check_ID.NgayXuat && x.PhongBanID == Check_ID.PhongBanID).FirstOrDefault();

            var Dk = db_context.DinhBien_T.Where(x => x.NgayXuat >= Check_ID.NgayXuat && x.NgayXuat <= Check_ID.NgayXuat && x.PhongBanID == Check_ID.PhongBanID && x.PheDuyetID == 2).ToList();
            foreach (var item in Dk)
            {
                var th = db_context.ThoiHanBHLĐ_T.Where(x => x.PhongBanID == item.PhongBanID && x.PhanXuongID == item.PhanXuongID && x.ToID == item.ToID).FirstOrDefault();
                var Dk_ct = db_context.BHLD_T.Where(x => x.DB_T_ID == item.IDDB_T).ToList();
                if (Dk_ct.Count() > 0)
                {
                    foreach (var item1 in Dk_ct)
                    {
                        if (th != null)
                        {
                            var Th_ct = db_context.ThoiHanBHLĐ_T_CT.Where(x => x.THTID == th.IDTHT && x.BHLDID == item1.BHLDID).FirstOrDefault();
                            if (Th_ct != null)
                            {
                                DateTime THN = (DateTime)item.NgayXuat;

                                DateTime THNTT = THN.AddMonths((int)Th_ct.ThoiHan);

                                db_context.ThoiHanBHLĐ_T_CT_updateTHNTT(Th_ct.IDTHT_CT, THN, THNTT);
                            }

                        }

                    }
                }

            }
            return RedirectToAction("Indes", "Detail_Filenewstaff", new { id = IDUpload.IDUpload, idpb = IDUpload.PhongBanID, idl = 2 });
        }
        public ActionResult Upload(int? id, int? idupload)
        {
            var res = (from a in db_context.Upload_searchByID(idupload)
                       join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                       select new FilenewstaffValidation()
                       {
                           IDUpload = a.IDUpload,
                           PhongBanID = (int)a.PhongBanID,
                           TenPB = pb.TenPhongBan,
                           TenFile = (int)a.TenFile,
                           FilePath = a.FilePath,
                           NgayTK = (DateTime)a.NgayTK,
                           TPBP = (int)a.TPBP,
                           NVAT = (int)a.NVAT,
                           TPAT = (int)a.TPAT
                       }).ToList();
            FilenewstaffValidation DO = new FilenewstaffValidation();

            if (res.Count > 0)
            {
                foreach (var a in res)
                {
                    DO.IDUpload = a.IDUpload;
                    DO.PhongBanID = (int)a.PhongBanID;
                    DO.TenFile = (int)a.TenFile;
                    DO.FilePath = a.FilePath;
                    DO.NgayTK = (DateTime)a.NgayTK;
                    DO.GhiChu = a.GhiChu;
                    DO.TPBP = (int)a.TPBP;
                    DO.NVAT = (int)a.NVAT;
                    DO.TPAT = (int)a.TPAT;
                }

                List<TrangBiDK> dk = db_context.TrangBiDKs.ToList();
                ViewBag.BHLDList = new SelectList(dk, "IDTBDK", "TenTrangBi");

                List<PhongBan> pb = db_context.PhongBans.ToList();
                ViewBag.PBList = new SelectList(pb, "IDPhongBan", "TenPhongBan");

                List<Size> sz = db_context.Sizes.ToList();
                ViewBag.SizeList = new SelectList(sz, "IDSize", "TenSize");

                ViewBag.NTK = DO.NgayTK.ToString("yyyy-MM-dd");

            }
            else
            {
                return HttpNotFound();
            }
            return PartialView(DO);

        }
        [HttpPost]
        public ActionResult Upload(FilenewstaffValidation _DO)
        {
            //var IDDK = db_context.DinhBienTKs.Where(x => x.PhongBanID == _DO.PhongBanID && x.NgayXuat == _DO.NgayTK && x.TinhTrangID == 0).OrderBy(x=>x.NhanSuID).ToList();

            var IDDK = db_context.DinhBienTKs.Where(x => x.PhongBanID == _DO.PhongBanID && x.NgayXuat == _DO.NgayTK).OrderBy(x => x.NhanSuID).ToList();
            if (IDDK.Count() == 0)
            {
                TempData["msgSuccess"] = "<script>alert('Không thể cập nhật');</script>";
                return RedirectToAction("Index", "Periodicwarehouse", new { id = _DO.IDUpload, idpb = _DO.PhongBanID });
            }
            List<FilenewstaffValidation> Number = new List<FilenewstaffValidation>();
            int stt = 1;
            foreach (var id in IDDK)
            {
                FilenewstaffValidation Filenewstaff = null;
                Filenewstaff = new FilenewstaffValidation();
                Filenewstaff.IDDSTK = id.IDDSTK;
                Filenewstaff.STT = stt;
                Number.Add(Filenewstaff);
                stt++;
            }   
            var Dis = Number.Where(x=>x.STT >= Convert.ToInt32(_DO.Tu) && x.STT <= Convert.ToInt32(_DO.Den)).ToList();
            try
            {
                foreach (var number in Dis)
                {
                    var IDDKCT = db_context.BHLDTKs.Where(x=>x.DBTKID == number.IDDSTK && x.BHLDID == _DO.BHLDID && x.Size == _DO.Size).FirstOrDefault();
                    if(IDDKCT != null)
                    {
                        db_context.BHLDTK_upload(IDDKCT.IDBHLDTK, _DO.Soluong);
                    }    
                }    
                TempData["msgSuccess"] = "<script>alert('Cập nhập thành công');</script>";

            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Có lỗi khi cập nhật: " + e.Message + "');</script>";
            }

            return RedirectToAction("Index", "Periodicwarehouse", new {id =_DO.IDUpload, idpb = _DO.PhongBanID});
        }

        public ActionResult Enough(int? id, int? idupload)
        {
            var res = (from a in db_context.Upload_searchByID(idupload)
                       join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                       select new FilenewstaffValidation()
                       {
                           IDUpload = a.IDUpload,
                           PhongBanID = (int)a.PhongBanID,
                           TenPB = pb.TenPhongBan,
                           TenFile = (int)a.TenFile,
                           FilePath = a.FilePath,
                           NgayTK = (DateTime)a.NgayTK,
                           TPBP = (int)a.TPBP,
                           NVAT = (int)a.NVAT,
                           TPAT = (int)a.TPAT
                       }).ToList();
            FilenewstaffValidation DO = new FilenewstaffValidation();

            if (res.Count > 0)
            {
                foreach (var a in res)
                {
                    DO.IDUpload = a.IDUpload;
                    DO.PhongBanID = (int)a.PhongBanID;
                    DO.TenFile = (int)a.TenFile;
                    DO.FilePath = a.FilePath;
                    DO.NgayTK = (DateTime)a.NgayTK;
                    DO.GhiChu = a.GhiChu;
                    DO.TPBP = (int)a.TPBP;
                    DO.NVAT = (int)a.NVAT;
                    DO.TPAT = (int)a.TPAT;
                }

                List<TrangBiDK> dk = db_context.TrangBiDKs.ToList();
                ViewBag.BHLDList = new SelectList(dk, "IDTBDK", "TenTrangBi");

                List<PhongBan> pb = db_context.PhongBans.ToList();
                ViewBag.PBList = new SelectList(pb, "IDPhongBan", "TenPhongBan");

                List<Size> sz = db_context.Sizes.ToList();
                ViewBag.SizeList = new SelectList(sz, "IDSize", "TenSize");

                List<TinhTrangTT> tt = db_context.TinhTrangTTs.ToList();
                ViewBag.TTList = new SelectList(tt, "IDTTTT", "TenTT");


                ViewBag.NTK = DO.NgayTK.ToString("yyyy-MM-dd");

            }
            else
            {
                return HttpNotFound();
            }
            return PartialView(DO);

        }
        [HttpPost]
        public ActionResult Enough(FilenewstaffValidation _DO)
        {
            var IDDK = db_context.DinhBienTKs.Where(x => x.PhongBanID == _DO.PhongBanID && x.NgayXuat == _DO.NgayTK).OrderBy(x => x.NhanSuID).ToList();
            if(IDDK.Count() == 0)
            {
                TempData["msgSuccess"] = "<script>alert('Không thể cập nhật');</script>";
                return RedirectToAction("Index", "Periodicwarehouse", new { id = _DO.IDUpload, idpb = _DO.PhongBanID });
            }    
            List<FilenewstaffValidation> Number = new List<FilenewstaffValidation>();
            int stt = 1;
            foreach (var id in IDDK)
            {
                FilenewstaffValidation Filenewstaff = null;
                Filenewstaff = new FilenewstaffValidation();
                Filenewstaff.IDDSTK = id.IDDSTK;
                Filenewstaff.NhanSuID = id.NhanSuID;
                Filenewstaff.STT = stt;
                Number.Add(Filenewstaff);
                stt++;
            }
            var Dis = Number.Where(x => x.STT >= Convert.ToInt32(_DO.Tu) && x.STT <= Convert.ToInt32(_DO.Den)).ToList();
            try
            {
                foreach (var number in Dis)
                {
                    var IDTKCT = db_context.BHLDTKs.Where(x => x.DBTKID == number.IDDSTK && x.BHLDID == _DO.BHLDID && x.Size == _DO.Size).FirstOrDefault();
                    var IDDS = db_context.DinhBienDKs.Where(x => x.NhanSuID == number.NhanSuID && x.NgayXuat == _DO.NgayTK).FirstOrDefault();
                    var IDDSCT = db_context.BHLDDKs.Where(x => x.DBDKID == IDDS.IDDBDK && x.BHLDID == _DO.BHLDID && x.Size == _DO.Size).FirstOrDefault();
                    if (_DO.IDTT == 1 && IDTKCT != null)
                    {
                        db_context.BHLDTK_upload(IDTKCT.IDBHLDTK, IDDSCT.Soluong);

                        
                        DateTime XTT = _DO.NgayTK.AddMonths(1);
                        DateTime startDay = new DateTime(XTT.Year, XTT.Month, 1);
                        DateTime endDay = startDay.AddMonths(1).AddDays(-1);
                        var ID = db_context.DinhBienDKs.Where(x => x.NhanSuID == number.NhanSuID && x.NgayXuat >= startDay && x.NgayXuat <= endDay).FirstOrDefault();
                        if(ID != null)
                        {
                            var IDCT = db_context.BHLDDKs.Where(x => x.DBDKID == ID.IDDBDK && x.BHLDID == _DO.BHLDID).FirstOrDefault();
                            if (IDCT != null)
                            {
                                db_context.BHLDDK_delete(IDCT.IDBHLDDK);
                             
                            }
                            var Check_ = db_context.BHLDDKs.Where(x => x.DBDKID == ID.IDDBDK).Count();
                            if(Check_ == 0)
                            {
                                db_context.DinhBienDK_delete(ID.IDDBDK);
                            }    
                        }    

                    }
                    else if(_DO.IDTT == 2 && IDTKCT != null)
                    {
                        db_context.BHLDTK_upload(IDTKCT.IDBHLDTK, 0);
                    }    

                   

                }
                TempData["msgSuccess"] = "<script>alert('Cập nhập thành công');</script>";

            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Có lỗi khi cập nhật: " + e.Message + "');</script>";
            }

            return RedirectToAction("Index", "Periodicwarehouse", new { id = _DO.IDUpload, idpb = _DO.PhongBanID });
        }

        private List<Demarcation_WarehouseValidation> GetDemarcation(int? IDPhongBan, DateTime? begind, DateTime? endd)
        {
            List<PhongBan> pb1 = db_context.PhongBans.ToList();
            if (IDPhongBan == null) IDPhongBan = 0;
            ViewBag.PBList = new SelectList(pb1, "IDPhongBan", "TenPhongBan", IDPhongBan);

            var res = (from a in db_context.DinhBienTKs
                       join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                       join ns in db_context.NhanViens on a.NhanSuID equals ns.ID
                       join vt in db_context.ViTriTheoDinhBiens on a.VTLVID equals vt.IDVT into ulist4
                       from vt in ulist4.DefaultIfEmpty()
                       join to in db_context.ToTheoDinhBiens on a.ToID equals to.IDT into ulist2
                       from to in ulist2.DefaultIfEmpty()
                       join tt in db_context.TinhTrangNBHLDs on a.TinhTrangNĐ equals tt.IDNBHLD
                       where (a.PhongBanID == IDPhongBan && a.NgayXuat >= begind && a.NgayXuat <= endd)
                       select new Demarcation_WarehouseValidation()
                       {
                           IDDSTK = a.IDDSTK,
                           NhanSuID = (int)a.NhanSuID,
                           MaNV = ns.MaNV,
                           HoTen = ns.HoTen,
                           PhongBanID = (int)a.PhongBanID,
                           TenPhongBan = pb.TenPhongBan,
                           VTLVID = (int?)a.VTLVID ?? default,
                           TenVTLV = vt.TenViTri ?? default,
                           NgayXuat = (DateTime)a.NgayXuat,
                           TinhTrangID = (int)a.TinhTrangID,
                           TinhTrangNĐ = (int)a.TinhTrangNĐ,
                           TenTT = tt.TenTT,
                           ToID = (int?)a.ToID ?? default,
                           TenTo = to.TenTo ?? default
                       }).OrderBy(x => x.NhanSuID).ToList();
            return res;
        }
        private List<PeriodicdetailsValidation> GetDetai(int id)
        {

            var res = (from a in db_context.BHLDTKs.Where(x => x.DBTKID == id)
                       join dk in db_context.DinhBienTKs on a.DBTKID equals dk.IDDSTK
                       join bhld in db_context.TrangBiDKs on a.BHLDID equals bhld.IDTBDK
                       join s in db_context.Sizes on a.Size equals s.IDSize
                       select new PeriodicdetailsValidation()
                       {
                           IDBHLDTK = a.IDBHLDTK,
                           DBTKID = (int)a.DBTKID,
                           PhongBanID = (int)dk.PhongBanID,
                           BHLDID = (int)a.BHLDID,
                           TenBHLD = bhld.TenTrangBi,
                           Soluong = (int)a.Soluong,
                           Size = (int?)a.Size??default,
                           TenSize = s.TenSize,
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
        public ActionResult ExportToExcel(int? IDUpload)
        {
            var IDUpLoad = db_context.Uploads.Where(x=>x.IDUpload == IDUpload).FirstOrDefault();
            int IDPhongBan = Convert.ToInt32(IDUpLoad.PhongBanID);
            int checkID = 0;
            try
            {

                string fileNamemau = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\DinhKy_TK.xlsx";
                string fileNamemaunew = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\DinhKy_TK_Temp.xlsx";
                XLWorkbook Workbook = new XLWorkbook(fileNamemau);
                IXLWorksheet Worksheet = Workbook.Worksheet("DK");
                List<Demarcation_WarehouseValidation> Data = GetDemarcation(IDPhongBan, IDUpLoad.NgayTK, IDUpLoad.NgayTK);
                List<PeriodicdetailsValidation> Detai = null;
                List<PeriodicequipmentValidation> Equipment = GetEquipment();
                List<int> al = new List<int>();

                var CheckDBDK = db_context.DinhBienTKs.Where(x => x.PhongBanID == IDPhongBan && x.NgayXuat >= IDUpLoad.NgayTK && x.NgayXuat <= IDUpLoad.NgayTK).OrderBy(x => x.NhanSuID).ToList();
                foreach (var dbdk in CheckDBDK)
                {
                    var TB = db_context.BHLDTKs.Where(x => x.DBTKID == dbdk.IDDSTK).ToList();

                    foreach (var tb in TB)
                    {
                        checkID = (int)tb.DBTKID;
                        var CheckTB = db_context.BHLDTKs.Where(x => x.BHLDID == tb.BHLDID && x.DBTKID == tb.DBTKID).FirstOrDefault();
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

                        Detai = GetDetai(item.IDDSTK);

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
                    if(IDUpLoad.TKTPBP == 1 && IDUpLoad.TKNVAT == 1 && IDUpLoad.TKTPAT == 1)
                    {
                        Worksheet.Cell("A3").Value ="Ngày hoàn thành phê duyệt: " + IDUpLoad.NgayKDTPAT;
                    }
                    else if(IDUpLoad.TKTPBP == 0 && IDUpLoad.TKNVAT == 1 && IDUpLoad.TKTPAT == 1)
                    {
                        Worksheet.Cell("A3").Value = "Ngày hoàn thành phê duyệt: " + IDUpLoad.NgayKDTPAT;
                    }
                    Workbook.SaveAs(fileNamemaunew);
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                    string fileName = "Danh sách Định kỳ" + DateTime.Now.Date.ToString("dd/MM/yyyy") + ".xlsx";
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
                }
                else
                {

                    if (IDUpLoad.TKTPBP == 1 && IDUpLoad.TKNVAT == 1 && IDUpLoad.TKTPAT == 1)
                    {
                        Worksheet.Cell("A3").Value = "Ngày hoàn thành phê duyệt: " + IDUpLoad.NgayKDTPAT;
                    }
                    else if (IDUpLoad.TKTPBP == 0 && IDUpLoad.TKNVAT == 1 && IDUpLoad.TKTPAT == 1)
                    {
                        Worksheet.Cell("A3").Value = "Ngày hoàn thành phê duyệt: " + IDUpLoad.NgayKDTPAT;
                    }
                    Workbook.SaveAs(fileNamemaunew);
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                    string fileName = "Danh sách Tiêu hao" + DateTime.Now.Date.ToString("dd/MM/yyyy") + ".xlsx";
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
                }
            }
            catch (Exception ex)
            {
                TempData["msg"] = "<script>alert('" + ex + "');window.location.href = '/Everyday/'</script>";
                return View(TempData);
            }
        }

        public ActionResult ExportToExcelData(int? IDUpload, int? ID_Loai)
        {
            var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).FirstOrDefault();
            var IDUpLoad = db_context.Uploads.Where(x => x.IDUpload == IDUpload).FirstOrDefault();
            int IDPhongBan = Convert.ToInt32(IDUpLoad.PhongBanID);
            try
            {

                string fileNamemau = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\DinhKy_TK.xlsx";
                string fileNamemaunew = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\DinhKy_TK_Temp.xlsx";
                XLWorkbook Workbook = new XLWorkbook(fileNamemau);
                IXLWorksheet Worksheet = Workbook.Worksheet("DK");
                List<Demarcation_WarehouseValidation> Data = GetDemarcation(IDPhongBan, IDUpLoad.NgayTK, IDUpLoad.NgayTK);
                List<PeriodicdetailsValidation> Detai = null;
                List<PeriodicequipmentValidation> Equipment = GetEquipment();
                List<int> al = new List<int>();
                List<int> dk = new List<int>();
                var CheckDBDK = db_context.DinhBienTKs.Where(x => x.PhongBanID == IDPhongBan && x.NgayXuat >= IDUpLoad.NgayTK && x.NgayXuat <= IDUpLoad.NgayTK).OrderBy(x => x.NhanSuID).ToList();
                foreach (var dbdk in CheckDBDK)
                {
                    var TB = db_context.BHLDTKs.Where(x => x.DBTKID == dbdk.IDDSTK).ToList();
                    foreach (var tb in TB)
                    {
                        if (tb.Soluong == 0)
                        {
                            al.Add((int)tb.BHLDID);
                            dk.Add((int)dbdk.IDDSTK);
                        }
                    }

                }
                int row = 6, stt = 0, icol = 1;
                if (Data.Count > 0)
                {
                    List<int> distinct = al.Distinct().ToList();
                    if(distinct.Count <= 0)
                    {
                        TempData["msgError"] = "<script>alert('Không có số lượng thiếu tồn');</script>";
                        if(ID_Loai == 1)
                        {
                            return RedirectToAction("Index", "Link", new { id = IDUpload, idpb = IDPhongBan, idl = IDUpLoad.TenFile });
                        }    
                       else
                        {
                            return RedirectToAction("Index", "Periodicwarehouse", new { id = IDUpload, idpb = IDPhongBan, idl = IDUpLoad.TenFile });
                        }    
                    }
                    List<int> distinct_dk = dk.Distinct().ToList();
                    if(distinct_dk.Count <= 0)
                    {
                        TempData["msgError"] = "<script>alert('Không có số lượng thiếu tồn');</script>";
                        if (ID_Loai == 1)
                        {
                            return RedirectToAction("Index", "Link", new { id = IDUpload, idpb = IDPhongBan, idl = IDUpLoad.TenFile });
                        }
                        else
                        {
                            return RedirectToAction("Index", "Periodicwarehouse", new { id = IDUpload, idpb = IDPhongBan, idl = IDUpLoad.TenFile });
                        }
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

                    foreach (var item in distinct_dk)
                    {
                        var DinhKy = db_context.DinhBienTKs.Where(x => x.IDDSTK == item).FirstOrDefault();
                        var IDNhanVien = db_context.NhanViens.Where(x => x.ID == DinhKy.NhanSuID).FirstOrDefault();
                        var ID_TH = db_context.ThoiHanBHLDDKs.Where(x => x.NhanSuID == IDNhanVien.ID).FirstOrDefault();
                        row++; stt++; icol = 1;

                        Detai = GetDetai(DinhKy.IDDSTK);

                        Worksheet.Cell(row, icol).Value = stt;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        //Worksheet.Range("A7","B7").Merge();

                        icol++;

                        Worksheet.Cell(row, icol).Value = IDNhanVien.MaNV;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                        //Worksheet.Range("C7", "D7").Merge();

                        icol++;
                        Worksheet.Cell(row, icol).Value = IDNhanVien.HoTen;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                        //Worksheet.Range(row, icol, (row + ChiTiet.Count), icol).Merge();

                        icol++;
                        Worksheet.Cell(row, icol).Value = IDNhanVien.PhongBan.TenPhongBan;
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
                        }    
                      
                        //Worksheet.Range(row, icol, (row + ChiTiet.Count), icol).Merge();

                        foreach (var item1 in Detai)
                        {
                            int icol1 = 1;

                            foreach (var item2 in Equipment)
                            {

                                var res = Worksheet.Cell(5, (icol1 + 6)).Value.ToString();
                                icol1++;

                                if (res == item1.TenBHLD && item1.Soluong == 0)
                                {
                                    var TH_CT = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == ID_TH.IDTHDK && x.BHLDID == item1.BHLDID).FirstOrDefault();
                                    if(item1.GhiChu == "2" || item1.GhiChu == "Danh sách bổ sung bộ thứ 3")
                                    {
                                        if (TH_CT != null)
                                        {
                                            if (item1.TenBHLD != null && item1.Size != null)
                                            {
                                                if(TH_CT.SoLuong == 3)
                                                {
                                                    //icol++;
                                                    Worksheet.Cell(row, (icol1 + 5)).Value = 1;
                                                    Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                                    Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                                    Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.WrapText = true;
                                                }    
                                                else
                                                {
                                                    //icol++;
                                                    Worksheet.Cell(row, (icol1 + 5)).Value = 2;
                                                    Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                                    Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                                    Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.WrapText = true;
                                                }    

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
                                                Worksheet.Cell(row, (icol1 + 5)).Value = TH_CT.SoLuong;
                                                Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                                Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                                Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.WrapText = true;
                                                icol++;
                                            }
                                            break;
                                        }
                                    }  
                                    else
                                    {
                                        if (TH_CT != null)
                                        {
                                            if (item1.TenBHLD != null && item1.Size != null)
                                            {
                                                //icol++;
                                                Worksheet.Cell(row, (icol1 + 5)).Value = TH_CT.SoLuong;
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
                                                Worksheet.Cell(row, (icol1 + 5)).Value = TH_CT.SoLuong;
                                                Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                                Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                                Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.WrapText = true;
                                                icol++;
                                            }
                                            break;
                                        }
                                    }    
                              
                             
                                }
                                icol1++;

                            }

                        }

                    }

                    Worksheet.Range("A7:AD" + (row)).Style.Font.SetFontName("Times New Roman");
                    Worksheet.Range("A7:AD" + (row)).Style.Font.SetFontSize(13);
                    Worksheet.Range("A7:AD" + (row)).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    Worksheet.Range("A7:AD" + (row)).Style.Border.InsideBorder = XLBorderStyleValues.Thin;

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

        public ActionResult Edit(int? id, int? idpb, int? idup, int? idl)
        {
            var res = (from a in db_context.BHLDTKs.Where(x=>x.IDBHLDTK == id)
                       select new PeriodicdetailsValidation
                       {
                           IDBHLDTK = a.IDBHLDTK,
                           DBTKID = (int)a.DBTKID,
                           BHLDID = (int)a.BHLDID,
                           Soluong = (int)a.Soluong,
                           Size = (int)a.Size,
                           PhongBanID = (int?)idpb??default,
                           IDUpload =(int?)idup??default,
                           IDLoai = (int?)idl??default,

                       }).ToList();
            PeriodicdetailsValidation DO = new PeriodicdetailsValidation();

            if (res.Count > 0)
            {
                foreach (var a in res)
                {
                    DO.IDBHLDTK = a.IDBHLDTK;
                    DO.DBTKID = (int)a.DBTKID;
                    DO.BHLDID = (int)a.BHLDID;
                    DO.Soluong = (int)a.Soluong;
                    DO.Size = (int)a.Size;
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
        public ActionResult Edit(PeriodicdetailsValidation _DO, int id)
        {
            try
            {
                var ID_CT_TK = db_context.BHLDTKs.Where(x=>x.IDBHLDTK == id).FirstOrDefault();
                var ID_TK = db_context.DinhBienTKs.Where(x=>x.IDDSTK == ID_CT_TK.DBTKID).FirstOrDefault();

                db_context.BHLDTK_update(_DO.IDBHLDTK, _DO.Soluong, _DO.Size);

                if(_DO.Soluong != 0)
                {
                    DateTime Day = (DateTime)ID_TK.NgayXuat;
                    DateTime Now = Day.AddMonths(1);
                    DateTime startDay = new DateTime(Now.Year, Now.Month, 1);
                    DateTime endDay = startDay.AddMonths(1).AddDays(-1);
                    var ID_DK = db_context.DinhBienDKs.Where(x => x.NhanSuID == ID_TK.NhanSuID && x.NgayXuat >= startDay && x.NgayXuat <= endDay).FirstOrDefault();
                    if (ID_DK != null)
                    {
                        var ID_CT_DK = db_context.BHLDDKs.Where(x => x.DBDKID == ID_DK.IDDBDK && x.BHLDID == _DO.BHLDID).FirstOrDefault();
                        if(ID_CT_DK != null)
                        {
                            db_context.BHLDDK_delete(ID_CT_DK.IDBHLDDK);
                        }    

                        var Check_ = db_context.BHLDDKs.Where(x => x.DBDKID == ID_DK.IDDBDK).Count();
                        if(Check_ == 0)
                        {
                            db_context.DinhBienDK_delete(ID_DK.IDDBDK);
                        }    
                    }

                }
                else if(_DO.Soluong == 0)
                {
                    DateTime NgayX = (DateTime)ID_TK.NgayXuat;
                    DateTime Now = NgayX.AddMonths(1);
                    DateTime startDay = new DateTime(Now.Year, Now.Month, 1);
                    DateTime endDay = startDay.AddMonths(1).AddDays(-1);
                    var GhiChu = "1";

                    var KT = db_context.DinhBienDKs.Where(x => x.NhanSuID == ID_TK.NhanSuID && x.NgayXuat >= startDay && x.NgayXuat <= endDay).FirstOrDefault();
                    var IDTHDK = db_context.ThoiHanBHLDDKs.Where(x => x.NhanSuID == ID_TK.NhanSuID).FirstOrDefault();
                    var IDTHDKCT = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == IDTHDK.IDTHDK && x.BHLDID == ID_CT_TK.BHLDID).FirstOrDefault();
                    int SoLuong = ((int)IDTHDKCT.SoLuong) - ((int)_DO.Soluong);
                    if (KT == null)
                    {
                        DateTime NgayXuat = (DateTime)ID_TK.NgayXuat;
                        DateTime NgayBS = NgayXuat.AddMonths(1);
                        System.Data.Entity.Core.Objects.ObjectParameter returnIDDBDK = new System.Data.Entity.Core.Objects.ObjectParameter("IDDBDK", typeof(int));
                        db_context.DinhBienDK_insertDS(ID_TK.NhanSuID, ID_TK.PhongBanID, ID_TK.ToID, ID_TK.VTLVID, NgayBS, 0, 0, null, returnIDDBDK);
                        int DBDKID = Convert.ToInt32(returnIDDBDK.Value);
                        db_context.BHLDDK_insertDS(DBDKID, ID_CT_TK.BHLDID, SoLuong, ID_CT_TK.Size, GhiChu);
                    }
                    else
                    {
                        db_context.BHLDDK_insertDS(KT.IDDBDK, ID_CT_TK.BHLDID, SoLuong, ID_CT_TK.Size, GhiChu);
                    }
                }    
                TempData["msgSuccess"] = "<script>alert('Cập nhập thành công');</script>";

            }
            catch (Exception e)
            {
                TempData["msgSuccess"] = "<script>alert('Cập nhập thất bại " + e.Message + " ');</script>";
            }

            return RedirectToAction("Index", "Periodicwarehouse", new { id = _DO.IDUpload, idpb = _DO.PhongBanID });
        }

        public ActionResult Refresh(PeriodicdetailsValidation _DO, int? id, int? idpb)
        {

            try
            {
                var upload = db_context.Uploads.Where(x=>x.IDUpload == id && x.PhongBanID == idpb).FirstOrDefault();
                var refresh = db_context.DinhBienTKs.Where(x => x.PhongBanID == upload.PhongBanID && x.NgayXuat == upload.NgayTK).ToList();
                foreach (var item in refresh)
                {
                    db_context.DinhBienTK_save(item.IDDSTK, 0);
                }
                TempData["msgSuccess"] = "<script>alert('Cập nhập thành công');</script>";
            }
            catch (Exception e)
            {
                TempData["msgSuccess"] = "<script>alert('Cập nhập thất bại " + e.Message + " ');</script>";
            }

            return RedirectToAction("Index", "WarehousePeriodic");
        }

        public ActionResult ExportToExcel_Sum(DateTime? begind, DateTime? endd)
        {
            try
            {

                string fileNamemau = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\BM_TongTB.xlsx";
                string fileNamemaunew = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\BM_TongTB_Temp.xlsx";
                XLWorkbook Workbook = new XLWorkbook(fileNamemau);
                IXLWorksheet Worksheet = Workbook.Worksheet("SUM");
                int row = 6, stt = 0, icol = 1;

                var List = db_context.TrangBiDKs.ToList();
                foreach (var item in List)
                {
                    
                    var Deatail_List =(from a in db_context.BHLDTKs
                               join dk in db_context.DinhBienTKs on a.DBTKID equals dk.IDDSTK
                               join bhld in db_context.TrangBiDKs on a.BHLDID equals bhld.IDTBDK                     
                               where (dk.NgayXuat >= begind && dk.NgayXuat <= endd)
                               select new PeriodicdetailsValidation()
                               {
                                   IDBHLDTK = a.IDBHLDTK,
                                   DBTKID = (int)a.DBTKID,
                                   PhongBanID = (int)dk.PhongBanID,
                                   NgayXuat = (DateTime)dk.NgayXuat,
                                   BHLDID = (int)a.BHLDID,
                                   TenBHLD = bhld.TenTrangBi,
                                   Soluong = (int)a.Soluong,
                                   Size = (int?)a.Size?? default
                               }).ToList();

                    var Sum = Deatail_List.Where(x=>x.BHLDID == item.IDTBDK).Sum(x => x.Soluong);
                    if(Sum > 0)
                    {
                        row++; stt++;
                        icol = 1;
                        Worksheet.Cell(row, icol).Value = stt;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;



                        icol++;

                        Worksheet.Cell(row, icol).Value = item.TenTrangBi;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;

                        icol++;

                        Worksheet.Cell(row, icol).Value = Sum;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                    }    

                }


                Worksheet.Range("A6:C" + (row)).Style.Font.SetFontName("Times New Roman");
                Worksheet.Range("A6:C" + (row)).Style.Font.SetFontSize(13);
                Worksheet.Range("A6:C" + (row)).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                Worksheet.Range("A6:C" + (row)).Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                Workbook.SaveAs(fileNamemaunew);
                byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                string fileName = "Danh sách Định kỳ" + DateTime.Now.Date.ToString("dd/MM/yyyy") + ".xlsx";
                return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
            }
            catch (Exception ex)
            {
                TempData["msg"] = "<script>alert('" + ex + "');window.location.href = '/Everyday/'</script>";
                return View(TempData);
            }
        }

        public ActionResult Upload_T(int? id, int? idupload)
        {
            var res = (from a in db_context.Upload_searchByID(idupload)
                       join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                       select new FilenewstaffValidation()
                       {
                           IDUpload = a.IDUpload,
                           PhongBanID = (int)a.PhongBanID,
                           TenPB = pb.TenPhongBan,
                           TenFile = (int)a.TenFile,
                           FilePath = a.FilePath,
                           NgayTK = (DateTime)a.NgayTK,
                           TPBP = (int)a.TPBP,
                           NVAT = (int)a.NVAT,
                           TPAT = (int)a.TPAT
                       }).ToList();
            FilenewstaffValidation DO = new FilenewstaffValidation();

            if (res.Count > 0)
            {
                foreach (var a in res)
                {
                    DO.IDUpload = a.IDUpload;
                    DO.PhongBanID = (int)a.PhongBanID;
                    DO.TenFile = (int)a.TenFile;
                    DO.FilePath = a.FilePath;
                    DO.NgayTK = (DateTime)a.NgayTK;
                    DO.GhiChu = a.GhiChu;
                    DO.TPBP = (int)a.TPBP;
                    DO.NVAT = (int)a.NVAT;
                    DO.TPAT = (int)a.TPAT;
                }

                List<TrangBiDK> dk = db_context.TrangBiDKs.ToList();
                ViewBag.BHLDList = new SelectList(dk, "IDTBDK", "TenTrangBi");

                List<PhongBan> pb = db_context.PhongBans.ToList();
                ViewBag.PBList = new SelectList(pb, "IDPhongBan", "TenPhongBan");

                List<Size> sz = db_context.Sizes.ToList();
                ViewBag.SizeList = new SelectList(sz, "IDSize", "TenSize");

                ViewBag.NTK = DO.NgayTK.ToString("yyyy-MM-dd");

            }
            else
            {
                return HttpNotFound();
            }
            return PartialView(DO);

        }
        [HttpPost]
        public ActionResult Upload_T(FilenewstaffValidation _DO)
        {
            var IDDK_T = db_context.DinhBien_T.Where(x => x.PhongBanID == _DO.PhongBanID && x.NgayXuat == _DO.NgayTK).OrderBy(x => x.ToID).ToList();
            if (IDDK_T.Count() == 0)
            {
                TempData["msgSuccess"] = "<script>alert('Không thể cập nhật');</script>";
                return RedirectToAction("Index", "Periodicwarehouse", new { id = _DO.IDUpload, idpb = _DO.PhongBanID });
            }
            List<ConsumedregularlyValidation> Number = new List<ConsumedregularlyValidation>();
            int stt = 1;
            foreach (var id in IDDK_T)
            {
                ConsumedregularlyValidation Filenewstaff = null;
                Filenewstaff = new ConsumedregularlyValidation();
                Filenewstaff.IDDB_T = id.IDDB_T;
                Filenewstaff.PhanXuongID = (int)id.PhanXuongID;
                Filenewstaff.ToID = (int)id.ToID;
                Filenewstaff.STT = stt;
                Number.Add(Filenewstaff);
                stt++;
            }
            var Dis = Number.Where(x => x.STT >= Convert.ToInt32(_DO.Tu) && x.STT <= Convert.ToInt32(_DO.Den)).ToList();
            try
            {
                foreach (var number in Dis)
                {
                    var IDDKCT = db_context.BHLD_T.Where(x => x.DB_T_ID == number.IDDB_T && x.BHLDID == _DO.BHLDID && x.SizeID == _DO.Size).FirstOrDefault();
                    if (IDDKCT != null)
                    {
                        db_context.BHLD_T_update(IDDKCT.IDDBT_CT, _DO.BHLDID, _DO.Soluong,_DO.Size, null);
                    }
                }
                TempData["msgSuccess"] = "<script>alert('Cập nhập thành công');</script>";

            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Có lỗi khi cập nhật: " + e.Message + "');</script>";
            }

            return RedirectToAction("Indes", "Detail_Filenewstaff", new { id = _DO.IDUpload, idpb = _DO.PhongBanID });
        }

    }
}