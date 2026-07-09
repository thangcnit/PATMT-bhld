using DocumentFormat.OpenXml.Office2010.Excel;
using PagedList;
using QLNT.Models;
using QLNT.Models.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QLNT.Controllers.Protection
{
    public class ListemployeeController : Controller
    {
        QLNhaThauEntities db_context = new QLNhaThauEntities();
        // GET: Listemployee
        public ActionResult Index(int? page, string search)
        {

            if (search == null) search = "";
            ViewBag.search = search;

            if(search == "")
            {
                var res = (from a in db_context.NhanVien_select(search)
                           join pb in db_context.PhongBans on a.IDPhongBan equals pb.IDPhongBan
                           join vt in db_context.Vitris on a.IDViTri equals vt.IDViTri
                           join lv in db_context.TinhTrangLVs on a.IDTinhTrangLV equals lv.ID
                           join q in db_context.Quyens on a.IDQuyen equals q.IDQuyen into ulist1
                           from q in ulist1.DefaultIfEmpty()
                           select new NhanVienValidation()
                           {
                               ID = a.ID,
                               MaNV = a.MaNV,
                               HoTen = a.HoTen,
                               IDPhongBan = (int)a.IDPhongBan,
                               TenPB = pb.TenPhongBan,
                               IDViTri = (int)a.IDViTri,
                               TenVT = vt.TenViTri,
                               IDTinhTrangLV = (int)a.IDTinhTrangLV,
                               TenTT = lv.TinhTrangLV1
                           });

                if (page == null) page = 1;
                int pageSize = 20;
                int pageNumber = ((int)(page ?? 1));
                return View(res.OrderBy(x => x.ID).Where(x=>x.MaNV.Count() > 1).ToList().ToPagedList(pageNumber, pageSize));
            }    
           else
            {
                var res = (from a in db_context.NhanVien_select(search)
                           join pb in db_context.PhongBans on a.IDPhongBan equals pb.IDPhongBan
                           join vt in db_context.Vitris on a.IDViTri equals vt.IDViTri
                           join lv in db_context.TinhTrangLVs on a.IDTinhTrangLV equals lv.ID
                           join q in db_context.Quyens on a.IDQuyen equals q.IDQuyen into ulist1
                           from q in ulist1.DefaultIfEmpty()
                           select new NhanVienValidation()
                           {
                               ID = a.ID,
                               MaNV = a.MaNV,
                               HoTen = a.HoTen,
                               IDPhongBan = (int)a.IDPhongBan,
                               TenPB = pb.TenPhongBan,
                               IDViTri = (int)a.IDViTri,
                               TenVT = vt.TenViTri,
                               IDTinhTrangLV = (int)a.IDTinhTrangLV,
                               TenTT = lv.TinhTrangLV1
                           });

                if (page == null) page = 1;
                int pageSize = 20;
                int pageNumber = ((int)(page ?? 1));
                return View(res.OrderBy(x => x.ID).ToList().ToPagedList(pageNumber, pageSize));
            }    
        }
        public ActionResult Edit(int id)
        {
            var res = (from a in db_context.NhanViens.Where(x => x.IDTinhTrangLV == 1)
                       join pb in db_context.PhongBans on a.IDPhongBan equals pb.IDPhongBan
                       join vt in db_context.Vitris on a.IDViTri equals vt.IDViTri
                       join lv in db_context.TinhTrangLVs on a.IDTinhTrangLV equals lv.ID
                       join q in db_context.Quyens on a.IDQuyen equals q.IDQuyen into ulist1
                       from q in ulist1.DefaultIfEmpty()
                       select new NhanVienValidation()
                       {
                           ID = a.ID,
                           MaNV = a.MaNV,
                           HoTen = a.HoTen,
                           IDPhongBan = (int)a.IDPhongBan,
                           TenPB = pb.TenPhongBan,
                           IDViTri = (int)a.IDViTri,
                           TenVT = vt.TenViTri,
                           IDTinhTrangLV = (int)a.IDTinhTrangLV,
                           TenTT = lv.TinhTrangLV1
                       }).ToList();

            NhanVienValidation DO = new NhanVienValidation();
            if (res.Count > 0)
            {
                foreach (var a in res)
                {
                    DO.ID = a.ID;
                    DO.IDPhongBan = (int)a.IDPhongBan;
                    DO.IDViTri = (int)a.IDViTri;
                    DO.IDTinhTrangLV = (int)a.IDTinhTrangLV;

                }

                List<TinhTrangLV> tt = db_context.TinhTrangLVs.ToList();
                ViewBag.IDTinhTrangLV = new SelectList(tt, "ID", "TinhTrangLV1", DO.IDTinhTrangLV);

            }
            else
            {
                return HttpNotFound();
            }
            return PartialView(DO);
        }
        [HttpPost]
        public ActionResult Edit(NhanVienValidation _DO)
        {
            var NgayCN = DateTime.Now;
            try
            {
                if(_DO.IDTinhTrangLV == 1)
                {
                    db_context.NhanVien_updateTTLV(_DO.ID, null, _DO.IDTinhTrangLV);
                   
                }    
                else
                {
                    db_context.NhanVien_updateTTLV(_DO.ID, NgayCN, _DO.IDTinhTrangLV);
                }    
                

                TempData["msgSuccess"] = "<script>alert('Cập nhập thành công');</script>";
            }
            catch (Exception e)
            {

                TempData["msgSuccess"] = "<script>alert('Cập nhập thất bại " + e.Message + " ');</script>";
            }

            return RedirectToAction("Index", "Listemployee");
        }

        public ActionResult Delete(int id)
        {
            var idth = db_context.ThoiHanBHLDDKs.Where(x=>x.NhanSuID == id).FirstOrDefault();
            try
            {
                if(idth == null)
                {
                    db_context.NhanVien_delete(id);
                    TempData["msgError"] = "<script>alert('Xóa dữ liệu thành công');</script>";
                } 
                else
                {
                    TempData["msgError"] = "<script>alert('Dữ liệu đang tồn tại');</script>";
                }    
            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Xóa dữ liệu thất bại');</script>";
            }
            return RedirectToAction("Index", "Listemployee");
        }
        public ActionResult Sorf()
        {
            int stt = 0;
            var NhanVienID = db_context.NhanViens.ToList();
            try
            {
                foreach(var item in NhanVienID)
                {
                  var CheckNV = db_context.NhanViens.Where(x=>x.MaNV == item.MaNV).ToList();
                    if(CheckNV.Count() > 1)
                    {
                        foreach (var item2 in CheckNV)
                        {
                            var CheckTH = db_context.ThoiHanBHLDDKs.Where(x=>x.NhanSuID == item.ID).FirstOrDefault();
                            if(CheckTH == null)
                            {
                                db_context.NhanVien_delete(item2.ID);
                                stt++;
                            }    
                        }    
                    }    
                }
                TempData["msgSuccess"] = "<script>alert('Lọc được:  " + stt + " CBNV ');</script>";
            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Xóa dữ liệu thất bại');</script>";
            }
            return RedirectToAction("Index", "Listemployee");
        }



        public ActionResult Index_NVM (int? page, string search)
        {

            if (search == null) search = "";
            ViewBag.search = search;

            var res = (from a in db_context.DinhBienNV_SelectNVM(search)
                       join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                       where( a.TinhTrangID != 3)
                       select new StaffingValidation()
                       {
                           IDBDNV = a.IDBDNV,
                           MaNV = a.MaNV,
                           HoTen = a.HoTen,
                           NgaySinh = (DateTime?)a.NgaySinh ?? default,
                           PhongBanID = (int?)a.PhongBanID ?? default,
                           TenPhongBan = pb.TenPhongBan,
                           VTLVID = (int?)a.VTLVID ?? default,
                           NgayXuat = (DateTime?)a.NgayXuat ?? default,
                           TinhTrangID = (int?)a.TinhTrangID ?? default
                       }).ToList();
            if (page == null) page = 1;
            int pageSize = 20;
            int pageNumber = ((int)(page ?? 1));

            return View(res.OrderBy(x => x.IDBDNV).ToList().ToPagedList(pageNumber, pageSize));
        }
        public ActionResult Edit_NVM(int id)
        {
            var res = (from a in db_context.DinhBienNV_searchByID(id)
                       select new StaffingValidation
                       {
                           IDBDNV = a.IDBDNV,
                           MaNV = a.MaNV,
                           HoTen = a.HoTen,
                           NgaySinh = (DateTime?)a.NgaySinh ?? default,
                           PhongBanID = (int)a.PhongBanID,
                           VTLVID = (int?)a.VTLVID ?? default,
                           NgayXuat = (DateTime)a.NgayXuat,
                           TinhTrangID = (int)a.TinhTrangID
                       }).ToList();
            StaffingValidation DO = new StaffingValidation();

            if (res.Count > 0)
            {
                foreach (var a in res)
                {
                    DO.IDBDNV = a.IDBDNV;
                    DO.MaNV = a.MaNV;
                    DO.HoTen = a.HoTen;
                    DO.NgaySinh = (DateTime?)a.NgaySinh ?? default;
                    DO.PhongBanID = (int)a.PhongBanID;
                    DO.VTLVID = (int?)a.VTLVID ?? default;
                    DO.NgayXuat = (DateTime)a.NgayXuat;
                    DO.TinhTrangID = (int)a.TinhTrangID;
                }


            }
            else
            {
                return HttpNotFound();
            }
            return PartialView(DO);
        }
        [HttpPost]
        public ActionResult Edit_NVM(StaffingValidation _DO)
        {
            var ID_NVM = db_context.DinhBienNVs.Where(x => x.IDBDNV == _DO.IDBDNV).FirstOrDefault();
            try
            {
               

                if (_DO.TinhTrangID == 3) {
                    db_context.DinhBienNV_save(_DO.IDBDNV, 3);
                }
                else
                {
                   
                    db_context.DinhBienNV_save(_DO.IDBDNV, ID_NVM.TinhTrangID);
                }    

                TempData["msgSuccess"] = "<script>alert('Cập nhập thành công');</script>";
            }
            catch (Exception e)
            {

                TempData["msgSuccess"] = "<script>alert('Cập nhập thất bại " + e.Message + " ');</script>";
            }

            return RedirectToAction("Index_NVM", "Listemployee", new { search = ID_NVM.MaNV});
        }
    }
}