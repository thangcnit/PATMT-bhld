using PagedList;
using QLNT.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QLNT.Controllers.Protection
{
    public class ProbationController : Controller
    {
        QLNhaThauEntities db_context = new QLNhaThauEntities();
        // GET: Probation
        public ActionResult Index(int? page, DateTime? begind, DateTime? endd, int? IDPhongBan)
        {
            List<PhongBan> pb1 = db_context.PhongBans.ToList();
            if (IDPhongBan == null) IDPhongBan = 0;
            ViewBag.PBList = new SelectList(pb1, "IDPhongBan", "TenPhongBan", IDPhongBan);

         

            DateTime Now = DateTime.Now;
            DateTime startDay = new DateTime(Now.Year, Now.Month, 1);
            DateTime endDay = startDay.AddMonths(1).AddDays(-1);

            var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).SingleOrDefault();
            var pbt = db_context.PhongBans.Where(x => x.IDPhongBan == nd.NhanVien.IDPhongBan).SingleOrDefault();

            var res = (from a in db_context.DinhBienNVs.Where(x=>x.TinhTrangID == 1)
                       join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                       select new StaffingValidation()
                       {
                           IDBDNV = a.IDBDNV,
                           MaNV = a.MaNV,
                           HoTen = a.HoTen,
                           PhongBanID = (int?)a.PhongBanID??default,
                           TenPhongBan = pb.TenPhongBan,
                           VTLVID = (int?)a.VTLVID ?? default,
                           NgayXuat = (DateTime?)a.NgayXuat ?? default,
                           TinhTrangID = (int?)a.TinhTrangID??default
                       }).ToList();
            if (nd.IDQuyen == 1 || nd.IDQuyen == 4 || nd.IDQuyen == 8 || nd.IDQuyen == 13)
            {
                if (begind == null && endd == null)
                {
                    res = res.Where(x => x.NgayXuat >= startDay && x.NgayXuat <= endDay).ToList();
                }
                else
                {
                    if (IDPhongBan == 0)
                    {
                        res = res.Where(x => x.NgayXuat >= begind && x.NgayXuat <= endd).ToList();
                    }
                    else
                    {
                        res = res.Where(x => x.PhongBanID == IDPhongBan && x.NgayXuat >= begind && x.NgayXuat <= endd).ToList();
                    }
                }
            }
            else
            {
                if (IDPhongBan == 0 && begind == null && endd == null)
                {
                    res = res.Where(x => x.PhongBanID == pbt.IDPhongBan && x.NgayXuat >= startDay && x.NgayXuat <= endDay).ToList();
                }
                else
                {
                    if (nd.BDAID == IDPhongBan)
                    {
                        res = res.Where(x => x.PhongBanID == nd.BDAID && x.NgayXuat >= begind && x.NgayXuat <= endd).ToList();
                    }
                    else
                    {
                        res = res.Where(x => x.PhongBanID == IDPhongBan && x.NgayXuat >= begind && x.NgayXuat <= endd).ToList();
                    }

                }
            }

            if (begind != null && endd != null)
            {
                ViewBag.Begind = begind;
                ViewBag.Endd = endd;
            }
            if (page == null) page = 1;
            int pageSize = 1000;
            int pageNumber = ((int)(page ?? 1));
            return View(res.OrderBy(x => x.NgayXuat).ToList().ToPagedList(pageNumber, pageSize));
        }
        public ActionResult Confirm(StaffingValidation _DO, FormCollection collection)
        {
            try
            {
                foreach (var key in collection.AllKeys)
                {
                    var Value = key.ToString();
                    if (key != "select-all")
                    {
                        string[] arrListStr = collection[key].Split(',');
                        int IDNV = Convert.ToInt32(key);
                        var IDDBNV = db_context.DinhBienNVs.Where(x => x.IDBDNV == IDNV).FirstOrDefault();                    
                        var IDDBNVCT = db_context.BHLĐXuat.Where(x => x.BDNVID == IDNV).ToList();

                        if (arrListStr.Length >= 2)
                        {
                            DateTime NVV = (DateTime)IDDBNV.NgayXuat;
                            if (NVV.AddMonths(1) >= DateTime.Now)
                            {
                                TempData["msgError"] = "<script>alert('Vui lòng kiểm tra CBNV: " + IDDBNV.MaNV + " chưa kết thúc thử việc');</script>";
                                return RedirectToAction("Index", "Probation");
                            }
                            foreach (var value in arrListStr)
                            {
                                if (IDDBNV.TinhTrangID == 0)
                                {
                                    TempData["msgError"] = "<script>alert('Vui lòng xác nhận nhân viên mới: " + IDDBNV.MaNV + "');</script>";
                                    return RedirectToAction("Index", "Probation");
                                }
                                if (value == "true" && IDDBNV.TinhTrangID == 1)
                                {
                                    var NhanSuID = db_context.NhanViens.Where(x => x.MaNV == IDDBNV.MaNV).FirstOrDefault();
                                    var IDTHDK = db_context.ThoiHanBHLDDKs.Where(x => x.NhanSuID == NhanSuID.ID).FirstOrDefault();
                                    if (IDTHDK == null)
                                    {
                                        TempData["msgError"] = "<script>alert('Có lỗi khi xác nhận BT3: Vui cập nhật thời hạn vị trí cho CBNV');</script>";

                                        return RedirectToAction("Index", "Probation");
                                    }
                                    DateTime Now = DateTime.Now;
                                    DateTime startDay = new DateTime(Now.Year, Now.Month, 1);
                                    DateTime endDay = startDay.AddMonths(1).AddDays(-1);
                                    var Check_ = db_context.DinhBienDKs.Where(x => x.PhongBanID == IDTHDK.PhongBanID && x.NgayXuat >= startDay && x.NgayXuat <= endDay && x.PheDuyetID != 0).Count();
                                    if(Check_ > 0)
                                    {
                                        TempData["msgError"] = "<script>alert('Danh sách đã tháng được trình ký.');</script>";

                                        return RedirectToAction("Index", "Probation");
                                    }
                                    db_context.DinhBienNV_save(IDDBNV.IDBDNV, 2);

                                    foreach (var item in IDDBNVCT)
                                    {
                                        var GhiChu = "2";
                                        var IDTHDKCT = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == IDTHDK.IDTHDK && x.BHLDID == item.BHLDID).FirstOrDefault();
                                        if(IDTHDKCT != null)
                                        {
                                            int SoLuong = ((int)IDTHDKCT.SoLuong) - ((int)item.Soluong);
                                            if (SoLuong > 0)
                                            {
                                                var Check = db_context.DinhBienDKs.Where(x => x.NhanSuID == IDTHDK.NhanSuID && x.NgayXuat >= startDay && x.NgayXuat <= endDay).FirstOrDefault();
                                                if(Check != null)
                                                {
                                                    var Detai = db_context.BHLDDKs.Where(x => x.DBDKID == Check.IDDBDK && x.BHLDID == item.BHLDID).FirstOrDefault();
                                                    if(Detai == null)
                                                    {
                                                        db_context.BHLDDK_insertDS(Check.IDDBDK, item.BHLDID, SoLuong, item.Size, GhiChu);
                                                    }    
                                                }    
                                                else
                                                {
                                                    System.Data.Entity.Core.Objects.ObjectParameter returnIDDBDK = new System.Data.Entity.Core.Objects.ObjectParameter("IDDBDK", typeof(int));
                                                    db_context.DinhBienDK_insertDS(IDTHDK.NhanSuID, IDTHDK.PhongBanID, IDTHDK.ToID, IDTHDK.VTLVID, DateTime.Now, 0, 0, null, returnIDDBDK);
                                                    int DBDKID = Convert.ToInt32(returnIDDBDK.Value);
                                                    db_context.BHLDDK_insertDS(DBDKID, item.BHLDID, SoLuong, item.Size, GhiChu);
                                                }    
                                            }
                                        }    
                                    }                               
                                }
                            }
                        }
                    }
                }
                TempData["msgSuccess"] = "<script>alert('Xác nhận thành công');</script>";

            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Có lỗi khi xác nhận nhận đồ: " + e.Message + "');</script>";
            }
            return RedirectToAction("Index", "Probation");
        }
    }
}