using ClosedXML.Excel;
using DocumentFormat.OpenXml.Office2010.Excel;
using ExcelDataReader;
using PagedList;
using QLNT.Models;
using QLNT.Models.Protection;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QLNT.Controllers
{
    public class StaffingController : Controller
    {
        QLNhaThauEntities db_context = new QLNhaThauEntities();
        // GET: Staffing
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

            var res = (from a in db_context.DinhBienNVs
                       join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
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
            if (page == null) page = 1;
            int pageSize = 100;
            int pageNumber = ((int)(page ?? 1));
            return View(res.OrderByDescending(x => x.NgayXuat).ToList().ToPagedList(pageNumber, pageSize));

        }
        public ActionResult Create()
        {
            List<PhongBan> pb = db_context.PhongBans.ToList();
            ViewBag.PBList = new SelectList(pb, "IDPhongBan", "TenPhongBan");

            return PartialView();
        }
        [HttpPost]
        public ActionResult Create(StaffingValidation DO)
        {
            int stt = 0;
            try
            {
                var check_ = db_context.DinhBienNVs.Where(x => x.NgayXuat == DO.Begind).ToList();
                foreach (var _DO in check_)
                {
                    db_context.DinhBienNV_update(_DO.IDBDNV, _DO.MaNV, _DO.HoTen, _DO.NgaySinh, _DO.PhongBanID, _DO.VTLVID, DO.Endd, _DO.TinhTrangID);

                }
                TempData["msgSuccess"] = "<script>alert('Cập nhật được: " + stt + " dòng');</script>";

            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Có lỗi khi cập nhật: " + e.Message + "');</script>";
            }

            return RedirectToAction("Index", "Staffing");
        }

        public ActionResult Delete(int id)
        {
            var nvm = db_context.DinhBienNVs.Where(x => x.IDBDNV == id).FirstOrDefault();
            var ct = db_context.BHLĐXuat.Where(x => x.BDNVID == id).ToList();
            try
            {
                foreach (var delete in ct)
                {
                    db_context.BHLĐXuat_deleteAll(id);
                }

                db_context.DinhBienNV_delete(id);
            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Xóa dữ liệu thất bại: Vui lòng xóa chi tiết trang bị BHLĐ');</script>";
            }
            return RedirectToAction("Index", "Staffing", new { begind = nvm.NgayXuat, endd = nvm.NgayXuat });
        }
        public ActionResult Edit(int id)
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

                List<PhongBan> pb = db_context.PhongBans.ToList();
                ViewBag.PhongBanID = new SelectList(pb, "IDPhongBan", "TenPhongBan", DO.PhongBanID);

                List<ViTriLamViec> vt = db_context.ViTriLamViecs.ToList();
                ViewBag.VTLVID = new SelectList(vt, "IDViTri", "TenViTri", DO.VTLVID);

                List<TinhTrangNBHLD> tt = db_context.TinhTrangNBHLDs.ToList();
                ViewBag.TinhTrangID = new SelectList(tt, "IDNBHLD", "TenTT", DO.TinhTrangID);

                ViewBag.NXBHLD = DO.NgayXuat.ToString("yyyy-MM-dd");
                ViewBag.NSBHLD = DO.NgaySinh.ToString("yyyy-MM-dd");

            }
            else
            {
                return HttpNotFound();
            }
            return PartialView(DO);
        }
        [HttpPost]
        public ActionResult Edit(StaffingValidation _DO)
        {
            try
            {
                var ID_NVM = db_context.DinhBienNVs.Where(x => x.IDBDNV == _DO.IDBDNV).FirstOrDefault();

                db_context.DinhBienNV_update(_DO.IDBDNV, _DO.MaNV, _DO.HoTen, null, _DO.PhongBanID, _DO.VTLVID, _DO.NgayXuat, ID_NVM.TinhTrangID);

                TempData["msgSuccess"] = "<script>alert('Cập nhập thành công');</script>";
            }
            catch (Exception e)
            {

                TempData["msgSuccess"] = "<script>alert('Cập nhập thất bại " + e.Message + " ');</script>";
            }

            return RedirectToAction("Index", "Staffing");
        }
        public ActionResult ImportExcel()
        {
            return PartialView();
        }
        //[HttpPost]
        //public ActionResult ImportExcel(StaffingValidation _DO)
        //{
        //    string filePath = string.Empty;
        //    if (Request != null)
        //    {
        //        HttpPostedFileBase file = Request.Files["FileUpload"];
        //        if ((file != null) && (file.ContentLength > 0) && !string.IsNullOrEmpty(file.FileName))
        //        {
        //            string path = Server.MapPath("~/UploadedFiles/");
        //            if (!Directory.Exists(path))
        //            {
        //                Directory.CreateDirectory(path);
        //            }
        //            filePath = path + Path.GetFileName(DateTime.Now.ToString("yyyyMMddHHmm") + "-" + file.FileName);

        //            file.SaveAs(filePath);
        //            Stream stream = file.InputStream;

        //            IExcelDataReader reader = null;
        //            if (file.FileName.EndsWith(".xls"))
        //            {
        //                reader = ExcelReaderFactory.CreateBinaryReader(stream);
        //            }
        //            else if (file.FileName.EndsWith(".xlsx"))
        //            {
        //                reader = ExcelReaderFactory.CreateOpenXmlReader(stream);
        //            }
        //            else
        //            {
        //                TempData["msg"] = "<script>alert('Vui lòng chọn đúng định dạng file Excel');</script>";
        //                return View();
        //            }
        //            DataSet result = reader.AsDataSet();
        //            DataTable dt = result.Tables[0];
        //            reader.Close();
        //            try
        //            {

        //                string TB1 = dt.Rows[5][6].ToString().Trim();
        //                var TrangBi_ID1 = db_context.TrangBiDKs.Where(x => x.TenTrangBi == TB1).FirstOrDefault();
        //                if (TrangBi_ID1 == null)
        //                {
        //                    TempData["msgSuccess"] = "<script>alert('Vui lòng kiểm tra lại trang bị " + TB1 + "');</script>";
        //                    return RedirectToAction("Index", "Staffing");
        //                }
        //                string TB2 = dt.Rows[5][8].ToString().Trim();
        //                var TrangBi_ID2 = db_context.TrangBiDKs.Where(x => x.TenTrangBi == TB2).FirstOrDefault();
        //                if (TrangBi_ID2 == null)
        //                {
        //                    TempData["msgSuccess"] = "<script>alert('Vui lòng kiểm tra lại trang bị " + TB2 + "');</script>";
        //                    return RedirectToAction("Index", "Staffing");
        //                }
        //                string TB3 = dt.Rows[5][10].ToString().Trim();
        //                var TrangBi_ID3 = db_context.TrangBiDKs.Where(x => x.TenTrangBi == TB3).FirstOrDefault();
        //                if (TrangBi_ID3 == null)
        //                {
        //                    TempData["msgSuccess"] = "<script>alert('Vui lòng kiểm tra lại trang bị " + TB3 + "');</script>";
        //                    return RedirectToAction("Index", "Staffing");
        //                }
        //                string TB4 = dt.Rows[5][12].ToString().Trim();
        //                var TrangBi_ID4 = db_context.TrangBiDKs.Where(x => x.TenTrangBi == TB4).FirstOrDefault();
        //                if (TrangBi_ID4 == null)
        //                {
        //                    TempData["msgSuccess"] = "<script>alert('Vui lòng kiểm tra lại trang bị " + TB4 + "');</script>";
        //                    return RedirectToAction("Index", "Staffing");
        //                }
        //                string TB5 = dt.Rows[5][14].ToString().Trim();
        //                var TrangBi_ID5 = db_context.TrangBiDKs.Where(x => x.TenTrangBi == TB5).FirstOrDefault();
        //                if (TrangBi_ID5 == null)
        //                {
        //                    TempData["msgSuccess"] = "<script>alert('Vui lòng kiểm tra lại trang bị " + TB5 + "');</script>";
        //                    return RedirectToAction("Index", "Staffing");
        //                }
        //                string TB6 = dt.Rows[5][16].ToString().Trim();
        //                var TrangBi_ID6 = db_context.TrangBiDKs.Where(x => x.TenTrangBi == TB6).FirstOrDefault();
        //                if (TrangBi_ID6 == null)
        //                {
        //                    TempData["msgSuccess"] = "<script>alert('Vui lòng kiểm tra lại trang bị " + TB6 + "');</script>";
        //                    return RedirectToAction("Index", "Staffing");
        //                }
        //                string TB7 = dt.Rows[5][18].ToString().Trim();
        //                var TrangBi_ID7 = db_context.TrangBiDKs.Where(x => x.TenTrangBi == TB7).FirstOrDefault();
        //                if (TrangBi_ID7 == null)
        //                {
        //                    TempData["msgSuccess"] = "<script>alert('Vui lòng kiểm tra lại trang bị " + TB7 + "');</script>";
        //                    return RedirectToAction("Index", "Staffing");
        //                }
        //                string TB8 = dt.Rows[5][20].ToString().Trim();
        //                var TrangBi_ID8 = db_context.TrangBiDKs.Where(x => x.TenTrangBi == TB8).FirstOrDefault();
        //                if (TrangBi_ID8 == null)
        //                {
        //                    TempData["msgSuccess"] = "<script>alert('Vui lòng kiểm tra lại trang bị " + TB8 + "');</script>";
        //                    return RedirectToAction("Index", "Staffing");
        //                }
        //                string TB9 = dt.Rows[5][22].ToString().Trim();
        //                var TrangBi_ID9 = db_context.TrangBiDKs.Where(x => x.TenTrangBi == TB9).FirstOrDefault();
        //                if (TrangBi_ID9 == null)
        //                {
        //                    TempData["msgSuccess"] = "<script>alert('Vui lòng kiểm tra lại trang bị " + TB9 + "');</script>";
        //                    return RedirectToAction("Index", "Staffing");
        //                }
        //                string TB10 = dt.Rows[5][24].ToString().Trim();
        //                var TrangBi_ID10 = db_context.TrangBiDKs.Where(x => x.TenTrangBi == TB10).FirstOrDefault();
        //                if (TrangBi_ID10 == null)
        //                {
        //                    TempData["msgSuccess"] = "<script>alert('Vui lòng kiểm tra lại trang bị " + TB10 + "');</script>";
        //                    return RedirectToAction("Index", "Staffing");
        //                }
        //                string TB11 = dt.Rows[5][26].ToString().Trim();
        //                var TrangBi_ID11 = db_context.TrangBiDKs.Where(x => x.TenTrangBi == TB11).FirstOrDefault();
        //                if (TrangBi_ID11 == null)
        //                {
        //                    TempData["msgSuccess"] = "<script>alert('Vui lòng kiểm tra lại trang bị " + TB11 + "');</script>";
        //                    return RedirectToAction("Index", "Staffing");
        //                }
        //                string TB12 = dt.Rows[5][28].ToString().Trim();
        //                var TrangBi_ID12 = db_context.TrangBiDKs.Where(x => x.TenTrangBi == TB12).FirstOrDefault();
        //                if (TrangBi_ID12 == null)
        //                {
        //                    TempData["msgSuccess"] = "<script>alert('Vui lòng kiểm tra lại trang bị " + TB12 + "');</script>";
        //                    return RedirectToAction("Index", "Staffing");
        //                }
        //                string TB13 = dt.Rows[5][30].ToString().Trim();
        //                var TrangBi_ID13 = db_context.TrangBiDKs.Where(x => x.TenTrangBi == TB13).FirstOrDefault();
        //                if (TrangBi_ID13 == null)
        //                {
        //                    TempData["msgSuccess"] = "<script>alert('Vui lòng kiểm tra lại trang bị " + TB13 + "');</script>";
        //                    return RedirectToAction("Index", "Staffing");
        //                }
        //                string TB14 = dt.Rows[5][32].ToString().Trim();
        //                var TrangBi_ID14 = db_context.TrangBiDKs.Where(x => x.TenTrangBi == TB14).FirstOrDefault();
        //                if (TrangBi_ID14 == null)
        //                {
        //                    TempData["msgSuccess"] = "<script>alert('Vui lòng kiểm tra lại trang bị " + TB14 + "');</script>";
        //                    return RedirectToAction("Index", "Staffing");
        //                }
        //                if(dt.Rows[5][34].ToString().Trim()!= "")
        //                {
        //                    string TB15 = dt.Rows[5][34].ToString().Trim();
        //                    var TrangBi_ID15 = db_context.TrangBiDKs.Where(x => x.TenTrangBi == TB15).FirstOrDefault();
        //                    if (TrangBi_ID15 == null)
        //                    {
        //                        TempData["msgSuccess"] = "<script>alert('Vui lòng kiểm tra lại trang bị " + TB15 + "');</script>";
        //                        return RedirectToAction("Index", "Staffing");
        //                    }
        //                }
        //                if (dt.Rows[5][36].ToString().Trim() != "")
        //                {
        //                    string TB16 = dt.Rows[5][36].ToString().Trim();
        //                    var TrangBi_ID16 = db_context.TrangBiDKs.Where(x => x.TenTrangBi == TB16).FirstOrDefault();
        //                    if (TrangBi_ID16 == null)
        //                    {
        //                        TempData["msgSuccess"] = "<script>alert('Vui lòng kiểm tra lại trang bị " + TB16 + "');</script>";
        //                        return RedirectToAction("Index", "Staffing");
        //                    }
        //                }
        //                if (dt.Rows[5][38].ToString().Trim() != "")
        //                {
        //                    string TB17 = dt.Rows[5][38].ToString().Trim();
        //                    var TrangBi_ID17 = db_context.TrangBiDKs.Where(x => x.TenTrangBi == TB17).FirstOrDefault();
        //                    if (TrangBi_ID17 == null)
        //                    {
        //                        TempData["msgSuccess"] = "<script>alert('Vui lòng kiểm tra lại trang bị " + TB17 + "');</script>";
        //                        return RedirectToAction("Index", "Staffing");
        //                    }
        //                }
        //                if (dt.Rows[5][40].ToString().Trim() != "")
        //                {
        //                    string TB18 = dt.Rows[5][40].ToString().Trim();
        //                    var TrangBi_ID18 = db_context.TrangBiDKs.Where(x => x.TenTrangBi == TB18).FirstOrDefault();
        //                    if (TrangBi_ID18 == null)
        //                    {
        //                        TempData["msgSuccess"] = "<script>alert('Vui lòng kiểm tra lại trang bị " + TB18 + "');</script>";
        //                        return RedirectToAction("Index", "Staffing");
        //                    }
        //                }

        //                for (int i = 7; i < dt.Rows.Count; i++)
        //                {
        //                   string MaNV = dt.Rows[i][1].ToString();
        //                   string HoTen = dt.Rows[i][2].ToString();
        //                   string ViTri = dt.Rows[i][3].ToString();
        //                   var ViTri_ID = db_context.ViTriLamViecs.Where(x=>x.TenViTri == ViTri).FirstOrDefault();
        //                   if(ViTri_ID == null)
        //                   {
        //                        db_context.ViTriLamViec_insert(ViTri);
        //                    }    
        //                   string BP_NM = dt.Rows[i][4].ToString().Trim();
        //                   var PhongBan_ID = db_context.PhongBans.Where(x=>x.TenPhongBan == BP_NM).FirstOrDefault();
        //                   if(PhongBan_ID ==  null)
        //                   {
        //                        TempData["msgSuccess"] = "<script>alert('Vui lòng kiểm tra lại BP/NM tại dòng:  " + i + " ');</script>";
        //                        return RedirectToAction("Index", "Staffing");
        //                    }
        //                    var ViTri_ID_OK = db_context.ViTriLamViecs.Where(x => x.TenViTri == ViTri).FirstOrDefault();
        //                    System.Data.Entity.Core.Objects.ObjectParameter returnIDBDNV = new System.Data.Entity.Core.Objects.ObjectParameter("IDBDNV", typeof(int));
        //                    db_context.DinhBienNV_insertDS(MaNV, HoTen, null, PhongBan_ID.IDPhongBan, ViTri_ID_OK.IDViTri, DateTime.Now, 0, returnIDBDNV);
        //                    int IDBDNV = Convert.ToInt32(returnIDBDNV.Value);


        //                    string SL1 = dt.Rows[i][6].ToString();
        //                    string Size1 = dt.Rows[i][7].ToString();
        //                    if(SL1 != "" && Size1 != "")
        //                    {
        //                        var Size_ID = db_context.Sizes.Where(x => x.TenSize == Size1).FirstOrDefault();
        //                        if (Size_ID == null)
        //                        {
        //                            TempData["msgSuccess"] = "<script>alert('Vui lòng kiểm tra lại size tại dòng:  " + i + " ');</script>";
        //                            return RedirectToAction("Index", "Staffing");
        //                        }

        //                        db_context.BHLĐXuat_InsertDS(IDBDNV, TrangBi_ID1.IDTBDK, Convert.ToInt32(SL1), Size_ID.IDSize);

        //                    }   
        //                    else if(SL1 != "")
        //                    {
        //                        db_context.BHLĐXuat_InsertDS(IDBDNV, TrangBi_ID1.IDTBDK, Convert.ToInt32(SL1), null) ;
        //                    }    
        //                    string SL2 = dt.Rows[i][8].ToString();
        //                    string Size2 = dt.Rows[i][9].ToString();
        //                    if (SL2 != "" && Size2 != "")
        //                    {
        //                        var Size_ID = db_context.Sizes.Where(x => x.TenSize == Size2).FirstOrDefault();
        //                        if (Size_ID == null)
        //                        {
        //                            TempData["msgSuccess"] = "<script>alert('Vui lòng kiểm tra lại size tại dòng:  " + i + " ');</script>";
        //                            return RedirectToAction("Index", "Staffing");
        //                        }

        //                        db_context.BHLĐXuat_InsertDS(IDBDNV, TrangBi_ID2.IDTBDK, Convert.ToInt32(SL2), Size_ID.IDSize);

        //                    }
        //                    else if (SL2 != "")
        //                    {
        //                        db_context.BHLĐXuat_InsertDS(IDBDNV, TrangBi_ID2.IDTBDK, Convert.ToInt32(SL2), null);
        //                    }
        //                    string SL3 = dt.Rows[i][10].ToString();
        //                    string Size3 = dt.Rows[i][11].ToString();
        //                    if (SL3 != "" && Size3 != "")
        //                    {
        //                        var Size_ID = db_context.Sizes.Where(x => x.TenSize == Size3).FirstOrDefault();
        //                        if (Size_ID == null)
        //                        {
        //                            TempData["msgSuccess"] = "<script>alert('Vui lòng kiểm tra lại size tại dòng:  " + i + " ');</script>";
        //                            return RedirectToAction("Index", "Staffing");
        //                        }

        //                        db_context.BHLĐXuat_InsertDS(IDBDNV, TrangBi_ID3.IDTBDK, Convert.ToInt32(SL3), Size_ID.IDSize);

        //                    }
        //                    else if (SL3 != "")
        //                    {
        //                        db_context.BHLĐXuat_InsertDS(IDBDNV, TrangBi_ID3.IDTBDK, Convert.ToInt32(SL3), null);
        //                    }
        //                    string SL4 = dt.Rows[i][12].ToString();
        //                    string Size4 = dt.Rows[i][13].ToString();
        //                    if (SL4 != "" && Size4 != "")
        //                    {
        //                        var Size_ID = db_context.Sizes.Where(x => x.TenSize == Size4).FirstOrDefault();
        //                        if (Size_ID == null)
        //                        {
        //                            TempData["msgSuccess"] = "<script>alert('Vui lòng kiểm tra lại size tại dòng:  " + i + " ');</script>";
        //                            return RedirectToAction("Index", "Staffing");
        //                        }

        //                        db_context.BHLĐXuat_InsertDS(IDBDNV, TrangBi_ID4.IDTBDK, Convert.ToInt32(SL4), Size_ID.IDSize);

        //                    }
        //                    else if (SL4 != "")
        //                    {
        //                        db_context.BHLĐXuat_InsertDS(IDBDNV, TrangBi_ID4.IDTBDK, Convert.ToInt32(SL4), null);
        //                    }
        //                    string SL5= dt.Rows[i][14].ToString();
        //                    string Size5 = dt.Rows[i][15].ToString();
        //                    if (SL5 != "" && Size5 != "")
        //                    {
        //                        var Size_ID = db_context.Sizes.Where(x => x.TenSize == Size5).FirstOrDefault();
        //                        if (Size_ID == null)
        //                        {
        //                            TempData["msgSuccess"] = "<script>alert('Vui lòng kiểm tra lại size tại dòng:  " + i + " ');</script>";
        //                            return RedirectToAction("Index", "Staffing");
        //                        }

        //                        db_context.BHLĐXuat_InsertDS(IDBDNV, TrangBi_ID5.IDTBDK, Convert.ToInt32(SL5), Size_ID.IDSize);

        //                    }
        //                    else if (SL5 != "")
        //                    {
        //                        db_context.BHLĐXuat_InsertDS(IDBDNV, TrangBi_ID5.IDTBDK, Convert.ToInt32(SL5), null);
        //                    }
        //                    string SL6 = dt.Rows[i][16].ToString();
        //                    string Size6 = dt.Rows[i][17].ToString();
        //                    if (SL6 != "" && Size6 != "")
        //                    {
        //                        var Size_ID = db_context.Sizes.Where(x => x.TenSize == Size6).FirstOrDefault();
        //                        if (Size_ID == null)
        //                        {
        //                            TempData["msgSuccess"] = "<script>alert('Vui lòng kiểm tra lại size tại dòng:  " + i + " ');</script>";
        //                            return RedirectToAction("Index", "Staffing");
        //                        }

        //                        db_context.BHLĐXuat_InsertDS(IDBDNV, TrangBi_ID6.IDTBDK, Convert.ToInt32(SL6), Size_ID.IDSize);

        //                    }
        //                    else if (SL6 != "")
        //                    {
        //                        db_context.BHLĐXuat_InsertDS(IDBDNV, TrangBi_ID6.IDTBDK, Convert.ToInt32(SL6), null);
        //                    }
        //                    string SL7 = dt.Rows[i][18].ToString();
        //                    string Size7 = dt.Rows[i][19].ToString();
        //                    if (SL7 != "" && Size7 != "")
        //                    {
        //                        var Size_ID = db_context.Sizes.Where(x => x.TenSize == Size7).FirstOrDefault();
        //                        if (Size_ID == null)
        //                        {
        //                            TempData["msgSuccess"] = "<script>alert('Vui lòng kiểm tra lại size tại dòng:  " + i + " ');</script>";
        //                            return RedirectToAction("Index", "Staffing");
        //                        }

        //                        db_context.BHLĐXuat_InsertDS(IDBDNV, TrangBi_ID7.IDTBDK, Convert.ToInt32(SL7), Size_ID.IDSize);

        //                    }
        //                    else if (SL7 != "")
        //                    {
        //                        db_context.BHLĐXuat_InsertDS(IDBDNV, TrangBi_ID7.IDTBDK, Convert.ToInt32(SL7), null);
        //                    }
        //                    string SL8 = dt.Rows[i][20].ToString();
        //                    string Size8 = dt.Rows[i][21].ToString();
        //                    if (SL8 != "" && Size8 != "")
        //                    {
        //                        var Size_ID = db_context.Sizes.Where(x => x.TenSize == Size8).FirstOrDefault();
        //                        if (Size_ID == null)
        //                        {
        //                            TempData["msgSuccess"] = "<script>alert('Vui lòng kiểm tra lại size tại dòng:  " + i + " ');</script>";
        //                            return RedirectToAction("Index", "Staffing");
        //                        }

        //                        db_context.BHLĐXuat_InsertDS(IDBDNV, TrangBi_ID8.IDTBDK, Convert.ToInt32(SL8), Size_ID.IDSize);

        //                    }
        //                    else if (SL8 != "")
        //                    {
        //                        db_context.BHLĐXuat_InsertDS(IDBDNV, TrangBi_ID8.IDTBDK, Convert.ToInt32(SL8), null);
        //                    }
        //                    string SL9 = dt.Rows[i][22].ToString();
        //                    string Size9 = dt.Rows[i][23].ToString();
        //                    if (SL9 != "" && Size9 != "")
        //                    {
        //                        var Size_ID = db_context.Sizes.Where(x => x.TenSize == Size9).FirstOrDefault();
        //                        if (Size_ID == null)
        //                        {
        //                            TempData["msgSuccess"] = "<script>alert('Vui lòng kiểm tra lại size tại dòng:  " + i + " ');</script>";
        //                            return RedirectToAction("Index", "Staffing");
        //                        }

        //                        db_context.BHLĐXuat_InsertDS(IDBDNV, TrangBi_ID9.IDTBDK, Convert.ToInt32(SL9), Size_ID.IDSize);

        //                    }
        //                    else if (SL9 != "")
        //                    {
        //                        db_context.BHLĐXuat_InsertDS(IDBDNV, TrangBi_ID9.IDTBDK, Convert.ToInt32(SL9), null);
        //                    }
        //                    string SL10 = dt.Rows[i][24].ToString();
        //                    string Size10= dt.Rows[i][25].ToString();
        //                    if (SL10 != "" && Size10 != "")
        //                    {
        //                        var Size_ID = db_context.Sizes.Where(x => x.TenSize == Size10).FirstOrDefault();
        //                        if (Size_ID == null)
        //                        {
        //                            TempData["msgSuccess"] = "<script>alert('Vui lòng kiểm tra lại size tại dòng:  " + i + " ');</script>";
        //                            return RedirectToAction("Index", "Staffing");
        //                        }

        //                        db_context.BHLĐXuat_InsertDS(IDBDNV, TrangBi_ID10.IDTBDK, Convert.ToInt32(SL10), Size_ID.IDSize);

        //                    }
        //                    else if (SL10 != "")
        //                    {
        //                        db_context.BHLĐXuat_InsertDS(IDBDNV, TrangBi_ID10.IDTBDK, Convert.ToInt32(SL10), null);
        //                    }
        //                    string SL11 = dt.Rows[i][26].ToString();
        //                    string Size11 = dt.Rows[i][27].ToString();
        //                    if (SL11 != "" && Size11 != "")
        //                    {
        //                        var Size_ID = db_context.Sizes.Where(x => x.TenSize == Size11).FirstOrDefault();
        //                        if (Size_ID == null)
        //                        {
        //                            TempData["msgSuccess"] = "<script>alert('Vui lòng kiểm tra lại size tại dòng:  " + i + " ');</script>";
        //                            return RedirectToAction("Index", "Staffing");
        //                        }

        //                        db_context.BHLĐXuat_InsertDS(IDBDNV, TrangBi_ID11.IDTBDK, Convert.ToInt32(SL11), Size_ID.IDSize);

        //                    }
        //                    else if (SL11 != "")
        //                    {
        //                        db_context.BHLĐXuat_InsertDS(IDBDNV, TrangBi_ID11.IDTBDK, Convert.ToInt32(SL11), null);
        //                    }
        //                    string SL12 = dt.Rows[i][28].ToString();
        //                    string Size12 = dt.Rows[i][29].ToString();
        //                    if (SL12 != "" && Size12 != "")
        //                    {
        //                        var Size_ID = db_context.Sizes.Where(x => x.TenSize == Size12).FirstOrDefault();
        //                        if (Size_ID == null)
        //                        {
        //                            TempData["msgSuccess"] = "<script>alert('Vui lòng kiểm tra lại size tại dòng:  " + i + " ');</script>";
        //                            return RedirectToAction("Index", "Staffing");
        //                        }

        //                        db_context.BHLĐXuat_InsertDS(IDBDNV, TrangBi_ID12.IDTBDK, Convert.ToInt32(SL12), Size_ID.IDSize);

        //                    }
        //                    else if (SL12 != "")
        //                    {
        //                        db_context.BHLĐXuat_InsertDS(IDBDNV, TrangBi_ID12.IDTBDK, Convert.ToInt32(SL12), null);
        //                    }
        //                    string SL13 = dt.Rows[i][30].ToString();
        //                    string Size13 = dt.Rows[i][31].ToString();
        //                    if (SL13 != "" && Size13 != "")
        //                    {
        //                        var Size_ID = db_context.Sizes.Where(x => x.TenSize == Size13).FirstOrDefault();
        //                        if (Size_ID == null)
        //                        {
        //                            TempData["msgSuccess"] = "<script>alert('Vui lòng kiểm tra lại size tại dòng:  " + i + " ');</script>";
        //                            return RedirectToAction("Index", "Staffing");
        //                        }

        //                        db_context.BHLĐXuat_InsertDS(IDBDNV, TrangBi_ID13.IDTBDK, Convert.ToInt32(SL13), Size_ID.IDSize);

        //                    }
        //                    else if (SL13 != "")
        //                    {
        //                        db_context.BHLĐXuat_InsertDS(IDBDNV, TrangBi_ID13.IDTBDK, Convert.ToInt32(SL13), null);
        //                    }
        //                    string SL14 = dt.Rows[i][32].ToString();
        //                    string Size14 = dt.Rows[i][33].ToString();
        //                    if (SL14 != "" && Size14 != "")
        //                    {
        //                        var Size_ID = db_context.Sizes.Where(x => x.TenSize == Size14).FirstOrDefault();
        //                        if (Size_ID == null)
        //                        {
        //                            TempData["msgSuccess"] = "<script>alert('Vui lòng kiểm tra lại size tại dòng:  " + i + " ');</script>";
        //                            return RedirectToAction("Index", "Staffing");
        //                        }

        //                        db_context.BHLĐXuat_InsertDS(IDBDNV, TrangBi_ID14.IDTBDK, Convert.ToInt32(SL14), Size_ID.IDSize);

        //                    }
        //                    else if (SL13 != "")
        //                    {
        //                        db_context.BHLĐXuat_InsertDS(IDBDNV, TrangBi_ID14.IDTBDK, Convert.ToInt32(SL14), null);
        //                    }
        //                }

        //                TempData["msgSuccess"] = "<script>alert('Import dữ liệu thành công');</script>";

        //            }
        //            catch (Exception ex)
        //            {
        //                TempData["msgSuccess"] = "<script>alert('File import không đúng định dạng. Vui lòng tải biểu mẫu file import');</script>";
        //            }

        //        }
        //        else
        //        {
        //            TempData["msgSuccess"] = "<script>alert('Vui lòng nhập file Import');</script>";
        //        }
        //    }
        //    else
        //    {
        //        TempData["msgSuccess"] = "<script>alert('Vui lòng nhập file Import');</script>";
        //    }

        //    return RedirectToAction("Index", "Staffing");
        //}
        [HttpPost]
        public ActionResult ImportExcel(StaffingValidation _DO)
        {
            if (Request == null || Request.Files["FileUpload"] == null || Request.Files["FileUpload"].ContentLength == 0)
            {
                TempData["msgSuccess"] = "<script>alert('Vui lòng nhập file Import');</script>";
                return RedirectToAction("Index", "Staffing");
            }

            var file = Request.Files["FileUpload"];
            var path = Server.MapPath("~/UploadedFiles/");
            if (!Directory.Exists(path)) Directory.CreateDirectory(path);

            var filePath = Path.Combine(path, DateTime.Now.ToString("yyyyMMddHHmm") + "-" + file.FileName);
            file.SaveAs(filePath);

            IExcelDataReader reader = null;
            if (file.FileName.EndsWith(".xls"))
                reader = ExcelReaderFactory.CreateBinaryReader(file.InputStream);
            else if (file.FileName.EndsWith(".xlsx"))
                reader = ExcelReaderFactory.CreateOpenXmlReader(file.InputStream);
            else
            {
                TempData["msgSuccess"] = "<script>alert('Sai định dạng file');</script>";
                return RedirectToAction("Index", "Staffing");
            }

            var dt = reader.AsDataSet().Tables[0];
            reader.Close();

            try
            {
                // ================== LẤY DANH SÁCH TRANG BỊ ==================
                var trangBiList = new List<dynamic>();

                for (int col = 6; col <= dt.Columns.Count; col += 2)
                {
                    var aa = dt.Rows[5][col];
                    var tenTB = dt.Rows[5][col] == null ? "" : dt.Rows[5][col]?.ToString().Trim();
                    if (string.IsNullOrEmpty(tenTB)) continue;

                    var tb = db_context.TrangBiDKs.FirstOrDefault(x => x.TenTrangBi == tenTB);
                    if (tb == null)
                    {
                        TempData["msgSuccess"] = $"<script>alert('Sai trang bị: {tenTB}');</script>";
                        return RedirectToAction("Index", "Staffing");
                    }

                    trangBiList.Add(new
                    {
                        ID = tb.IDTBDK,
                        ColSL = col,
                        ColSize = col + 1
                    });
                }

                // ================== LOOP DATA ==================
                for (int i = 7; i < dt.Rows.Count; i++)
                {
                    var row = dt.Rows[i];

                    string maNV = row[1]?.ToString();
                    string hoTen = row[2]?.ToString();
                    string viTri = row[3]?.ToString();
                    string phongBan = row[4]?.ToString().Trim();

                    var pb = db_context.PhongBans.FirstOrDefault(x => x.TenPhongBan == phongBan);
                    if (pb == null)
                    {
                        TempData["msgSuccess"] = $"<script>alert('Sai BP/NM dòng {i}');</script>";
                        return RedirectToAction("Index", "Staffing");
                    }

                    var vt = db_context.ViTriLamViecs.FirstOrDefault(x => x.TenViTri == viTri);
                    if (vt == null)
                    {
                        db_context.ViTriLamViec_insert(viTri);
                        vt = db_context.ViTriLamViecs.FirstOrDefault(x => x.TenViTri == viTri);
                    }

                    var returnID = new System.Data.Entity.Core.Objects.ObjectParameter("IDBDNV", typeof(int));
                    db_context.DinhBienNV_insertDS(maNV, hoTen, null, pb.IDPhongBan, vt.IDViTri, DateTime.Now, 0, returnID);
                    int idBDNV = Convert.ToInt32(returnID.Value);

                    // ================== LOOP TRANG BỊ ==================
                    foreach (var tb in trangBiList)
                    {
                        string sl = row[tb.ColSL]?.ToString();
                        string size = row[tb.ColSize]?.ToString();

                        if (string.IsNullOrEmpty(sl)) continue;

                        int? sizeId = null;
                        if (!string.IsNullOrEmpty(size))
                        {
                            var s = db_context.Sizes.FirstOrDefault(x => x.TenSize == size);
                            if (s == null)
                            {
                                TempData["msgSuccess"] = $"<script>alert('Sai size dòng {i}');</script>";
                                return RedirectToAction("Index", "Staffing");
                            }
                            sizeId = s.IDSize;
                        }

                        db_context.BHLĐXuat_InsertDS(idBDNV, tb.ID, Convert.ToInt32(sl), sizeId);
                    }
                }

                TempData["msgSuccess"] = "<script>alert('Import thành công');</script>";
            }
            catch
            {
                TempData["msgSuccess"] = "<script>alert('File không đúng định dạng');</script>";
            }

            return RedirectToAction("Index", "Staffing");
        }
        public void DownExcelFile(object sender, EventArgs e)
        {

            string filePath = Server.MapPath("~/Form files/Biểu mấu bảo hộ lao động Nhân viên mới.xlsx");
            FileInfo file = new FileInfo(filePath);
            if (file.Exists)
            {
                // Clear Rsponse reference  
                Response.Clear();
                // Add header by specifying file name  
                Response.AddHeader("Content-Disposition", "attachment; filename=" + file.Name);
                // Add header for content length  
                Response.AddHeader("Content-Length", file.Length.ToString());
                // Specify content type  
                Response.ContentType = "text/plain";
                // Clearing flush  
                Response.Flush();
                // Transimiting file  
                Response.TransmitFile(file.FullName);
                Response.End();
            }
        }
        private List<StaffingValidation> GetStaffing(DateTime? begind, DateTime? endd, int? IDPhongBan)
        {
            var res = (from a in db_context.DinhBienNVs
                       join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                       join vt in db_context.ViTriLamViecs on a.VTLVID equals vt.IDViTri
                       join tt in db_context.TinhTrangNBHLDs on a.TinhTrangID equals tt.IDNBHLD
                       where (IDPhongBan == null ? (a.NgayXuat >= begind && a.NgayXuat <= endd) : (a.PhongBanID == IDPhongBan && a.NgayXuat >= begind && a.NgayXuat <= endd))
                       select new StaffingValidation()
                       {
                           IDBDNV = a.IDBDNV,
                           MaNV = a.MaNV,
                           HoTen = a.HoTen,
                           PhongBanID = (int)a.PhongBanID,
                           TenPhongBan = pb.TenPhongBan,
                           VTLVID = (int?)a.VTLVID ?? default,
                           TenVTLV = vt.TenViTri,
                           NgayXuat = (DateTime)a.NgayXuat,
                           TinhTrangID = (int)a.TinhTrangID,
                           TenTT = tt.TenTT
                       }).OrderByDescending(x => x.NgayXuat).ToList();
            return res;
        }
        private List<ExportprotectionValidation> GetDetai(int id)
        {
            var res = (from a in db_context.BHLĐXuat.Where(x => x.BDNVID == id)
                       join db in db_context.DinhBienNVs on a.BDNVID equals db.IDBDNV
                       join dk in db_context.TrangBiDKs on a.BHLDID equals dk.IDTBDK
                       join s in db_context.Sizes on a.Size equals s.IDSize into ulist1
                       from s in ulist1.DefaultIfEmpty()
                       select new ExportprotectionValidation()
                       {
                           IDBHLDX = a.IDBHLDX,
                           BHLDID = (int)a.BHLDID,
                           TenBHLD = dk.TenTrangBi,
                           Soluong = (int)a.Soluong,
                           Size = (int?)a.Size ?? default,
                           TenSize = s.TenSize
                       }).ToList();
            return res;
        }
        private List<PeriodicequipmentValidation> GetEquipment()
        {
            var res = (from a in db_context.TrangBiDKs
                       select new PeriodicequipmentValidation()
                       {
                           IDTBDK = a.IDTBDK,
                           TenTrangBi = a.TenTrangBi
                       }).ToList();

            return res;
        }
        public ActionResult ExportToExcel(int? IDPhongBan, DateTime? begind, DateTime? endd)
        {
            try
            {

                string fileNamemau = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\NhanVienMoi.xlsx";
                string fileNamemaunew = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\NhanVienMoi_Temp.xlsx";
                XLWorkbook Workbook = new XLWorkbook(fileNamemau);
                IXLWorksheet Worksheet = Workbook.Worksheet("NVM");
                List<StaffingValidation> Data = GetStaffing(begind, endd, IDPhongBan);
                List<ExportprotectionValidation> Detai = null;
                List<PeriodicequipmentValidation> Equipment = GetEquipment();

                List<int> al = new List<int>();

                var CheckDBDK = db_context.DinhBienNVs.Where(x => x.NgayXuat >= begind && x.NgayXuat <= endd).ToList();
                foreach (var dbdk in CheckDBDK)
                {
                    var TB = db_context.BHLĐXuat.Where(x => x.BDNVID == dbdk.IDBDNV).ToList();

                    foreach (var tb in TB)
                    {
                        var CheckTB = db_context.BHLĐXuat.Where(x => x.BHLDID == tb.BHLDID && x.BDNVID == tb.BDNVID).SingleOrDefault();
                        al.Add((int)CheckTB.BHLDID);
                    }

                }

                int row = 6, stt = 0, icol = 1;
                if (Data.Count > 0)
                {
                    List<int> distinct = al.Distinct().ToList();
                    foreach (var check in distinct)
                    {
                        foreach (var item2 in Equipment)
                        {
                            if (item2.IDTBDK == check)
                            {
                                icol++;
                                Worksheet.Cell(row = 5, (icol + 5)).Value = item2.TenTrangBi;
                                Worksheet.Cell(row = 5, (icol + 5)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row = 5, (icol + 5)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                Worksheet.Cell(row = 5, (icol + 5)).Style.Alignment.WrapText = true;
                                Worksheet.Range("G5", "H5").Merge();
                                //icol++;
                                Worksheet.Cell(row = 6, (icol + 5)).Value = "Số lượng";
                                Worksheet.Cell(row = 6, (icol + 5)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row = 6, (icol + 5)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                Worksheet.Cell(row = 6, (icol + 5)).Style.Alignment.WrapText = true;

                                ////////////icol++;
                                Worksheet.Cell(row = 6, (icol + 6)).Value = "Size";
                                Worksheet.Cell(row = 6, (icol + 6)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row = 6, (icol + 6)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                Worksheet.Cell(row = 6, (icol + 6)).Style.Alignment.WrapText = true;

                                icol++;
                                //row++;
                            }

                        }
                    }

                    foreach (var item in Data)
                    {

                        row++; stt++; icol = 1;

                        Detai = GetDetai(item.IDBDNV);

                        Worksheet.Cell(row, icol).Value = stt;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        //Worksheet.Range("A7","B7").Merge();

                        icol++;

                        Worksheet.Cell(row, icol).Value = item.MaNV;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                        //Worksheet.Range("C7", "D7").Merge();

                        icol++;
                        Worksheet.Cell(row, icol).Value = item.HoTen;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                        //Worksheet.Range(row, icol, (row + ChiTiet.Count), icol).Merge();

                        icol++;
                        Worksheet.Cell(row, icol).Value = item.TenPhongBan;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                        //Worksheet.Range(row, icol, (row + ChiTiet.Count), icol).Merge();

                        icol++;
                        Worksheet.Cell(row, icol).Value = item.TenVTLV;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                        //Worksheet.Range(row, icol, (row + ChiTiet.Count), icol).Merge();

                        foreach (var item1 in Detai)
                        {
                            int icol1 = 1;

                            foreach (var item2 in Equipment)
                            {

                                var res = Worksheet.Cell(5, (icol1 + 4)).Value.ToString();
                                icol1++;

                                if (res == item1.TenBHLD)
                                {
                                    if (item1.TenBHLD != null && item1.Size != null)
                                    {
                                        //icol++;
                                        Worksheet.Cell(row, (icol1 + 3)).Value = item1.Soluong;
                                        Worksheet.Cell(row, (icol1 + 3)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 3)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 3)).Style.Alignment.WrapText = true;

                                        icol++;
                                        Worksheet.Cell(row, (icol1 + 4)).Value = item1.TenSize;
                                        Worksheet.Cell(row, (icol1 + 4)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 4)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 4)).Style.Alignment.WrapText = true;
                                        icol++;
                                    }
                                    else
                                    {
                                        icol++;
                                        Worksheet.Cell(row, (icol1 + 3)).Value = item1.Soluong;
                                        Worksheet.Cell(row, (icol1 + 3)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 3)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 3)).Style.Alignment.WrapText = true;
                                        icol++;
                                    }
                                    break;
                                }
                                icol1++;

                            }

                        }

                    }

                    Worksheet.Range("A7:AB" + (row)).Style.Font.SetFontName("Times New Roman");
                    Worksheet.Range("A7:AB" + (row)).Style.Font.SetFontSize(13);
                    Worksheet.Range("A7:AB" + (row)).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    Worksheet.Range("A7:AB" + (row)).Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                    Worksheet.Cell("A3").Value = "Ngày: " + DateTime.Now.Date.ToString("dd/MM/yyyy");
                    Workbook.SaveAs(fileNamemaunew);
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                    string fileName = "Danh sách Nhân viên mới - " + DateTime.Now.Date.ToString("dd/MM/yyyy") + ".xlsx";
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
                }
                else
                {

                    Worksheet.Cell("A3").Value = "Ngày: " + DateTime.Now.Date.ToString("dd/MM/yyyy");
                    Workbook.SaveAs(fileNamemaunew);
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                    string fileName = "Danh sách Nhân viên mới - " + DateTime.Now.Date.ToString("dd/MM/yyyy") + ".xlsx";
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
                }
            }
            catch (Exception ex)
            {
                TempData["msg"] = "<script>alert('" + ex + "');window.location.href = '/Everyday/'</script>";
                return View(TempData);
            }
        }

        public ActionResult Filter()
        {
            List<PhongBan> pb = db_context.PhongBans.ToList();
            ViewBag.PBList = new SelectList(pb, "IDPhongBan", "TenPhongBan");


            return PartialView();
        }
        [HttpPost]
        public ActionResult Filter(PeriodicalperiodValidation _DO)
        {
            try
            {
                List<string> All = new List<string>();
                var NVM = db_context.DinhBienNVs.Where(x => x.PhongBanID == _DO.PhongBanID && x.NgayXuat >= _DO.Begind && x.NgayXuat <= _DO.Endd).ToList();
                foreach (var item in NVM)
                {
                    All.Add(item.MaNV);
                }
                List<string> Distinct = All.Distinct().ToList();
                foreach (var item1 in Distinct)
                {
                    var SoLuong = db_context.DinhBienNVs.Where(x => x.MaNV == item1).ToList();
                    if (SoLuong.Count() > 1)
                    {
                        for (int a = 1; a < (SoLuong.Count()); a++)
                        {
                            var Delete = db_context.DinhBienNVs.Where(x => x.MaNV == item1).FirstOrDefault();
                            db_context.BHLĐXuat_deleteAll(Delete.IDBDNV);
                            db_context.DinhBienNV_delete(Delete.IDBDNV);
                        }
                    }
                }
                TempData["msgSuccess"] = "<script>alert('Cập nhập thành công');</script>";
            }
            catch (Exception e)
            {

                TempData["msgSuccess"] = "<script>alert('Cập nhập thất bại " + e.Message + " ');</script>";
            }

            return RedirectToAction("Index", "Staffing");
        }
    }
}