using ClosedXML.Excel;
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

namespace QLNT.Controllers.Protection
{
    public class AddnewstaffController : Controller
    {
        // GET: Addnewstaff
        QLNhaThauEntities db_context = new QLNhaThauEntities();
        public ActionResult Index(int? page, DateTime? begind, DateTime? endd, int? IDPhongBan)
        {
            List<PhongBan> pb1 = db_context.PhongBans.ToList();
            if (IDPhongBan == null) IDPhongBan = 0;
            ViewBag.PBList = new SelectList(pb1, "IDPhongBan", "TenPhongBan", IDPhongBan);


            var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).SingleOrDefault();

            var pbt = db_context.PhongBans.Where(x => x.IDPhongBan == nd.NhanVien.IDPhongBan).SingleOrDefault();
            var res = (from a in db_context.DinhBienBS
                       join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                       join ns in db_context.NhanViens on a.NhanSuID equals ns.ID
                       join vt in db_context.ViTriLamViecs on a.VTLVID equals vt.IDViTri
                       join tt in db_context.TinhTrangNBHLDs on a.TinhTrangID equals tt.IDNBHLD
                       join lbs in db_context.LoaiBoSungs on a.LoaiBSID equals lbs.IDLoaiBS
                       join to in db_context.ToLamViecs on a.ToID equals to.IDTo into ulist1
                       from to in ulist1.DefaultIfEmpty()
                       select new AddnewstaffValidation()
                       {
                           IDBS = a.IDBS,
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
                           TenTo = to.TenTo ?? default,
                           LoaiBSID = (int?)a.LoaiBSID ?? default
                       }).OrderByDescending(x => x.ToID).ToList();

            if (nd.IDQuyen == 1 || nd.IDQuyen == 8 || nd.IDQuyen == 4)
            {
                res = res.Where(x => x.PhongBanID == IDPhongBan && x.NgayXuat >= begind && x.NgayXuat <= endd).ToList();
             
            }    
            else
            {
                res = res.Where(x => x.PhongBanID == pbt.IDPhongBan && x.NgayXuat >= begind && x.NgayXuat <= endd).ToList();
            }
            if (page == null) page = 1;
            int pageSize = 20;
            int pageNumber = ((int)(page ?? 1));
            return View(res.ToList().ToPagedList(pageNumber, pageSize));


        }
        public JsonResult GetNhanvien(string search)
        {
            var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).SingleOrDefault();

            var pbt = db_context.PhongBans.Where(x => x.IDPhongBan == nd.NhanVien.IDPhongBan).SingleOrDefault();

            var result = (from a in db_context.NhanVien_search_DK(search).Where(x => x.IDPhongBan == pbt.IDPhongBan)
                          select new AddnewstaffValidation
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

            return PartialView();
        }
        [HttpPost]
        public ActionResult Create(AddnewstaffValidation _DO)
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

                            db_context.DinhBienBS_insert(idnv.ID, pb.IDPhongBan, _DO.VTLVID, _DO.NgayXuat, 0, 0, NgayTN,_DO.LoaiBSID);
                            TempData["msgSuccess"] = "<script>alert('Thêm mới thành công');</script>";

                        }
        
                }

            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Có lỗi khi thêm mới: " + e.Message + "');</script>";
            }

            return RedirectToAction("Index", "Addnewstaff");
        }

        public ActionResult Delete(int id)
        {
            var ct = db_context.BHLDBS.Where(x => x.BSID == id).ToList();
            try
            {
                foreach(var delete in ct)
                {
                    db_context.BHLDBS_deleteAll(id);
                }

                db_context.DinhBienBS_delete(id);
            }
            catch (Exception e)
            {
                TempData["msgSuccess"] = "<script>alert('Xóa dữ liệu thất bại: " + e.Message + "');</script>";
            }
            return RedirectToAction("Index", "Addnewstaff");
        }

        public ActionResult Edit(int id)
        {
            var res = (from a in db_context.DinhBienBS_searchByID(id)
                       join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                       join ns in db_context.NhanViens on a.NhanSuID equals ns.ID
                       join vt in db_context.ViTriLamViecs on a.VTLVID equals vt.IDViTri
                       join tt in db_context.TinhTrangNBHLDs on a.TinhTrangID equals tt.IDNBHLD
                       select new AddnewstaffValidation
                       {
                           IDBS = a.IDBS,
                           NhanSuID = (int)a.NhanSuID,
                           MaNV = ns.MaNV,
                           HoTen = ns.HoTen,
                           PhongBanID = (int)a.PhongBanID,
                           TenPhongBan = pb.TenPhongBan,
                           VTLVID = (int)a.VTLVID,
                           TenVTLV = vt.TenViTri,
                           NgayXuat = (DateTime)a.NgayXuat,
                           TinhTrangID = (int)a.TinhTrangID,
                           TenTT = tt.TenTT
                       }).ToList();
            AddnewstaffValidation DO = new AddnewstaffValidation();

            if (res.Count > 0)
            {
                foreach (var a in res)
                {
                    DO.IDBS = a.IDBS;
                    DO.NhanSuID = (int)a.NhanSuID;
                    DO.PhongBanID = (int)a.PhongBanID;
                    DO.VTLVID = (int)a.VTLVID;
                    DO.NgayXuat = (DateTime)a.NgayXuat;
                    DO.TinhTrangID = (int)a.TinhTrangID;
                }

                List<PhongBan> pb = db_context.PhongBans.ToList();
                ViewBag.PhongBanID = new SelectList(pb, "IDPhongBan", "TenPhongBan", DO.PhongBanID);

                List<NhanVien> ns = db_context.NhanViens.Where(x => x.IDPhongBan == DO.PhongBanID).ToList();
                ViewBag.NhanSuID = new SelectList(ns, "ID", "HoTen", DO.NhanSuID);

                List<ViTriLamViec> vt = db_context.ViTriLamViecs.ToList();
                ViewBag.VTLVID = new SelectList(vt, "IDViTri", "TenViTri", DO.VTLVID);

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
        public ActionResult Edit(AddnewstaffValidation _DO)
        {
            try
            {

                db_context.DinhBienBS_update(_DO.IDBS, _DO.NhanSuID, _DO.PhongBanID, _DO.VTLVID, _DO.NgayXuat, _DO.TinhTrangID);

                TempData["msgSuccess"] = "<script>alert('Cập nhập thành công');</script>";
            }
            catch (Exception e)
            {

                TempData["msgSuccess"] = "<script>alert('Cập nhập thất bại " + e.Message + " ');</script>";
            }

            return RedirectToAction("Index", "Addnewstaff");
        }

        //public ActionResult ImportExcel()
        //{
        //    return PartialView();
        //}
        //[HttpPost]
        //public ActionResult ImportExcel(AddnewstaffValidation _DO)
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
        //            int dtc = 0;
        //            string S_SL = "";
        //            string ID = "";
        //            try
        //            {
        //                for (int i = 2; i < dt.Rows.Count; i++)
        //                {
        //                    if (dt.Rows[i][0].ToString() != "")
        //                    {
        //                        string NhanVien = dt.Rows[i][0].ToString();
        //                        var CheckNV = db_context.NhanViens.Where(x => x.MaNV == NhanVien).ToList();

        //                        string PhongBan = dt.Rows[i][2].ToString();
        //                        var CheckPB = db_context.PhongBans.Where(x => x.TenPhongBan == PhongBan).ToList();

        //                        string ViTri = dt.Rows[i][3].ToString();
        //                        var CheckVT = db_context.ViTriLamViecs.Where(x => x.TenViTri == ViTri).ToList();

        //                        string NgayX = dt.Rows[i][4].ToString();

        //                        string TinhTrang = dt.Rows[i][5].ToString();
        //                        var CheckTT = db_context.TinhTrangNBHLDs.Where(x => x.TenTT == TinhTrang).ToList();

        //                        NhanVienValidation _DONV = new NhanVienValidation();
        //                        PhongBanValidation _DOPB = new PhongBanValidation();
        //                        WorkingpositionValidation _DOVT = new WorkingpositionValidation();
        //                        TinhTrangValidation _DOTT = new TinhTrangValidation();
        //                        ProtectionmarginValidation _DOBHLD = new ProtectionmarginValidation();

        //                        foreach (var nv in CheckNV)
        //                        {
        //                            _DONV.ID = nv.ID;
        //                            _DONV.MaNV = nv.MaNV;
        //                            _DONV.HoTen = nv.HoTen;
        //                        }
        //                        foreach (var pb in CheckPB)
        //                        {
        //                            _DOPB.IDPhongBan = pb.IDPhongBan;
        //                            _DOPB.TenPhongBan = pb.TenPhongBan;

        //                        }
        //                        foreach (var vt in CheckVT)
        //                        {
        //                            _DOVT.IDViTri = vt.IDViTri;
        //                            _DOVT.TenViTri = vt.TenViTri;
        //                        }
        //                        foreach (var tt in CheckTT)
        //                        {
        //                            _DOTT.IDNBHLD = tt.IDNBHLD;
        //                            _DOTT.TenTT = tt.TenTT;
        //                        }
        //                        var NX = DateTime.ParseExact(NgayX, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None);
        //                        var NgayTN = NX;
        //                        System.Data.Entity.Core.Objects.ObjectParameter returnIDBS = new System.Data.Entity.Core.Objects.ObjectParameter("IDBS", typeof(int));
        //                        //db_context.DinhBienBS_insertDS(_DONV.ID, _DOPB.IDPhongBan, _DOVT.IDViTri, NX, _DOTT.IDNBHLD, 0, NgayTN, returnIDBS);
        //                        int IDBS = Convert.ToInt32(returnIDBS.Value);
        //                        ID = returnIDBS.Value.ToString();


        //                        string LoaiBHLD = dt.Rows[i][6].ToString();
        //                        var CheckLBH = db_context.TrangBiDKs.Where(x => x.TenTrangBi == LoaiBHLD).ToList();

        //                        PeriodicequipmentValidation _DOL = new PeriodicequipmentValidation();
        //                        foreach (var lbh in CheckLBH)
        //                        {
        //                            _DOL.IDTBDK = lbh.IDTBDK;
        //                            _DOL.TenTrangBi = lbh.TenTrangBi;
        //                        }

        //                        S_SL = dt.Rows[i][7].ToString();

        //                        string Size = dt.Rows[i][8].ToString();
        //                        var checkSize = db_context.Sizes.Where(x => x.TenSize == Size).ToList();

        //                        SizeValidation _DOS = new SizeValidation();
        //                        foreach (var s in checkSize)
        //                        {
        //                            _DOS.IDSize = s.IDSize;
        //                            _DOS.TenSize = s.TenSize;
        //                        }


        //                        db_context.BHLDBS_insertDS(IDBS, _DOL.IDTBDK, Convert.ToInt32(S_SL), _DOS.IDSize);



        //                    }
        //                    else
        //                    {
        //                        string LoaiBHLD = dt.Rows[i][6].ToString();
        //                        var CheckLBH = db_context.TrangBiDKs.Where(x => x.TenTrangBi == LoaiBHLD).ToList();

        //                        PeriodicequipmentValidation _DOL = new PeriodicequipmentValidation();
        //                        foreach (var lbh in CheckLBH)
        //                        {
        //                            _DOL.IDTBDK = lbh.IDTBDK;
        //                            _DOL.TenTrangBi = lbh.TenTrangBi;
        //                        }

        //                        S_SL = dt.Rows[i][7].ToString();

        //                        string Size = dt.Rows[i][8].ToString();
        //                        var checkSize = db_context.Sizes.Where(x => x.TenSize == Size).ToList();

        //                        SizeValidation _DOS = new SizeValidation();
        //                        foreach (var s in checkSize)
        //                        {
        //                            _DOS.IDSize = s.IDSize;
        //                            _DOS.TenSize = s.TenSize;
        //                        }

        //                        db_context.BHLDBS_insertDS(Convert.ToInt32(ID), _DOL.IDTBDK, Convert.ToInt32(S_SL), _DOS.IDSize);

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

        //    return RedirectToAction("Index", "Addnewstaff");
        //}

        public ActionResult DownExcelFile()
        {
            return PartialView();
        }
        [HttpPost]
        public ActionResult DownExcelFile(object sender, EventArgs e)
        {


            string filePath = Server.MapPath("~/Form files/Biểu mẫu bảo hộ lao động Bổ sung.xlsx");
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
            else
            {

            }
            return RedirectToAction("Index", "Addnewstaff");
        }

        private List<AddnewstaffValidation> GetDemarcation(int? IDPhongBan, DateTime? begind, DateTime? endd, int? IDLoaiBS)
        {
            List<PhongBan> pb1 = db_context.PhongBans.ToList();
            if (IDPhongBan == null) IDPhongBan = 0;
            ViewBag.PBList = new SelectList(pb1, "IDPhongBan", "TenPhongBan", IDPhongBan);

            List<LoaiBoSung> l = db_context.LoaiBoSungs.ToList();
            if (IDLoaiBS == null) IDLoaiBS = 0;
            ViewBag.LBSList = new SelectList(l, "IDLoaiBS", "TenLoai", IDLoaiBS);

            var res = (from a in db_context.DinhBienBS
                       join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                       join ns in db_context.NhanViens on a.NhanSuID equals ns.ID
                       join vt in db_context.ViTriLamViecs on a.VTLVID equals vt.IDViTri
                       join tt in db_context.TinhTrangNBHLDs on a.TinhTrangID equals tt.IDNBHLD
                       join to in db_context.ToLamViecs on a.ToID equals to.IDTo into ulist1
                       from to in ulist1.DefaultIfEmpty()
                       where (IDLoaiBS == 0 ? (a.PhongBanID == IDPhongBan && a.NgayXuat >= begind && a.NgayXuat <= endd) :(a.PhongBanID == IDPhongBan && a.NgayXuat >= begind && a.NgayXuat <= endd && a.LoaiBSID == IDLoaiBS))
                       select new AddnewstaffValidation()
                       {
                           IDBS = a.IDBS,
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
                           ToID = (int?)a.ToID ?? default,
                           TenTo = to.TenTo ?? default
                       }).OrderByDescending(x => x.ToID).ToList();

            return res;
        }
        private List<AddnewstaffDetailsValidation> GetDetai(int id)
        {

            var res = (from a in db_context.BHLDBS.Where(x => x.BSID == id)
                       join db in db_context.DinhBienBS on a.BSID equals db.IDBS
                       join s in db_context.Sizes on a.Size equals s.IDSize into ulist1
                       from s in ulist1.DefaultIfEmpty()
                       join dk in db_context.TrangBiDKs on a.BHLDID equals dk.IDTBDK
                       select new AddnewstaffDetailsValidation()
                       {
                           IDBHLDBS = a.IDBHLDBS,
                           BSID = (int)a.BSID,
                           BHLDID = (int)a.BHLDID,
                           TenBHLD = dk.TenTrangBi,
                           Soluong = (int)a.Soluong,
                           Size = (int)a.Size,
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
        public ActionResult ExportToExcel(int? IDPhongBan, DateTime? begind, DateTime? endd, int? IDLoaiBS)
        {
            try
            {

                string fileNamemau = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\DinhKy.xlsx";
                string fileNamemaunew = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\DinhKy_Temp.xlsx";
                XLWorkbook Workbook = new XLWorkbook(fileNamemau);
                IXLWorksheet Worksheet = Workbook.Worksheet("DK");
                List<AddnewstaffValidation> Data = GetDemarcation (IDPhongBan, begind, endd, IDLoaiBS);
                List<AddnewstaffDetailsValidation> Detai = null;
                List<PeriodicequipmentValidation> Equipment = GetEquipment();

                List<int> al = new List<int>();
                if(IDLoaiBS == null)
                {
                    var CheckDBDK = db_context.DinhBienBS.Where(x => x.PhongBanID == IDPhongBan && x.NgayXuat >= begind && x.NgayXuat <= endd).ToList();
                    foreach (var dbdk in CheckDBDK)
                    {
                        var TB = db_context.BHLDBS.Where(x => x.BSID == dbdk.IDBS).ToList();

                        foreach (var tb in TB)
                        {
                            var CheckTB = db_context.BHLDBS.Where(x => x.BHLDID == tb.BHLDID && x.BSID == tb.BSID).SingleOrDefault();
                            al.Add((int)CheckTB.BHLDID);
                        }

                    }
                }    
                else
                {
                    var CheckDBDK = db_context.DinhBienBS.Where(x => x.PhongBanID == IDPhongBan && x.NgayXuat >= begind && x.NgayXuat <= endd && x.LoaiBSID == IDLoaiBS).ToList();
                    foreach (var dbdk in CheckDBDK)
                    {
                        var TB = db_context.BHLDBS.Where(x => x.BSID == dbdk.IDBS).ToList();

                        foreach (var tb in TB)
                        {
                            var CheckTB = db_context.BHLDBS.Where(x => x.BHLDID == tb.BHLDID && x.BSID == tb.BSID).SingleOrDefault();
                            al.Add((int)CheckTB.BHLDID);
                        }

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

                        Detai = GetDetai(item.IDBS);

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
                        Worksheet.Cell(row, icol).Value = item.TenTo;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;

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
                                    if (item1.TenBHLD != null && item1.Size != null)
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
                                        icol++;
                                        Worksheet.Cell(row, (icol1 + 5)).Value = item1.Soluong;
                                        Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.WrapText = true;
                                        icol++;
                                    }
                                    break;
                                }
                                icol1++;

                            }

                        }

                    }

                    Worksheet.Range("A7:Q" + (row)).Style.Font.SetFontName("Times New Roman");
                    Worksheet.Range("A7:Q" + (row)).Style.Font.SetFontSize(13);
                    Worksheet.Range("A7:Q" + (row)).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    Worksheet.Range("A7:Q" + (row)).Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                    Worksheet.Cell("A3").Value = "Ngày xuất file: " + DateTime.Now.Date.ToString("dd/MM/yyyy");
                    Workbook.SaveAs(fileNamemaunew);
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                    string fileName = "Danh sách Định kỳ - " + DateTime.Now.Date.ToString("dd/MM/yyyy") + ".xlsx";
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
                }
                else
                {

                    Worksheet.Cell("A3").Value = "Ngày xuất file: " + DateTime.Now.Date.ToString("dd/MM/yyyy");
                    Workbook.SaveAs(fileNamemaunew);
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                    string fileName = "Danh sách Định kỳ - " + DateTime.Now.Date.ToString("dd/MM/yyyy") + ".xlsx";
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
                }
            }
            catch (Exception ex)
            {
                TempData["msg"] = "<script>alert('" + ex + "');window.location.href = '/Everyday/'</script>";
                return View(TempData);
            }
        }



        public ActionResult Save(List<AddnewstaffValidation> data)
        {

            try
            {
                foreach (var i in data)
                {
                    db_context.DinhBienBS_Saveds(i.IDBS, i.PheDuyetID);
                }

                TempData["msgSuccess"] = "<script>alert('Cập nhật thành công');</script>";
            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Có lỗi khi cập nhật');</script>";
            }
            return RedirectToAction("Index", "Addnewstaff");
        }
        public ActionResult UpdateBulk(string data)
        {
            List<PhongBan> pb = db_context.PhongBans.ToList();
            ViewBag.PBList = new SelectList(pb, "IDPhongBan", "TenPhongBan");

            return PartialView();
        }
        [HttpPost]
        public ActionResult UpdateBulk(List<AddnewstaffValidation> data, DateTime NgayXuat, int PhongBanID)
        {

            var DK = db_context.DinhBienBS.Where(x => x.NgayXuat == NgayXuat && x.PhongBanID == PhongBanID).ToList();
            try
            {
                foreach (var i in DK)
                {
                    if(i.PheDuyetID == 0)
                    {
                        db_context.DinhBienBS_saveALLds(i.IDBS, 1);
                    } 
                    else if(i.PheDuyetID == 1)
                    {
                        db_context.DinhBienBS_saveALLds(i.IDBS, 0);
                    }
                   
                }

                TempData["msgSuccess"] = "<script>alert('Cập nhật thành công');</script>";
            }
            catch
            {
                TempData["msgError"] = "<script>alert('Có lỗi khi cập nhật');</script>";
            }
            return RedirectToAction("Index", "Addnewstaff");
        }
  
    }
}