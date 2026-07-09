//using PagedList;
//using QLNT.Models;
//using QLNT.Models.Protection;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Web;
//using System.Web.Mvc;

//namespace QLNT.Controllers.Protection
//{
//    public class StatisticalBSTHController : Controller
//    {
//        QLNhaThauEntities db_context = new QLNhaThauEntities();
//        // GET: StatisticalBSTH
//        public ActionResult Index(int? page, DateTime? begind, DateTime? endd, int? IDTBTH, int? IDPhongBan)
//        {
//            List<PhongBan> pb1 = db_context.PhongBans.ToList();
//            if (IDPhongBan == null) IDPhongBan = 0;
//            ViewBag.PBList = new SelectList(pb1, "IDPhongBan", "TenPhongBan", IDPhongBan);

//            var res = (from a in db_context.BHLDBSTHs
//                       join db in db_context.DinhBienBSTHs on a.BSTHID equals db.IDBSTH
//                       join th in db_context.TrangBiTHs on a.BHLDID equals th.IDTBTH
//                       where (a.DinhBienBSTH.NgayXuat >= begind && a.DinhBienBSTH.NgayXuat <= endd && a.DinhBienBSTH.PhongBanID == IDPhongBan)
//                       select new AddnewConsumptionDetailValidation()
//                       {
//                           IDBSTHCT = a.IDBSTHCT,
//                           BHLDID = (int)a.BHLDID,
//                           TenPB = db.NhanVien.PhongBan.TenPhongBan,
//                           MaNV = db.NhanVien.MaNV,
//                           TenNV = db.NhanVien.HoTen,
//                           NgayXuat = (DateTime)db.NgayXuat,
//                           TenBHLD = th.TenTrangBi,
//                           Soluong = (int)a.Soluong

//                       }).OrderByDescending(x => x.NgayXuat).ToList();

//            if (page == null) page = 1;
//            int pageSize = 1000;
//            int pageNumber = (page ?? 1);

//            return View(res.ToPagedList(pageNumber, pageSize));
//        }
//    }
//}