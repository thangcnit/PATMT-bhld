using PagedList;
using QLNT.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QLNT.Controllers.Protection
{
    public class StatisticalBSDKController : Controller
    {
        QLNhaThauEntities db_context = new QLNhaThauEntities();
        // GET: StatisticalBSDK
        public ActionResult Index(int? page, DateTime? begind, DateTime? endd, int? IDTBDK, int? IDSize, int? IDPhongBan)
        {
            List<PhongBan> pb1 = db_context.PhongBans.ToList();
            if (IDPhongBan == null) IDPhongBan = 0;
            ViewBag.PBList = new SelectList(pb1, "IDPhongBan", "TenPhongBan", IDPhongBan);

            var res = (from a in db_context.BHLDBS
                       join db in db_context.DinhBienBS on a.BSID equals db.IDBS
                       join s in db_context.Sizes on a.Size equals s.IDSize
                       join dk in db_context.TrangBiDKs on a.BHLDID equals dk.IDTBDK
                       where (a.DinhBienB.NgayXuat >= begind && a.DinhBienB.NgayXuat <= endd && a.DinhBienB.PhongBanID == IDPhongBan)

                       select new AddnewstaffDetailsValidation()
                       {
                           IDBHLDBS = a.IDBHLDBS,
                           BSID = (int)a.BSID,
                           TenPB =db.NhanVien.PhongBan.TenPhongBan,
                           MaNV = db.NhanVien.MaNV,
                           TenNV = db.NhanVien.HoTen,
                           NgayXuat = (DateTime)db.NgayXuat,
                           BHLDID = (int)a.BHLDID,
                           TenBHLD = dk.TenTrangBi,
                           Soluong = (int)a.Soluong,
                           Size = (int)a.Size,
                           TenSize = s.TenSize
                       }).OrderByDescending(x => x.NgayXuat).ToList();

            if (page == null) page = 1;
            int pageSize = 10000;
            int pageNumber = (page ?? 1);

            return View(res.ToPagedList(pageNumber, pageSize));
        }
    }
}