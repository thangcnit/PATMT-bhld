using QLNT.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PagedList;
using DocumentFormat.OpenXml.Office2010.Excel;

namespace QLNT.Controllers.Protection
{
    public class LinkController : Controller
    {
        QLNhaThauEntities db_context = new QLNhaThauEntities();
        // GET: Link
        public ActionResult Index(int? page, int id, int idpb, int idl)
        {

            var DateTime = db_context.Uploads.Where(x => x.IDUpload == id).FirstOrDefault();
            var res = (from a in db_context.DinhBienDKs
                       join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                       join ns in db_context.NhanViens on a.NhanSuID equals ns.ID
                       join vt in db_context.ViTriTheoDinhBiens on a.VTLVID equals vt.IDVT into ulist4
                       from vt in ulist4.DefaultIfEmpty()
                       join to in db_context.ToTheoDinhBiens on a.ToID equals to.IDT into ulist2
                       from to in ulist2.DefaultIfEmpty()
                       join tt in db_context.TinhTrangNBHLDs on a.TinhTrangID equals tt.IDNBHLD
                       where (a.PhongBanID == idpb && a.NgayXuat == DateTime.NgayTK)
                       select new DemarcationValidation()
                       {
                           IDDBDK = a.IDDBDK,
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
                       }).ToList();
            ViewBag.IDUpload = id;
            ViewBag.IDPhongBan = idpb;

            if (page == null) page = 1;
            int pageSize = 1000;
            int pageNumber = ((int)(page ?? 1));
            return View(res.OrderBy(x => x.NhanSuID).ToList().ToPagedList(pageNumber, pageSize));
        }
        public ActionResult Show(int? page, int? IDUpload, int? IDPhongBan, DateTime? NgayXuat)
        {
            var res = (from a in db_context.BHLDDKs
                       join dk in db_context.DinhBienDKs on a.DBDKID equals dk.IDDBDK
                       join s in db_context.Sizes on a.Size equals s.IDSize into ulist1
                       from s in ulist1.DefaultIfEmpty()
                       join bhld in db_context.TrangBiDKs on a.BHLDID equals bhld.IDTBDK
                       where (dk.PhongBanID == IDPhongBan && dk.NgayXuat >= NgayXuat && dk.NgayXuat <= NgayXuat)
                       select new PeriodicdetailsValidation()
                       {
                           IDBHLDDK = a.IDBHLDDK,
                           DBDKID = (int)a.DBDKID,
                           PhongBanID = (int)dk.PhongBanID,
                           NgayXuat = (DateTime?)dk.NgayXuat??default,
                           BHLDID = (int)a.BHLDID,
                           TenBHLD = bhld.TenTrangBi,
                           Soluong = (int)a.Soluong,
                           Size = (int?)a.Size ?? default,
                           TenSize = s.TenSize
                       }).ToList();
            ViewBag.IDUpload = IDUpload;
            if (page == null) page = 1;
            int pageSize = 10000;
            int pageNumber = ((int)(page ?? 1));
            return PartialView(res.ToList().ToPagedList(pageNumber, pageSize));
        }

        public ActionResult Index_T(int? page, int id, int idpb, int idl)
        {

            var DateTime = db_context.Uploads.Where(x => x.IDUpload == id).FirstOrDefault();
            var res = (from a in db_context.DinhBien_T
                       join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                       join to in db_context.ToTheoDinhBiens on a.ToID equals to.IDT into ulist2
                       from to in ulist2.DefaultIfEmpty()
                       join px in db_context.PhanXuongTheoDinhBiens on a.PhanXuongID equals px.IDPX into ulist3
                       from px in ulist3.DefaultIfEmpty()
                       where (a.PhongBanID == idpb && a.NgayXuat == DateTime.NgayTK)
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
            ViewBag.IDUpload = id;
            ViewBag.IDPhongBan = idpb;

            if (page == null) page = 1;
            int pageSize = 1000;
            int pageNumber = ((int)(page ?? 1));
            return View(res.OrderBy(x => x.ToID).ToList().ToPagedList(pageNumber, pageSize));
        }
        public ActionResult Show_T(int? page, int? IDUpload, int? IDPhongBan, DateTime? NgayXuat)
        {

            var res = (from a in db_context.BHLD_T
                       join dk in db_context.DinhBien_T on a.DB_T_ID equals dk.IDDB_T
                       join s in db_context.Sizes on a.SizeID equals s.IDSize into ulist1
                       from s in ulist1.DefaultIfEmpty()
                       join bhld in db_context.TrangBiDKs on a.BHLDID equals bhld.IDTBDK
                       where (dk.PhongBanID == IDPhongBan && dk.NgayXuat >= NgayXuat && dk.NgayXuat <= NgayXuat)
                       select new ConsumedregularlyDetaiValidation()
                       {

                           IDDBT_CT = a.IDDBT_CT,
                           PhongBanID = (int)dk.PhongBanID,
                           NgayXuat = (DateTime)dk.NgayXuat,
                           BHLDID = (int)a.BHLDID,
                           TenBHLD = bhld.TenTrangBi,
                           DB_T_ID = (int)a.DB_T_ID,
                           SizeID = (int?)a.SizeID ?? default,
                           TenSize = s.TenSize ?? default,
                           SoLuong = (int)a.Soluong,
                           GhiChu = a.GhiChu
                       }).ToList();
            ViewBag.IDUpload = IDUpload;
            if (page == null) page = 1;
            int pageSize = 10000;
            int pageNumber = ((int)(page ?? 1));
            return PartialView(res.ToList().ToPagedList(pageNumber, pageSize));
        }

        public ActionResult Index_TH(int? page, int id, int idpb, int idl)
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




            ViewBag.IDUpload = id;
            ViewBag.IDPhongBan = idpb;

            if (page == null) page = 1;
            int pageSize = 1000;
            int pageNumber = ((int)(page ?? 1));
            return View(res.OrderBy(x => x.NhanSuID).ToList().ToPagedList(pageNumber, pageSize));
        }
        public ActionResult Show_TH(int? page, int? IDUpload, int? IDPhongBan, DateTime? NgayXuat)
        {

            var res = (from a in db_context.BHLDTHs
                       join db in db_context.DinhBienTHs on a.DBTHID equals db.IDDBTH
                       join dk in db_context.TrangBiDKs on a.BHLDID equals dk.IDTBDK
                       where (db.PhongBanID == IDPhongBan && db.NgayXuat >= NgayXuat && db.NgayXuat <= NgayXuat)
                       select new ConsumabledetailsValidation()
                       {
                           IDBHLDTH = a.IDBHLDTH,
                           DBTHID = (int)a.DBTHID,
                           PhongBanID = (int)db.PhongBanID,
                           NgayXuat = (DateTime?)db.NgayXuat ?? default,
                           BHLDID = (int)a.BHLDID,
                           TenBHLD = dk.TenTrangBi,
                           Soluong = (int)a.Soluong
                       }).ToList();

            ViewBag.IDUpload = IDUpload;
            if (page == null) page = 1;
            int pageSize = 10000;
            int pageNumber = ((int)(page ?? 1));
            return PartialView(res.ToList().ToPagedList(pageNumber, pageSize));
        }

        public ActionResult ThongKe_DK_BPK(int? page, int? IDUpload, int? IDPhongBan, DateTime? NgayXuat)
        {
            var res = (from a in db_context.BHLDTKs
                       join db in db_context.DinhBienTKs on a.DBTKID equals db.IDDSTK
                       join s in db_context.Sizes on a.Size equals s.IDSize into ulist1
                       from s in ulist1.DefaultIfEmpty()
                       join dk in db_context.TrangBiDKs on a.BHLDID equals dk.IDTBDK
                       where (db.PhongBanID == IDPhongBan && db.NgayXuat >= NgayXuat && db.NgayXuat <= NgayXuat)
                       select new PeriodicdetailsValidation()
                       {
                           IDBHLDTK = a.IDBHLDTK,
                           DBTKID = (int)a.DBTKID,
                           BHLDID = (int)a.BHLDID,
                           TenBHLD = dk.TenTrangBi,
                           Soluong = (int)a.Soluong,
                           Size = (int)a.Size,
                           TenSize = s.TenSize,
                           GhiChu = a.GhiChu
                       }).ToList();
            ViewBag.IDUpload = IDUpload;
            if (page == null) page = 1;
            int pageSize = 10000;
            int pageNumber = ((int)(page ?? 1));
            return PartialView(res.ToList().ToPagedList(pageNumber, pageSize));
        }
    }
}