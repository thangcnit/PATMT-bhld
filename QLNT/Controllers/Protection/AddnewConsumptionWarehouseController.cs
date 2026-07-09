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
    public class AddnewConsumptionWarehouseController : Controller
    {
        QLNhaThauEntities db_context = new QLNhaThauEntities();
        // GET: AddnewConsumptionWarehouse
        public ActionResult Index(int? page, DateTime? begind, DateTime? endd, int? IDPhongBan)
        {
            List<PhongBan> pb1 = db_context.PhongBans.ToList();
            if (IDPhongBan == null) IDPhongBan = 0;
            ViewBag.PBList = new SelectList(pb1, "IDPhongBan", "TenPhongBan", IDPhongBan);
            var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).SingleOrDefault();

            var pbt = db_context.PhongBans.Where(x => x.IDPhongBan == nd.NhanVien.IDPhongBan).SingleOrDefault();

            if (nd.IDQuyen == 1 || nd.IDQuyen == 8 || nd.IDQuyen == 4)
            {
                var res = (from a in db_context.DinhBienBSTHs.Where(x => x.PheDuyetID == 1)
                           join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                           join ns in db_context.NhanViens on a.NhanSuID equals ns.ID
                           join vt in db_context.ViTriLamViecs on a.VTLVID equals vt.IDViTri
                           join tt in db_context.TinhTrangNBHLDs on a.TinhTrangID equals tt.IDNBHLD
                           join to in db_context.ToLamViecs on a.ToID equals to.IDTo into ulist1
                           from to in ulist1.DefaultIfEmpty()
                           where (a.PhongBanID == IDPhongBan && a.NgayXuat >= begind && a.NgayXuat <= endd)
                           select new AddnewConsumptionValidation()
                           {
                               IDBSTH = a.IDBSTH,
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
                           }).OrderByDescending(x => x.ToID).ToList();

                if (page == null) page = 1;
                int pageSize = 20;
                int pageNumber = ((int)(page ?? 1));
                return View(res.ToList().ToPagedList(pageNumber, pageSize));
            }    
            else
            {
                var res = (from a in db_context.DinhBienBSTHs.Where(x => x.PheDuyetID == 1 && x.PhongBanID == pbt.IDPhongBan)
                           join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                           join ns in db_context.NhanViens on a.NhanSuID equals ns.ID
                           join vt in db_context.ViTriLamViecs on a.VTLVID equals vt.IDViTri
                           join tt in db_context.TinhTrangNBHLDs on a.TinhTrangID equals tt.IDNBHLD
                           join to in db_context.ToLamViecs on a.ToID equals to.IDTo into ulist1
                           from to in ulist1.DefaultIfEmpty()
                           where (a.PhongBanID == IDPhongBan && a.NgayXuat >= begind && a.NgayXuat <= endd)
                           select new AddnewConsumptionValidation()
                           {
                               IDBSTH = a.IDBSTH,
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
                           }).OrderByDescending(x => x.ToID).ToList();

                if (page == null) page = 1;
                int pageSize = 20;
                int pageNumber = ((int)(page ?? 1));
                return View(res.ToList().ToPagedList(pageNumber, pageSize));
            }    
                
        }
        //public ActionResult Save(List<AddnewConsumptionValidation> data)
        //{

        //    try
        //    {
        //        foreach (var i in data)
        //        {
        //            var NgayNT = DateTime.Now.AddMonths(1);
        //            var NgayNhan = DateTime.Now;

        //            var dk = db_context.DinhBienBSTHs.Where(x => x.IDBSTH == i.IDBSTH).SingleOrDefault();

        //            var ns = db_context.DinhBienBSTHs.Where(x => x.NhanSuID == dk.NhanSuID).SingleOrDefault();

        //            var th = db_context.ThoiHanBHLDTHs.Where(x => x.NhanSuID == ns.NhanSuID).SingleOrDefault();

        //            var id = db_context.ThoiHanBHLDTHs.Where(x => x.IDTHTH == th.IDTHTH).SingleOrDefault();

        //            var idct = db_context.ThoiHanBHLDTHCTs.Where(x => x.THTHID == id.IDTHTH).FirstOrDefault();

        //            var bhld = db_context.ThoiHanBHLDTHCTs.ToList();

        //            var bhdk = db_context.BHLDBSTHs.ToList();

        //            string ID = "";

        //            if (i.TinhTrangID == 1)
        //            {

        //                db_context.DinhBienBSTH_save(i.IDBSTH, i.TinhTrangID, NgayNhan);

        //                foreach (var ct in bhdk)
        //                {
        //                    if (ct.BSTHID == dk.IDBSTH)
        //                    {
        //                        foreach (var bh in bhld)
        //                        {
        //                            if (bh.THTHID == idct.THTHID)
        //                            {
        //                                if (ct.BHLDID == bh.BHLDID)
        //                                {
        //                                    DateTime THN = (DateTime)bh.ThoiHanNTT;

        //                                    DateTime THNTT = THN.AddMonths((int)bh.ThoiHan);

        //                                    db_context.ThoiHanBHLDTHCT_updateTHNTT(bh.IDTHTHCT, THNTT);
        //                                }

        //                            }

        //                        }
        //                    }

        //                }
        //            }
        //            else if (i.TinhTrangID == 0)
        //            {
        //                db_context.DinhBienBSTH_save(i.IDBSTH, i.TinhTrangID, NgayNT);

        //                foreach (var ct in bhdk)
        //                {
        //                    if (ct.BSTHID == dk.IDBSTH)
        //                    {
        //                        foreach (var bh in bhld)
        //                        {
        //                            if (bh.THTHID == idct.THTHID)
        //                            {
        //                                if (ct.BHLDID == bh.BHLDID)
        //                                {
        //                                    DateTime THN = (DateTime)bh.ThoiHanNTT;
        //                                    DateTime THNTT = THN.AddMonths(-((int)bh.ThoiHan));

        //                                    db_context.ThoiHanBHLDTHCT_updateTHNTT(bh.IDTHTHCT, THNTT);
        //                                }

        //                            }

        //                        }
        //                    }

        //                }
        //            }

        //            TempData["msgSuccess"] = "<script>alert('Thêm mới thành công');</script>";
        //        }
        //    }
        //    catch (Exception e)
        //    {
        //        TempData["msgError"] = "<script>alert('Có lỗi khi thêm mới hợp đồng');</script>";
        //    }
        //    return RedirectToAction("Index", "AddnewConsumptionWarehouse");
        //}
        //public ActionResult UpdateBulk(string data)
        //{
        //    List<PhongBan> pb = db_context.PhongBans.ToList();
        //    ViewBag.PBList = new SelectList(pb, "IDPhongBan", "TenPhongBan");

        //    List<NhanVien> ns = db_context.NhanViens.ToList();
        //    ViewBag.NSList = new SelectList(ns, "ID", "MaNV");


        //    return PartialView();
        //}
        //[HttpPost]
        //public ActionResult UpdateBulk(List<AddnewConsumptionValidation> data, DateTime NgayXuat, int PhongBanID)
        //{

        //    var NgayX = db_context.DinhBienBSTHs.Where(x => x.NgayXuat == NgayXuat && x.PhongBanID == PhongBanID).ToList();
        //    try
        //    {
        //        foreach (var i in NgayX)
        //        {
        //            var NgayNT = DateTime.Now.AddMonths(1);

        //            var NgayNhan = DateTime.Now;

        //            var dk = db_context.DinhBienBSTHs.Where(x => x.IDBSTH == i.IDBSTH).SingleOrDefault();

        //            var ns = db_context.DinhBienBSTHs.Where(x => x.NhanSuID == dk.NhanSuID).SingleOrDefault();

        //            var th = db_context.ThoiHanBHLDTHs.Where(x => x.NhanSuID == ns.NhanSuID).SingleOrDefault();

        //            var id = db_context.ThoiHanBHLDTHs.Where(x => x.IDTHTH == th.IDTHTH).SingleOrDefault();

        //            var idct = db_context.ThoiHanBHLDTHCTs.Where(x => x.THTHID == id.IDTHTH).FirstOrDefault();

        //            var bhld = db_context.ThoiHanBHLDTHCTs.ToList();

        //            var bhdk = db_context.BHLDBSTHs.ToList();


        //            string ID = "";

        //            if (i.TinhTrangID == 0)
        //            {
        //                db_context.DinhBienBSTH_save(i.IDBSTH, 1, NgayNhan);


        //                foreach (var ct in bhdk)
        //                {
        //                    if (ct.BSTHID == dk.IDBSTH)
        //                    {
        //                        foreach (var bh in bhld)
        //                        {
        //                            if (bh.THTHID == idct.THTHID)
        //                            {
        //                                if (ct.BHLDID == bh.BHLDID)
        //                                {
        //                                    DateTime THN = DateTime.Now;

        //                                    DateTime THNTT = THN.AddMonths((int)bh.ThoiHan);

        //                                    db_context.ThoiHanBHLDTHCT_updateTHNTT(bh.IDTHTHCT, THNTT);
        //                                }

        //                            }

        //                        }
        //                    }

        //                }
        //            }
        //            else if (i.TinhTrangID == 1)
        //            {
        //                db_context.DinhBienBSTH_save(i.IDBSTH, 1, dk.NgayXuat);

        //                foreach (var ct in bhdk)
        //                {
        //                    if (ct.BSTHID == dk.IDBSTH)
        //                    {
        //                        foreach (var bh in bhld)
        //                        {
        //                            if (bh.THTHID == idct.THTHID)
        //                            {
        //                                if (ct.BHLDID == bh.BHLDID)
        //                                {
        //                                    DateTime THN = (DateTime)bh.ThoiHanNTT;
        //                                    DateTime THNTT = THN.AddMonths(-((int)bh.ThoiHan));

        //                                    db_context.ThoiHanBHLDTHCT_updateTHNTT(bh.IDTHTHCT, THNTT);
        //                                }

        //                            }

        //                        }
        //                    }

        //                }
        //            }

        //        }

        //    }

        //    catch
        //    {
        //        TempData["msgError"] = "<script>alert('Có lỗi khi cập nhật');</script>";
        //    }
        //    return RedirectToAction("Index", "AddnewConsumptionWarehouse");
        //}
    }
}