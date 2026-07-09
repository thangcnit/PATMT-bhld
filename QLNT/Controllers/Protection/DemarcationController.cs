using ClosedXML.Excel;
using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Wordprocessing;
using ExcelDataReader;
using PagedList;
using QLNT.Models;
using QLNT.Models.Protection;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QLNT.Controllers
{
    public class DemarcationController : Controller
    {
        QLNhaThauEntities db_context = new QLNhaThauEntities();

        // GET: Demarcation
        public ActionResult Index(int? page, DateTime? begind, DateTime? endd, int? IDPhongBan )
        {
            List<PhongBan> pb1 = db_context.PhongBans.ToList();
            if (IDPhongBan == null) IDPhongBan = 0;
            ViewBag.PBList = new SelectList(pb1, "IDPhongBan", "TenPhongBan", IDPhongBan);

            DateTime Now = DateTime.Now;
            DateTime startDay = new DateTime(Now.Year, Now.Month, 1);
            DateTime endDay = startDay.AddMonths(1).AddDays(-1);

            var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).SingleOrDefault();
            var pbt = db_context.PhongBans.Where(x => x.IDPhongBan == nd.NhanVien.IDPhongBan).SingleOrDefault();

            var res = (from a in db_context.DinhBienDKs
                       join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                       join ns in db_context.NhanViens on a.NhanSuID equals ns.ID
                       join vt in db_context.ViTriTheoDinhBiens on a.VTLVID equals vt.IDVT into ulist4
                       from vt in ulist4.DefaultIfEmpty()
                       join to in db_context.ToTheoDinhBiens on a.ToID equals to.IDT into ulist2
                       from to in ulist2.DefaultIfEmpty()
                       join tt in db_context.TinhTrangNBHLDs on a.TinhTrangID equals tt.IDNBHLD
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
                       });
            if (nd.IDQuyen == 1 || nd.IDQuyen == 8)
            {
                if(IDPhongBan == 0 && begind == null && endd == null)
                {
                    res = res.Where(x => x.PhongBanID == pbt.IDPhongBan && x.NgayXuat >= startDay && x.NgayXuat <= endDay);
                }    
                else
                {
                    res = res.Where(x => x.PhongBanID == IDPhongBan && x.NgayXuat >= begind && x.NgayXuat <= endd);
                }

            }
            else
            {

                if (IDPhongBan == 0 && begind == null && endd == null)
                {
                    res = res.Where(x => x.PhongBanID == pbt.IDPhongBan && x.NgayXuat >= startDay && x.NgayXuat <= endDay);
                }
                else
                {
                    if(nd.BDAID == IDPhongBan)
                    {
                        res = res.Where(x => x.PhongBanID == nd.BDAID && x.NgayXuat >= begind && x.NgayXuat <= endd);
                    }   
                    else
                    {
                        res = res.Where(x => x.PhongBanID == pbt.IDPhongBan && x.NgayXuat >= begind && x.NgayXuat <= endd);
                    }    
                 
                }
              
            }
            var check = res.Where(x => x.PheDuyetID != 0).Count();
            ViewBag.Check = check;
            if (page == null) page = 1;
            int pageSize = 20;
            int pageNumber = ((int)(page ?? 1));
            return View(res.OrderBy(x => x.NhanSuID).ToList().ToPagedList(pageNumber, pageSize));

        }

        // get phòng ban vị trí làm việc theo nhân viên
        public JsonResult GetNhanvien(string search)
        {
            var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).SingleOrDefault();

            var pbt = db_context.PhongBans.Where(x => x.IDPhongBan == nd.NhanVien.IDPhongBan).SingleOrDefault();

            var result = (from a in db_context.NhanVien_search_DK(search).Where(x => x.IDPhongBan == pbt.IDPhongBan)
                          select new DemarcationValidation
                          {
                              NhanSuID = a.ID,
                              MaNV = a.MaNV,
                              HoTen = a.HoTen,
                              PhongBanID = (int)a.IDPhongBan
                          }).ToList();
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Create()
        {
            List<PhongBan> pb = db_context.PhongBans.ToList();
            ViewBag.PBList = new SelectList(pb, "IDPhongBan", "TenPhongBan");

            List<NhanVien> ns = db_context.NhanViens.ToList();
            ViewBag.NSList = new SelectList(ns, "ID", "HoTen");

            List<ViTriLamViec> vt = db_context.ViTriLamViecs.ToList();
            ViewBag.VTList = new SelectList(vt, "IDViTri", "TenViTri");

            List<TinhTrangNBHLD> tt = db_context.TinhTrangNBHLDs.ToList();
            ViewBag.TTList = new SelectList(tt, "IDNBHLD", "TenTT");

            List<TrangBiBHLD> tb = db_context.TrangBiBHLDs.ToList();
            ViewBag.TBList = new SelectList(tb, "IDLBHLD", "TenLoai");

            List<ToLamViec> to = db_context.ToLamViecs.ToList();
            ViewBag.TLVList = new SelectList(to, "IDTo", "TenTo");


            return PartialView();
        }
        [HttpPost]
        public ActionResult Create(DemarcationValidation _DO)
        {
            DateTime NgayTN = _DO.NgayXuat;
            try
            {
                var nv = db_context.NhanViens.Where(x => x.MaNV == _DO.MaNV).SingleOrDefault();
                var idnv = db_context.NhanViens.Where(x => x.ID == nv.ID).SingleOrDefault();
                if (nv != null)
                {
                        var pb = db_context.PhongBans.Where(x => x.IDPhongBan == nv.IDPhongBan).SingleOrDefault();
                        if (pb != null)
                        {

                            db_context.DinhBienDK_insert(idnv.ID, pb.IDPhongBan, _DO.ToID, _DO.VTLVID, _DO.NgayXuat, 0, 0, null);
                            TempData["msgSuccess"] = "<script>alert('Thêm mới thành công');</script>";

                        }
                    
                }

            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Có lỗi khi thêm mới: " + e.Message + "');</script>";
            }

            return RedirectToAction("Index", "Demarcation");
        }

        public ActionResult Delete(int id, DateTime? begind, DateTime? endd, int? IDPhongBan, int? page)
        {
        
            try
            {
                db_context.BHLDDK_deleteAll(id);
                db_context.DinhBienDK_delete(id);

                var idtk = db_context.DinhBienTKs.Where(x => x.IDDSTK == id).FirstOrDefault();
                var cttk = db_context.BHLDTKs.Where(x => x.DBTKID == id).ToList();
                foreach (var c in cttk)
                {
                    db_context.BHLDTK_delete(c.IDBHLDTK);
                }
                db_context.DinhBienTK_delete(id);


            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Xóa dữ liệu thất bại: Vui lòng xóa chi tiết trang bị BHLĐ');</script>";
            }
            return RedirectToAction("Index", "Demarcation", new { page = page, begind = begind, endd = endd , IDPhongBan = IDPhongBan });
        }

        public ActionResult Edit(int id)
        {
            var res = (from a in db_context.DinhBienDK_searchByID(id)
                       select new DemarcationValidation
                       {
                           IDDBDK = a.IDDBDK,
                           NhanSuID = (int)a.NhanSuID,
                           PhongBanID = (int)a.PhongBanID,
                           VTLVID = (int)a.VTLVID,
                           NgayXuat = (DateTime)a.NgayXuat,
                           TinhTrangID = (int)a.TinhTrangID,
                           ToID = (int)a.ToID
                       }).ToList();
            DemarcationValidation DO = new DemarcationValidation();

            if (res.Count > 0)
            {
                foreach (var a in res)
                {
                    DO.IDDBDK = a.IDDBDK;
                    DO.NhanSuID = (int)a.NhanSuID;
                    DO.PhongBanID = (int)a.PhongBanID;
                    DO.VTLVID = (int)a.VTLVID;
                    DO.NgayXuat = (DateTime)a.NgayXuat;
                    DO.TinhTrangID = (int)a.TinhTrangID;
                    DO.ToID = (int)a.ToID;


                }

                List<PhongBan> pb = db_context.PhongBans.ToList();
                ViewBag.PhongBanID = new SelectList(pb, "IDPhongBan", "TenPhongBan", DO.PhongBanID);

                List<NhanVien> ns = db_context.NhanViens.Where(x => x.IDPhongBan == DO.PhongBanID).ToList();
                ViewBag.NhanSuID = new SelectList(ns, "ID", "HoTen", DO.NhanSuID);

                List<ViTriTheoDinhBien> vt = db_context.ViTriTheoDinhBiens.ToList();
                ViewBag.VTLVID = new SelectList(vt, "IDVT", "TenViTri", DO.VTLVID);

                List<ToTheoDinhBien> to = db_context.ToTheoDinhBiens.ToList();
                ViewBag.ToID = new SelectList(to, "IDT", "TenTo", DO.ToID);

                List<TinhTrangNBHLD> tt = db_context.TinhTrangNBHLDs.ToList();
                ViewBag.TinhTrangID = new SelectList(tt, "IDNBHLD", "TenTT", DO.TinhTrangID);


            

                ViewBag.NXBHLD = DO.NgayXuat.ToString("yyyy-MM-dd");

            }
            else
            {
                return HttpNotFound();
            }
            return PartialView(DO);
        }

        [HttpPost]
        public ActionResult Edit(DemarcationValidation _DO)
        {
            var iddk = db_context.DinhBienDKs.Where(x => x.IDDBDK == _DO.IDDBDK).FirstOrDefault();
            int IDPhongBan = Convert.ToInt32(iddk.PhongBanID);
            try
            {

                db_context.DinhBienDK_update(_DO.IDDBDK, _DO.NhanSuID, _DO.PhongBanID, _DO.ToID, _DO.VTLVID, _DO.NgayXuat, _DO.TinhTrangID);

                TempData["msgSuccess"] = "<script>alert('Cập nhập thành công');</script>";
            }
            catch (Exception e)
            {

                TempData["msgSuccess"] = "<script>alert('Cập nhập thất bại " + e.Message + " ');</script>";
            }

            return RedirectToAction("Index", "Demarcation");
        }
        public ActionResult ImportExcel()
        {

            List<PhongBan> pb = db_context.PhongBans.ToList();
            ViewBag.PBList = new SelectList(pb, "IDPhongBan", "TenPhongBan");

            return PartialView();
        }
        [HttpPost]
        public ActionResult ImportExcel(DemarcationValidation _DO)
        {
            DateTime Now = (DateTime)_DO.NgayXuat;
            DateTime startDay = Now;
            DateTime endDay = startDay.AddDays(1);
            int ID_PhongBan = 0;
            string filePath = string.Empty;
            if (Request != null)
            {
                HttpPostedFileBase file = Request.Files["FileUpload"];
                if ((file != null) && (file.ContentLength > 0) && !string.IsNullOrEmpty(file.FileName))
                {
                    string path = Server.MapPath("~/UploadedFiles/");
                    if (!Directory.Exists(path))
                    {
                        Directory.CreateDirectory(path);
                    }
                    filePath = path + Path.GetFileName(DateTime.Now.ToString("yyyyMMddHHmm") + "-" + file.FileName);

                    file.SaveAs(filePath);
                    Stream stream = file.InputStream;

                    IExcelDataReader reader = null;
                    if (file.FileName.EndsWith(".xls"))
                    {
                        reader = ExcelReaderFactory.CreateBinaryReader(stream);
                    }
                    else if (file.FileName.EndsWith(".xlsx"))
                    {
                        reader = ExcelReaderFactory.CreateOpenXmlReader(stream);
                    }
                    else
                    {
                        TempData["msg"] = "<script>alert('Vui lòng chọn đúng định dạng file Excel');</script>";
                        return View();
                    }
                    DataSet result = reader.AsDataSet();
                    System.Data.DataTable dt = result.Tables[0];
                    reader.Close();
                    string MaNV = "";
                    string HoTen = "";
                    string ID = "";
                    string CheckMNV = "";
                    try
                    {

                        if(_DO.IDDelete == 2)
                        {
                            for (int i = 7; i < dt.Rows.Count; i++)
                            {
                                string NhanVien = dt.Rows[i][0].ToString().Trim();
                                var NV = db_context.NhanViens.Where(x => x.MaNV == NhanVien).FirstOrDefault();
                                if (NV == null)
                                {
                                    TempData["msgError"] = "<script>alert('Có lỗi khi import: Vui lòng kiểm tra thông tin CBNV: " + NhanVien + ". Tại dòng " + (i + 1) + "');</script>";
                                    return RedirectToAction("Index", "Demarcation");
                                }

                                string PhongBan = dt.Rows[i][2].ToString().Trim();
                                var Check_PB = db_context.PhongBans.Where(x => x.TenPhongBan == PhongBan).FirstOrDefault();
                                if (Check_PB == null)
                                {
                                    TempData["msgError"] = "<script>alert('Có lỗi khi import: Vui lòng kiểm tra BP/NM: " + PhongBan + ". Tại dòng " + (i + 1) + "');</script>";
                                    return RedirectToAction("Index", "Demarcation");
                                }

                                string PhanXuong = dt.Rows[i][3].ToString().Trim();
                                var Check_PhanXuong = db_context.PhanXuongTheoDinhBiens.Where(x => x.TenPhanXuong == PhanXuong).FirstOrDefault();
                                if (Check_PhanXuong == null)
                                {
                                    TempData["msgError"] = "<script>alert('Có lỗi khi import: Vui lòng kiểm tra phân xưởng: " + PhanXuong + ". Tại dòng " + (i + 1) + "');</script>";
                                    return RedirectToAction("Index", "Demarcation");
                                }

                                string ToLamViec = dt.Rows[i][4].ToString().Trim();
                                var CheckVTT = db_context.ToTheoDinhBiens.Where(x => x.TenTo == ToLamViec).FirstOrDefault();
                                if (CheckVTT == null)
                                {
                                    TempData["msgError"] = "<script>alert('Có lỗi khi import: Vui lòng kiểm tra tổ: " + ToLamViec + ". Tại dòng " + (i + 1) + "');</script>";
                                    return RedirectToAction("Index", "Demarcation");
                                }

                                string ViTri = dt.Rows[i][5].ToString().Trim();
                                var Check_ViTri = db_context.ViTriTheoDinhBiens.Where(x => x.TenViTri == ViTri).FirstOrDefault();
                                if (Check_ViTri == null)
                                {
                                    TempData["msgError"] = "<script>alert('Có lỗi khi import: Vui lòng kiểm tra vị trí: " + ViTri + ". Tại dòng " + (i + 1) + "');</script>";
                                    return RedirectToAction("Index", "Demarcation");
                                }
                                var Check_ID = db_context.DinhBienDKs.Where(x=>x.NhanSuID == NV.ID && x.NgayXuat == _DO.NgayXuat).FirstOrDefault();
                                if(Check_ID != null)
                                {
                                    db_context.DinhBienDK_update(Check_ID.IDDBDK, Check_ID.NhanSuID, Check_PB.IDPhongBan, CheckVTT.IDT, Check_ViTri.IDVT, Check_ID.NgayXuat, Check_ID.TinhTrangID);
                                }

                            }
                            TempData["msgSuccess"] = "<script>alert('Cập nhật dữ liệu thành công');</script>";
                        } 
                        else
                        {
                            for (int i = 2; i < dt.Rows.Count; i++)
                            {
                                MaNV = dt.Rows[i][0].ToString();
                                if (MaNV != "")
                                {
                                    HoTen = dt.Rows[i][1].ToString();

                                    string PhongBan = dt.Rows[i][2].ToString();
                                    var CheckPB = db_context.PhongBans.Where(x => x.TenPhongBan == PhongBan).FirstOrDefault();
                                    if (CheckPB == null)
                                    {
                                        TempData["msgError"] = "<script>alert('Có lỗi khi import: Vui lòng kiểm tra tổ" + CheckPB + "');</script>";
                                        return RedirectToAction("Index", "Demarcation");
                                    }
                                    ID_PhongBan = CheckPB.IDPhongBan;
                                    string ToLV = dt.Rows[i][3].ToString();

                                    var CheckTo = db_context.ToTheoDinhBiens.Where(x => x.TenTo.Contains(ToLV)).FirstOrDefault();
                                    if (CheckTo == null)
                                    {
                                        TempData["msgError"] = "<script>alert('Có lỗi khi import: Vui lòng kiểm tra tổ" + ToLV + "');</script>";
                                        return RedirectToAction("Index", "Demarcation");
                                    }

                                    string ViTri = dt.Rows[i][4].ToString();
                                    var CheckVT = db_context.ViTriTheoDinhBiens.Where(x => x.TenViTri.Contains(ViTri)).FirstOrDefault();

                                    if (CheckVT == null)
                                    {
                                        TempData["msgError"] = "<script>alert('Có lỗi khi import: Vui lòng kiểm vị trí" + ViTri + "');</script>";
                                        return RedirectToAction("Index", "Demarcation");
                                    }
                                    var NhanSuID = db_context.NhanViens.Where(x => x.MaNV == MaNV).FirstOrDefault();
                                    var CheckNV = db_context.DinhBienDKs.Where(x => x.NhanSuID == NhanSuID.ID && x.NgayXuat >= startDay && x.NgayXuat <= endDay).FirstOrDefault();
                                    if (CheckNV == null)
                                    {
                                        System.Data.Entity.Core.Objects.ObjectParameter returnIDDBDK = new System.Data.Entity.Core.Objects.ObjectParameter("IDDBDK", typeof(int));
                                        db_context.DinhBienDK_insertDS(NhanSuID.ID, CheckPB.IDPhongBan, CheckTo.IDT, CheckVT.IDVT, _DO.NgayXuat, 0, 0, null, returnIDDBDK);

                                        int IDDBDK = Convert.ToInt32(returnIDDBDK.Value);
                                        ID = returnIDDBDK.Value.ToString();

                                        string LoaiBHLD = dt.Rows[i][5].ToString();
                                        var CheckLBH = db_context.TrangBiDKs.Where(x => x.TenTrangBi == LoaiBHLD).FirstOrDefault();

                                        string SoLuong = dt.Rows[i][6].ToString();

                                        string Size = dt.Rows[i][7].ToString();
                                        var checkSize = db_context.Sizes.Where(x => x.TenSize == Size).FirstOrDefault();

                                        string GhiChu = dt.Rows[i][8].ToString();

                                        db_context.BHLDDK_insertDS(IDDBDK, CheckLBH.IDTBDK, Convert.ToInt32(SoLuong), checkSize.IDSize, GhiChu);

                                        CheckMNV = "";
                                    }
                                    else
                                    {
                                        string LoaiBHLD = dt.Rows[i][5].ToString();
                                        var CheckLBH = db_context.TrangBiDKs.Where(x => x.TenTrangBi == LoaiBHLD).FirstOrDefault();

                                        string SoLuong = dt.Rows[i][6].ToString();

                                        string Size = dt.Rows[i][7].ToString();
                                        var checkSize = db_context.Sizes.Where(x => x.TenSize == Size).FirstOrDefault();

                                        string GhiChu = dt.Rows[i][8].ToString();

                                        db_context.BHLDDK_insertDS(CheckNV.IDDBDK, CheckLBH.IDTBDK, Convert.ToInt32(SoLuong), checkSize.IDSize, GhiChu);
                                    }

                                }

                            }
                            TempData["msgSuccess"] = "<script>alert('Import dữ liệu thành công');</script>";
                        }    
                     

                    }
                    catch (Exception ex)
                    {
                        TempData["msgSuccess"] = "<script>alert('File import không đúng định dạng. Vui lòng tải biểu mẫu file import');</script>";
                    }

                }
                else
                {
                    TempData["msgSuccess"] = "<script>alert('Vui lòng nhập file Import');</script>";
                }
            }
            else
            {
                TempData["msgSuccess"] = "<script>alert('Vui lòng nhập file Import');</script>";
            }

            return RedirectToAction("Index", "Demarcation", new { IDPhongBan = ID_PhongBan, begind = startDay, endd = endDay });
        }
        private bool SL(string Soluong)
        {
            if (Soluong != "")
                return true;
            else
                return false;
        }
        public void DownExcelFile(object sender, EventArgs e)
        {


            string filePath = Server.MapPath("~/Form files/BM_IMPORT NM-BP_DK.xlsx");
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
        private List<DemarcationValidation> GetDemarcation(int? IDPhongBan, DateTime? begind, DateTime? endd)
        {
            List<PhongBan> pb1 = db_context.PhongBans.ToList();
            if (IDPhongBan == null) IDPhongBan = 0;
            ViewBag.PBList = new SelectList(pb1, "IDPhongBan", "TenPhongBan", IDPhongBan);

            var res = (from a in db_context.DinhBienDKs
                       join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                       join ns in db_context.NhanViens on a.NhanSuID equals ns.ID
                       join vt in db_context.ViTriTheoDinhBiens on a.VTLVID equals vt.IDVT into ulist4
                       from vt in ulist4.DefaultIfEmpty()
                       join to in db_context.ToTheoDinhBiens on a.ToID equals to.IDT into ulist2
                       from to in ulist2.DefaultIfEmpty()
                       join tt in db_context.TinhTrangNBHLDs on a.TinhTrangID equals tt.IDNBHLD
                       where (a.PhongBanID == IDPhongBan && a.NgayXuat >= begind && a.NgayXuat <= endd)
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
                       }).OrderBy(x => x.NhanSuID).ToList();

            return res;
        }
        private List<PeriodicdetailsValidation> GetDetai(int id)
        {

            var res = (from a in db_context.BHLDDKs.Where(x => x.DBDKID == id)
                       join db in db_context.DinhBienDKs on a.DBDKID equals db.IDDBDK
                       join dk in db_context.TrangBiDKs on a.BHLDID equals dk.IDTBDK
                       join s in db_context.Sizes on a.Size equals s.IDSize into ulist1
                       from s in ulist1.DefaultIfEmpty()
                       select new PeriodicdetailsValidation()
                       {
                           IDBHLDDK = a.IDBHLDDK,
                           BHLDID = (int?)a.BHLDID??default,
                           TenBHLD = dk.TenTrangBi,
                           Soluong = (int)a.Soluong,
                           Size = (int?)a.Size??default,
                           TenSize = s.TenSize,
                           TBID = (int?)dk.TBID??default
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
        public ActionResult ExportToExcel(int? IDPhongBan, DateTime? begind, DateTime? endd, int? IDUpload)
        {
            var PhongBanID = "";
            var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).SingleOrDefault();
            var pbt = db_context.PhongBans.Where(x => x.IDPhongBan == nd.NhanVien.IDPhongBan).SingleOrDefault();
            DateTime now = DateTime.Now;
            var startDate = new DateTime(now.Year, now.Month, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);
            if (IDUpload != null)
            {
                var dateTime = db_context.Uploads.Where(x => x.IDUpload == IDUpload).FirstOrDefault();
                startDate = (DateTime)dateTime.NgayTK;
                endDate = (DateTime)dateTime.NgayTK;
                PhongBanID = dateTime.PhongBanID.ToString();
            } 
            else
            {
                PhongBanID = IDPhongBan.ToString();
                startDate = (DateTime)begind;
                endDate = (DateTime)endd;
            }    
            int IDCT = 0;
            try
            {
                string fileNamemau = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\DinhKy.xlsx";
                string fileNamemaunew = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\DinhKy_Temp.xlsx";
                XLWorkbook Workbook = new XLWorkbook(fileNamemau);
                IXLWorksheet Worksheet = Workbook.Worksheet("DK");
                List<DemarcationValidation> Data = GetDemarcation(Convert.ToInt32(PhongBanID), startDate, endDate);
                List<PeriodicdetailsValidation> Detai = null;
                List<PeriodicequipmentValidation> Equipment = GetEquipment();
                int ID_PhongBan = Convert.ToInt32(PhongBanID);
                int ID_BPNM = Convert.ToInt32(PhongBanID);
                List<int> al = new List<int>();
                var CheckDBDK = db_context.DinhBienDKs.Where(x => x.PhongBanID == ID_PhongBan && x.NgayXuat >= startDate && x.NgayXuat <= endDate).OrderBy(x => x.NhanSuID).ToList();
                foreach (var dbdk in CheckDBDK)
                {
                    var TB = db_context.BHLDDKs.Where(x => x.DBDKID == dbdk.IDDBDK).ToList();

                    foreach (var tb in TB)
                    {
                        IDCT = tb.IDBHLDDK;
                        var CheckTB = db_context.BHLDDKs.Where(x => x.BHLDID == tb.BHLDID && x.DBDKID == tb.DBDKID).SingleOrDefault();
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
                                Worksheet.Range("G5", "H5").Merge();
                                Worksheet.Cell(row = 5, (icol + 5)).Value = item2.TenTrangBi;
                                Worksheet.Cell(row = 5, (icol + 5)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row = 5, (icol + 5)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                Worksheet.Cell(row = 5, (icol + 5)).Style.Alignment.WrapText = true;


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

                        Detai = GetDetai(item.IDDBDK);

                        Worksheet.Cell(row, icol).Value = stt;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        //Worksheet.Range("A7","B7").Merge();

                        icol++;

                        Worksheet.Cell(row, icol).Value = item.MaNV;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;

                        //MaNhanVien = item.MaNV.ToString();
                        //Worksheet.Range("C7", "D7").Merge();

                        icol++;
                        Worksheet.Cell(row, icol).Value = item.HoTen;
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

                                var res = Worksheet.Cell(5, (icol1 + 6)).Value.ToString();
                                icol1++;

                                if (res == item1.TenBHLD)
                                {
                                    if (item1.TenBHLD != null && item1.Size != null || item1.TenBHLD != null && item1.Size != 0)
                                    {
                                        //icol++;
                                        Worksheet.Cell(row, (icol1 + 5)).Value = item1.Soluong;
                                        Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.WrapText = true;

                                        icol++;
                                        Worksheet.Cell(row, (icol1 + 6)).Value = item1.TenSize;
                                        Worksheet.Cell(row, (icol1 + 6)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 6)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 6)).Style.Alignment.WrapText = true;
                                        icol++;
                                    }
                                    else
                                    {
                                        //icol++;
                                        Worksheet.Cell(row, (icol1 + 5)).Value = item1.Soluong;
                                        Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.WrapText = true;

                                        icol++;
                                        Worksheet.Cell(row, (icol1 + 6)).Value = "Không Size";
                                        Worksheet.Cell(row, (icol1 + 6)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 6)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 6)).Style.Alignment.WrapText = true;
                                        icol++;
                                    }
                                    break;
                                }
                                icol1++;

                            }

                        }

                    }

                    Worksheet.Range("A7:AD" + (row)).Style.Font.SetFontName("Times New Roman");
                    Worksheet.Range("A7:AD" + (row)).Style.Font.SetFontSize(13);
                    Worksheet.Range("A7:AD" + (row)).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    Worksheet.Range("A7:AD" + (row)).Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                    var ID_PB = db_context.PhongBans.Where(x => x.IDPhongBan == ID_BPNM).FirstOrDefault();
                    Worksheet.Cell("A3").Value = "Bộ phận: " + ID_PB.TenPhongBan;
                    Workbook.SaveAs(fileNamemaunew);
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                    string fileName = "Danh sách Định kỳ - " + DateTime.Now.Date.ToString("dd/MM/yyyy") + ".xlsx";
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
                }
                else
                {

                    var ID_PB = db_context.PhongBans.Where(x => x.IDPhongBan == ID_BPNM).FirstOrDefault();
                    Worksheet.Cell("A3").Value = "Bộ phận: " + ID_PB.TenPhongBan;
                    Workbook.SaveAs(fileNamemaunew);
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                    string fileName = "Danh sách Định kỳ - " + DateTime.Now.Date.ToString("dd/MM/yyyy") + ".xlsx";
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
                }
            }
            catch (Exception ex)
            {
                var CT = db_context.BHLDDKs.Where(x => x.IDBHLDDK == IDCT).FirstOrDefault();
                var DK = db_context.DinhBienDKs.Where(x => x.IDDBDK == CT.DBDKID).FirstOrDefault();
                var ID = db_context.NhanViens.Where(x => x.ID == DK.NhanSuID).FirstOrDefault();
                TempData["msgSuccess"] = "<script>alert('Cập nhập thất bại ở ID:  " + ID.MaNV + " ');</script>";
                return RedirectToAction("Index", "Demarcation");
            }
        }
        public ActionResult Save(List<DemarcationValidation> data)
        {
            try
            {
                foreach (var i in data)
                {
                    db_context.DinhBienDK_Saveds(i.IDDBDK, i.PheDuyetID);
                }

                TempData["msgSuccess"] = "<script>alert('Cập nhật thành công');</script>";
            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Có lỗi khi cập nhật');</script>";
            }
            return RedirectToAction("Index", "Demarcation");
        }

        public ActionResult UpdateBulk(string data)
        {
            List<PhongBan> pb = db_context.PhongBans.ToList();
            ViewBag.PBList = new SelectList(pb, "IDPhongBan", "TenPhongBan");
            return PartialView();
        }
        [HttpPost]
        public ActionResult UpdateBulk(List<DemarcationValidation> data, DateTime NgayXuat, int PhongBanID)
        {
            var DK = db_context.DinhBienDKs.Where(x => x.NgayXuat == NgayXuat && x.PhongBanID == PhongBanID).ToList();
            //var CT = db_context.DinhBienBHLDDKCTs.Where( x => x.)
            try
            {
                foreach (var i in DK)
                {
                    if (i.PheDuyetID == 0)
                    {
                        db_context.DinhBienDK_saveALLds(i.IDDBDK, 1);
                    }
                    else if (i.PheDuyetID == 1)
                    {
                        db_context.DinhBienDK_saveALLds(i.IDDBDK, 0);
                    }

                }

                TempData["msgSuccess"] = "<script>alert('Cập nhật thành công');</script>";
            }
            catch
            {
                TempData["msgError"] = "<script>alert('Có lỗi khi cập nhật');</script>";
            }
            return RedirectToAction("Index", "Demarcation", new
            {
                begind = NgayXuat,
                endd = NgayXuat,
                IDPhongBan = PhongBanID
            });
        }
        public ActionResult DeleteAll()
        {
            List<PhongBan> pb = db_context.PhongBans.ToList();
            ViewBag.PBList = new SelectList(pb, "IDPhongBan", "TenPhongBan");
            return PartialView();
        }
        [HttpPost]
        public ActionResult DeleteAll(DemarcationValidation _DO, DateTime NgayXuat, int? PhongBanID, int? IDDelete)
        {
            try
            {
                var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).SingleOrDefault();
                var pbt = db_context.PhongBans.Where(x => x.IDPhongBan == nd.NhanVien.IDPhongBan).SingleOrDefault(); 
                if (IDDelete == 1)
                {
                    var Delete = db_context.DinhBienDKs.Where(x => x.NgayXuat == NgayXuat && x.PhongBanID == PhongBanID && x.TinhTrangID == 0).ToList();

                    foreach (var delte in Delete)
                    {
                        var Delete_Detail = db_context.BHLDDKs.Where(x => x.DBDKID == delte.IDDBDK).ToList();
                        foreach (var item in Delete_Detail)
                        {
                            if(item.GhiChu == null || item.GhiChu == "")
                            {
                                db_context.BHLDDK_delete(item.IDBHLDDK);
                            }    
                        }
                        var Delete_Check = db_context.BHLDDKs.Where(x => x.DBDKID == delte.IDDBDK && x.GhiChu != null || x.DBDKID == delte.IDDBDK && x.GhiChu != "").Count();
                        if(Delete_Check <= 0)
                        {
                            db_context.DinhBienDK_delete(delte.IDDBDK);
                        }    

                    }
                    TempData["msgError"] = "<script>alert('Xóa thành công');</script>";
                }    
                else if(IDDelete == 2)
                {
                    var Delete = db_context.DinhBienDKs.Where(x => x.NgayXuat == NgayXuat && x.PhongBanID == PhongBanID && x.TinhTrangID == 0).ToList();

                    int check_ = 0;
                    foreach (var item in Delete)
                    {
                        var Detail = db_context.BHLDDKs.Where(x => x.DBDKID == item.IDDBDK).OrderByDescending(x=>x.BHLDID).ToList();
                        foreach(var item1 in Detail)
                        {
                           
                            if (item1.BHLDID == check_)
                            {

                                db_context.BHLDDK_delete(item1.IDBHLDDK);
                            }
                            check_ = (int)item1.BHLDID;
                        }
                        check_ = 0;
                    }
                    TempData["msgError"] = "<script>alert('Xóa thành công');</script>";
                }
                else if (IDDelete == 3)
                {
                    if(nd.IDQuyen == 1 || nd.IDQuyen == 8)
                    {
                        var Delete = db_context.DinhBienDKs.Where(x => x.NgayXuat == NgayXuat && x.PhongBanID == PhongBanID).ToList();

                        foreach (var delte in Delete)
                        {
                            var Delete_Detail = db_context.BHLDDKs.Where(x => x.DBDKID == delte.IDDBDK).ToList();
                            foreach (var item in Delete_Detail)
                            {
                                db_context.BHLDDK_delete(item.IDBHLDDK);
                            }

                            db_context.DinhBienDK_delete(delte.IDDBDK);
                        }
                        TempData["msgError"] = "<script>alert('Xóa thành công');</script>";
                    }    
                    else
                    {
                        TempData["msgError"] = "<script>alert('Tài khoản bạn không được phân quyền');</script>";
                        return RedirectToAction("Index", "Demarcation", new { begind = NgayXuat, endd = NgayXuat, IDPhongBan = PhongBanID });
                    }    
                }
            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Có lỗi khi thêm mới: " + e.Message + "');</script>";
            }

            return RedirectToAction("Index", "Demarcation", new { begind = NgayXuat, endd = NgayXuat, IDPhongBan = PhongBanID });
        }

        public ActionResult UpDay()
        {
            List<PhongBan> pb = db_context.PhongBans.ToList();
            ViewBag.PBList = new SelectList(pb, "IDPhongBan", "TenPhongBan");
            return PartialView();
        }
        [HttpPost]
        public ActionResult UpDay(DemarcationValidation _DO, DateTime? Begind, DateTime? Endd, int? PhongBanID, DateTime? NgayCapNhat, int? IDDelete)
        {
            try
            {
                DateTime Now = DateTime.Now;
                DateTime startDay = new DateTime(Now.Year, Now.Month, 1);
                DateTime endDay = startDay.AddMonths(1).AddDays(-1);
                if(startDay >= NgayCapNhat || endDay >= NgayCapNhat)
                {
                    TempData["msgError"] = "<script>alert('Vui lòng kiểm tra là khoảng thời gian cập nhật');</script>";
                    return RedirectToAction("Index", "Demarcation", new { begind = startDay, endd = endDay, IDPhongBan = PhongBanID });
                }    

                var Up = db_context.DinhBienDKs.Where(x => x.NgayXuat >= Begind && x.NgayXuat <= Endd && x.PhongBanID == PhongBanID).ToList();

                foreach(var t in Up)
                {
                    if(IDDelete == 1)
                    {
                        if (t.TinhTrangID == 0 && t.PheDuyetID == 0)
                        {
                            db_context.DinhBienDK_update(t.IDDBDK, t.NhanSuID, t.PhongBanID, t.ToID, t.VTLVID, NgayCapNhat, 0);
                        }
                    }    
                   else
                    {
                        db_context.DinhBienDK_update(t.IDDBDK, t.NhanSuID, t.PhongBanID, t.ToID, t.VTLVID, NgayCapNhat, 0);
                    }    
                }    

                TempData["msgError"] = "<script>alert('Cập nhật thành công');</script>";
            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Có lỗi khi thêm mới: " + e.Message + "');</script>";
            }

            return RedirectToAction("Index", "Demarcation", new { begind = Begind, endd = Endd, IDPhongBan = PhongBanID});
        }
        public ActionResult Update()
        {
            List<PhongBan> pb = db_context.PhongBans.ToList();
            ViewBag.PBList = new SelectList(pb, "IDPhongBan", "TenPhongBan");
            return PartialView();
        }
        [HttpPost]
        public ActionResult Update(DemarcationValidation _DO, DateTime NgayXuat, int? PhongBanID, int? IDDelete, int? idl)
        {
            int dtc = 0;
            try
            {
               if(IDDelete == 1)
                {
                    var TK = db_context.DinhBienTKs.Where(x => x.NgayXuat == NgayXuat && x.PhongBanID == PhongBanID).ToList();
                    if (TK.Count != 0)
                    {
                        foreach (var item in TK)
                        {
                            var CT = db_context.BHLDTKs.Where(x => x.DBTKID == item.IDDSTK).ToList();
                            foreach (var item2 in CT)
                            {
                                db_context.BHLDTK_delete(item2.IDBHLDTK);
                            }

                            db_context.DinhBienTK_delete(item.IDDSTK);
                        }
                    }
                    var DK = db_context.DinhBienDKs.Where(x => x.NgayXuat == NgayXuat && x.PhongBanID == PhongBanID).ToList();
                    foreach (var item in DK)
                    {
                        db_context.DinhBienTK_insert(item.IDDBDK, item.NhanSuID, item.PhongBanID, item.ToID, item.VTLVID, item.NgayXuat, 0, 0);
                        var CT = db_context.BHLDDKs.Where(x => x.DBDKID == item.IDDBDK).ToList();
                        foreach (var item2 in CT)
                        {
                            db_context.BHLDTK_insert(item2.DBDKID, item2.BHLDID, item2.Soluong, item2.Size, item2.GhiChu);
                        }
                        dtc++;
                    }
                    TempData["msgError"] = "<script>alert('Cập nhật thành công: " + dtc + " dòng');</script>";
                }    
                else
                {

                    var TK = db_context.DinhBienTKs.Where(x => x.NgayXuat == NgayXuat && x.PhongBanID == PhongBanID).ToList();
                    foreach (var item in TK)
                    {
                        System.Data.Entity.Core.Objects.ObjectParameter returnIDDBDK = new System.Data.Entity.Core.Objects.ObjectParameter("IDDBDK", typeof(int));
                        db_context.DinhBienDK_insertDS(item.NhanSuID, item.PhongBanID, item.ToID, item.VTLVID, item.NgayXuat, 0, 1, null, returnIDDBDK);
                        int IDDBDK = Convert.ToInt32(returnIDDBDK.Value);
   
   
                        var CT = db_context.BHLDTKs.Where(x => x.DBTKID == item.IDDSTK).ToList();

                        foreach (var item2 in CT)
                        {
                            db_context.BHLDDK_insert(IDDBDK, item2.BHLDID, item2.Soluong, item2.Size);
                        }
                        dtc++;

                    }

                    TempData["msgError"] = "<script>alert('Cập nhật thành công: " + dtc + " dòng');</script>";

                }
            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Có lỗi khi cập nhật: " + e.Message + "');</script>";
            }

            return RedirectToAction("Index", "Demarcation", new { begind = NgayXuat, endd = NgayXuat, IDPhongBan = PhongBanID });
        }

        public ActionResult Update_TK()
        {
            List<PhongBan> pb = db_context.PhongBans.ToList();
            ViewBag.PBList = new SelectList(pb, "IDPhongBan", "TenPhongBan");
            return PartialView();
        }
        [HttpPost]
        public ActionResult Update_TK(DemarcationValidation _DO, DateTime NgayXuat, int? PhongBanID, int? IDDelete, DateTime? NgayTN)
        {
            var update = db_context.DinhBienDKs.Where(x => x.PhongBanID == PhongBanID && x.NgayXuat == NgayXuat).ToList();
            try
            {
                if(IDDelete == 1)
                {
                    foreach (var item in update)
                    {
                        db_context.DinhBienDK_saveALLds(item.IDDBDK, 2);
                    }
                }
                else if(IDDelete == 2)
                {
                    foreach (var item in update)
                    {
                        db_context.DinhBienDK_save(item.IDDBDK, 1, NgayTN);
                    }
                }
                else if (IDDelete == 3)
                {
                    var TK = db_context.DinhBienTKs.Where(x => x.NgayXuat == NgayXuat && x.PhongBanID == PhongBanID).ToList();
                    if (TK.Count != 0)
                    {
                        foreach (var item in TK)
                        {
                            var CT = db_context.BHLDTKs.Where(x => x.DBTKID == item.IDDSTK).ToList();
                            foreach (var item2 in CT)
                            {
                                db_context.BHLDTK_delete(item2.IDBHLDTK);
                            }

                            db_context.DinhBienTK_delete(item.IDDSTK);
                        }
                    }
                    var DK = db_context.DinhBienDKs.Where(x => x.NgayXuat == NgayXuat && x.PhongBanID == PhongBanID).ToList();
                    foreach (var item in DK)
                    {
                        db_context.DinhBienTK_insert(item.IDDBDK, item.NhanSuID, item.PhongBanID, item.ToID, item.VTLVID, item.NgayXuat, 0, 0);
                        var CT = db_context.BHLDDKs.Where(x => x.DBDKID == item.IDDBDK).ToList();
                        foreach (var item2 in CT)
                        {
                            db_context.BHLDTK_insert(item2.DBDKID, item2.BHLDID, item2.Soluong, item2.Size, item2.GhiChu);
                        }
                    }
                }
                else if (IDDelete == 4)
                {

                    var TK = db_context.DinhBienTKs.Where(x => x.NgayXuat == NgayXuat && x.PhongBanID == PhongBanID).ToList();
                    foreach (var item in TK)
                    {
                        System.Data.Entity.Core.Objects.ObjectParameter returnIDDBDK = new System.Data.Entity.Core.Objects.ObjectParameter("IDDBDK", typeof(int));
                        db_context.DinhBienDK_insertDS(item.NhanSuID, item.PhongBanID, item.ToID, item.VTLVID, item.NgayXuat, 0, 1, null, returnIDDBDK);
                        int IDDBDK = Convert.ToInt32(returnIDDBDK.Value);


                        var CT = db_context.BHLDTKs.Where(x => x.DBTKID == item.IDDSTK).ToList();

                        foreach (var item2 in CT)
                        {
                            db_context.BHLDDK_insert(IDDBDK, item2.BHLDID, item2.Soluong, item2.Size);
                        }

                    }
                }

                TempData["msgSuccess"] = "<script>alert('Cập nhập thành công');</script>";
            }
            catch (Exception e)
            {
                TempData["msgSuccess"] = "<script>alert('Cập nhập thất bại " + e.Message + " ');</script>";
            }

            return RedirectToAction("Index", "Demarcation", new {begind = NgayXuat, endd = NgayXuat, IDPhongBan = PhongBanID});
        }

        public ActionResult History (int? page, string search, int? IDPhongBan)
       
        {
            List<PhongBan> pb1 = db_context.PhongBans.ToList();
            if (IDPhongBan == null) IDPhongBan = 0;
            ViewBag.PBList = new SelectList(pb1, "IDPhongBan", "TenPhongBan", IDPhongBan);
            //if(IDPhongBan!= 0) {
            //    var res1 = (from a in db_context.DinhBienTKs
            //               join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
            //               join ns in db_context.NhanViens on a.NhanSuID equals ns.ID
            //               join vt in db_context.ViTriTheoDinhBiens on a.VTLVID equals vt.IDVT into ulist4
            //               from vt in ulist4.DefaultIfEmpty()
            //               join to in db_context.ToTheoDinhBiens on a.ToID equals to.IDT into ulist2
            //               from to in ulist2.DefaultIfEmpty()
            //               join tt in db_context.TinhTrangNBHLDs on a.TinhTrangNĐ equals tt.IDNBHLD
            //               where (ns.MaNV.Contains(search))
            //               select new Demarcation_WarehouseValidation()
            //               {
            //                   IDDSTK = a.IDDSTK,
            //                   NhanSuID = (int)a.NhanSuID,
            //                   MaNV = ns.MaNV,
            //                   HoTen = ns.HoTen,
            //                   PhongBanID = (int)a.PhongBanID,
            //                   TenPhongBan = pb.TenPhongBan,
            //                   VTLVID = (int?)a.VTLVID ?? default,
            //                   TenVTLV = vt.TenViTri ?? default,
            //                   NgayXuat = (DateTime)a.NgayXuat,
            //                   TinhTrangID = (int)a.TinhTrangID,
            //                   TinhTrangNĐ = (int)a.TinhTrangNĐ,
            //                   TenTT = tt.TenTT,
            //                   ToID = (int?)a.ToID ?? default,
            //                   TenTo = to.TenTo ?? default
            //               }).ToList();
            //}

            var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).FirstOrDefault();
            var pbt = db_context.PhongBans.Where(x => x.IDPhongBan == nd.NhanVien.IDPhongBan).FirstOrDefault();
            var res = (from a in db_context.DinhBienTKs
                       join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                       join ns in db_context.NhanViens on a.NhanSuID equals ns.ID
                       join vt in db_context.ViTriTheoDinhBiens on a.VTLVID equals vt.IDVT into ulist4
                       from vt in ulist4.DefaultIfEmpty()
                       join to in db_context.ToTheoDinhBiens on a.ToID equals to.IDT into ulist2
                       from to in ulist2.DefaultIfEmpty()
                       join tt in db_context.TinhTrangNBHLDs on a.TinhTrangNĐ equals tt.IDNBHLD
                       where(ns.MaNV.Contains(search))
                       select new Demarcation_WarehouseValidation()
                       {
                           IDDSTK = a.IDDSTK,
                           NhanSuID = (int)a.NhanSuID,
                           MaNV = ns.MaNV,
                           HoTen = ns.HoTen,
                           PhongBanID = (int)a.PhongBanID,
                           TenPhongBan = pb.TenPhongBan,
                           VTLVID = (int?)a.VTLVID ?? default,
                           TenVTLV = vt.TenViTri ?? default,
                           NgayXuat = (DateTime)a.NgayXuat,
                           TinhTrangID = (int)a.TinhTrangID,
                           TinhTrangNĐ = (int)a.TinhTrangNĐ,
                           TenTT = tt.TenTT,
                           ToID = (int?)a.ToID ?? default,
                           TenTo = to.TenTo ?? default
                       }).ToList();

            if (search != null)
            {
                res = res.Where(x => x.MaNV.Contains(search) || x.HoTen.Contains(search)).ToList();
            }
            else
            {
                res = res.Where(x => x.NhanSuID == null).ToList();
            }

            if (page == null) page = 1;
            int pageSize = 20;
            int pageNumber = ((int)(page ?? 1));
            return View(res.OrderBy(x => x.NhanSuID).ToList().ToPagedList(pageNumber, pageSize));
        }

        //public ActionResult ExportExcel(int IDPhongBan)
        //{
        //    List<PhongBan> pb1 = db_context.PhongBans.ToList();
        //    if (IDPhongBan == null) IDPhongBan = 0;
        //    ViewBag.PBList = new SelectList(pb1, "IDPhongBan", "TenPhongBan", IDPhongBan);


        //    var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).FirstOrDefault();
        //    var pbt = db_context.PhongBans.Where(x => x.IDPhongBan == nd.NhanVien.IDPhongBan).FirstOrDefault();
        //    var res = (from a in db_context.DinhBienTKs
        //               join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
        //               join ns in db_context.NhanViens on a.NhanSuID equals ns.ID
        //               join vt in db_context.ViTriTheoDinhBiens on a.VTLVID equals vt.IDVT into ulist4
        //               from vt in ulist4.DefaultIfEmpty()
        //               join to in db_context.ToTheoDinhBiens on a.ToID equals to.IDT into ulist2
        //               from to in ulist2.DefaultIfEmpty()
        //               join tt in db_context.TinhTrangNBHLDs on a.TinhTrangNĐ equals tt.IDNBHLD
        //               where (ns.MaNV.Contains(search))
        //               select new Demarcation_WarehouseValidation()
        //               {
        //                   IDDSTK = a.IDDSTK,
        //                   NhanSuID = (int)a.NhanSuID,
        //                   MaNV = ns.MaNV,
        //                   HoTen = ns.HoTen,
        //                   PhongBanID = (int)a.PhongBanID,
        //                   TenPhongBan = pb.TenPhongBan,
        //                   VTLVID = (int?)a.VTLVID ?? default,
        //                   TenVTLV = vt.TenViTri ?? default,
        //                   NgayXuat = (DateTime)a.NgayXuat,
        //                   TinhTrangID = (int)a.TinhTrangID,
        //                   TinhTrangNĐ = (int)a.TinhTrangNĐ,
        //                   TenTT = tt.TenTT,
        //                   ToID = (int?)a.ToID ?? default,
        //                   TenTo = to.TenTo ?? default
        //               }).ToList();

        //    if (search != null)
        //    {
        //        res = res.Where(x => x.MaNV.Contains(search) || x.HoTen.Contains(search)).ToList();
        //    }
        //    else
        //    {
        //        res = res.Where(x => x.NhanSuID == null).ToList();
        //    }

        //    if (page == null) page = 1;
        //    int pageSize = 20;
        //    int pageNumber = ((int)(page ?? 1));
        //    return View(res.OrderBy(x => x.NhanSuID).ToList().ToPagedList(pageNumber, pageSize));
        //}

        public ActionResult History_T(int? page, int? IDT, int? IDPhongBan, int? IDPX)
        {
            var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).SingleOrDefault();
            var pbt = db_context.PhongBans.Where(x => x.IDPhongBan == nd.NhanVien.IDPhongBan).SingleOrDefault();

            List<PhongBan> pb1 = db_context.PhongBans.ToList();
            if (IDPhongBan == null) IDPhongBan = 0;
            ViewBag.PBList = new SelectList(pb1, "IDPhongBan", "TenPhongBan", IDPhongBan);

            List<PhanXuongTheoDinhBien> px1 = db_context.PhanXuongTheoDinhBiens.ToList();
            if (IDPX == null) IDPX = 0;
            ViewBag.PXList = new SelectList(px1, "IDPX", "TenPhanXuong", IDPX);

            List<ToTheoDinhBien> t = db_context.ToTheoDinhBiens.ToList();
            if (IDT == null) IDT = 0;
            ViewBag.TList = new SelectList(t, "IDT", "TenTo", IDT);


            var res = (from a in db_context.DinhBien_T.Where(x=>x.PhongBanID == IDPhongBan && x.ToID == IDT)
                       join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                       join px in db_context.PhanXuongTheoDinhBiens on a.PhanXuongID equals px.IDPX into ulist1
                       from px in ulist1.DefaultIfEmpty()
                       join to in db_context.ToTheoDinhBiens on a.ToID equals to.IDT into ulist2
                       from to in ulist2.DefaultIfEmpty()
                       select new ConsumedregularlyValidation()
                       {
                           IDDB_T = a.IDDB_T,
                           PhongBanID = (int)a.PhongBanID,
                           TenPhongBan = pb.TenPhongBan,
                           PhanXuongID = (int?)a.PhanXuongID??default,
                           TenPhanXuong = px.TenPhanXuong,
                           ToID = (int)a.ToID,
                           TenTo = to.TenTo,
                           NgayXuat = (DateTime?)a.NgayXuat ?? default,
                           NgayThucNhan = (DateTime?)a.NgayThucNhan ?? default,
                           TinhTrangID = (int?)a.TinhTrangID ?? default,
                           PheDuyetID = (int?)a.PheDuyetID ?? default
                       }).ToList();
            if(IDPX != 0)
            {
                res = res.Where(x=>x.PhanXuongID == IDPX).ToList();
            }    

            if (page == null) page = 1;
            int pageSize = 20;
            int pageNumber = ((int)(page ?? 1));
            return View(res.OrderBy(x => x.ToID).ToList().ToPagedList(pageNumber, pageSize));
        }

        public ActionResult Delete_TB()
        {
            List<TrangBiDK> dk = db_context.TrangBiDKs.ToList();
            ViewBag.BHLDList = new SelectList(dk, "IDTBDK", "TenTrangBi");

            List<PhongBan> pb = db_context.PhongBans.ToList();
            ViewBag.PBList = new SelectList(pb, "IDPhongBan", "TenPhongBan");
            return PartialView();
        }
        [HttpPost]
        public ActionResult Delete_TB(DemarcationValidation _DO, DateTime NgayXuat, int? PhongBanID, int? LBHLDID)
        {
            try
            {
                var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).SingleOrDefault();
                var pbt = db_context.PhongBans.Where(x => x.IDPhongBan == nd.NhanVien.IDPhongBan).SingleOrDefault();

                var Delete = db_context.DinhBienDKs.Where(x => x.NgayXuat == NgayXuat && x.PhongBanID == PhongBanID && x.TinhTrangID == 0).ToList();

                foreach (var delte in Delete)
                {
                    var Delete_Detail = db_context.BHLDDKs.Where(x => x.DBDKID == delte.IDDBDK && x.BHLDID == LBHLDID).ToList();
                    foreach (var item in Delete_Detail)
                    {
                        db_context.BHLDDK_delete(item.IDBHLDDK);
                    }
                    var Check_Detail = db_context.BHLDDKs.Where(x => x.DBDKID == delte.IDDBDK).Count();
                    if(Check_Detail == 0)
                    {
                        db_context.DinhBienDK_delete(delte.IDDBDK);
                    }    
                  
                }
                TempData["msgError"] = "<script>alert('Xóa thành công');</script>";
            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Có lỗi khi thêm mới: " + e.Message + "');</script>";
            }

            return RedirectToAction("Index", "Demarcation", new { begind = NgayXuat, endd = NgayXuat, IDPhongBan = PhongBanID });
        }

        public ActionResult Up_Timeout()
        {
            return PartialView();
        }


        public ActionResult ExportExcel()
        {
            List<PhongBan> pb1 = db_context.PhongBans.ToList();
            ViewBag.PBList = new SelectList(pb1, "IDPhongBan", "TenPhongBan");
            return PartialView();
        }

        public ActionResult ExportExcelNew(int? IDPhongBan)
        {
            try
            {

                string fileNamemau = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\ThoiHanDK.xlsx";
                string fileNamemaunew = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\ThoiHanDK_Temp.xlsx";
                XLWorkbook Workbook = new XLWorkbook(fileNamemau);
                IXLWorksheet Worksheet = Workbook.Worksheet("DK");

                if(IDPhongBan == null || IDPhongBan == 0)
                {
                    TempData["msg"] = "<script>alert('Vui lòng chọn phòng ban');window.location.href = '/Everyday/'</script>";
                    return View(TempData);
                }

                var danhSachNhanVienIds = db_context.NhanViens.Where(x => x.IDPhongBan == IDPhongBan).OrderBy(x=> x.MaNV).Select(x => x.ID).ToList();

                var res = (from a in db_context.DinhBienDKs
                           join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                           join ns in db_context.NhanViens on a.NhanSuID equals ns.ID
                           join vt in db_context.ViTriTheoDinhBiens on a.VTLVID equals vt.IDVT into ulist4
                           from vt in ulist4.DefaultIfEmpty()
                           join to in db_context.ToTheoDinhBiens on a.ToID equals to.IDT into ulist2
                           from to in ulist2.DefaultIfEmpty()
                           join tt in db_context.TinhTrangNBHLDs on a.TinhTrangID equals tt.IDNBHLD
                           where danhSachNhanVienIds.Contains(ns.ID)
                               select new Demarcation_WarehouseValidation()
                               {
                                   IDDSTK = a.IDDBDK,
                                   NhanSuID = (int)a.NhanSuID,
                                   MaNV = ns.MaNV,
                                   HoTen = ns.HoTen,
                                   PhongBanID = (int)a.PhongBanID,
                                   TenPhongBan = pb.TenPhongBan,
                                   VTLVID = (int?)a.VTLVID ?? default,
                                   TenVTLV = vt.TenViTri ?? default,
                                   NgayXuat = a.NgayTN ?? (a.NgayXuat?? DateTime.MinValue),
                                   TinhTrangID = (int?)a.TinhTrangID??1,
                                   TinhTrangNĐ = (int?)a.TinhTrangID??1,
                                   TenTT = tt.TenTT,
                                   ToID = (int?)a.ToID ?? default,
                                   TenTo = to.TenTo ?? default,
                                   
                                   
                               }).ToList();

                List<PeriodicalperiodValidation> data = new List<PeriodicalperiodValidation> ();

                foreach (var lsNhan in res)
                {
                    List<PeriodicalperiodValidation> danhSachNhanCT = (from a in db_context.BHLDTKs.Where(x => x.DBTKID == lsNhan.IDDSTK)
                               join db in db_context.DinhBienTKs on a.DBTKID equals db.IDDSTK
                               join s in db_context.Sizes on a.Size equals s.IDSize into ulist1
                               from s in ulist1.DefaultIfEmpty()
                               join dk in db_context.TrangBiDKs on a.BHLDID equals dk.IDTBDK
                               select new PeriodicalperiodValidation()
                               {
                                   IDTHDK = (int?)a.DBTKID??1,
                                   NhanSuID = (int)lsNhan.NhanSuID,
                                   MaNV = lsNhan.MaNV,
                                   HoTen = lsNhan.HoTen,
                                   NgayVaoLam = lsNhan.NgayXuat,
                                   PhongBanID = (int)lsNhan.PhongBanID,
                                   TenPhongBan = lsNhan.TenPhongBan,
                                   VTLVID = (int)lsNhan.VTLVID,
                                   TenVTLV = lsNhan.TenVTLV ?? default,
                                   ToID = (int?)lsNhan.ToID ?? default,
                                   TenTo = lsNhan.TenTT ?? "",
                                   PhanXuongID = 1,
                                   TenPhanXuong = s.TenSize,
                                   PheDuyetID = a.Soluong??0,
                                   DBDKID = 1,
                                   TenVTBHLD = dk.TenTrangBi,
  
                               }).ToList();
                    data.AddRange(danhSachNhanCT);

                }
                if (data.Count > 0)
                {
                    int row = 6;
                    Worksheet.Cell(4, 10).Value = "Ngày Nhận";

                    Worksheet.Cell(4, 11).Value = "Tình Trạng";

                    Worksheet.Cell(4, 12).Value = "";

                    Worksheet.Cell(4, 13).Value = "";
                    Worksheet.Cell(4, 14).Value = "";


                    foreach (var item in data)
                    {
                        row++;
                        Worksheet.Cell(row, 1).Value = item.MaNV;
                        Worksheet.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        Worksheet.Cell(row, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, 1).Style.Alignment.WrapText = true;


                        Worksheet.Cell(row, 2).Value = item.HoTen;
                        Worksheet.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        Worksheet.Cell(row, 2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, 2).Style.Alignment.WrapText = true;

                        Worksheet.Cell(row, 3).Value = item.TenPhongBan;
                        Worksheet.Cell(row, 3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        Worksheet.Cell(row, 3).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, 3).Style.Alignment.WrapText = true;

                        Worksheet.Cell(row, 4).Value = "";
                        Worksheet.Cell(row, 4).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        Worksheet.Cell(row, 4).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, 4).Style.Alignment.WrapText = true;

                        Worksheet.Cell(row, 5).Value = "";
                        Worksheet.Cell(row, 5).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        Worksheet.Cell(row, 5).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, 5).Style.Alignment.WrapText = true;

                        Worksheet.Cell(row, 6).Value = item.TenVTLV;
                        Worksheet.Cell(row, 6).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        Worksheet.Cell(row, 6).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, 6).Style.Alignment.WrapText = true;

                        Worksheet.Cell(row, 7).Value = item.TenVTBHLD;
                        Worksheet.Cell(row, 7).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        Worksheet.Cell(row, 7).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, 7).Style.Alignment.WrapText = true;

                        Worksheet.Cell(row, 8).Value = item.PheDuyetID;
                        Worksheet.Cell(row, 8).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        Worksheet.Cell(row, 8).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, 8).Style.Alignment.WrapText = true;

                        Worksheet.Cell(row, 9).Value = item.TenPhanXuong;
                        Worksheet.Cell(row, 9).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        Worksheet.Cell(row, 9).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, 9).Style.Alignment.WrapText = true;

                        Worksheet.Cell(row, 10).Value = item.NgayVaoLam;
                        Worksheet.Cell(row, 10).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        Worksheet.Cell(row, 10).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, 10).Style.Alignment.WrapText = true;
                        Worksheet.Cell(row, 10).Style.DateFormat.Format = "dd/MM/yyyy";

                        Worksheet.Cell(row, 11).Value = item.TenTo;
                        Worksheet.Cell(row, 11).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        Worksheet.Cell(row, 11).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, 11).Style.Alignment.WrapText = true;

                    }
                    Worksheet.Range("A7:N" + (row)).Style.Font.SetFontName("Times New Roman");
                    Worksheet.Range("A7:N" + (row)).Style.Font.SetFontSize(13);
                    Worksheet.Range("A7:N" + (row)).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    Worksheet.Range("A7:N" + (row)).Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                    Worksheet.Cell("A3").Value = "Ngày xuất file: " + DateTime.Now.Date.ToString("dd/MM/yyyy");
                    Workbook.SaveAs(fileNamemaunew);
                    var IDPB = db_context.PhongBans.Where(x => x.IDPhongBan == IDPhongBan).FirstOrDefault();
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                    //string fileName = IDPB.TenPhongBan + ".xlsx";
                    string fileName = "BP/NM" + ".xlsx";
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);

                }
                else
                {

                    Worksheet.Cell("A1").Value = "Ngày xuất file: " + DateTime.Now.Date.ToString("dd/MM/yyyy");
                    Workbook.SaveAs(fileNamemaunew);
                    var IDPB = db_context.PhongBans.Where(x => x.IDPhongBan == IDPhongBan).FirstOrDefault();
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                    string fileName = "BP/NM" + ".xlsx";
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
                }
            }
            catch (Exception ex)
            {
                TempData["msg"] = "<script>alert('" + ex + "');window.location.href = '/Everyday/'</script>";
                return View(TempData);
            }
        }


        [HttpPost]
        public ActionResult Up_Timeout(PeriodicalperiodValidation _DO, DateTime? Begind, DateTime? Endd, int? LoạiCN)
        {
            try
            {
                var Dk = db_context.DinhBienTKs.Where(x => x.NgayXuat >= Begind && x.NgayXuat <= Endd && x.TinhTrangID == 1).ToList();
                foreach (var item in Dk)
                {
                    var th = db_context.ThoiHanBHLDDKs.Where(x => x.NhanSuID == item.NhanSuID).FirstOrDefault();
                    var Dk_ct = db_context.BHLDTKs.Where(x => x.DBTKID == item.IDDSTK && x.GhiChu == null || x.DBTKID == item.IDDSTK && x.GhiChu == "").ToList();
                    if (Dk_ct.Count() > 0)
                    {
                        foreach (var item1 in Dk_ct)
                        {
                            if (th != null)
                            {
                                var Th_ct = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == th.IDTHDK && x.BHLDID == item1.BHLDID).FirstOrDefault();
                                if (Th_ct != null)
                                {
                                    DateTime THN = (DateTime)item.NgayXuat;

                                    DateTime THNTT = THN.AddMonths((int)Th_ct.ThoiHan);

                                    db_context.ThoiHanBHLDDKCT_updateTHNTT(Th_ct.IDTHDDKCT, THN, THNTT);
                                }

                            }

                        }
                    }

                }

                TempData["msgError"] = "<script>alert('Cập nhật thành công');</script>";
            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Có lỗi khi thêm mới: " + e.Message + "');</script>";
            }

            return RedirectToAction("History", "Demarcation");
        }

        public ActionResult Up_Timeout_T()
        {
            return PartialView();
        }
        [HttpPost]
        public ActionResult Up_Timeout_T(PeriodicalperiodValidation _DO, DateTime? Begind, DateTime? Endd, int? ID_CapNhat)
        {
            try
            {

                if(ID_CapNhat == 1)
                {
                    var DK_T = db_context.DinhBien_T.Where(x => x.NgayXuat >= Begind && x.NgayXuat <= Endd && x.TinhTrangID == 1).ToList();
                    foreach (var item in DK_T)
                    {
                        var th = db_context.ThoiHanBHLĐ_T.Where(x => x.PhongBanID == item.PhongBanID && x.PhanXuongID == item.PhanXuongID && x.ToID == item.ToID).FirstOrDefault();
                        var Dk_ct = db_context.BHLD_T.Where(x => x.DB_T_ID == item.IDDB_T).ToList();
                        if (Dk_ct.Count() > 0)
                        {
                            foreach (var item1 in Dk_ct)
                            {
                                if (th != null)
                                {
                                    var Th_ct = db_context.ThoiHanBHLĐ_T_CT.Where(x => x.THTID == th.IDTHT && x.BHLDID == item1.BHLDID).FirstOrDefault();
                                    if (Th_ct != null)
                                    {
                                        DateTime THN = (DateTime)item.NgayXuat;

                                        DateTime THNTT = THN.AddMonths((int)Th_ct.ThoiHan);

                                        db_context.ThoiHanBHLĐ_T_CT_updateTHNTT(Th_ct.IDTHT_CT, THN, THNTT);
                                    }

                                }

                            }
                        }

                    }
                }
                else
                {
                    var DK_T = db_context.DinhBien_T.Where(x => x.NgayXuat >= Begind && x.NgayXuat <= Endd && x.TinhTrangID == 0).ToList();
                    foreach (var item in DK_T)
                    {
                        DateTime Now = (DateTime)item.NgayXuat;
                        DateTime startDay = new DateTime(Now.Year, Now.Month, 1);
                        DateTime endDay = startDay.AddMonths(1).AddDays(-1);
                        var th = db_context.ThoiHanBHLĐ_T.Where(x => x.PhongBanID == item.PhongBanID && x.PhanXuongID == item.PhanXuongID && x.ToID == item.ToID).FirstOrDefault();
                        var Dk_ct = db_context.BHLD_T.Where(x => x.DB_T_ID == item.IDDB_T).ToList();
                        if (Dk_ct.Count() > 0)
                        {
                            foreach (var item1 in Dk_ct)
                            {
                                if (th != null)
                                { 
                                    var Th_ct = db_context.ThoiHanBHLĐ_T_CT.Where(x => x.THTID == th.IDTHT && x.BHLDID == item1.BHLDID).FirstOrDefault();
                                    if (Th_ct != null && endDay < Th_ct.ThoiHanNTT)
                                    {
                                        DateTime THNTT = (DateTime)Th_ct.ThoiHanNT;
                                        DateTime THN = THNTT.AddMonths(-(int)Th_ct.ThoiHan);
                                        db_context.ThoiHanBHLĐ_T_CT_updateTHNTT(Th_ct.IDTHT_CT, THN, THNTT);
                                    }

                                }

                            }
                        }

                    }
                }    


                TempData["msgError"] = "<script>alert('Cập nhật thành công');</script>";
            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Có lỗi khi thêm mới: " + e.Message + "');</script>";
            }

            return RedirectToAction("History_T", "Demarcation");
        }



        public ActionResult ExportToExcel_DataBase(int? IDPhongBan, DateTime? begind, DateTime? endd, int? IDLCP, int? IDTo, int? IDViTri)
        {
            try
            {

                string fileNamemau = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\ThoiHanDK.xlsx";
                string fileNamemaunew = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\ThoiHanDK_Temp.xlsx";
                XLWorkbook Workbook = new XLWorkbook(fileNamemau);
                IXLWorksheet Worksheet = Workbook.Worksheet("DK");
                var Data = db_context.DinhBienDKs.Where(x => x.PhongBanID == IDPhongBan && x.NgayXuat >= begind && x.NgayXuat <= endd).ToList();
                int row = 6, stt = 0, icol = 1;
                string CheckMNV = "";
                if (Data.Count > 0)
                {
                    foreach (var item in Data)
                    {
                        var Detai = db_context.BHLDDKs.Where(x => x.DBDKID == item.IDDBDK).ToList();
                        foreach (var item1 in Detai)
                        {
                            var ID_NV = db_context.NhanViens.Where(x => x.ID == item.NhanSuID).FirstOrDefault();
                            row++; stt++; icol = 1;
                            Worksheet.Cell(row, icol).Value = ID_NV.MaNV;
                            Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                            Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                            //Worksheet.Range("C7", "D7").Merge();

                            icol++;
                            Worksheet.Cell(row, icol).Value = ID_NV.HoTen;
                            Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                            Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                            Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                            //Worksheet.Range(row, icol, (row + ChiTiet.Count), icol).Merge();

                            var ID_PB = db_context.PhongBans.Where(x=>x.IDPhongBan == item.PhongBanID).FirstOrDefault();
                            icol++;
                            Worksheet.Cell(row, icol).Value = ID_PB.TenPhongBan;
                            Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                            Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                            Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                            //Worksheet.Range(row, icol, (row + ChiTiet.Count), icol).Merge();

                            var ID_T = db_context.ToTheoDinhBiens.Where(x => x.IDT == item.ToID).FirstOrDefault();
                            icol++;
                            Worksheet.Cell(row, icol).Value = ID_T.TenTo;
                            Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                            Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                            Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                            //Worksheet.Range(row, icol, (row + ChiTiet.Count), icol).Merge();

                            var ID_VT = db_context.ViTriTheoDinhBiens.Where(x => x.IDVT == item.VTLVID).FirstOrDefault();
                            icol++;
                            Worksheet.Cell(row, icol).Value = ID_VT.TenViTri;
                            Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                            Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                            Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                            //Worksheet.Range(row, icol, (row + ChiTiet.Count), icol).Merge();

                            var ID_TB = db_context.TrangBiDKs.Where(x=>x.IDTBDK == item1.BHLDID).FirstOrDefault();
                            icol++;
                            Worksheet.Cell(row, icol).Value = ID_TB.TenTrangBi;
                            Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                            Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                            Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;

                            icol++;
                            Worksheet.Cell(row, icol).Value = item1.Soluong;
                            Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                            Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;

                            var ID_S = db_context.Sizes.Where(x => x.IDSize == item1.Size).FirstOrDefault();
                            if( ID_S != null )
                            {
                                icol++;
                                Worksheet.Cell(row, icol).Value = ID_S.TenSize;
                                Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                            }  
                            else
                            {
                                icol++;
                                Worksheet.Cell(row, icol).Value = "Không Size";
                                Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                            }
                            icol++;
                            Worksheet.Cell(row, icol).Value = item1.GhiChu;
                            Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                            Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;

                        }
                    }
                    //row = row - 2;
                    Worksheet.Range("A7:N" + (row)).Style.Font.SetFontName("Times New Roman");
                    Worksheet.Range("A7:N" + (row)).Style.Font.SetFontSize(13);
                    Worksheet.Range("A7:N" + (row)).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    Worksheet.Range("A7:N" + (row)).Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                    Worksheet.Cell("A3").Value = "Ngày xuất file: " + DateTime.Now.Date.ToString("dd/MM/yyyy");
                    Workbook.SaveAs(fileNamemaunew);
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                    string fileName = "Danh sách Thời hạn Định kỳ - " + DateTime.Now.Date.ToString("dd/MM/yyyy") + ".xlsx";
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
                }
                else
                {

                    Worksheet.Cell("A1").Value = "Ngày xuất file: " + DateTime.Now.Date.ToString("dd/MM/yyyy");
                    Workbook.SaveAs(fileNamemaunew);
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                    string fileName = "Danh sách Thời hạn Định kỳ - " + DateTime.Now.Date.ToString("dd/MM/yyyy") + ".xlsx";
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
                }
            }
            catch (Exception ex)
            {
                TempData["msg"] = "<script>alert('" + ex + "');window.location.href = '/Everyday/'</script>";
                return View(TempData);
            }
        }
    }
}