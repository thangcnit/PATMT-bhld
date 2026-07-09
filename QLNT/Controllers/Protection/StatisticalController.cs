using PagedList;
using QLNT.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QLNT.Controllers
{
    public class StatisticalController : Controller
    {
        QLNhaThauEntities db_context = new QLNhaThauEntities();
        // GET: Statistical
        public ActionResult Index(int? page, DateTime? begind, DateTime? endd, int? IDTBDK, int? IDSize)
        {
            var tbdk = db_context.TrangBiDKs.Where(x => x.IDTBDK == IDTBDK).SingleOrDefault();
            List<TrangBiDK> tb = db_context.TrangBiDKs.ToList();
            if (IDTBDK == null) IDTBDK = 0;
            ViewBag.IDTBDK = new SelectList(tb, "IDTBDK", "TenTrangBi", IDTBDK);
            if (IDTBDK != 0)
            {
                ViewBag.IDSize = new SelectList(db_context.Sizes.Where(x => x.TBID == tbdk.TBID), "IDSize", "TenSize", tbdk.TBID);
            }
            else
            {
                var size = new List<Size>();
                Size h = new Size();
                h.TBID = 0;
                h.TenSize = "--Chọn Tên Size--";
                h.IDSize = 0;
                size.Add(h);
                ViewBag.IDSize = new SelectList(size, "IDSize", "TenSize", 0);
            }

            var res = (from a in db_context.ThuHoiBHLDCTs
                       join dk in db_context.ThuHoiBHLDs on a.ThuHoiID equals dk.IDThuHoi
                       join bhld in db_context.TrangBiDKs on a.BHLDID equals bhld.IDTBDK
                       join s in db_context.Sizes on a.Size equals s.IDSize /*into ulist1*/
                       //from s in ulist1.DefaultIfEmpty()
                       where (IDSize == 0? (a.ThuHoiBHLD.NgayTH >= begind && a.ThuHoiBHLD.NgayTH <= endd && a.BHLDID == IDTBDK || a.Size == IDSize) :
                       (a.ThuHoiBHLD.NgayTH >= begind && a.ThuHoiBHLD.NgayTH <= endd && a.BHLDID == IDTBDK && a.Size == IDSize))
                       select new RecalldetailsValidation()
                       {
                           IDTHCT = a.IDTHCT,
                           ThuHoiID = (int)a.ThuHoiID,
                           TenPB = dk.NhanVien.PhongBan.TenPhongBan,
                           MaNV = dk.NhanVien.MaNV,
                           TenNV = dk.NhanVien.HoTen,
                           NgayTH = (DateTime)dk.NgayTH,
                           BHLDID = (int)a.BHLDID,
                           TenBHLD = bhld.TenTrangBi,
                           SoLuong = (int)a.SoLuong,
                           Size = (int)a.Size,
                           TenSize = s.TenSize
                       }).OrderByDescending(x => x.NgayTH).ToList();

            if (page == null) page = 1;
            int pageSize = 20;
            int pageNumber = (page ?? 1);

            return View(res.ToPagedList(pageNumber, pageSize));
        }
        public JsonResult GetSize(int IDTBDK)
        {
            db_context.Configuration.ProxyCreationEnabled = false;
            var tbdk = db_context.TrangBiDKs.Where(x => x.IDTBDK == IDTBDK).SingleOrDefault();
            List<Size> Size = db_context.Sizes.Where(x => x.TBID == tbdk.TBID).ToList();
            Size h = new Size();
            h.IDSize = 0;
            h.TenSize = "--Chọn Tên Size--";
            h.TBID = tbdk.TBID;
            Size.Add(h);

            return Json(Size.OrderBy(x => x.IDSize).ToList(), JsonRequestBehavior.AllowGet);
        }
    }
}