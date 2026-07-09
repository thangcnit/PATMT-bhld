using ClosedXML.Excel;
using DocumentFormat.OpenXml.Office2010.Excel;
using ExcelDataReader;
using PagedList;
using QLNT.Models;
using QLNT.Models.Protection;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QLNT.Controllers
{
    public class ProtectionmarginController : Controller
    {
        QLNhaThauEntities db_context = new QLNhaThauEntities();
        // GET: Protectionmargin
        public ActionResult Index(int? page, int? IDViTri, int? IDPhongBan, int? IDTBDK)
        {

            var vt1 = (from nv in db_context.ViTriTheoDinhBiens
                       select new WorkingpositionValidation
                       {
                           IDVT = (int)nv.IDVT,
                           TenViTri = nv.IDVT + " : " + nv.TenViTri
                       }).ToList();
            if (IDViTri == null) IDViTri = 0;
            ViewBag.VTList = new SelectList(vt1, "IDVT", "TenViTri", IDViTri);


            List<PhongBan> pb1 = db_context.PhongBans.ToList();
            if (IDPhongBan == null) IDPhongBan = 0;
            ViewBag.PBList = new SelectList(pb1, "IDPhongBan", "TenPhongBan", IDPhongBan);


            List<TrangBiDK> tb1 = db_context.TrangBiDKs.ToList();
            if (IDTBDK == null) IDTBDK = 0;
            ViewBag.TBList = new SelectList(tb1, "IDTBDK", "TenTrangBi", IDTBDK);

            var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).SingleOrDefault();
            var pbt = db_context.PhongBans.Where(x => x.IDPhongBan == nd.NhanVien.IDPhongBan).SingleOrDefault();


            if (IDTBDK == 0)
            {
                var res = (from a in db_context.DinhBienBHLDDKs
                           join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                           join vt in db_context.ViTriTheoDinhBiens on a.ViTriLamViec equals vt.IDVT into ulist1
                           from vt in ulist1.DefaultIfEmpty()
                           join to in db_context.ToTheoDinhBiens on a.ToLV equals to.IDT into ulist2
                           from to in ulist2.DefaultIfEmpty()
                           join px in db_context.PhanXuongTheoDinhBiens on a.PhanXuong equals px.IDPX into ulist3
                           from px in ulist3.DefaultIfEmpty()
                           select new ProtectionmarginValidation()
                           {
                               IDDBDK = a.IDDBDK,
                               PhongBanID = (int)a.PhongBanID,
                               TenPhongBan = pb.TenPhongBan,
                               ToLV = (int?)a.ToLV ?? default,
                               TenTo = to.TenTo ?? default,
                               PhanXuong = (int?)a.PhanXuong ?? default,
                               TenPhanXuong = px.TenPhanXuong ?? default,
                               ViTriLamViec = (int?)a.ViTriLamViec ?? default,
                               TenVT = vt.TenViTri ?? default,
                               LoaiDBID = (int)a.LoaiDBID,
                               PheDuyet_ID = (int?)a.PheDuyet_ID ?? default
                           }).OrderBy(x => x.ViTriLamViec).Distinct().ToList();
                if (nd.IDQuyen != 1 && nd.IDQuyen != 8)
                {

                    if (nd.BDAID == IDPhongBan)
                    {
                        if (IDViTri == 0 && IDTBDK == 0)
                        {
                            res = res.Where(x => x.PhongBanID == nd.BDAID).ToList();
                        }
                        if (IDTBDK == 0 && IDViTri != 0)
                        {
                            res = res.Where(x => x.PhongBanID == nd.BDAID && x.ViTriLamViec == IDViTri).ToList();
                        }
                        if (IDTBDK != 0 && IDViTri == 0)
                        {
                            res = res.Where(x => x.PhongBanID == nd.BDAID && x.IDTB == IDTBDK).ToList();
                        }
                        if (IDTBDK != 0 && IDViTri != 0)
                        {
                            res = res.Where(x => x.PhongBanID == nd.BDAID && x.IDTB == IDTBDK && x.ViTriLamViec == IDViTri).ToList();
                        }
                    }
                    else
                    {
                        res = res.Where(x => x.PhongBanID == pbt.IDPhongBan).ToList();
                        if (IDViTri == 0 && IDTBDK == 0)
                        {
                            res = res.Where(x => x.PhongBanID == pbt.IDPhongBan).ToList();
                        }
                        if (IDTBDK == 0 && IDViTri != 0)
                        {
                            res = res.Where(x => x.PhongBanID == pbt.IDPhongBan && x.ViTriLamViec == IDViTri).ToList();
                        }
                        if (IDTBDK != 0 && IDViTri == 0)
                        {
                            res = res.Where(x => x.PhongBanID == pbt.IDPhongBan && x.IDTB == IDTBDK).ToList();
                        }
                        if (IDTBDK != 0 && IDViTri != 0)
                        {
                            res = res.Where(x => x.PhongBanID == pbt.IDPhongBan && x.IDTB == IDTBDK && x.ViTriLamViec == IDViTri).ToList();
                        }
                    }

                }
                else
                {
                    if (IDViTri == 0 && IDTBDK == 0)
                    {
                        res = res.Where(x => x.PhongBanID == IDPhongBan).ToList();
                    }
                    if (IDTBDK == 0 && IDViTri != 0)
                    {
                        res = res.Where(x => x.PhongBanID == IDPhongBan && x.ViTriLamViec == IDViTri).ToList();
                    }
                    if (IDTBDK != 0 && IDViTri == 0)
                    {
                        res = res.Where(x => x.PhongBanID == IDPhongBan && x.IDTB == IDTBDK).ToList();
                    }
                    if (IDTBDK != 0 && IDViTri != 0)
                    {
                        res = res.Where(x => x.PhongBanID == IDPhongBan && x.IDTB == IDTBDK && x.ViTriLamViec == IDViTri).ToList();
                    }



                }

                if (page == null) page = 1;
                int pageSize = 40;
                int pageNumber = ((int)(page ?? 1));
                return View(res.ToList().ToPagedList(pageNumber, pageSize));
            }
            else
            {
                var res = (from a in db_context.DinhBienBHLDDKs
                           join ct in db_context.DinhBienBHLDDKCTs on a.IDDBDK equals ct.DBDKID
                           join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                           join vt in db_context.ViTriTheoDinhBiens on a.ViTriLamViec equals vt.IDVT into ulist1
                           from vt in ulist1.DefaultIfEmpty()
                           join to in db_context.ToTheoDinhBiens on a.ToLV equals to.IDT into ulist2
                           from to in ulist2.DefaultIfEmpty()
                           join px in db_context.PhanXuongTheoDinhBiens on a.PhanXuong equals px.IDPX into ulist3
                           from px in ulist3.DefaultIfEmpty()
                           select new ProtectionmarginValidation()
                           {
                               IDDBDK = a.IDDBDK,
                               PhongBanID = (int)a.PhongBanID,
                               TenPhongBan = pb.TenPhongBan,
                               ToLV = (int?)a.ToLV ?? default,
                               TenTo = to.TenTo ?? default,
                               PhanXuong = (int?)a.PhanXuong ?? default,
                               TenPhanXuong = px.TenPhanXuong ?? default,
                               ViTriLamViec = (int?)a.ViTriLamViec ?? default,
                               TenVT = vt.TenViTri ?? default,
                               LoaiDBID = (int)a.LoaiDBID,
                               PheDuyet_ID = (int?)a.PheDuyet_ID ?? default,
                               IDTB = (int?)ct.BHLDID ?? default
                           }).OrderBy(x => x.ViTriLamViec).Distinct().ToList();
                if (nd.IDQuyen != 1 && nd.IDQuyen != 8)
                {

                    if (nd.BDAID == IDPhongBan)
                    {
                        if (IDViTri == 0 && IDTBDK == 0)
                        {
                            res = res.Where(x => x.PhongBanID == nd.BDAID).ToList();
                        }
                        if (IDTBDK == 0 && IDViTri != 0)
                        {
                            res = res.Where(x => x.PhongBanID == nd.BDAID && x.ViTriLamViec == IDViTri).ToList();
                        }
                        if (IDTBDK != 0 && IDViTri == 0)
                        {
                            res = res.Where(x => x.PhongBanID == nd.BDAID && x.IDTB == IDTBDK).ToList();
                        }
                        if (IDTBDK != 0 && IDViTri != 0)
                        {
                            res = res.Where(x => x.PhongBanID == nd.BDAID && x.IDTB == IDTBDK && x.ViTriLamViec == IDViTri).ToList();
                        }
                    }
                    else
                    {
                        res = res.Where(x => x.PhongBanID == pbt.IDPhongBan).ToList();
                        if (IDViTri == 0 && IDTBDK == 0)
                        {
                            res = res.Where(x => x.PhongBanID == pbt.IDPhongBan).ToList();
                        }
                        if (IDTBDK == 0 && IDViTri != 0)
                        {
                            res = res.Where(x => x.PhongBanID == pbt.IDPhongBan && x.ViTriLamViec == IDViTri).ToList();
                        }
                        if (IDTBDK != 0 && IDViTri == 0)
                        {
                            res = res.Where(x => x.PhongBanID == pbt.IDPhongBan && x.IDTB == IDTBDK).ToList();
                        }
                        if (IDTBDK != 0 && IDViTri != 0)
                        {
                            res = res.Where(x => x.PhongBanID == pbt.IDPhongBan && x.IDTB == IDTBDK && x.ViTriLamViec == IDViTri).ToList();
                        }
                    }

                }
                else
                {
                    if (IDViTri == 0 && IDTBDK == 0)
                    {
                        res = res.Where(x => x.PhongBanID == IDPhongBan).ToList();
                    }
                    if (IDTBDK == 0 && IDViTri != 0)
                    {
                        res = res.Where(x => x.PhongBanID == IDPhongBan && x.ViTriLamViec == IDViTri).ToList();
                    }
                    if (IDTBDK != 0 && IDViTri == 0)
                    {
                        res = res.Where(x => x.PhongBanID == IDPhongBan && x.IDTB == IDTBDK).ToList();
                    }
                    if (IDTBDK != 0 && IDViTri != 0)
                    {
                        res = res.Where(x => x.PhongBanID == IDPhongBan && x.IDTB == IDTBDK && x.ViTriLamViec == IDViTri).ToList();
                    }



                }

                if (page == null) page = 1;
                int pageSize = 40;
                int pageNumber = ((int)(page ?? 1));
                return View(res.ToList().ToPagedList(pageNumber, pageSize));
            }


        }
        public ActionResult Create()
        {
            List<PhongBan> pb = db_context.PhongBans.ToList();
            ViewBag.PBList = new SelectList(pb, "IDPhongBan", "TenPhongBan");

            return PartialView();
        }
        [HttpPost]
        public ActionResult Create(ProtectionmarginValidation _DO)
        {
            try
            {

                //db_context.DinhBienBHLDDK_insert(_DO.PhongBanID, _DO.ToLV,_DO.PhanXuong,_DO.ViTriLamViec);

                TempData["msgSuccess"] = "<script>alert('Thêm mới thành công');</script>";
            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Xóa dữ liệu thất bại: Vui lòng xóa chi tiết trang bị BHLĐ');</script>";
            }


            return RedirectToAction("Index", "Protectionmargin");
        }
        public ActionResult Delete(int id, int? idpb)
        {
            //var check_id = db_context.ThoiHanBHLDDKs.Where(x =>x.DBDKID == id).FirstOrDefault();
            //if(check_id != null)
            //{
            //    TempData["msgError"] = "<script>alert('Dữ liệu đã tồn tại');</script>";

            //    return RedirectToAction("Index", "Protectionmargin", new { IDPhongBan = idpb });
            //}    

            var ct = db_context.DinhBienBHLDDKCTs.Where(x => x.DBDKID == id).ToList();
            try
            {
                foreach (var delete in ct)
                {
                    db_context.DinhBienBHLDDKCT_deleteAll(id);
                }
                db_context.DinhBienBHLDDK_delete(id);
            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Xóa dữ liệu thất bại');</script>";
            }
            return RedirectToAction("Index", "Protectionmargin", new { IDPhongBan = idpb });
        }
        public ActionResult Edit(int id)
        {
            var res = (from a in db_context.DinhBienBHLDDKs.Where(x => x.IDDBDK == id)
                       select new ProtectionmarginValidation()
                       {
                           IDDBDK = a.IDDBDK,
                           PhongBanID = (int)a.PhongBanID,
                           ToLV = (int?)a.ToLV ?? default,
                           PhanXuong = (int?)a.PhanXuong ?? default,
                           ViTriLamViec = (int?)a.ViTriLamViec ?? default,
                           LoaiDBID = (int)a.LoaiDBID
                       }).ToList();
            ProtectionmarginValidation DO = new ProtectionmarginValidation();

            if (res.Count > 0)
            {
                foreach (var a in res)
                {
                    DO.IDDBDK = a.IDDBDK;
                    DO.PhongBanID = a.PhongBanID;
                    DO.ToLV = (int?)a.ToLV ?? default;
                    DO.PhanXuong = (int?)a.PhanXuong ?? default;
                    DO.ViTriLamViec = (int?)a.ViTriLamViec ?? default;
                }

                List<PhongBan> pb = db_context.PhongBans.ToList();
                ViewBag.IDPhongBan = new SelectList(pb, "IDPhongBan", "TenPhongBan", DO.PhongBanID);

                List<ViTriTheoDinhBien> vt = db_context.ViTriTheoDinhBiens.ToList();
                ViewBag.IDVT = new SelectList(vt, "IDVT", "TenViTri", DO.ViTriLamViec);

                List<ToTheoDinhBien> to = db_context.ToTheoDinhBiens.ToList();
                ViewBag.IDT = new SelectList(to, "IDT", "TenTo", DO.ToLV);

                List<PhanXuongTheoDinhBien> px = db_context.PhanXuongTheoDinhBiens.ToList();
                ViewBag.IDPX = new SelectList(px, "IDPX", "TenPhanXuong", DO.PhanXuong);

            }
            else
            {
                return HttpNotFound();
            }
            return PartialView(DO);
        }
        [HttpPost]
        public ActionResult Edit(ProtectionmarginValidation _DO)
        {
            try
            {

                db_context.DinhBienBHLDDK_update(_DO.IDDBDK, _DO.IDPhongBan, _DO.IDT, _DO.IDPX, _DO.IDVT);

                TempData["msgSuccess"] = "<script>alert('Cập nhập thành công');</script>";
            }
            catch (Exception e)
            {
                TempData["msgSuccess"] = "<script>alert('Cập nhập thất bại " + e.Message + " ');</script>";
            }

            return RedirectToAction("Index", "Protectionmargin");
        }

        public void DownExcelFile(object sender, EventArgs e)
        {

            string filePath = Server.MapPath("~/Form files/BM_DinhBienViTri_BP.xlsx");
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
        public ActionResult ImportExcel()
        {
            return PartialView();
        }
        [HttpPost]
        public ActionResult ImportExcel(ProtectionmarginValidation _DO)
        {
            string filePath = string.Empty;
            var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).SingleOrDefault();
            var pbt = db_context.PhongBans.Where(x => x.IDPhongBan == nd.NhanVien.IDPhongBan).SingleOrDefault();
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
                        reader = (IExcelDataReader)ExcelReaderFactory.CreateBinaryReader(stream);
                    }
                    else if (file.FileName.EndsWith(".xlsx"))
                    {
                        reader = (IExcelDataReader)ExcelReaderFactory.CreateOpenXmlReader(stream);
                    }
                    else
                    {
                        TempData["msg"] = "<script>alert('Vui lòng chọn đúng định dạng file Excel');</script>";
                        return View();
                    }
                    DataSet result = reader.AsDataSet();
                    DataTable dt = result.Tables[0];
                    reader.Close();

                    string ĐVT = "";
                    string S_SL = "";
                    string T_TH = "";
                    string GhiChu = "";
                    int ID = 0;
                    int ID_ = 0;
                    string LoaiBH = "";
                    int Check_ = 0;
                    try
                    {
                        for (int i = 5; i < dt.Rows.Count; i++)
                        {

                            if (dt.Rows[i][0].ToString() != "")
                            {
                                string PhongBan = dt.Rows[i][0].ToString().Trim();
                                var CheckPB = db_context.PhongBans.Where(x => x.TenPhongBan == PhongBan).FirstOrDefault();
                                if (CheckPB == null)
                                {
                                    if (ID != 0)
                                    {
                                        db_context.DinhBienBHLDDKCT_deleteAll(ID);
                                        db_context.DinhBienBHLDDK_delete(ID);
                                    }
                                    TempData["msgSuccess"] = "<script>alert('Vui kiểm tra BP/NM:" + PhongBan + ". Tại dòng : " + (i + 1) + " ');</script>";

                                    return RedirectToAction("Index", "Protectionmargin");
                                }
                                if (nd.IDQuyen != 1 && nd.IDQuyen != 8)
                                {
                                    if (CheckPB.IDPhongBan != nd.BDAID && CheckPB.IDPhongBan != pbt.IDPhongBan)
                                    {
                                        TempData["msgSuccess"] = "<script>alert('Vui kiểm tra BP/NM:" + PhongBan + ". Tại dòng : " + (i + 1) + " ');</script>";

                                        return RedirectToAction("Index", "Protectionmargin");
                                    }
                                }
                                string PhanXuong = dt.Rows[i][1].ToString().Trim();
                                var CheckPX = db_context.PhanXuongTheoDinhBiens.Where(x => x.TenPhanXuong == PhanXuong).FirstOrDefault();
                                if (CheckPX == null)
                                {
                                    if (ID != 0)
                                    {
                                        db_context.DinhBienBHLDDKCT_deleteAll(ID);
                                        db_context.DinhBienBHLDDK_delete(ID);
                                    }
                                    TempData["msgSuccess"] = "<script>alert('Vui kiểm tra Phân xưởng: " + PhanXuong + ". Tại dòng : " + (i + 1) + " ');</script>";

                                    return RedirectToAction("Index", "Protectionmargin");
                                }
                                string To = dt.Rows[i][2].ToString().Trim();
                                var CheckT = db_context.ToTheoDinhBiens.Where(x => x.TenTo == To).FirstOrDefault();
                                if (CheckT == null)
                                {
                                    if (ID != 0)
                                    {
                                        db_context.DinhBienBHLDDKCT_deleteAll(ID);
                                        db_context.DinhBienBHLDDK_delete(ID);
                                    }
                                    TempData["msgSuccess"] = "<script>alert('Vui kiểm tra tổ: " + To + ". Tại dòng : " + (i + 1) + " ');</script>";

                                    return RedirectToAction("Index", "Protectionmargin");
                                }

                                string ViTri = dt.Rows[i][3].ToString().Trim();
                                var CheckVT = db_context.ViTriTheoDinhBiens.Where(x => x.TenViTri == ViTri).FirstOrDefault();
                                if (CheckVT == null)
                                {
                                    if (ID != 0)
                                    {
                                        db_context.DinhBienBHLDDKCT_deleteAll(ID);
                                        db_context.DinhBienBHLDDK_delete(ID);
                                    }
                                    TempData["msgSuccess"] = "<script>alert('Vui kiểm tra Vị trí:" + ViTri + ". Tại dòng : " + (i + 1) + " ');</script>";

                                    return RedirectToAction("Index", "Protectionmargin");
                                }

                                var Check = db_context.DinhBienBHLDDKs.Where(x => x.PhongBanID == CheckPB.IDPhongBan && x.PhanXuong == CheckPX.IDPX && x.ToLV == CheckT.IDT && x.ViTriLamViec == CheckVT.IDVT).FirstOrDefault();
                                if (Check == null)
                                {

                                    System.Data.Entity.Core.Objects.ObjectParameter returnIDDBDK = new System.Data.Entity.Core.Objects.ObjectParameter("IDDBDK", typeof(int));
                                    db_context.DinhBienBHLDDK_insertDS(CheckPB.IDPhongBan, CheckT.IDT, CheckPX.IDPX, CheckVT.IDVT, 1, returnIDDBDK);
                                    int IDDBDK = Convert.ToInt32(returnIDDBDK.Value);
                                    ID = IDDBDK;

                                    if (nd.IDQuyen == 1 || nd.IDQuyen == 8 || nd.IDQuyen == 16)
                                    {
                                        db_context.DinhBienBHLDDK_PheDuyet(ID, 1);
                                    }

                                    LoaiBH = dt.Rows[i][4].ToString().Trim();
                                    var CheckLBHLĐ = db_context.TrangBiDKs.Where(x => x.TenTrangBi == LoaiBH).FirstOrDefault();

                                    if (CheckLBHLĐ == null)
                                    {
                                        if (ID != 0)
                                        {
                                            db_context.DinhBienBHLDDKCT_deleteAll(ID);
                                            db_context.DinhBienBHLDDK_delete(ID);
                                        }
                                        TempData["msgSuccess"] = "<script>alert('Vui kiểm tra tên trang bị BHLĐ: " + LoaiBH + "  tại dòng  " + (i + 1) + "');</script>";

                                        return RedirectToAction("Index", "Protectionmargin");
                                    }

                                    ĐVT = dt.Rows[i][5].ToString().Trim();
                                    S_SL = dt.Rows[i][6].ToString().Trim();
                                    T_TH = dt.Rows[i][7].ToString().Trim();
                                    GhiChu = dt.Rows[i][8].ToString().Trim();
                                    db_context.DinhBienBHLDDKCT_Insert_BP_NM(CheckLBHLĐ.IDTBDK, IDDBDK, ĐVT, Convert.ToInt32(S_SL), Convert.ToInt32(T_TH), GhiChu);

                                    Check_ = 0;
                                }
                                else
                                {

                                    ID_ = Check.IDDBDK;

                                    if (Check.IDDBDK != null)
                                    {
                                        db_context.DinhBienBHLDDK_PheDuyet(Check.IDDBDK, 0);
                                        db_context.DinhBienBHLDDKCT_deleteAll(Check.IDDBDK);
                                    }

                                    LoaiBH = dt.Rows[i][4].ToString().Trim();
                                    var CheckLBHLĐ = db_context.TrangBiDKs.Where(x => x.TenTrangBi == LoaiBH).FirstOrDefault();

                                    if (CheckLBHLĐ == null)
                                    {
                                        if (ID != 0)
                                        {
                                            db_context.DinhBienBHLDDKCT_deleteAll(ID);
                                            db_context.DinhBienBHLDDK_delete(ID);
                                        }

                                        TempData["msgSuccess"] = "<script>alert('Vui kiểm tra tên trang bị BHLĐ: " + LoaiBH + "  tại dòng  " + (i + 1) + "');</script>";

                                        return RedirectToAction("Index", "Protectionmargin");
                                    }
                                    ĐVT = dt.Rows[i][5].ToString().Trim();
                                    S_SL = dt.Rows[i][6].ToString().Trim();
                                    T_TH = dt.Rows[i][7].ToString().Trim();
                                    GhiChu = dt.Rows[i][8].ToString().Trim();

                                    db_context.DinhBienBHLDDKCT_Insert_BP_NM(CheckLBHLĐ.IDTBDK, Check.IDDBDK, ĐVT, Convert.ToInt32(S_SL), Convert.ToInt32(T_TH), GhiChu);
                                    Check_ = 1;

                                }
                            }
                            else
                            {
                                if (Check_ == 0)
                                {

                                    LoaiBH = dt.Rows[i][4].ToString().Trim();
                                    var CheckLBHLĐ = db_context.TrangBiDKs.Where(x => x.TenTrangBi == LoaiBH).FirstOrDefault();

                                    if (CheckLBHLĐ == null)
                                    {
                                        if (ID != 0)
                                        {
                                            db_context.DinhBienBHLDDKCT_deleteAll(ID);
                                            db_context.DinhBienBHLDDK_delete(ID);
                                        }

                                        TempData["msgSuccess"] = "<script>alert('Vui kiểm tra tên trang bị BHLĐ: " + LoaiBH + "  tại dòng  " + (i + 1) + "');</script>";

                                        return RedirectToAction("Index", "Protectionmargin");
                                    }
                                    ĐVT = dt.Rows[i][5].ToString().Trim();
                                    S_SL = dt.Rows[i][6].ToString().Trim();
                                    T_TH = dt.Rows[i][7].ToString().Trim();
                                    GhiChu = dt.Rows[i][8].ToString().Trim();

                                    db_context.DinhBienBHLDDKCT_Insert_BP_NM(CheckLBHLĐ.IDTBDK, Convert.ToInt32(ID), ĐVT, Convert.ToInt32(S_SL), Convert.ToInt32(T_TH), GhiChu);
                                }
                                else
                                {
                                    LoaiBH = dt.Rows[i][4].ToString().Trim();
                                    var CheckLBHLĐ = db_context.TrangBiDKs.Where(x => x.TenTrangBi == LoaiBH).FirstOrDefault();

                                    if (CheckLBHLĐ == null)
                                    {
                                        if (ID != 0)
                                        {
                                            db_context.DinhBienBHLDDKCT_deleteAll(ID);
                                            db_context.DinhBienBHLDDK_delete(ID);
                                        }

                                        TempData["msgSuccess"] = "<script>alert('Vui kiểm tra tên trang bị BHLĐ: " + LoaiBH + "  tại dòng  " + (i + 1) + "');</script>";

                                        return RedirectToAction("Index", "Protectionmargin");
                                    }
                                    ĐVT = dt.Rows[i][5].ToString().Trim();
                                    S_SL = dt.Rows[i][6].ToString().Trim();
                                    T_TH = dt.Rows[i][7].ToString().Trim();
                                    GhiChu = dt.Rows[i][8].ToString().Trim();

                                    db_context.DinhBienBHLDDKCT_Insert_BP_NM(CheckLBHLĐ.IDTBDK, ID_, ĐVT, Convert.ToInt32(S_SL), Convert.ToInt32(T_TH), GhiChu);
                                }
                            }

                        }
                        TempData["msgSuccess"] = "<script>alert('Import dữ liệu thành công');</script>";

                    }
                    catch (Exception ex)
                    {
                        if (ID != 0)
                        {
                            db_context.DinhBienBHLDDKCT_deleteAll(ID);
                            db_context.DinhBienBHLDDK_delete(ID);
                        }
                        TempData["msgSuccess"] = "<script>alert('Vui kiểm tra lại: " + ex + " ');</script>";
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

            return RedirectToAction("Index", "Protectionmargin");
        }
        private List<ProtectionmarginValidation> GetPeriodicalperiod(int? IDPhongBan)
        {
            List<PhongBan> pb1 = db_context.PhongBans.ToList();
            if (IDPhongBan == null) IDPhongBan = 0;
            ViewBag.PBList = new SelectList(pb1, "IDPhongBan", "TenPhongBan", IDPhongBan);

            var res = (from a in db_context.DinhBienBHLDDKs.Where(x => x.PhongBanID == IDPhongBan || IDPhongBan == -1)
                       join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                       join vt in db_context.ViTriTheoDinhBiens on a.ViTriLamViec equals vt.IDVT into ulist1
                       from vt in ulist1.DefaultIfEmpty()
                       join to in db_context.ToTheoDinhBiens on a.ToLV equals to.IDT into ulist2
                       from to in ulist2.DefaultIfEmpty()
                       join px in db_context.PhanXuongTheoDinhBiens on a.PhanXuong equals px.IDPX into ulist3
                       from px in ulist3.DefaultIfEmpty()
                       select new ProtectionmarginValidation()
                       {
                           IDDBDK = a.IDDBDK,
                           PhongBanID = (int)a.PhongBanID,
                           TenPhongBan = pb.TenPhongBan,
                           ToLV = (int?)a.ToLV ?? default,
                           TenTo = to.TenTo ?? default,
                           PhanXuong = (int?)a.PhanXuong ?? default,
                           TenPhanXuong = px.TenPhanXuong ?? default,
                           ViTriLamViec = (int?)a.ViTriLamViec ?? default,
                           TenVT = vt.TenViTri ?? default,
                           LoaiDBID = (int)a.LoaiDBID
                       }).ToList();
            return res.OrderBy(x => x.ViTriLamViec).ToList();
        }
        private List<ProtectionmargindetailValidation> GetDetai(int id)
        {

            var res = (from a in db_context.DinhBienBHLDDKCTs.Where(x => x.DBDKID == id)
                       join dk in db_context.TrangBiDKs on a.BHLDID equals dk.IDTBDK
                       join db in db_context.DinhBienBHLDDKs on a.DBDKID equals db.IDDBDK
                       select new ProtectionmargindetailValidation()
                       {
                           IDDBDKCT = a.IDDBDKCT,
                           BHLDID = (int)a.BHLDID,
                           TenBHLD = dk.TenTrangBi,
                           DBDKID = (int)a.DBDKID,
                           DVT = a.DVT,
                           SoLuong = (int)a.SoLuong,
                           ThoiHan = (int)a.ThoiHan,
                           GhiChu = a.GhiChu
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
        public ActionResult ExportToExcel(int? IDPhongBan)
        {
            try
            {

                string fileNamemau = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\BM_EX_DK_BP.xlsx";
                string fileNamemaunew = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\BM_EX_BP_DK_Temp.xlsx";
                XLWorkbook Workbook = new XLWorkbook(fileNamemau);
                IXLWorksheet Worksheet = Workbook.Worksheet("BP");
                if (IDPhongBan == null) IDPhongBan = -1;
                List<ProtectionmarginValidation> Data = GetPeriodicalperiod(IDPhongBan);
                List<ProtectionmargindetailValidation> Detai = null;
                List<PeriodicequipmentValidation> Equipment = GetEquipment();
                int row = 6, stt = 0, icol = 1;
                var Data_List = Data.OrderBy(x => x.ViTriLamViec).ToList();
                if (Data_List.Count > 0)
                {
                    string ViTri = "";
                    string To = "";
                    string PhanXuong = "";
                    foreach (var item in Data_List)
                    {
                        stt++; icol = 1;
                        Worksheet.Cell(row, icol).Value = item.TenPhongBan;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;

                        //Worksheet.Range("C7", "D7").Merge();




                        Detai = GetDetai(item.IDDBDK).ToList();

                        foreach (var item1 in Detai)
                        {
                            int icol1 = 1;

                            if (item.IDDBDK == item1.DBDKID)
                            {
                                icol++;
                                Worksheet.Cell(row, (icol1 + 1)).Value = item.TenPhanXuong;
                                Worksheet.Cell(row, (icol1 + 1)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                                Worksheet.Cell(row, (icol1 + 1)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                Worksheet.Cell(row, (icol1 + 1)).Style.Alignment.WrapText = true;
                                PhanXuong = item.TenPhanXuong;
                                //Worksheet.Range(row, icol, (row + ChiTiet.Count), icol).Merge();

                                icol++;
                                Worksheet.Cell(row, (icol1 + 2)).Value = item.TenTo;
                                Worksheet.Cell(row, (icol1 + 2)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                                Worksheet.Cell(row, (icol1 + 2)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                Worksheet.Cell(row, (icol1 + 2)).Style.Alignment.WrapText = true;
                                To = item.TenTo;
                                //Worksheet.Range(row, icol, (row + ChiTiet.Count), icol).Merge();

                                icol++;
                                Worksheet.Cell(row, (icol1 + 3)).Value = item.TenVT;
                                Worksheet.Cell(row, (icol1 + 3)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                                Worksheet.Cell(row, (icol1 + 3)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                Worksheet.Cell(row, (icol1 + 3)).Style.Alignment.WrapText = true;
                                ViTri = item.TenVT;

                                icol++;
                                Worksheet.Cell(row, (icol1 + 4)).Value = item1.TenBHLD;
                                Worksheet.Cell(row, (icol1 + 4)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                                Worksheet.Cell(row, (icol1 + 4)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                Worksheet.Cell(row, (icol1 + 4)).Style.Alignment.WrapText = true;

                                icol++;
                                Worksheet.Cell(row, (icol1 + 5)).Value = item1.DVT;
                                Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.WrapText = true;

                                icol++;
                                Worksheet.Cell(row, (icol1 + 6)).Value = item1.SoLuong;
                                Worksheet.Cell(row, (icol1 + 6)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row, (icol1 + 6)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                Worksheet.Cell(row, (icol1 + 6)).Style.Alignment.WrapText = true;

                                icol++;
                                Worksheet.Cell(row, (icol1 + 7)).Value = item1.ThoiHan;
                                Worksheet.Cell(row, (icol1 + 7)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row, (icol1 + 7)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                Worksheet.Cell(row, (icol1 + 7)).Style.Alignment.WrapText = true;

                                icol++;
                                Worksheet.Cell(row, (icol1 + 8)).Value = item1.GhiChu;
                                Worksheet.Cell(row, (icol1 + 8)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row, (icol1 + 8)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                Worksheet.Cell(row, (icol1 + 8)).Style.Alignment.WrapText = true;
                                row++;
                            }
                        }
                    }
                    //row = row - 2;
                    Worksheet.Range("A6:I" + (row)).Style.Font.SetFontName("Times New Roman");
                    Worksheet.Range("A7:I" + (row)).Style.Font.SetFontSize(13);
                    Worksheet.Range("A7:I" + (row)).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    Worksheet.Range("A7:I" + (row)).Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                    //Worksheet.Cell("A3").Value = "Ngày xuất file: " + DateTime.Now.Date.ToString("dd/MM/yyyy");
                    Workbook.SaveAs(fileNamemaunew);
                    var IDPB = db_context.PhongBans.Where(x => x.IDPhongBan == IDPhongBan).FirstOrDefault();
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                    string fileName = IDPB == null ? "Tất cả BP" : IDPB.TenPhongBan + ".xlsx";
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
                }
                else
                {

                    //Worksheet.Cell("A1").Value = "Ngày xuất file: " + DateTime.Now.Date.ToString("dd/MM/yyyy");
                    Workbook.SaveAs(fileNamemaunew);
                    var IDPB = db_context.PhongBans.Where(x => x.IDPhongBan == IDPhongBan).FirstOrDefault();
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                    string fileName = IDPB.TenPhongBan + ".xlsx";
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
                }
            }
            catch (Exception ex)
            {
                TempData["msg"] = "<script>alert('" + ex + "');window.location.href = '/Everyday/'</script>";
                return View(TempData);
            }
        }

        public ActionResult Approve(int? id)
        {
            var ID_PhongBan = db_context.DinhBienBHLDDKs.Where(x => x.IDDBDK == id).FirstOrDefault();
            try
            {
                db_context.DinhBienBHLDDK_PheDuyet(id, 1);
                TempData["msgSuccess"] = "<script>alert('Phê duyệt thành công');</script>";
            }
            catch (Exception e)
            {

                TempData["msgSuccess"] = "<script>alert('Phê duyệt thất bại " + e.Message + " ');</script>";
            }

            return RedirectToAction("Index", "Protectionmargin", new { IDPhongBan = ID_PhongBan.PhongBanID });
        }
        public ActionResult Cancel(int? id)
        {
            var ID_PhongBan = db_context.DinhBienBHLDDKs.Where(x => x.IDDBDK == id).FirstOrDefault();
            try
            {
                db_context.DinhBienBHLDDK_PheDuyet(id, 0);
                TempData["msgSuccess"] = "<script>alert('Hủy phê duyệt thành công');</script>";
            }
            catch (Exception e)
            {

                TempData["msgSuccess"] = "<script>alert('Hủy phê duyệt thành công " + e.Message + " ');</script>";
            }

            return RedirectToAction("Index", "Protectionmargin", new { IDPhongBan = ID_PhongBan.PhongBanID });
        }
        public ActionResult Approve_()
        {

            List<PhongBan> pb = db_context.PhongBans.ToList();
            ViewBag.PBList = new SelectList(pb, "IDPhongBan", "TenPhongBan");

            return PartialView();
        }
        [HttpPost]
        public ActionResult Approve_(ProtectionmarginValidation _DO)
        {
            var DinhBien = db_context.DinhBienBHLDDKs.Where(x => x.PhongBanID == _DO.PhongBanID).ToList();
            try
            {
                foreach (var item in DinhBien)
                {
                    db_context.DinhBienBHLDDK_PheDuyet(item.IDDBDK, 1);
                }

                TempData["msgSuccess"] = "<script>alert('Phê duyệt thành công');</script>";
            }
            catch (Exception e)
            {

                TempData["msgSuccess"] = "<script>alert('Phê duyệt thất bại " + e.Message + " ');</script>";
            }

            return RedirectToAction("Index", "Protectionmargin", new { IDPhongBan = _DO.PhongBanID });
        }
    }
}