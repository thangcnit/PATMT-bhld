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

namespace QLNT.Controllers.Protection
{
    public class WarehouseConsumableController : Controller
    {
        QLNhaThauEntities db_context = new QLNhaThauEntities();
        // GET: WarehouseConsumable
        public ActionResult Index(int? page, int? IDPhongBan, DateTime? begind, DateTime? endd)
        {
            List<PhongBan> pb1 = db_context.PhongBans.ToList();
            if (IDPhongBan == null) IDPhongBan = 0;
            ViewBag.PBList = new SelectList(pb1, "IDPhongBan", "TenPhongBan", IDPhongBan);

            var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).SingleOrDefault();
            var pbt = db_context.PhongBans.Where(x => x.IDPhongBan == nd.NhanVien.IDPhongBan).SingleOrDefault();

            DateTime Now = DateTime.Now;
            DateTime startDay = new DateTime(Now.Year, Now.Month, 1);
            DateTime endDay = startDay.AddMonths(1).AddDays(-1);

            var res = (from a in db_context.Uploads.Where(x => x.TKTPBP == 1 && x.TKNVAT == 1 && x.TKTPAT == 1 && x.TenFile == 3 || x.TKTPBP == 0 && x.TKNVAT == 1 && x.TKTPAT == 1 && x.TenFile == 3||
                       x.TKTPBP == 1 && x.TKNVAT == 1 && x.TPAT == 0 && x.TenFile == 3 || x.TKTPBP == 0 && x.TKNVAT == 1 && x.TPAT == 0 && x.TenFile == 3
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

            if (begind == null && endd == null)
            {
                res = res.Where(x => x.NgayTK >= startDay && x.NgayTK <= endDay);
            }
            else
            {
                res = res.Where(x => x.NgayTK >= begind && x.NgayTK <= endd);
            }
            if (page == null) page = 1;
            int pageSize = 20;
            int pageNumber = ((int)(page ?? 1));
            return View(res.ToList().ToPagedList(pageNumber, pageSize));
        }
        public ActionResult Confirm(FilenewstaffValidation _DO, FormCollection collection, DateTime? date = null)
        {
            int ID_ = 0;
            try
            {
                foreach (var key in collection.AllKeys)
                {
                    int IDTH = Convert.ToInt32(key);
                    ID_ = Convert.ToInt32(key);
                    var IDDBTH = db_context.DinhBienTHs.Where(x => x.IDDBTH == IDTH).FirstOrDefault();
                    var IDDBTHCT = db_context.BHLDTHs.Where(x => x.DBTHID == IDTH).ToList();
                    var NhanVienID = db_context.NhanViens.Where(x => x.ID == IDDBTH.NhanSuID).FirstOrDefault();
                    if (NhanVienID.IDTinhTrangLV != 0)
                    {
                        if (IDDBTH.TinhTrangID == 0)
                        {
                            db_context.DinhBienTH_save(IDDBTH.IDDBTH, 1, DateTime.Now);

                            foreach (var item in IDDBTHCT)
                            {
                                var GhiChu = "Danh sách bổ sung định biên theo CBNV";
                                var IDTHTH = db_context.ThoiHanBHLDDKs.Where(x => x.NhanSuID == IDDBTH.NhanSuID).FirstOrDefault();
                                if (IDTHTH == null)
                                {
                                    TempData["msgError"] = "<script>alert('Vui lòng kiểm tra thông tin nhân viên: " + NhanVienID.MaNV + "');</script>";
                                    return RedirectToAction("Index", "Consumablewarehouse");
                                }
                                var IDTHTHCT = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == IDTHTH.IDTHDK && x.BHLDID == item.BHLDID).FirstOrDefault();
                                if (IDTHTHCT != null)
                                {
                                    if (item.GhiChu == null || item.GhiChu == "")
                                    {
                                        DateTime THN = DateTime.Now;
                                        DateTime THNTT = THN.AddMonths((int)IDTHTHCT.ThoiHan);
                                        db_context.ThoiHanBHLDDKCT_updateTHNTT(IDTHTHCT.IDTHDDKCT, THN, THNTT);
                                    }
                                    int SoLuong = ((int)IDTHTHCT.SoLuong) - ((int)item.Soluong);

                                    if (IDTHTHCT.ThoiHan != 1 && SoLuong > 0)
                                    {
                                        DateTime NgayXuat = (DateTime)IDDBTH.NgayXuat;
                                        DateTime NgayBS = NgayXuat.AddMonths(1);
                                        System.Data.Entity.Core.Objects.ObjectParameter returnIDDBTH = new System.Data.Entity.Core.Objects.ObjectParameter("IDDBTH", typeof(int));
                                        db_context.DinhBienTH_insertDS(IDDBTH.NhanSuID, IDDBTH.PhongBanID, IDDBTH.ToID, IDDBTH.VTLVID, NgayBS, 0, 0, null, returnIDDBTH);
                                        int BDTHID = Convert.ToInt32(returnIDDBTH.Value);
                                        db_context.BHLDTH_insertDS(BDTHID, item.BHLDID, SoLuong, GhiChu);
                                    }

                                }

                            }
                            TempData["msgError"] = "<script>alert('Xác nhận nhận đồ thành công');</script>";
                        }
                        else if (date != null)
                        {
                            db_context.DinhBienTH_save(IDDBTH.IDDBTH, 1, (DateTime)date);

                            foreach (var item in IDDBTHCT)
                            {
                                var GhiChu = "Danh sách bổ sung định biên theo CBNV";
                                var IDTHTH = db_context.ThoiHanBHLDDKs.Where(x => x.NhanSuID == IDDBTH.NhanSuID).FirstOrDefault();
                                if (IDTHTH == null)
                                {
                                    TempData["msgError"] = "<script>alert('Vui lòng kiểm tra thông tin nhân viên: " + NhanVienID.MaNV + "');</script>";
                                    return RedirectToAction("Index", "Consumablewarehouse");
                                }
                                var IDTHTHCT = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == IDTHTH.IDTHDK && x.BHLDID == item.BHLDID).FirstOrDefault();
                                if (IDTHTHCT != null)
                                {
                                    if (item.GhiChu == null || item.GhiChu == "")
                                    {
                                        DateTime THN = (DateTime)date;
                                        DateTime THNTT = THN.AddMonths((int)IDTHTHCT.ThoiHan);
                                        db_context.ThoiHanBHLDDKCT_updateTHNTT(IDTHTHCT.IDTHDDKCT, THN, THNTT);
                                    }
                                    int SoLuong = ((int)IDTHTHCT.SoLuong) - ((int)item.Soluong);

                                    if (IDTHTHCT.ThoiHan != 1 && SoLuong > 0)
                                    {
                                        DateTime NgayXuat = (DateTime)date;
                                        DateTime NgayBS = NgayXuat.AddMonths(1);
                                        System.Data.Entity.Core.Objects.ObjectParameter returnIDDBTH = new System.Data.Entity.Core.Objects.ObjectParameter("IDDBTH", typeof(int));
                                        db_context.DinhBienTH_insertDS(IDDBTH.NhanSuID, IDDBTH.PhongBanID, IDDBTH.ToID, IDDBTH.VTLVID, NgayBS, 0, 0, null, returnIDDBTH);
                                        int BDTHID = Convert.ToInt32(returnIDDBTH.Value);
                                        db_context.BHLDTH_insertDS(BDTHID, item.BHLDID, SoLuong, GhiChu);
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
            var Check_ID = db_context.DinhBienTHs.Where(x => x.IDDBTH == ID_).FirstOrDefault();
            var IDUpload = db_context.Uploads.Where(x => x.NgayTK == Check_ID.NgayXuat && x.PhongBanID == Check_ID.PhongBanID).FirstOrDefault();

            var Dk = db_context.DinhBienTHs.Where(x => x.NgayXuat >= Check_ID.NgayXuat && x.NgayXuat <= Check_ID.NgayXuat && x.PhongBanID == Check_ID.PhongBanID && x.PheDuyetID == 1).ToList();
            foreach (var item in Dk)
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
            return RedirectToAction("Index", "Consumablewarehouse", new { id = IDUpload.IDUpload, idpb = IDUpload.PhongBanID, idl = 3 });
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
            var IDTH = db_context.DinhBienTHs.Where(x => x.PhongBanID == _DO.PhongBanID && x.NgayXuat == _DO.NgayTK).OrderBy(x => x.NhanSuID).ToList();
            List<FilenewstaffValidation> Number = new List<FilenewstaffValidation>();
            int stt = 1;
            foreach (var id in IDTH)
            {
                FilenewstaffValidation Filenewstaff = null;
                Filenewstaff = new FilenewstaffValidation();
                Filenewstaff.IDDBTH = id.IDDBTH;
                Filenewstaff.STT = stt;
                Number.Add(Filenewstaff);
                stt++;
            }
            var Dis = Number.Where(x => x.STT >= Convert.ToInt32(_DO.Tu) && x.STT <= Convert.ToInt32(_DO.Den)).ToList();
            try
            {
                foreach (var number in Dis)
                {
                    var IDTHCT = db_context.BHLDTHs.Where(x => x.DBTHID == number.IDDBTH && x.BHLDID == _DO.BHLDID).FirstOrDefault();
                    if (IDTHCT != null)
                    {
                        db_context.BHLDTH_update(IDTHCT.IDBHLDTH, IDTHCT.BHLDID, _DO.Soluong);
                    }
                }
                TempData["msgSuccess"] = "<script>alert('Cập nhập thành công');</script>";

            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Có lỗi khi cập nhật: " + e.Message + "');</script>";
            }

            return RedirectToAction("Index", "Consumablewarehouse", new { id = _DO.IDUpload, idpb = _DO.PhongBanID });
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
                //List<TrangBiTH> dk = db_context.TrangBiTHs.ToList();
                //ViewBag.BHLDList = new SelectList(dk, "IDTBTH", "TenTrangBi");

                List<PhongBan> pb = db_context.PhongBans.ToList();
                ViewBag.PBList = new SelectList(pb, "IDPhongBan", "TenPhongBan");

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
            var IDTH = db_context.DinhBienTHs.Where(x => x.PhongBanID == _DO.PhongBanID && x.NgayXuat == _DO.NgayTK).OrderBy(x => x.NhanSuID).ToList();
            List<FilenewstaffValidation> Number = new List<FilenewstaffValidation>();
            int stt = 1;
            foreach (var id in IDTH)
            {
                FilenewstaffValidation Filenewstaff = null;
                Filenewstaff = new FilenewstaffValidation();
                Filenewstaff.IDDBTH = id.IDDBTH;
                Filenewstaff.STT = stt;
                Number.Add(Filenewstaff);
                stt++;
            }
            var Dis = Number.Where(x => x.STT >= Convert.ToInt32(_DO.Tu) && x.STT <= Convert.ToInt32(_DO.Den)).ToList();
            try
            {
                foreach (var number in Dis)
                {
                    var IDTHCT = db_context.BHLDTHs.Where(x => x.DBTHID == number.IDDBTH && x.BHLDID == _DO.BHLDID).FirstOrDefault();
                    if (IDTHCT != null)
                    {
                        db_context.BHLDTH_update(IDTHCT.IDBHLDTH, IDTHCT.BHLDID, _DO.Soluong);
                    }
                }
                TempData["msgSuccess"] = "<script>alert('Cập nhập thành công');</script>";

            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Có lỗi khi cập nhật: " + e.Message + "');</script>";
            }

            return RedirectToAction("Index", "Consumablewarehouse", new { id = _DO.IDUpload, idpb = _DO.PhongBanID });
        }
    }

}