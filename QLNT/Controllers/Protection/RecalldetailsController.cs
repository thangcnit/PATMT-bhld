using PagedList;
using QLNT.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity.Migrations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QLNT.Controllers
{
    public class RecalldetailsController : Controller
    {
        QLNhaThauEntities db_context = new QLNhaThauEntities();
        // GET: Recalldetails
        public ActionResult Index(int? page, int? id)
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
            if(id != null || id != 0)
            {
                res = res.ToList();
            }    

            if (page == null) page = 1;
            int pageSize = 10;
            int pageNumber = ((int)(page ?? 1));
            return View(res.ToList().ToPagedList(pageNumber, pageSize));
        }
        public ActionResult Edit(int? id)
        {
            var res = (from a in db_context.ThoiHanBHLDDKCTs.Where(x=>x.IDTHDDKCT == id)
                       select new PeriodicalperiodDetaiValidation
                       {
                           IDTHDDKCT = a.IDTHDDKCT,
                           THDKID = (int)a.THDKID,
                           BHLDID = (int)a.BHLDID,
                           ThoiHan = (int)a.ThoiHan,
                           NgayNV = (DateTime?)a.NgayNV ?? default,
                           ThoiHanNTT = (DateTime?)a.ThoiHanNTT ?? default,
                           SoLuong = (int)a.SoLuong,
                           Size = (int?)a.Size ?? default,
                           GhiChu = a.GhiChu,
                           VatTuID =(int?)a.VatTuID?? default,
                           SoLuongThuHoi = (int?)a.SoLuongThuHoi ?? default,
                           ThuHoiTaiChe = (int?)a.ThuHoiTaiChe ?? default,
                           ThuHoiTieuHuy = (int?)a.ThuHoiTieuHuy ?? default

                       }).ToList();
            PeriodicalperiodDetaiValidation DO = new PeriodicalperiodDetaiValidation();

            if (res.Count > 0)
            {
                foreach (var a in res)
                {
                    DO.IDTHDDKCT = a.IDTHDDKCT;
                    DO.THDKID = (int)a.THDKID;
                    DO.BHLDID = (int)a.BHLDID;
                    DO.ThoiHan = (int)a.ThoiHan;
                    DO.NgayNV = (DateTime?)a.NgayNV ?? default;
                    DO.ThoiHanNTT = (DateTime?)a.ThoiHanNTT ?? default;
                    DO.SoLuong = (int)a.SoLuong;
                    DO.Size = (int?)a.Size ?? default;
                    DO.GhiChu = a.GhiChu;
                    DO.VatTuID = (int?)a.VatTuID?? default;
                    DO.SoLuongThuHoi = (int?)a.SoLuongThuHoi ?? default;
                    DO.ThuHoiTaiChe = (int?)a.ThuHoiTaiChe ?? default;
                    DO.ThuHoiTieuHuy = (int?)a.ThuHoiTieuHuy ?? default;

                }
                db_context.Configuration.ProxyCreationEnabled = false;
                List<TrangBiDK> bh = db_context.TrangBiDKs.ToList();
                ViewBag.IDTBDK = new SelectList(bh, "IDTBDK", "TenTrangBi", DO.BHLDID);

                List<Size> s = db_context.Sizes.ToList();
                ViewBag.IDSize = new SelectList(s, "IDSize", "TenSize", DO.Size);

                List<MaVatTu> vt = db_context.MaVatTus.ToList();
                ViewBag.VatTuID = new SelectList(vt, "IDVatTu", "TenVatTu", DO.VatTuID);

                ViewBag.NNV = DO.NgayNV.ToString("yyyy-MM-dd");
            }
            else
            {
                return HttpNotFound();
            }
            return PartialView(DO);
        }
        [HttpPost]
        public ActionResult Edit(PeriodicalperiodDetaiValidation _DO, int id, int? idl)
        {
            var idbhldxedit = db_context.ThoiHanBHLDDKCTs.Where(x => x.IDTHDDKCT == id).FirstOrDefault();
            try
            {
                    db_context.ThoiHanBHLDDKCT_UpdateTH(_DO.IDTHDDKCT, _DO.IDSize, _DO.ThuHoiTaiChe, _DO.ThuHoiTieuHuy, _DO.GhiChu);
                    TempData["msgSuccess"] = "<script>alert('Cập nhập thành công');</script>";
               
            }
            catch (Exception e)
            {
                TempData["msgSuccess"] = "<script>alert('Cập nhập thất bại " + e.Message + " ');</script>";
            }
            return RedirectToAction("Index", "Recalldetails", new { id = idbhldxedit.THDKID });
        }

        public ActionResult Indes(int? page, int? id)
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

            if (page == null) page = 1;
            int pageSize = 10;
            int pageNumber = ((int)(page ?? 1));
            return View(res.ToList().ToPagedList(pageNumber, pageSize));
        }

        public ActionResult Index_CT_TH(int? page, int? id)
        {

            var res = (from a in db_context.BHLĐXuat.Where(x => x.BDNVID == id)
                       join db in db_context.DinhBienNVs on a.BDNVID equals db.IDBDNV
                       join dk in db_context.TrangBiDKs on a.BHLDID equals dk.IDTBDK
                       join s in db_context.Sizes on a.Size equals s.IDSize into ulist1
                       from s in ulist1.DefaultIfEmpty()
                       select new ExportprotectionValidation()
                       {
                           IDBHLDX = a.IDBHLDX,
                           BDNVID = (int)a.BDNVID,
                           BHLDID = (int)a.BHLDID,
                           TenBHLD = dk.TenTrangBi,
                           Soluong = (int)a.Soluong,
                           Size = (int?)a.Size ?? default,
                           TenSize = s.TenSize ?? default,
                           TinhTrangID = (int?)db.TinhTrangID ?? default,
                           ThuHoiTaiChe = (int?)a.ThuHoiTaiChe??default,
                           ThuHoiTieuHuy = (int?)a.ThuHoiTieuHuy??default,
                           GhiChu = a.GhiChu
                       });

            if (page == null) page = 1;
            int pageSize = 10;
            int pageNumber = ((int)(page ?? 1));
            return View(res.ToList().ToPagedList(pageNumber, pageSize));
        }
        public ActionResult Edit_NVM(int? id)
        {
            var res = (from a in db_context.BHLĐXuat.Where(x=>x.IDBHLDX == id)
                       select new ExportprotectionValidation
                       {
                           IDBHLDX = a.IDBHLDX,
                           BDNVID = (int)a.BDNVID,
                           BHLDID = (int)a.BHLDID,
                           Soluong = (int)a.Soluong,
                           Size = (int)a.Size, 
                           ThuHoiTieuHuy = (int?)a.ThuHoiTieuHuy??default,
                           ThuHoiTaiChe = (int?)a.ThuHoiTaiChe??default,
                           GhiChu = a.GhiChu


                       }).ToList();
            ExportprotectionValidation DO = new ExportprotectionValidation();

            if (res.Count > 0)
            {
                foreach (var a in res)
                {
                    DO.IDBHLDX = a.IDBHLDX;
                    DO.BDNVID = (int)a.BDNVID;
                    DO.BHLDID = (int)a.BHLDID;
                    DO.Soluong = (int)a.Soluong;
                    DO.Size = (int)a.Size;
                    DO.ThuHoiTieuHuy = (int?)a.ThuHoiTieuHuy ?? default;
                    DO.ThuHoiTaiChe = (int?)a.ThuHoiTaiChe ?? default;
                    DO.GhiChu = a.GhiChu;

                }
                List<TrangBiDK> dk = db_context.TrangBiDKs.ToList();
                ViewBag.BHLDList = new SelectList(dk, "IDTBDK", "TenTrangBi");

                List<Size> s = db_context.Sizes.ToList();
                ViewBag.IDSize = new SelectList(s, "IDSize", "TenSize", DO.Size);
            }
            else
            {
                return HttpNotFound();
            }
            return PartialView(DO);
        }
        [HttpPost]
        public ActionResult Edit_NVM(ExportprotectionValidation _DO, int id, int? idl)
        {
            var idbhldxedit = db_context.BHLĐXuat.Where(x => x.IDBHLDX == id).FirstOrDefault();
            try
            {
                

                db_context.BHLĐXuat_UpdateTH(_DO.IDBHLDX, _DO.IDSize, _DO.ThuHoiTaiChe, _DO.ThuHoiTieuHuy);

                TempData["msgSuccess"] = "<script>alert('Cập nhập thành công');</script>";
            }
            catch (Exception e)
            {
                TempData["msgSuccess"] = "<script>alert('Cập nhập thất bại " + e.Message + " ');</script>";
            }
            return RedirectToAction("Index_CT_TH", "Recalldetails", new { id = idbhldxedit.BDNVID });
        }
 
    }
}