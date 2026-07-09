using QLNT.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QLNT.Controllers
{
    public class HomeController : Controller
    {
        QLNhaThauEntities db_context = new QLNhaThauEntities();
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
        public ActionResult GetAll()
        {
            DateTime now = DateTime.Now;
            var begind = new DateTime(now.Year, now.Month, 1);
            var end = begind.AddMonths(1).AddDays(-1);
            var query1 = db_context.DinhBienDKs.Where(x => x.NgayXuat >= begind && x.NgayXuat <= end).ToList().Count; 
            var query2 = db_context.DinhBien_T.Where(x => x.NgayXuat >= begind && x.NgayXuat <= end).ToList().Count;
            var query3 = db_context.DinhBienNVs.Where(x => x.NgayXuat >= begind && x.NgayXuat <= end).ToList().Count;
            var query4 = db_context.ThoiHanBHLDDKCTs.Where(x => x.ThoiHanBHLDDK.NhanVien.NgayCapNhat >= begind && x.ThoiHanBHLDDK.NhanVien.NgayCapNhat <= end
                                 && x.ThoiHanBHLDDK.NhanVien.IDTinhTrangLV == 0).ToList().Count;

            return Json(new
            {
                query1 = query1,
                query2 = query2,
                query3 = query3,
                query4 = query4,
            }
                , JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetDataNV()
        {
            DateTime begind = DateTime.Now.AddDays(-30);
            DateTime end = DateTime.Now;
            var query = db_context.DinhBienNVs.Include("PhongBan")
                .Where(x => x.NgayXuat >= begind && x.NgayXuat <= end)
                .GroupBy(p => p.PhongBan.TenPhongBan)
                .Select(x => new { name = x.Key, count = x.Count() }).ToList();

            return Json(query, JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetDataTH()
        {
            DateTime begind = DateTime.Now.AddDays(-30);
            DateTime end = DateTime.Now;
            var query = db_context.DinhBienTHs.Include("NhanVien")
                .Where(x => x.NgayXuat >= begind && x.NgayXuat <= end)
                .GroupBy(p => p.NhanVien.PhongBan.TenPhongBan)
                .Select(x => new { name = x.Key, count = x.Count() }).ToList();
            return Json(query, JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetDataDK()
        {
            DateTime begind = DateTime.Now.AddDays(-30);
            DateTime end = DateTime.Now;
            var query = db_context.DinhBienDKs.Include("NhanVien")
                .Where(x => x.NgayXuat >= begind && x.NgayXuat <= end)
                .GroupBy(p => p.NhanVien.PhongBan.TenPhongBan)
                .Select(x => new { name = x.Key, count = x.Count() }).ToList();

             return Json(query, JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetData()
        {
            DateTime Now = DateTime.Now;
            DateTime begind = new DateTime(Now.Year, Now.Month, 1);
            DateTime end = begind.AddMonths(1).AddDays(-1);

            var PhongBanID = db_context.PhongBans.ToList();
            List<string> query = new List<string>();
            List<int> query1 = new List<int>();
            foreach(var dk in PhongBanID)
            {
                var dinhky = db_context.DinhBienDKs.Where(x=>x.PhongBanID == dk.IDPhongBan && x.NgayXuat >= begind && x.NgayXuat <= end).Count();
                query1.Add(Convert.ToInt32(dinhky));
                query.Add(dk.TenPhongBan);
            }
            List<int> query2 = new List<int>();
            foreach (var nvm in PhongBanID)
            {
                var nhanvienmoi = db_context.DinhBienNVs.Where(x => x.PhongBanID == nvm.IDPhongBan && x.NgayXuat >= begind && x.NgayXuat <= end).Count();
                query2.Add(Convert.ToInt32(nhanvienmoi));
            }
            List<int> query3 = new List<int>();
            foreach (var th in PhongBanID)
            {
                var tieuhao = db_context.DinhBien_T.Where(x => x.PhongBanID == th.IDPhongBan && x.NgayXuat >= begind && x.NgayXuat <= end).Count();
                query3.Add(Convert.ToInt32(tieuhao));
            }
            List<int> query4 = new List<int>();
            foreach (var thuhoi in PhongBanID)
            {
                var Thuhoi = db_context.ThuHoiBHLDs.Where(x => x.NgayTH >= begind && x.NgayTH <= end && x.PhongBanID == thuhoi.IDPhongBan).Count();
                query4.Add(Convert.ToInt32(Thuhoi));
            }

            return Json(new
                {
                query = query,
                query1 = query1,
                query2 = query2,
                query3 = query3,
                query4 = query4,
            }    
                , JsonRequestBehavior.AllowGet);
        }
    }
}