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

namespace QLNT.Controllers
{
    // GET: Addnewstaff
    public class PeriodicwarehouseController : Controller
    {
        QLNhaThauEntities db_context = new QLNhaThauEntities();
        // GET: Periodicwarehouse
        public ActionResult Index(int? page, DateTime? begind, DateTime? endd, int? id, int? idpb, int? idl, int? IDNV, int? IDPhongBan, int? IDL)
        {

            var DateTime = db_context.Uploads.Where(x => x.IDUpload == id).FirstOrDefault();
            var res = (from a in db_context.DinhBienTKs
                       join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                       join ns in db_context.NhanViens on a.NhanSuID equals ns.ID
                       join vt in db_context.ViTriTheoDinhBiens on a.VTLVID equals vt.IDVT into ulist4
                       from vt in ulist4.DefaultIfEmpty()
                       join to in db_context.ToTheoDinhBiens on a.ToID equals to.IDT into ulist2
                       from to in ulist2.DefaultIfEmpty()
                       join tt in db_context.TinhTrangNBHLDs on a.TinhTrangID equals tt.IDNBHLD
                       where (a.PhongBanID == idpb && a.NgayXuat == DateTime.NgayTK)
                       select new Demarcation_WarehouseValidation()
                       {
                           IDDSTK = a.IDDSTK,
                           NhanSuID = (int)a.NhanSuID,
                           MaNV = ns.MaNV,
                           HoTen = ns.HoTen,
                           PhongBanID = (int)a.PhongBanID,
                           TenPhongBan = pb.TenPhongBan,
                           VTLVID = (int?)a.VTLVID??default,
                           TenVTLV = vt.TenViTri??default,
                           NgayXuat = (DateTime)a.NgayXuat,
                           TinhTrangID = (int)a.TinhTrangID,
                           TinhTrangNĐ = (int)a.TinhTrangNĐ,
                           TenTT = tt.TenTT,
                           ToID = (int?)a.ToID ?? default,
                           TenTo = to.TenTo ?? default
                       }).ToList();
            ViewBag.IDUpload = id;
            ViewBag.IDPhongBan = idpb;
            if (page == null) page = 1;
            int pageSize = 3000;
            int pageNumber = ((int)(page ?? 1));
            return View(res.OrderBy(x => x.NhanSuID).ToList().ToPagedList(pageNumber, pageSize));
        }
        public ActionResult Delete(int? id, int? idup)
        {
            var IDUpload = db_context.Uploads.Where(x => x.IDUpload == idup).FirstOrDefault();
            try
            {
            
                var Ct = db_context.BHLDTKs.Where(x => x.DBTKID == id).ToList();
                foreach (var item in Ct)
                {
                    db_context.BHLDTK_delete(item.IDBHLDTK);
                }
                db_context.DinhBienTK_delete(id);
            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Xóa dữ liệu thất bại: Vui lòng xóa chi tiết trang bị BHLĐ');</script>";
            }
            return RedirectToAction("Index", "Periodicwarehouse", new { id = IDUpload.IDUpload, idpb = IDUpload.PhongBanID, idl = IDUpload.TenFile });
        }
    }
}