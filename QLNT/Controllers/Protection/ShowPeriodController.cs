using ClosedXML.Excel;
using DocumentFormat.OpenXml.Office2010.Excel;
using ExcelDataReader;
using PagedList;
using QLNT.Models;
using QLNT.Models.Protection;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Migrations;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http.Validation;
using System.Web.Mvc;
using System.Web.WebPages;

namespace QLNT.Controllers.Protection
{
    public class ShowPeriodController : Controller
    {
        QLNhaThauEntities db_context = new QLNhaThauEntities();
        //GET: ShowPeriod
        public ActionResult Index(int? page, int? IDPhongBan, int? ID, int? IDPD)
        {
            List<TinhTrangTrinhKy> pd = db_context.TinhTrangTrinhKies.ToList();
            ViewBag.PDList = new SelectList(pd, "ID", "TinhTrang", IDPD);

            List<PhongBan> pb1 = db_context.PhongBans.ToList();
            if (IDPhongBan == null) IDPhongBan = 0;
            ViewBag.PBList = new SelectList(pb1, "IDPhongBan", "TenPhongBan", IDPhongBan);

            var NhanVien = (from nv in db_context.NhanViens
                            select new NhanVienValidation
                            {
                                ID = (int)nv.ID,
                                HoTen = nv.MaNV + " : " + nv.HoTen
                            }).ToList();
            if (ID == null) ID = 0;
            ViewBag.NVList = new SelectList(NhanVien, "ID", "HoTen", ID);


            var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).SingleOrDefault();

            var pbt = db_context.PhongBans.Where(x => x.IDPhongBan == nd.NhanVien.IDPhongBan).SingleOrDefault();

            var res = (from a in db_context.ThoiHanBHLDDKs.Where(x => x.NhanVien.IDTinhTrangLV == 1)
                       join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                       join ns in db_context.NhanViens on a.NhanSuID equals ns.ID
                       join vt in db_context.ViTriTheoDinhBiens on a.VTLVID equals vt.IDVT into ulist1
                       from vt in ulist1.DefaultIfEmpty()
                       join to in db_context.ToTheoDinhBiens on a.ToID equals to.IDT into ulist2
                       from to in ulist2.DefaultIfEmpty()
                       join px in db_context.PhanXuongTheoDinhBiens on a.PhanXuongID equals px.IDPX into ulist3
                       from px in ulist3.DefaultIfEmpty()
                       select new PeriodicalperiodValidation()
                       {
                           IDTHDK = a.IDTHDK,
                           NhanSuID = (int)a.NhanSuID,
                           MaNV = ns.MaNV,
                           HoTen = ns.HoTen,
                           NgayVaoLam = (DateTime?)a.NgayNhanViec ?? default,
                           PhongBanID = (int)a.PhongBanID,
                           TenPhongBan = pb.TenPhongBan,
                           VTLVID = (int)a.VTLVID,
                           TenVTLV = vt.TenViTri ?? default,
                           ToID = (int?)a.ToID ?? default,
                           TenTo = to.TenTo ?? default,
                           PhanXuongID = (int?)a.PhanXuongID ?? default,
                           TenPhanXuong = px.TenPhanXuong ?? default,
                           PheDuyetID = (int?)a.PheDuyetID ?? default,
                           DBDKID = (int?)a.DBDKID ?? default,
                       });
            if (nd.IDQuyen == 1 || nd.IDQuyen == 8 || nd.IDQuyen == 4 || nd.IDChucVu == 4)
            {

                if (ID == 0 && IDPhongBan == 0 && IDPD == null)
                {
                    res = res.Where(x => x.PhongBanID == pbt.IDPhongBan);
                }
                else if (ID != 0 && IDPhongBan == 0 && IDPD == null)
                {
                    res = res.Where(x => x.NhanSuID == ID);
                }
                else if (ID != 0 && IDPhongBan != 0 && IDPD == null)
                {
                    res = res.Where(x => x.PhongBanID == IDPhongBan && x.NhanSuID == ID);
                }
                else if (ID != 0 && IDPhongBan != 0 && IDPD != null)
                {
                    res = res.Where(x => x.PheDuyetID == IDPD && x.PhongBanID == IDPhongBan && x.NhanSuID == ID);
                }
                else if (ID == 0 && IDPhongBan != 0 && IDPD == null)
                {
                    res = res.Where(x => x.PhongBanID == IDPhongBan);
                }
                else if (ID == 0 && IDPhongBan != 0 && IDPD != null)
                {
                    res = res.Where(x => x.PheDuyetID == IDPD && x.PhongBanID == IDPhongBan);
                }

            }
            else
            {
                if (ID == 0 && IDPhongBan == 0 && IDPD == null)
                {
                    res = res.Where(x => x.PhongBanID == pbt.IDPhongBan);
                }
                else if (ID == 0 && IDPhongBan != 0 && IDPD != null)
                {
                    res = res.Where(x => x.PhongBanID == pbt.IDPhongBan && x.PheDuyetID == IDPD || x.PhongBanID == nd.BDAID && x.PheDuyetID == IDPD);
                }
                else if (ID != 0 && IDPhongBan == 0 && IDPD == null)
                {
                    res = res.Where(x => x.NhanSuID == ID && x.PhongBanID == pbt.IDPhongBan || x.NhanSuID == ID && x.PhongBanID == nd.BDAID);
                }
                else if (ID == 0 && IDPhongBan != 0 && IDPD == null)
                {
                    res = res.Where(x => x.PhongBanID == pbt.IDPhongBan || x.PhongBanID == nd.BDAID);
                }
                else if (ID != 0 && IDPhongBan != 0 && IDPD == null)
                {
                    if (nd.BDAID == IDPhongBan)
                    {
                        res = res.Where(x => x.PhongBanID == nd.BDAID && x.NhanSuID == ID);
                    }
                    else
                    {
                        res = res.Where(x => x.PhongBanID == pbt.IDPhongBan && x.NhanSuID == ID);
                    }
                }
                else if (ID != 0 && IDPhongBan != 0 && IDPD != null)
                {
                    if (nd.BDAID == IDPhongBan)
                    {
                        res = res.Where(x => x.PhongBanID == nd.BDAID && x.NhanSuID == ID && x.PheDuyetID == IDPD);
                    }
                    else
                    {
                        res = res.Where(x => x.PhongBanID == pbt.IDPhongBan && x.NhanSuID == ID && x.PheDuyetID == IDPD);
                    }
                }
                else if (ID != 0 && IDPhongBan == 0 && IDPD != null)
                {
                    res = res.Where(x => x.NhanSuID == ID && x.PhongBanID == pbt.IDPhongBan && x.PheDuyetID == IDPD || x.NhanSuID == ID && x.PhongBanID == nd.BDAID && x.PheDuyetID == IDPD);
                }
                else
                {
                    res = res.Where(x => x.PhongBanID == pbt.IDPhongBan);
                }

            }
            if (page == null) page = 1;
            int pageSize = 30;
            int pageNumber = ((int)(page ?? 1));
            return View(res.OrderBy(x => x.NhanSuID).ToList().ToPagedList(pageNumber, pageSize));

        }



        public async Task<ActionResult> UpdateLap(int? IDPhongBan)
        {

            List<PhongBan> pb1 = await db_context.PhongBans.ToListAsync();
            if (IDPhongBan == null) IDPhongBan = 0;
            ViewBag.PBList = new SelectList(pb1, "IDPhongBan", "TenPhongBan", IDPhongBan);



            List<ThoiHanBHLDDK> danhSachDinhBienNV = await db_context.ThoiHanBHLDDKs.Where(x => x.NhanVien.IDTinhTrangLV == 1 && x.PhongBanID == IDPhongBan).ToListAsync();

            foreach (var dinhBienNV in danhSachDinhBienNV)
            {
                List<ThoiHanBHLDDKCT> danhSachDinhBienChiTiet = await db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == dinhBienNV.IDTHDK).ToListAsync();
                var nhomTheoBHLD = danhSachDinhBienChiTiet.GroupBy(x => x.BHLDID).ToList();
                var listCanXoa = new List<ThoiHanBHLDDKCT>();

                foreach (var group in nhomTheoBHLD)
                {
                    if (group.Count() <= 1) continue;

                    // Tìm record hợp lệ (có thời gian khác null và khác default)
                    var recordHopLe = group
                        .FirstOrDefault(x => x.ThoiHanNTT.HasValue && x.ThoiHanNTT.Value != default);

                    if (recordHopLe != null)
                    {
                        var recordSai = group.Where(x => x.IDTHDDKCT != recordHopLe.IDTHDDKCT).ToList();
                        listCanXoa.AddRange(recordSai);
                    }
                    else
                    {
                        var recordGiuLai = group.First();
                        var recordXoa = group.Where(x => x.IDTHDDKCT != recordGiuLai.IDTHDDKCT).ToList();
                        listCanXoa.AddRange(recordXoa);
                    }
                }

                // Xóa trong DB
                if (listCanXoa.Count > 0)
                {
                    db_context.ThoiHanBHLDDKCTs.RemoveRange(listCanXoa);
                    await db_context.SaveChangesAsync();
                }

            }




            return RedirectToAction("Index", "ShowPeriod");

        }

        public async Task<ActionResult> UpdateSize(int? IDPhongBan)
        {

            List<PhongBan> pb1 = await db_context.PhongBans.ToListAsync();
            if (IDPhongBan == null) IDPhongBan = 0;
            ViewBag.PBList = new SelectList(pb1, "IDPhongBan", "TenPhongBan", IDPhongBan);



            List<ThoiHanBHLDDK> danhSachDinhBienNV = await db_context.ThoiHanBHLDDKs.Where(x => x.NhanVien.IDTinhTrangLV == 1 && x.PhongBanID == IDPhongBan).ToListAsync();

            foreach (var dinhBienNV in danhSachDinhBienNV)
            {
                List<ThoiHanBHLDDKCT> danhSachDinhBienChiTiet = await db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == dinhBienNV.IDTHDK).ToListAsync();


                foreach (var chiTiet in danhSachDinhBienChiTiet)
                {
                    if (chiTiet.Size == null)
                    {
                        chiTiet.Size = 28;
                        db_context.ThoiHanBHLDDKCTs.AddOrUpdate(chiTiet);
                        await db_context.SaveChangesAsync();
                    }
                }

            }

            return RedirectToAction("Index", "ShowPeriod");

        }
        public JsonResult GetData()
        {
            // Fetch data
            List<TinhTrangTrinhKy> pd = db_context.TinhTrangTrinhKies.ToList();
            List<PhongBan> pb1 = db_context.PhongBans.ToList();
            List<NhanVienValidation> NhanVien = (from nv in db_context.NhanViens
                                                 select new NhanVienValidation
                                                 {
                                                     ID = (int)nv.ID,
                                                     HoTen = nv.MaNV + " : " + nv.HoTen
                                                 }).ToList();

            // Fetch current user and their department
            var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).SingleOrDefault();
            var pbt = db_context.PhongBans.Where(x => x.IDPhongBan == nd.NhanVien.IDPhongBan).SingleOrDefault();

            var res = (from a in db_context.ThoiHanBHLDDKs.Where(x => x.NhanVien.IDTinhTrangLV == 1)
                       join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                       join ns in db_context.NhanViens on a.NhanSuID equals ns.ID
                       join vt in db_context.ViTriTheoDinhBiens on a.VTLVID equals vt.IDVT into ulist1
                       from vt in ulist1.DefaultIfEmpty()
                       join to in db_context.ToTheoDinhBiens on a.ToID equals to.IDT into ulist2
                       from to in ulist2.DefaultIfEmpty()
                       join px in db_context.PhanXuongTheoDinhBiens on a.PhanXuongID equals px.IDPX into ulist3
                       from px in ulist3.DefaultIfEmpty()

                       select new PeriodicalGetDataModel()
                       {
                           IDTHDK = a.IDTHDK,
                           NhanSuID = (int)a.NhanSuID,
                           MaNV = ns.MaNV,
                           HoTen = ns.HoTen,
                           NgayVaoLam = a.NgayNhanViec.ToString(),
                           PhongBanID = (int)a.PhongBanID,
                           TenPhongBan = pb.TenPhongBan,
                           VTLVID = (int)a.VTLVID,
                           TenVTLV = vt.TenViTri ?? default,
                           ToID = (int?)a.ToID ?? default,
                           TenTo = to.TenTo ?? default,
                           PhanXuongID = (int?)a.PhanXuongID ?? default,
                           TenPhanXuong = px.TenPhanXuong ?? default,
                           DanhSachBHLD = (from aa in db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == a.IDTHDK)
                                           join dk in db_context.ThoiHanBHLDDKs on aa.THDKID equals dk.IDTHDK
                                           join bh in db_context.TrangBiDKs on aa.BHLDID equals bh.IDTBDK
                                           join s in db_context.Sizes on aa.Size equals s.IDSize into ulist1n
                                           from s in ulist1n.DefaultIfEmpty()
                                           join sd in db_context.TinhTrangSDs on aa.IDSD equals sd.IDSD into ulist2n
                                           from sd in ulist2n.DefaultIfEmpty()
                                           select new PeriodicalDetailGetData()
                                           {
                                               IDTHDDKCT = aa.IDTHDDKCT,
                                               THDKID = (int)aa.THDKID,
                                               BHLDID = (int)aa.BHLDID,
                                               TenBHLD = bh.TenTrangBi,
                                               ThoiHan = (int)aa.ThoiHan,
                                               ThoiGianNhanTruoc = aa.NgayNV.ToString(),
                                               ThoiGianNhanTiepTheo = aa.ThoiHanNTT.ToString(),
                                               SoLuong = (int)aa.SoLuong,
                                               Size = (int?)aa.Size ?? default,
                                               TenSize = s.TenSize,
                                               IDSD = (int?)aa.IDSD ?? default,
                                               Tentinhtrang = sd.Tentinhtrang,
                                               GhiChu = aa.GhiChu
                                           }).ToList()
                       });



            var result = res.OrderBy(x => x.NhanSuID).ToList();
            foreach (var item in result)
            {
                DateTime parsedDate = DateTime.Parse(item.NgayVaoLam, System.Globalization.CultureInfo.InvariantCulture);
                item.NgayVaoLam = parsedDate.ToString("yyyy-MM-dd");
                if (item.DanhSachBHLD.Count > 0)
                {
                    foreach (var bhld in item.DanhSachBHLD)
                    {
                        if (bhld.ThoiGianNhanTruoc != "")
                        {
                            DateTime parsedDate1 = DateTime.Parse(bhld.ThoiGianNhanTruoc, System.Globalization.CultureInfo.InvariantCulture);
                            bhld.ThoiGianNhanTruoc = parsedDate1.ToString("yyyy-MM-dd");
                        }
                        if (bhld.ThoiGianNhanTiepTheo != "")
                        {
                            DateTime parsedDate2 = DateTime.Parse(bhld.ThoiGianNhanTiepTheo, System.Globalization.CultureInfo.InvariantCulture);
                            bhld.ThoiGianNhanTiepTheo = parsedDate2.ToString("yyyy-MM-dd");
                        }


                    }
                }

            }

            var jsonResult = Json(new { data = result }, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            // Return the data as JSON
            return jsonResult;
        }


        public void DownExcelFile_ImportExcel(object sender, EventArgs e)
        {

            string filePath = Server.MapPath("~/Form files/BM_NVM_ChuyenVT.xlsx");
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
        public void DownExcelFile_Updatedeadline(object sender, EventArgs e)
        {

            string filePath = Server.MapPath("~/Form files/BM_CapNhatTieuHao_BP.xlsx");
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

        public ActionResult ImportExcelUpdate()
        {
            return PartialView();
        }

        public ActionResult AddSize()
        {
            return PartialView();
        }

        [HttpPost]
        public async Task<ActionResult> AddSize(string tenSize)
        {
            // Check if the size name is valid (not null or empty)
            if (!string.IsNullOrWhiteSpace(tenSize))
            {
                var existingSize = db_context.Sizes.FirstOrDefault(x => x.TenSize == tenSize);

                // If size already exists, show an error message
                if (existingSize != null)
                {
                    TempData["msgError"] = "<script>alert('Vui lòng kiểm tra lại size đã tồn tại');</script>";
                    return RedirectToAction("Index", "ShowPeriod");
                }
                else
                {
                    int lastId = db_context.Sizes.Max(x => x.IDSize);
                    int newIdSize = lastId + 1;
                    // Create a new size object and assign values
                    Models.Size newSize = new Models.Size
                    {
                        IDSize = newIdSize,
                        TenSize = tenSize,
                        TBID = 2 // This value is assumed to be valid
                    };

                    // Add the new size to the context and save changes
                    db_context.Sizes.Add(newSize);
                    await db_context.SaveChangesAsync(); // Correct method to save changes

                    // Display success message
                    TempData["msgSuccess"] = "<script>alert('Thêm size thành công');</script>";
                }
            }
            else
            {
                // Handle case where the size is null or empty
                TempData["msgError"] = "<script>alert('Vui lòng nhập size');</script>";
            }

            return RedirectToAction("Index", "ShowPeriod");
        }


        [HttpPost]
        public ActionResult ImportExcel(PeriodicalperiodValidation _DO)
        {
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
                    DataTable dt = result.Tables[0];
                    reader.Close();
                    int dtc = 7;
                    try
                    {
                        if (_DO.LoạiCN == 1)
                        {
                            for (int i = 7; i < dt.Rows.Count; i++)
                            {
                                dtc++;
                                string NhanVien = dt.Rows[i][0].ToString().Trim();
                                var NV = db_context.NhanViens.Where(x => x.MaNV == NhanVien).FirstOrDefault();
                                if (NV == null)
                                {
                                    TempData["msgError"] = "<script>alert('Có lỗi khi import: Vui lòng kiểm tra thông tin CBNV: " + NhanVien + ". Tại dòng " + (i + 1) + "');</script>";
                                    return RedirectToAction("Index", "ShowPeriod");
                                }
                                string PhongBan = dt.Rows[i][2].ToString().Trim();
                                var Check_PB = db_context.PhongBans.Where(x => x.TenPhongBan == PhongBan).FirstOrDefault();


                                if (Check_PB == null)
                                {
                                    TempData["msgError"] = "<script>alert('Có lỗi khi import: Vui lòng kiểm tra BP/NM: " + PhongBan + ". Tại dòng " + (i + 1) + "');</script>";
                                    return RedirectToAction("Index", "ShowPeriod");
                                }
                                var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).FirstOrDefault();
                                var pbt = db_context.PhongBans.Where(x => x.IDPhongBan == nd.NhanVien.IDPhongBan).FirstOrDefault();
                                if (nd.IDQuyen != 1 && nd.IDQuyen != 8)
                                {
                                    if (Check_PB.IDPhongBan != nd.BDAID && Check_PB.IDPhongBan != pbt.IDPhongBan)
                                    {
                                        TempData["msgError"] = "<script>alert('Có lỗi khi import: Vui lòng kiểm tra thông tin CBNV: " + NhanVien + ". Tại dòng " + (i + 1) + "');</script>";
                                        return RedirectToAction("Index", "ShowPeriod");
                                    }
                                }
                                string PhanXuong = dt.Rows[i][3].ToString().Trim();
                                var Check_PhanXuong = db_context.PhanXuongTheoDinhBiens.Where(x => x.TenPhanXuong == PhanXuong).FirstOrDefault();
                                if (Check_PhanXuong == null)
                                {
                                    TempData["msgError"] = "<script>alert('Có lỗi khi import: Vui lòng kiểm tra phân xưởng: " + PhanXuong + ". Tại dòng " + (i + 1) + "');</script>";
                                    return RedirectToAction("Index", "ShowPeriod");
                                }

                                string ToLamViec = dt.Rows[i][4].ToString().Trim();
                                var CheckVTT = db_context.ToTheoDinhBiens.Where(x => x.TenTo == ToLamViec).FirstOrDefault();
                                if (CheckVTT == null)
                                {
                                    TempData["msgError"] = "<script>alert('Có lỗi khi import: Vui lòng kiểm tra tổ: " + ToLamViec + ". Tại dòng " + (i + 1) + "');</script>";
                                    return RedirectToAction("Index", "ShowPeriod");
                                }

                                string ViTri = dt.Rows[i][5].ToString().Trim();
                                var Check_ViTri = db_context.ViTriTheoDinhBiens.Where(x => x.TenViTri == ViTri).FirstOrDefault();
                                if (Check_ViTri == null)
                                {
                                    TempData["msgError"] = "<script>alert('Có lỗi khi import: Vui lòng kiểm tra vị trí: " + ViTri + ". Tại dòng " + (i + 1) + "');</script>";
                                    return RedirectToAction("Index", "ShowPeriod");
                                }

                                var Check_ThoiHan = db_context.ThoiHanBHLDDKs.Where(x => x.NhanSuID == NV.ID).FirstOrDefault();
                                if (Check_ThoiHan == null)
                                {
                                    var DinhBien_NV = db_context.DinhBienBHLDDKs.Where(x => x.PhongBanID == Check_PB.IDPhongBan && x.PhanXuong == Check_PhanXuong.IDPX && x.ToLV == CheckVTT.IDT && x.ViTriLamViec == Check_ViTri.IDVT).FirstOrDefault();
                                    if (DinhBien_NV == null)
                                    {
                                        TempData["msgError"] = "<script>alert('Có lỗi khi import: Vui lòng kiểm tra vị trí không có trong định biên tại dòng " + (i + 1) + "');</script>";
                                        return RedirectToAction("Index", "ShowPeriod");
                                    }
                                    else
                                    {
                                        if (DinhBien_NV.PheDuyet_ID == 0)
                                        {
                                            TempData["msgError"] = "<script>alert('Định biên chưa được phê duyệt. Vui lòng liên hệ P. ATMT');</script>";
                                            return RedirectToAction("Index", "ShowPeriod");
                                        }
                                    }

                                    System.Data.Entity.Core.Objects.ObjectParameter returnIDTHDK = new System.Data.Entity.Core.Objects.ObjectParameter("IDTHDK", typeof(int));
                                    db_context.ThoiHanBHLDDK_insertDS(NV.ID, NV.NgayVaoLam, Check_PB.IDPhongBan, Check_PhanXuong.IDPX, CheckVTT.IDT, Check_ViTri.IDVT, null, 1, returnIDTHDK);
                                    int IDTHDK = Convert.ToInt32(returnIDTHDK.Value);
                                    // Kiểm tra định viên vị trí BP/NM

                                    // Update định biên cho CBNV
                                    db_context.ThoiHanBHLDDK_update_db(IDTHDK, DinhBien_NV.IDDBDK);
                                    //Kiểm tra CBNV mới nhận việc
                                    var CBNV_NV = db_context.DinhBienNVs.Where(x => x.MaNV == NhanVien && x.TinhTrangID == 1 || x.MaNV == NhanVien && x.TinhTrangID == 2).FirstOrDefault();
                                    if (CBNV_NV == null)
                                    {
                                        db_context.ThoiHanBHLDDK_delete(IDTHDK);
                                        TempData["msgError"] = "<script>alert(' Vui lòng kiểm tra dữ liệu nhân viên mới tại dòng: " + (i + 1) + "');</script>";
                                        return RedirectToAction("Index", "ShowPeriod");
                                    }

                                    // Update mũ BHLĐ
                                    var DinhBien_NVM_CT = db_context.BHLĐXuat.Where(x => x.BDNVID == CBNV_NV.IDBDNV && x.BHLDID == 17).FirstOrDefault();
                                    if (DinhBien_NVM_CT != null)
                                    {
                                        if (DinhBien_NVM_CT.BHLDID == 17)
                                        {
                                            if (DinhBien_NVM_CT.Size == 7)
                                            {
                                                db_context.BHLĐXuat_update(DinhBien_NVM_CT.IDBHLDX, 85, DinhBien_NVM_CT.Soluong, null);

                                            }
                                            else if (DinhBien_NVM_CT.Size == 8)
                                            {
                                                db_context.BHLĐXuat_update(DinhBien_NVM_CT.IDBHLDX, 86, DinhBien_NVM_CT.Soluong, null);
                                            }
                                            else if (DinhBien_NVM_CT.Size == 9)
                                            {
                                                db_context.BHLĐXuat_update(DinhBien_NVM_CT.IDBHLDX, 87, DinhBien_NVM_CT.Soluong, null);
                                            }
                                            else if (DinhBien_NVM_CT.Size == 10)
                                            {
                                                db_context.BHLĐXuat_update(DinhBien_NVM_CT.IDBHLDX, 83, DinhBien_NVM_CT.Soluong, null);
                                            }
                                            else if (DinhBien_NVM_CT.Size == 11)
                                            {
                                                db_context.BHLĐXuat_update(DinhBien_NVM_CT.IDBHLDX, 94, DinhBien_NVM_CT.Soluong, null);
                                            }
                                            else if (DinhBien_NVM_CT.Size == 12)
                                            {
                                                db_context.BHLĐXuat_update(DinhBien_NVM_CT.IDBHLDX, 82, DinhBien_NVM_CT.Soluong, null);
                                            }
                                            else if (DinhBien_NVM_CT.Size == 13)
                                            {
                                                db_context.BHLĐXuat_update(DinhBien_NVM_CT.IDBHLDX, 89, DinhBien_NVM_CT.Soluong, null);
                                            }
                                            else if (DinhBien_NVM_CT.Size == 35)
                                            {
                                                db_context.BHLĐXuat_update(DinhBien_NVM_CT.IDBHLDX, 103, DinhBien_NVM_CT.Soluong, null);
                                            }
                                        }
                                    }
                                    //Kiểm định biên vị trí BP/NM chi tiết
                                    var DinhBien_BPNM_CT = db_context.DinhBienBHLDDKCTs.Where(x => x.DBDKID == DinhBien_NV.IDDBDK).ToList();
                                    int size1 = 0;
                                    int size2 = 0;
                                    foreach (var item2 in DinhBien_BPNM_CT)
                                    {
                                        // Update định biên chi tiết cho CBNV
                                        var DinhBien_NV_CT = db_context.BHLĐXuat.Where(x => x.BDNVID == CBNV_NV.IDBDNV && x.BHLDID == item2.BHLDID).FirstOrDefault();
                                        if (DinhBien_NV_CT != null)
                                        { // Định biên chưa cập nhật
                                            DateTime THNT = (DateTime)CBNV_NV.NgayXuat;
                                            // Định biên đã cập nhật
                                            DateTime TTHNTT = THNT.AddMonths((int)item2.ThoiHan);

                                            db_context.ThoiHanBHLDDKCT_insert(IDTHDK, item2.BHLDID, item2.ThoiHan, THNT, TTHNTT, item2.SoLuong, DinhBien_NV_CT.Size, 1, null);
                                            if (DinhBien_NV_CT.Size != null)
                                            {
                                                var checl_size = db_context.Sizes.Where(x => x.IDSize == DinhBien_NV_CT.Size).FirstOrDefault();
                                                if (checl_size.TBID == 1)
                                                {
                                                    size1 = checl_size.IDSize;
                                                }
                                                else if (checl_size.TBID == 2)
                                                {
                                                    size2 = checl_size.IDSize;
                                                }
                                            }


                                        }
                                        else
                                        {
                                            if (item2.BHLDID == 19 || item2.BHLDID == 18)
                                            {
                                                if (size2 != 0)
                                                {

                                                    db_context.ThoiHanBHLDDKCT_insert(IDTHDK, item2.BHLDID, 24, null, null, item2.SoLuong, size2, 1, null);
                                                }
                                                else
                                                {
                                                    db_context.ThoiHanBHLDDKCT_insert(IDTHDK, item2.BHLDID, 24, null, null, item2.SoLuong, null, 1, null);
                                                }
                                            }
                                            else if (item2.BHLDID == 5)
                                            {
                                                if (size2 != 0)
                                                {
                                                    db_context.ThoiHanBHLDDKCT_insert(IDTHDK, item2.BHLDID, item2.ThoiHan, null, null, item2.SoLuong, size2, 1, null);
                                                }
                                                else
                                                {
                                                    db_context.ThoiHanBHLDDKCT_insert(IDTHDK, item2.BHLDID, item2.ThoiHan, null, null, item2.SoLuong, null, 1, null);
                                                }
                                            }
                                            else if (item2.BHLDID == 20)
                                            {
                                                if (size1 != 0)
                                                {
                                                    db_context.ThoiHanBHLDDKCT_insert(IDTHDK, item2.BHLDID, item2.ThoiHan, null, null, item2.SoLuong, size1, 1, null);
                                                }
                                                else
                                                {
                                                    db_context.ThoiHanBHLDDKCT_insert(IDTHDK, item2.BHLDID, item2.ThoiHan, null, null, item2.SoLuong, null, 1, null);
                                                }
                                            }
                                            else if (item2.BHLDID == 66)
                                            {
                                                if (size1 != 0)
                                                {
                                                    db_context.ThoiHanBHLDDKCT_insert(IDTHDK, item2.BHLDID, item2.ThoiHan, null, null, item2.SoLuong, size1, 1, null);
                                                }
                                                else
                                                {
                                                    db_context.ThoiHanBHLDDKCT_insert(IDTHDK, item2.BHLDID, item2.ThoiHan, null, null, item2.SoLuong, null, 1, null);
                                                }
                                            }
                                            else if (item2.BHLDID != 66 && item2.BHLDID != 20 && item2.BHLDID != 19)
                                            {
                                                db_context.ThoiHanBHLDDKCT_insert(IDTHDK, item2.BHLDID, item2.ThoiHan, null, null, item2.SoLuong, null, 1, null);
                                            }

                                        }
                                    }

                                    var TH_CT = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == IDTHDK).ToList();
                                    foreach (var item in TH_CT)
                                    {
                                        if (item.BHLDID == 19 || item.BHLDID == 18)
                                        {

                                            var Check_NM = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == IDTHDK && x.BHLDID == 1
                                                                                               || x.THDKID == IDTHDK && x.BHLDID == 2).FirstOrDefault();
                                            if (Check_NM.NgayNV != null)
                                            {
                                                if (Check_NM.NgayNV.HasValue)
                                                {
                                                    DateTime THN = Check_NM.NgayNV.Value;
                                                    DateTime futureDate = THN.AddMonths(1);
                                                    if (futureDate.Month >= 2 && futureDate.Month <= 8)
                                                    {
                                                        DateTime THNTT = new DateTime(futureDate.Year, 9, 1);
                                                        db_context.ThoiHanBHLDDKCT_updateTHNTT(item.IDTHDDKCT, null, THNTT);
                                                    }
                                                    else
                                                    {
                                                        DateTime THNTT = futureDate;
                                                        db_context.ThoiHanBHLDDKCT_updateTHNTT(item.IDTHDDKCT, null, THNTT);
                                                    }

                                                }
                                                else
                                                {
                                                    DateTime today = DateTime.Now;
                                                    DateTime futureDate = today.AddMonths(1);

                                                    if (futureDate.Month >= 2 && futureDate.Month <= 8)
                                                    {
                                                        DateTime THNTT = new DateTime(futureDate.Year, 9, 1);
                                                        db_context.ThoiHanBHLDDKCT_updateTHNTT(item.IDTHDDKCT, DateTime.MinValue, THNTT);
                                                    }
                                                    else
                                                    {
                                                        DateTime THNTT = futureDate;
                                                        db_context.ThoiHanBHLDDKCT_updateTHNTT(item.IDTHDDKCT, DateTime.MinValue, THNTT);
                                                    }
                                                }

                                            }
                                        }

                                        else if (item.BHLDID == 79)
                                        {
                                            //Lũy kế thời hạn dây giày BHLĐ
                                            var Check_NM = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == IDTHDK && x.BHLDID == 1
                                                                                               || x.THDKID == IDTHDK && x.BHLDID == 2).FirstOrDefault();
                                            if (Check_NM.NgayNV != null)
                                            {
                                                DateTime THN = (DateTime)Check_NM.NgayNV;
                                                DateTime THNTT = THN.AddMonths((int)item.ThoiHan);
                                                db_context.ThoiHanBHLDDKCT_updateTHNTT(item.IDTHDDKCT, THN, THNTT);
                                            }
                                        }
                                        else if (item.BHLDID == 80)
                                        {
                                            //Lũy kế thời hạn dây mũ

                                            var Check_NM = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == IDTHDK && x.BHLDID == 81
                                                                                                || x.THDKID == IDTHDK && x.BHLDID == 82
                                                                                                || x.THDKID == IDTHDK && x.BHLDID == 83
                                                                                                || x.THDKID == IDTHDK && x.BHLDID == 85
                                                                                                || x.THDKID == IDTHDK && x.BHLDID == 86
                                                                                                || x.THDKID == IDTHDK && x.BHLDID == 87
                                                                                                || x.THDKID == IDTHDK && x.BHLDID == 89
                                                                                                || x.THDKID == IDTHDK && x.BHLDID == 103).FirstOrDefault();
                                            if (Check_NM.NgayNV != null)
                                            {
                                                DateTime THN = (DateTime)Check_NM.NgayNV;
                                                DateTime THNTT = THN.AddMonths((int)item.ThoiHan);
                                                db_context.ThoiHanBHLDDKCT_updateTHNTT(item.IDTHDDKCT, THN, THNTT);
                                            }

                                        }
                                    }

                                    TempData["msgSuccess"] = "<script>alert('Import dữ liệu thành công " + dtc + " dòng');</script>";
                                }

                            }
                        }
                        else if (_DO.LoạiCN == 2)
                        {
                            for (int i = 7; i < dt.Rows.Count; i++)
                            {
                                dtc++;
                                string NhanVien = dt.Rows[i][0].ToString().Trim();
                                var NV = db_context.NhanViens.Where(x => x.MaNV == NhanVien).FirstOrDefault();
                                if (NV == null)
                                {
                                    TempData["msgError"] = "<script>alert('Có lỗi khi import: Vui lòng kiểm tra thông tin CBNV: " + NhanVien + ". Tại dòng " + (i + 1) + "');</script>";
                                    return RedirectToAction("Index", "ShowPeriod");
                                }

                                string PhongBan = dt.Rows[i][2].ToString().Trim();
                                var Check_PB = db_context.PhongBans.Where(x => x.TenPhongBan == PhongBan).FirstOrDefault();
                                if (Check_PB == null)
                                {
                                    TempData["msgError"] = "<script>alert('Có lỗi khi import: Vui lòng kiểm tra BP/NM: " + PhongBan + ". Tại dòng " + (i + 1) + "');</script>";
                                    return RedirectToAction("Index", "ShowPeriod");
                                }
                                var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).FirstOrDefault();
                                var pbt = db_context.PhongBans.Where(x => x.IDPhongBan == nd.NhanVien.IDPhongBan).FirstOrDefault();
                                if (nd.IDQuyen != 1 && nd.IDQuyen != 8)
                                {
                                    if (Check_PB.IDPhongBan != nd.BDAID && Check_PB.IDPhongBan != pbt.IDPhongBan)
                                    {
                                        TempData["msgError"] = "<script>alert('Có lỗi khi import: Vui lòng kiểm tra thông tin CBNV: " + NhanVien + ". Tại dòng " + (i + 1) + "');</script>";
                                        return RedirectToAction("Index", "ShowPeriod");
                                    }
                                }
                                string PhanXuong = dt.Rows[i][3].ToString().Trim();
                                var Check_PhanXuong = db_context.PhanXuongTheoDinhBiens.Where(x => x.TenPhanXuong == PhanXuong).FirstOrDefault();
                                if (Check_PhanXuong == null)
                                {
                                    TempData["msgError"] = "<script>alert('Có lỗi khi import: Vui lòng kiểm tra phân xưởng: " + PhanXuong + ". Tại dòng " + (i + 1) + "');</script>";
                                    return RedirectToAction("Index", "ShowPeriod");
                                }

                                string ToLamViec = dt.Rows[i][4].ToString().Trim();
                                var CheckVTT = db_context.ToTheoDinhBiens.Where(x => x.TenTo == ToLamViec).FirstOrDefault();
                                if (CheckVTT == null)
                                {
                                    TempData["msgError"] = "<script>alert('Có lỗi khi import: Vui lòng kiểm tra tổ: " + ToLamViec + ". Tại dòng " + (i + 1) + "');</script>";
                                    return RedirectToAction("Index", "ShowPeriod");
                                }

                                string ViTri = dt.Rows[i][5].ToString().Trim();
                                var Check_ViTri = db_context.ViTriTheoDinhBiens.Where(x => x.TenViTri == ViTri).FirstOrDefault();
                                if (Check_ViTri == null)
                                {
                                    TempData["msgError"] = "<script>alert('Có lỗi khi import: Vui lòng kiểm tra vị trí: " + ViTri + ". Tại dòng " + (i + 1) + "');</script>";
                                    return RedirectToAction("Index", "ShowPeriod");
                                }

                                var Check_ThoiHan = db_context.ThoiHanBHLDDKs.Where(x => x.NhanSuID == NV.ID).FirstOrDefault();
                                if (Check_ThoiHan == null)
                                {
                                    TempData["msgError"] = "<script>alert('Có lỗi khi import: Vui lòng kiểm tra thời hạn CBNV tại: " + (i + 1) + "');</script>";
                                    return RedirectToAction("Index", "ShowPeriod");
                                }
                                db_context.ThoiHanBHLDDK_update(Check_ThoiHan.IDTHDK, NV.ID, NV.NgayVaoLam, Check_PB.IDPhongBan, Check_PhanXuong.IDPX, CheckVTT.IDT, Check_ViTri.IDVT, Check_ThoiHan.DBDKID);
                                if (nd.IDQuyen == 1 || nd.IDQuyen == 8 || nd.IDQuyen == 16)
                                {
                                    db_context.ThoiHanBHLDDK_updatePD(Check_ThoiHan.IDTHDK, 1);
                                }
                                else
                                {
                                    db_context.ThoiHanBHLDDK_updatePD(Check_ThoiHan.IDTHDK, 0);

                                }

                                // Kiểm tra định viên vị trí BP/NM
                                var DinhBien_NV = db_context.DinhBienBHLDDKs.Where(x => x.PhongBanID == Check_PB.IDPhongBan && x.PhanXuong == Check_PhanXuong.IDPX && x.ToLV == CheckVTT.IDT && x.ViTriLamViec == Check_ViTri.IDVT).FirstOrDefault();
                                //var DinhBien_NV22 = db_context.DinhBienBHLDDKs.Where(x => x.PhongBanID == Check_PB.IDPhongBan && x.PhanXuong == Check_PhanXuong.IDPX && x.ToLV == CheckVTT.IDT && x.ViTriLamViec == Check_ViTri.IDVT);
                                if (DinhBien_NV == null)
                                {
                                    TempData["msgError"] = "<script>alert('Có lỗi khi import: Vui lòng kiểm tra vị trí không có trong định biên tại dòng " + (i + 1) + "');</script>";
                                    return RedirectToAction("Index", "ShowPeriod");
                                }
                                else
                                {
                                    if (DinhBien_NV.PheDuyet_ID == 0)
                                    {
                                        TempData["msgError"] = "<script>alert('Định biên chưa được phê duyệt. Vui lòng liên hệ P. ATMT');</script>";
                                        return RedirectToAction("Index", "ShowPeriod");
                                    }
                                }
                                // Update định biên cho CBNV
                                db_context.ThoiHanBHLDDK_update_db(Check_ThoiHan.IDTHDK, DinhBien_NV.IDDBDK);

                                // Update mũ BHLĐ
                                var DinhBien_NV_CT = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == Check_ThoiHan.IDTHDK && x.BHLDID == 17).FirstOrDefault();
                                //var DinhBien_CP = db_context.DinhBienBHLDDKCTs.Where(x => x.DBDKID == DinhBien_NV.).LastOrDefault();

                                if (DinhBien_NV_CT != null)
                                {
                                    if (DinhBien_NV_CT.BHLDID == 17)
                                    {
                                        if (DinhBien_NV_CT.Size == 7)
                                        {
                                            if (DinhBien_NV_CT.ThoiHanNTT == null && DinhBien_NV_CT.NgayNV == null)
                                            {


                                                db_context.ThoiHanBHLDDKCT_update(DinhBien_NV_CT.IDTHDDKCT, 85, DinhBien_NV_CT.ThoiHan, null, null, DinhBien_NV_CT.SoLuong, null, 1, null);
                                            }
                                            else
                                            {
                                                // Định biên chưa cập nhật
                                                DateTime TH = (DateTime)DinhBien_NV_CT.ThoiHanNTT;
                                                DateTime THNT = TH.AddMonths(-(int)DinhBien_NV_CT.ThoiHan);
                                                // Định biên đã cập nhật
                                                DateTime TTHNTT = THNT.AddMonths((int)DinhBien_NV_CT.ThoiHan);

                                                db_context.ThoiHanBHLDDKCT_update(DinhBien_NV_CT.IDTHDDKCT, 85, DinhBien_NV_CT.ThoiHan, THNT, TTHNTT, DinhBien_NV_CT.SoLuong, null, 1, null);
                                            }

                                        }
                                        else if (DinhBien_NV_CT.Size == 8)
                                        {
                                            if (DinhBien_NV_CT.ThoiHanNTT == null && DinhBien_NV_CT.NgayNV == null)
                                            {
                                                db_context.ThoiHanBHLDDKCT_update(DinhBien_NV_CT.IDTHDDKCT, 86, DinhBien_NV_CT.ThoiHan, null, null, DinhBien_NV_CT.SoLuong, null, 1, null);
                                            }
                                            else
                                            {
                                                // Định biên chưa cập nhật
                                                DateTime TH = (DateTime)DinhBien_NV_CT.ThoiHanNTT;
                                                DateTime THNT = TH.AddMonths(-(int)DinhBien_NV_CT.ThoiHan);
                                                // Định biên đã cập nhật
                                                DateTime TTHNTT = THNT.AddMonths((int)DinhBien_NV_CT.ThoiHan);

                                                db_context.ThoiHanBHLDDKCT_update(DinhBien_NV_CT.IDTHDDKCT, 86, DinhBien_NV_CT.ThoiHan, THNT, TTHNTT, DinhBien_NV_CT.SoLuong, null, 1, null);
                                            }

                                        }
                                        else if (DinhBien_NV_CT.Size == 9)
                                        {
                                            if (DinhBien_NV_CT.ThoiHanNTT == null && DinhBien_NV_CT.NgayNV == null)
                                            {

                                                db_context.ThoiHanBHLDDKCT_update(DinhBien_NV_CT.IDTHDDKCT, 87, DinhBien_NV_CT.ThoiHan, null, null, DinhBien_NV_CT.SoLuong, null, 1, null);
                                            }
                                            else
                                            {
                                                // Định biên chưa cập nhật
                                                DateTime TH = (DateTime)DinhBien_NV_CT.ThoiHanNTT;
                                                DateTime THNT = TH.AddMonths(-(int)DinhBien_NV_CT.ThoiHan);
                                                // Định biên đã cập nhật
                                                DateTime TTHNTT = THNT.AddMonths((int)DinhBien_NV_CT.ThoiHan);

                                                db_context.ThoiHanBHLDDKCT_update(DinhBien_NV_CT.IDTHDDKCT, 87, DinhBien_NV_CT.ThoiHan, THNT, TTHNTT, DinhBien_NV_CT.SoLuong, null, 1, null);
                                            }


                                        }
                                        else if (DinhBien_NV_CT.Size == 10)
                                        {
                                            if (DinhBien_NV_CT.ThoiHanNTT == null && DinhBien_NV_CT.NgayNV == null)
                                            {

                                                db_context.ThoiHanBHLDDKCT_update(DinhBien_NV_CT.IDTHDDKCT, 83, DinhBien_NV_CT.ThoiHan, null, null, DinhBien_NV_CT.SoLuong, null, 1, null);
                                            }
                                            else
                                            {
                                                // Định biên chưa cập nhật
                                                DateTime TH = (DateTime)DinhBien_NV_CT.ThoiHanNTT;
                                                DateTime THNT = TH.AddMonths(-(int)DinhBien_NV_CT.ThoiHan);
                                                // Định biên đã cập nhật
                                                DateTime TTHNTT = THNT.AddMonths((int)DinhBien_NV_CT.ThoiHan);

                                                db_context.ThoiHanBHLDDKCT_update(DinhBien_NV_CT.IDTHDDKCT, 83, DinhBien_NV_CT.ThoiHan, THNT, TTHNTT, DinhBien_NV_CT.SoLuong, null, 1, null);
                                            }

                                        }
                                        else if (DinhBien_NV_CT.Size == 11)
                                        {
                                            if (DinhBien_NV_CT.ThoiHanNTT == null && DinhBien_NV_CT.NgayNV == null)
                                            {

                                                db_context.ThoiHanBHLDDKCT_update(DinhBien_NV_CT.IDTHDDKCT, 94, DinhBien_NV_CT.ThoiHan, null, null, DinhBien_NV_CT.SoLuong, null, 1, null);
                                            }
                                            else
                                            {
                                                // Định biên chưa cập nhật
                                                DateTime TH = (DateTime)DinhBien_NV_CT.ThoiHanNTT;
                                                DateTime THNT = TH.AddMonths(-(int)DinhBien_NV_CT.ThoiHan);
                                                // Định biên đã cập nhật
                                                DateTime TTHNTT = THNT.AddMonths((int)DinhBien_NV_CT.ThoiHan);

                                                db_context.ThoiHanBHLDDKCT_update(DinhBien_NV_CT.IDTHDDKCT, 94, DinhBien_NV_CT.ThoiHan, THNT, TTHNTT, DinhBien_NV_CT.SoLuong, null, 1, null);
                                            }

                                        }
                                        else if (DinhBien_NV_CT.Size == 12)
                                        {
                                            if (DinhBien_NV_CT.ThoiHanNTT == null && DinhBien_NV_CT.NgayNV == null)
                                            {


                                                db_context.ThoiHanBHLDDKCT_update(DinhBien_NV_CT.IDTHDDKCT, 82, DinhBien_NV_CT.ThoiHan, null, null, DinhBien_NV_CT.SoLuong, null, 1, null);
                                            }
                                            else
                                            {
                                                // Định biên chưa cập nhật
                                                DateTime TH = (DateTime)DinhBien_NV_CT.ThoiHanNTT;
                                                DateTime THNT = TH.AddMonths(-(int)DinhBien_NV_CT.ThoiHan);
                                                // Định biên đã cập nhật
                                                DateTime TTHNTT = THNT.AddMonths((int)DinhBien_NV_CT.ThoiHan);

                                                db_context.ThoiHanBHLDDKCT_update(DinhBien_NV_CT.IDTHDDKCT, 82, DinhBien_NV_CT.ThoiHan, THNT, TTHNTT, DinhBien_NV_CT.SoLuong, null, 1, null);
                                            }

                                        }
                                        else if (DinhBien_NV_CT.Size == 13)
                                        {
                                            if (DinhBien_NV_CT.ThoiHanNTT == null && DinhBien_NV_CT.NgayNV == null)
                                            {


                                                db_context.ThoiHanBHLDDKCT_update(DinhBien_NV_CT.IDTHDDKCT, 89, DinhBien_NV_CT.ThoiHan, null, null, DinhBien_NV_CT.SoLuong, null, 1, null);
                                            }
                                            else
                                            {
                                                // Định biên chưa cập nhật
                                                DateTime TH = (DateTime)DinhBien_NV_CT.ThoiHanNTT;
                                                DateTime THNT = TH.AddMonths(-(int)DinhBien_NV_CT.ThoiHan);
                                                // Định biên đã cập nhật
                                                DateTime TTHNTT = THNT.AddMonths((int)DinhBien_NV_CT.ThoiHan);

                                                db_context.ThoiHanBHLDDKCT_update(DinhBien_NV_CT.IDTHDDKCT, 89, DinhBien_NV_CT.ThoiHan, THNT, TTHNTT, DinhBien_NV_CT.SoLuong, null, 1, null);
                                            }

                                        }
                                    }

                                }
                                //Kiểm định biên vị trí BP/NM chi tiết
                                var DinhBien_BPNM_CT = db_context.DinhBienBHLDDKCTs.Where(x => x.DBDKID == DinhBien_NV.IDDBDK).ToList();
                                // Kiểm tra trang bị BHLĐ
                                var DinhBien_TH = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == Check_ThoiHan.IDTHDK).ToList();

                                foreach (var item in DinhBien_TH)
                                {
                                    var Check_TB = db_context.DinhBienBHLDDKCTs.Where(x => x.DBDKID == DinhBien_NV.IDDBDK && x.BHLDID == item.BHLDID).FirstOrDefault();


                                    if (Check_TB == null && item.BHLDID != 17)
                                    {
                                        db_context.ThoiHanBHLDDKCT_update(item.IDTHDDKCT, item.BHLDID, item.ThoiHan, item.NgayNV, item.ThoiHanNTT, item.SoLuong, item.Size, 2, item.GhiChu);
                                    }

                                }

                                //cập nhật định biên vị trí BP/NM chi tiết
                                foreach (var item2 in DinhBien_BPNM_CT)
                                {
                                    var DinhBien_NV_CT1 = db_context.ThoiHanBHLDDKCTs.FirstOrDefault(x => x.THDKID == Check_ThoiHan.IDTHDK && x.BHLDID == item2.BHLDID);

                                    if (DinhBien_NV_CT1 != null)
                                    {

                                        if (DinhBien_NV_CT1.NgayNV != null && DinhBien_NV_CT1.ThoiHanNTT != null)
                                        {

                                            // Định biên chưa cập nhật
                                            DateTime TH = (DateTime)DinhBien_NV_CT1.ThoiHanNTT;
                                            DateTime THNT = TH.AddMonths(-(int)DinhBien_NV_CT1.ThoiHan);
                                            // Định biên đã cập nhật
                                            DateTime TTHNTT = THNT.AddMonths((int)item2.ThoiHan);

                                            if (item2.BHLDID == 19 || item2.BHLDID == 18)
                                            {

                                                if (TTHNTT.Month >= 2 && TTHNTT.Month <= 8)
                                                {
                                                    DateTime THNTT = new DateTime(TTHNTT.Year, 9, 1);
                                                    db_context.ThoiHanBHLDDKCT_update(DinhBien_NV_CT1.IDTHDDKCT, item2.BHLDID, item2.ThoiHan, THNT, THNTT, item2.SoLuong, DinhBien_NV_CT1.Size, 1, null);
                                                }
                                                else
                                                {
                                                    db_context.ThoiHanBHLDDKCT_update(DinhBien_NV_CT1.IDTHDDKCT, item2.BHLDID, item2.ThoiHan, THNT, TTHNTT, item2.SoLuong, DinhBien_NV_CT1.Size, 1, null);
                                                }

                                            }
                                            else
                                            {

                                                db_context.ThoiHanBHLDDKCT_update(DinhBien_NV_CT1.IDTHDDKCT, item2.BHLDID, item2.ThoiHan, THNT, TTHNTT, item2.SoLuong, DinhBien_NV_CT1.Size, 1, null);
                                                //DinhBien_NV_CT1.SoLuong = item2.SoLuong;
                                                //DinhBien_NV_CT1.ThoiHan = item2.ThoiHan;
                                                //DinhBien_NV_CT1.ThoiHanNTT = TTHNTT;
                                                //DinhBien_NV_CT1.BHLDID = item2.BHLDID;
                                                //DinhBien_NV_CT1.NgayNV = THNT;
                                                //DinhBien_NV_CT1.IDSD = 1;
                                                //db_context.ThoiHanBHLDDKCTs.AddOrUpdate(DinhBien_NV_CT1);
                                                //db_context.SaveChanges();

                                            }



                                        }
                                        else
                                        {

                                            DateTime TTHNTT = DateTime.Now;

                                            if (item2.BHLDID == 19 || item2.BHLDID == 18)
                                            {

                                                if (TTHNTT.Month >= 2 && TTHNTT.Month <= 8)
                                                {
                                                    DateTime THNTT = new DateTime(TTHNTT.Year, 9, 1);
                                                    db_context.ThoiHanBHLDDKCT_update(DinhBien_NV_CT1.IDTHDDKCT, item2.BHLDID, item2.ThoiHan, null, THNTT, item2.SoLuong, DinhBien_NV_CT1.Size, 1, null);
                                                }
                                                else
                                                {
                                                    db_context.ThoiHanBHLDDKCT_update(DinhBien_NV_CT1.IDTHDDKCT, item2.BHLDID, item2.ThoiHan, null, TTHNTT, item2.SoLuong, DinhBien_NV_CT1.Size, 1, null);
                                                }

                                            }
                                            else
                                            {
                                                if (DinhBien_NV_CT1.Size != null)
                                                {
                                                    db_context.ThoiHanBHLDDKCT_update(DinhBien_NV_CT1.IDTHDDKCT, item2.BHLDID, item2.ThoiHan, null, null, item2.SoLuong, DinhBien_NV_CT1.Size, 1, null);
                                                }
                                                else
                                                {
                                                    db_context.ThoiHanBHLDDKCT_update(DinhBien_NV_CT1.IDTHDDKCT, item2.BHLDID, item2.ThoiHan, null, null, item2.SoLuong, null, 1, null);
                                                }
                                            }



                                        }
                                    }
                                    else
                                    {
                                        if (item2.BHLDID == 19 || item2.BHLDID == 18)
                                        {

                                            var Check_NM = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == Check_ThoiHan.IDTHDK && x.BHLDID == 1
                                                                                               || x.THDKID == Check_ThoiHan.IDTHDK && x.BHLDID == 2).FirstOrDefault();
                                            if (Check_NM != null)
                                            {
                                                if (Check_NM.NgayNV != null)
                                                {
                                                    if (Check_NM.NgayNV.HasValue)
                                                    {
                                                        DateTime THN = DateTime.Now;
                                                        DateTime futureDate = THN;
                                                        if (futureDate.Month >= 2 && futureDate.Month <= 8)
                                                        {
                                                            DateTime THNTT = new DateTime(futureDate.Year, 9, 1);
                                                            db_context.ThoiHanBHLDDKCT_insert(Check_ThoiHan.IDTHDK, item2.BHLDID, item2.ThoiHan, null, THNTT, item2.SoLuong, null, 1, null);
                                                        }
                                                        else
                                                        {
                                                            DateTime THNTT = futureDate;
                                                            db_context.ThoiHanBHLDDKCT_insert(Check_ThoiHan.IDTHDK, item2.BHLDID, item2.ThoiHan, null, THNTT, item2.SoLuong, null, 1, null);
                                                        }

                                                    }
                                                    else
                                                    {
                                                        DateTime THN = DateTime.Now;
                                                        DateTime futureDate = THN;

                                                        if (futureDate.Month >= 2 && futureDate.Month <= 8)
                                                        {
                                                            DateTime THNTT = new DateTime(futureDate.Year, 9, 1);
                                                            db_context.ThoiHanBHLDDKCT_insert(Check_ThoiHan.IDTHDK, item2.BHLDID, item2.ThoiHan, null, THNTT, item2.SoLuong, null, 1, null);
                                                        }
                                                        else
                                                        {
                                                            DateTime THNTT = futureDate;
                                                            db_context.ThoiHanBHLDDKCT_insert(Check_ThoiHan.IDTHDK, item2.BHLDID, item2.ThoiHan, null, THNTT, item2.SoLuong, null, 1, null);
                                                        }
                                                    }

                                                }
                                            }
                                            else
                                            {
                                                DateTime THN = DateTime.Now;
                                                DateTime futureDate = THN;

                                                if (futureDate.Month >= 2 && futureDate.Month <= 8)
                                                {
                                                    DateTime THNTT = new DateTime(futureDate.Year, 9, 1);
                                                    db_context.ThoiHanBHLDDKCT_insert(Check_ThoiHan.IDTHDK, item2.BHLDID, item2.ThoiHan, null, THNTT, item2.SoLuong, null, 1, null);
                                                }
                                                else
                                                {
                                                    DateTime THNTT = futureDate;
                                                    db_context.ThoiHanBHLDDKCT_insert(Check_ThoiHan.IDTHDK, item2.BHLDID, item2.ThoiHan, null, THNTT, item2.SoLuong, null, 1, null);
                                                }
                                            }

                                        }
                                        else
                                        {
                                            var DinhBien_NV_CT_1 = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == Check_ThoiHan.IDTHDK).FirstOrDefault();
                                            db_context.ThoiHanBHLDDKCT_insert(Check_ThoiHan.IDTHDK, item2.BHLDID, item2.ThoiHan, null, null, item2.SoLuong, null, 1, null);
                                        }


                                    }
                                }



                                ////cập nhật thời hạn trang bị BHLĐ (Quần áo, giày, mũ)
                                //var DinhBien_NV_CT2 = db_context.DinhBienBHLDDKCTs.Where(x => x.DBDKID == DinhBien_NV.IDDBDK).ToList();

                                //foreach (var item in DinhBien_NV_CT2)
                                //{
                                //    //Cập nhật thời hạn quần áo
                                //    var CN_QA = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == Check_ThoiHan.IDTHDK && x.BHLDID == 8 && x.IDSD == 1
                                //                                                      || x.THDKID == Check_ThoiHan.IDTHDK && x.BHLDID == 5 && x.IDSD == 1
                                //                                                      || x.THDKID == Check_ThoiHan.IDTHDK && x.BHLDID == 6 && x.IDSD == 1
                                //                                                      || x.THDKID == Check_ThoiHan.IDTHDK && x.BHLDID == 9 && x.IDSD == 1
                                //                                                      || x.THDKID == Check_ThoiHan.IDTHDK && x.BHLDID == 10 && x.IDSD == 1
                                //                                                      || x.THDKID == Check_ThoiHan.IDTHDK && x.BHLDID == 11 && x.IDSD == 1
                                //                                                      || x.THDKID == Check_ThoiHan.IDTHDK && x.BHLDID == 12 && x.IDSD == 1
                                //                                                      || x.THDKID == Check_ThoiHan.IDTHDK && x.BHLDID == 13 && x.IDSD == 1
                                //                                                      || x.THDKID == Check_ThoiHan.IDTHDK && x.BHLDID == 25 && x.IDSD == 1).FirstOrDefault();
                                //    if (item.BHLDID == 8 && CN_QA != null)
                                //    {
                                //        if(CN_QA.ThoiHanNTT != null)
                                //        {
                                //            // Định biên chưa cập nhật
                                //            DateTime TH = (DateTime)CN_QA.ThoiHanNTT;
                                //            DateTime THNT = TH.AddMonths(-(int)CN_QA.ThoiHan);
                                //            // Định biên đã cập nhật
                                //            DateTime TTHNTT = THNT.AddMonths((int)item.ThoiHan);

                                //            var Check_ = db_context.DinhBienBHLDDKCTs.Where(x => x.DBDKID == DinhBien_NV.IDDBDK && x.BHLDID == item.BHLDID).FirstOrDefault();
                                //            if (Check_ != null)
                                //            {
                                //                db_context.ThoiHanBHLDDKCT_update(CN_QA.IDTHDDKCT, CN_QA.BHLDID, item.ThoiHan, THNT, TTHNTT, Check_.SoLuong, CN_QA.Size, 1, null);
                                //            }

                                //        }
                                //    }
                                //    else if (item.BHLDID == 5 && CN_QA != null)
                                //    {
                                //        if (CN_QA.ThoiHanNTT != null)
                                //        {
                                //            // Định biên chưa cập nhật
                                //            DateTime TH = (DateTime)CN_QA.ThoiHanNTT;
                                //            DateTime THNT = TH.AddMonths(-(int)CN_QA.ThoiHan);
                                //            // Định biên đã cập nhật
                                //            DateTime TTHNTT = THNT.AddMonths((int)item.ThoiHan);

                                //            var Check_ = db_context.DinhBienBHLDDKCTs.Where(x => x.DBDKID == DinhBien_NV.IDDBDK && x.BHLDID == item.BHLDID).FirstOrDefault();
                                //            if (Check_ != null)
                                //            {
                                //                db_context.ThoiHanBHLDDKCT_update(CN_QA.IDTHDDKCT, CN_QA.BHLDID, item.ThoiHan, THNT, TTHNTT, Check_.SoLuong, CN_QA.Size, 1, null);
                                //            }

                                //        }

                                //    }
                                //    else if (item.BHLDID == 6  && CN_QA != null)
                                //    {
                                //        if (CN_QA.ThoiHanNTT != null)
                                //        {
                                //            // Định biên chưa cập nhật
                                //            DateTime TH = (DateTime)CN_QA.ThoiHanNTT;
                                //            DateTime THNT = TH.AddMonths(-(int)CN_QA.ThoiHan);
                                //            // Định biên đã cập nhật
                                //            DateTime TTHNTT = THNT.AddMonths((int)item.ThoiHan);

                                //            var Check_ = db_context.DinhBienBHLDDKCTs.Where(x => x.DBDKID == DinhBien_NV.IDDBDK && x.BHLDID == item.BHLDID).FirstOrDefault();
                                //            if (Check_ != null)
                                //            {
                                //                db_context.ThoiHanBHLDDKCT_update(CN_QA.IDTHDDKCT, CN_QA.BHLDID, item.ThoiHan, THNT, TTHNTT, Check_.SoLuong, CN_QA.Size, 1, null);
                                //            }

                                //        }

                                //    }
                                //    else if (item.BHLDID == 9  && CN_QA != null)
                                //    {
                                //        if (CN_QA.ThoiHanNTT != null)
                                //        {
                                //            // Định biên chưa cập nhật
                                //            DateTime TH = (DateTime)CN_QA.ThoiHanNTT;
                                //            DateTime THNT = TH.AddMonths(-(int)CN_QA.ThoiHan);
                                //            // Định biên đã cập nhật
                                //            DateTime TTHNTT = THNT.AddMonths((int)item.ThoiHan);

                                //            var Check_ = db_context.DinhBienBHLDDKCTs.Where(x => x.DBDKID == DinhBien_NV.IDDBDK && x.BHLDID == item.BHLDID).FirstOrDefault();
                                //            if (Check_ != null)
                                //            {
                                //                db_context.ThoiHanBHLDDKCT_update(CN_QA.IDTHDDKCT, CN_QA.BHLDID, item.ThoiHan, THNT, TTHNTT, Check_.SoLuong, CN_QA.Size, 1, null);
                                //            }

                                //        }

                                //    }
                                //    else if (item.BHLDID == 10 && CN_QA != null)
                                //    {
                                //        if (CN_QA.ThoiHanNTT != null)
                                //        {
                                //            // Định biên chưa cập nhật
                                //            DateTime TH = (DateTime)CN_QA.ThoiHanNTT;
                                //            DateTime THNT = TH.AddMonths(-(int)CN_QA.ThoiHan);
                                //            // Định biên đã cập nhật
                                //            DateTime TTHNTT = THNT.AddMonths((int)item.ThoiHan);

                                //            var Check_ = db_context.DinhBienBHLDDKCTs.Where(x => x.DBDKID == DinhBien_NV.IDDBDK && x.BHLDID == item.BHLDID).FirstOrDefault();
                                //            if (Check_ != null)
                                //            {
                                //                db_context.ThoiHanBHLDDKCT_update(CN_QA.IDTHDDKCT, CN_QA.BHLDID, item.ThoiHan, THNT, TTHNTT, Check_.SoLuong, CN_QA.Size, 1, null);
                                //            }

                                //        }

                                //    }
                                //    else if (item.BHLDID == 11  && CN_QA != null)
                                //    {
                                //        if (CN_QA.ThoiHanNTT != null)
                                //        {
                                //            // Định biên chưa cập nhật
                                //            DateTime TH = (DateTime)CN_QA.ThoiHanNTT;
                                //            DateTime THNT = TH.AddMonths(-(int)CN_QA.ThoiHan);
                                //            // Định biên đã cập nhật
                                //            DateTime TTHNTT = THNT.AddMonths((int)item.ThoiHan);

                                //            var Check_ = db_context.DinhBienBHLDDKCTs.Where(x => x.DBDKID == DinhBien_NV.IDDBDK && x.BHLDID == item.BHLDID).FirstOrDefault();
                                //            if (Check_ != null)
                                //            {
                                //                db_context.ThoiHanBHLDDKCT_update(CN_QA.IDTHDDKCT, CN_QA.BHLDID, item.ThoiHan, THNT, TTHNTT, Check_.SoLuong, CN_QA.Size, 1, null);
                                //            }

                                //        }

                                //    }
                                //    else if (item.BHLDID == 12 && CN_QA != null)
                                //    {
                                //        if (CN_QA.ThoiHanNTT != null)
                                //        {
                                //            // Định biên chưa cập nhật
                                //            DateTime TH = (DateTime)CN_QA.ThoiHanNTT;
                                //            DateTime THNT = TH.AddMonths(-(int)CN_QA.ThoiHan);
                                //            // Định biên đã cập nhật
                                //            DateTime TTHNTT = THNT.AddMonths((int)item.ThoiHan);

                                //            var Check_ = db_context.DinhBienBHLDDKCTs.Where(x => x.DBDKID == DinhBien_NV.IDDBDK && x.BHLDID == item.BHLDID).FirstOrDefault();
                                //            if (Check_ != null)
                                //            {
                                //                db_context.ThoiHanBHLDDKCT_update(CN_QA.IDTHDDKCT, CN_QA.BHLDID, item.ThoiHan, THNT, TTHNTT, Check_.SoLuong, CN_QA.Size, 1, null);
                                //            }

                                //        }

                                //    }
                                //    else if (item.BHLDID == 13 && CN_QA != null)
                                //    {
                                //        if (CN_QA.ThoiHanNTT != null)
                                //        {
                                //            // Định biên chưa cập nhật
                                //            DateTime TH = (DateTime)CN_QA.ThoiHanNTT;
                                //            DateTime THNT = TH.AddMonths(-(int)CN_QA.ThoiHan);
                                //            // Định biên đã cập nhật
                                //            DateTime TTHNTT = THNT.AddMonths((int)item.ThoiHan);

                                //            var Check_ = db_context.DinhBienBHLDDKCTs.Where(x => x.DBDKID == DinhBien_NV.IDDBDK && x.BHLDID == item.BHLDID).FirstOrDefault();
                                //            if (Check_ != null)
                                //            {
                                //                db_context.ThoiHanBHLDDKCT_update(CN_QA.IDTHDDKCT, CN_QA.BHLDID, item.ThoiHan, THNT, TTHNTT, Check_.SoLuong, CN_QA.Size, 1, null);
                                //            }

                                //        }

                                //    }
                                //    else if (item.BHLDID == 25 && CN_QA != null)
                                //    {
                                //        if (CN_QA.ThoiHanNTT != null)
                                //        {
                                //            // Định biên chưa cập nhật
                                //            DateTime TH = (DateTime)CN_QA.ThoiHanNTT;
                                //            DateTime THNT = TH.AddMonths(-(int)CN_QA.ThoiHan);
                                //            // Định biên đã cập nhật
                                //            DateTime TTHNTT = THNT.AddMonths((int)item.ThoiHan);

                                //            var Check_ = db_context.DinhBienBHLDDKCTs.Where(x => x.DBDKID == DinhBien_NV.IDDBDK && x.BHLDID == item.BHLDID).FirstOrDefault();
                                //            if (Check_ != null)
                                //            {
                                //                db_context.ThoiHanBHLDDKCT_update(CN_QA.IDTHDDKCT, CN_QA.BHLDID, item.ThoiHan, THNT, TTHNTT, Check_.SoLuong, CN_QA.Size, 1, null);
                                //            }

                                //        }

                                //    }

                                //    //Cập nhật thời hạn mũ
                                //    var CN_Mu = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == Check_ThoiHan.IDTHDK && x.BHLDID == 82 && x.IDSD == 1
                                //                                                      || x.THDKID == Check_ThoiHan.IDTHDK && x.BHLDID == 83 && x.IDSD == 1
                                //                                                      || x.THDKID == Check_ThoiHan.IDTHDK && x.BHLDID == 85 && x.IDSD == 1
                                //                                                      || x.THDKID == Check_ThoiHan.IDTHDK && x.BHLDID == 86 && x.IDSD == 1
                                //                                                      || x.THDKID == Check_ThoiHan.IDTHDK && x.BHLDID == 87 && x.IDSD == 1
                                //                                                      || x.THDKID == Check_ThoiHan.IDTHDK && x.BHLDID == 89 && x.IDSD == 1).FirstOrDefault();
                                //    if (item.BHLDID == 82 && CN_Mu != null)
                                //    {
                                //        if (CN_Mu.ThoiHanNTT != null)
                                //        {
                                //            // Định biên chưa cập nhật
                                //            DateTime TH = (DateTime)CN_Mu.ThoiHanNTT;
                                //            DateTime THNT = TH.AddMonths(-(int)CN_Mu.ThoiHan);
                                //            // Định biên đã cập nhật
                                //            DateTime TTHNTT = THNT.AddMonths((int)item.ThoiHan);

                                //            var Check_ = db_context.DinhBienBHLDDKCTs.Where(x => x.DBDKID == DinhBien_NV.IDDBDK && x.BHLDID == item.BHLDID).FirstOrDefault();
                                //            if (Check_ != null)
                                //            {
                                //                db_context.ThoiHanBHLDDKCT_update(CN_Mu.IDTHDDKCT, CN_Mu.BHLDID, item.ThoiHan, THNT, TTHNTT, Check_.SoLuong, CN_Mu.Size, 1, null);
                                //            }

                                //        }

                                //    }
                                //    else if (item.BHLDID == 83 && CN_Mu != null)
                                //    {
                                //        if (CN_Mu.ThoiHanNTT != null)
                                //        {
                                //            // Định biên chưa cập nhật
                                //            DateTime TH = (DateTime)CN_Mu.ThoiHanNTT;
                                //            DateTime THNT = TH.AddMonths(-(int)CN_Mu.ThoiHan);
                                //            // Định biên đã cập nhật
                                //            DateTime TTHNTT = THNT.AddMonths((int)item.ThoiHan);

                                //            var Check_ = db_context.DinhBienBHLDDKCTs.Where(x => x.DBDKID == DinhBien_NV.IDDBDK && x.BHLDID == item.BHLDID).FirstOrDefault();
                                //            if (Check_ != null)
                                //            {
                                //                db_context.ThoiHanBHLDDKCT_update(CN_Mu.IDTHDDKCT, CN_Mu.BHLDID, item.ThoiHan, THNT, TTHNTT, Check_.SoLuong, CN_Mu.Size, 1, null);
                                //            }

                                //        }

                                //    }
                                //    else if (item.BHLDID == 85 && CN_Mu != null)
                                //    {
                                //        if (CN_Mu.ThoiHanNTT != null)
                                //        {
                                //            // Định biên chưa cập nhật
                                //            DateTime TH = (DateTime)CN_Mu.ThoiHanNTT;
                                //            DateTime THNT = TH.AddMonths(-(int)CN_Mu.ThoiHan);
                                //            // Định biên đã cập nhật
                                //            DateTime TTHNTT = THNT.AddMonths((int)item.ThoiHan);

                                //            var Check_ = db_context.DinhBienBHLDDKCTs.Where(x => x.DBDKID == DinhBien_NV.IDDBDK && x.BHLDID == item.BHLDID).FirstOrDefault();
                                //            if (Check_ != null)
                                //            {
                                //                db_context.ThoiHanBHLDDKCT_update(CN_Mu.IDTHDDKCT, CN_Mu.BHLDID, item.ThoiHan, THNT, TTHNTT, Check_.SoLuong, CN_Mu.Size, 1, null);
                                //            }

                                //        }

                                //    }
                                //    else if (item.BHLDID == 86  && CN_Mu != null)
                                //    {
                                //        if (CN_Mu.ThoiHanNTT != null)
                                //        {
                                //            // Định biên chưa cập nhật
                                //            DateTime TH = (DateTime)CN_Mu.ThoiHanNTT;
                                //            DateTime THNT = TH.AddMonths(-(int)CN_Mu.ThoiHan);
                                //            // Định biên đã cập nhật
                                //            DateTime TTHNTT = THNT.AddMonths((int)item.ThoiHan);

                                //            var Check_ = db_context.DinhBienBHLDDKCTs.Where(x => x.DBDKID == DinhBien_NV.IDDBDK && x.BHLDID == item.BHLDID).FirstOrDefault();
                                //            if (Check_ != null)
                                //            {
                                //                db_context.ThoiHanBHLDDKCT_update(CN_Mu.IDTHDDKCT, CN_Mu.BHLDID, item.ThoiHan, THNT, TTHNTT, Check_.SoLuong, CN_Mu.Size, 1, null);
                                //            }

                                //        }


                                //    }
                                //    else if (item.BHLDID == 87  && CN_Mu != null)
                                //    {
                                //        if (CN_Mu.ThoiHanNTT != null)
                                //        {
                                //            // Định biên chưa cập nhật
                                //            DateTime TH = (DateTime)CN_Mu.ThoiHanNTT;
                                //            DateTime THNT = TH.AddMonths(-(int)CN_Mu.ThoiHan);
                                //            // Định biên đã cập nhật
                                //            DateTime TTHNTT = THNT.AddMonths((int)item.ThoiHan);

                                //            var Check_ = db_context.DinhBienBHLDDKCTs.Where(x => x.DBDKID == DinhBien_NV.IDDBDK && x.BHLDID == item.BHLDID).FirstOrDefault();
                                //            if (Check_ != null)
                                //            {
                                //                db_context.ThoiHanBHLDDKCT_update(CN_Mu.IDTHDDKCT, CN_Mu.BHLDID, item.ThoiHan, THNT, TTHNTT, Check_.SoLuong, CN_Mu.Size, 1, null);
                                //            }

                                //        }

                                //    }
                                //    else if (item.BHLDID == 89 && CN_Mu != null)
                                //    {
                                //        if (CN_Mu.ThoiHanNTT != null)
                                //        {
                                //            // Định biên chưa cập nhật
                                //            DateTime TH = (DateTime)CN_Mu.ThoiHanNTT;
                                //            DateTime THNT = TH.AddMonths(-(int)CN_Mu.ThoiHan);
                                //            // Định biên đã cập nhật
                                //            DateTime TTHNTT = THNT.AddMonths((int)item.ThoiHan);

                                //            var Check_ = db_context.DinhBienBHLDDKCTs.Where(x => x.DBDKID == DinhBien_NV.IDDBDK && x.BHLDID == item.BHLDID).FirstOrDefault();
                                //            if (Check_ != null)
                                //            {
                                //                db_context.ThoiHanBHLDDKCT_update(CN_Mu.IDTHDDKCT, CN_Mu.BHLDID, item.ThoiHan, THNT, TTHNTT, Check_.SoLuong, CN_Mu.Size, 1, null);
                                //            }

                                //        }

                                //    }
                                //    //Cập nhật thời hạn giày
                                //    var CN_Giay = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == Check_ThoiHan.IDTHDK && x.BHLDID == 1 && x.IDSD == 1
                                //                                                    || x.THDKID == Check_ThoiHan.IDTHDK && x.BHLDID == 2 && x.IDSD == 1
                                //                                                    || x.THDKID == Check_ThoiHan.IDTHDK && x.BHLDID == 3 && x.IDSD == 1).FirstOrDefault();
                                //    if (item.BHLDID == 1 && CN_Giay != null)
                                //    {
                                //        if (CN_Giay.ThoiHanNTT != null)
                                //        {
                                //            // Định biên chưa cập nhật
                                //            DateTime TH = (DateTime)CN_Giay.ThoiHanNTT;
                                //            DateTime THNT = TH.AddMonths(-(int)CN_Giay.ThoiHan);
                                //            // Định biên đã cập nhật
                                //            DateTime TTHNTT = THNT.AddMonths((int)item.ThoiHan);

                                //            var Check_ = db_context.DinhBienBHLDDKCTs.Where(x => x.DBDKID == DinhBien_NV.IDDBDK && x.BHLDID == item.BHLDID).FirstOrDefault();
                                //            if (Check_ != null)
                                //            {
                                //                db_context.ThoiHanBHLDDKCT_update(CN_Giay.IDTHDDKCT, CN_Giay.BHLDID, item.ThoiHan, THNT, TTHNTT, Check_.SoLuong, CN_Giay.Size, 1, null);
                                //            }

                                //        }

                                //    }
                                //    else if (item.BHLDID == 2 && CN_Giay != null)
                                //    {
                                //        if (CN_Giay.ThoiHanNTT != null)
                                //        {
                                //            // Định biên chưa cập nhật
                                //            DateTime TH = (DateTime)CN_Giay.ThoiHanNTT;
                                //            DateTime THNT = TH.AddMonths(-(int)CN_Giay.ThoiHan);
                                //            // Định biên đã cập nhật
                                //            DateTime TTHNTT = THNT.AddMonths((int)item.ThoiHan);

                                //            var Check_ = db_context.DinhBienBHLDDKCTs.Where(x => x.DBDKID == DinhBien_NV.IDDBDK && x.BHLDID == item.BHLDID).FirstOrDefault();
                                //            if (Check_ != null)
                                //            {
                                //                db_context.ThoiHanBHLDDKCT_update(CN_Giay.IDTHDDKCT, CN_Giay.BHLDID, item.ThoiHan, THNT, TTHNTT, Check_.SoLuong, CN_Giay.Size, 1, null);
                                //            }

                                //        }

                                //    }
                                //    else if (item.BHLDID == 3 && CN_Giay != null)
                                //    {
                                //        if (CN_Giay.ThoiHanNTT != null)
                                //        {
                                //            // Định biên chưa cập nhật
                                //            DateTime TH = (DateTime)CN_Giay.ThoiHanNTT;
                                //            DateTime THNT = TH.AddMonths(-(int)CN_Giay.ThoiHan);
                                //            // Định biên đã cập nhật
                                //            DateTime TTHNTT = THNT.AddMonths((int)item.ThoiHan);

                                //            var Check_ = db_context.DinhBienBHLDDKCTs.Where(x => x.DBDKID == DinhBien_NV.IDDBDK && x.BHLDID == item.BHLDID).FirstOrDefault();
                                //            if (Check_ != null)
                                //            {
                                //                db_context.ThoiHanBHLDDKCT_update(CN_Giay.IDTHDDKCT, CN_Giay.BHLDID, item.ThoiHan, THNT, TTHNTT, Check_.SoLuong, CN_Giay.Size, 1, null);
                                //            }

                                //        }

                                //}

                                //}

                                TempData["msgSuccess"] = "<script>alert('Import dữ liệu thành công " + dtc + " dòng');</script>";
                            }
                        }
                        else if (_DO.LoạiCN == 3)
                        {
                            for (int i = 7; i < dt.Rows.Count; i++)
                            {
                                dtc++;
                                string NhanVien = dt.Rows[i][0].ToString().Trim();
                                var NV = db_context.NhanViens.Where(x => x.MaNV == NhanVien).FirstOrDefault();
                                if (NV == null)
                                {
                                    TempData["msgError"] = "<script>alert('Có lỗi khi import: Vui lòng kiểm tra thông tin CBNV: " + NhanVien + ". Tại dòng " + (i + 1) + "');</script>";
                                    return RedirectToAction("Index", "ShowPeriod");
                                }

                                string PhongBan = dt.Rows[i][2].ToString().Trim();
                                var Check_PB = db_context.PhongBans.Where(x => x.TenPhongBan == PhongBan).FirstOrDefault();
                                if (Check_PB == null)
                                {
                                    TempData["msgError"] = "<script>alert('Có lỗi khi import: Vui lòng kiểm tra BP/NM: " + PhongBan + ". Tại dòng " + (i + 1) + "');</script>";
                                    return RedirectToAction("Index", "ShowPeriod");
                                }
                                var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).FirstOrDefault();
                                var pbt = db_context.PhongBans.Where(x => x.IDPhongBan == nd.NhanVien.IDPhongBan).FirstOrDefault();
                                if (nd.IDQuyen != 1 && nd.IDQuyen != 8)
                                {
                                    if (Check_PB.IDPhongBan != nd.BDAID && Check_PB.IDPhongBan != pbt.IDPhongBan)
                                    {
                                        TempData["msgError"] = "<script>alert('Có lỗi khi import: Vui lòng kiểm tra thông tin CBNV: " + NhanVien + ". Tại dòng " + (i + 1) + "');</script>";
                                        return RedirectToAction("Index", "ShowPeriod");
                                    }
                                }
                                string PhanXuong = dt.Rows[i][3].ToString().Trim();
                                var Check_PhanXuong = db_context.PhanXuongTheoDinhBiens.Where(x => x.TenPhanXuong == PhanXuong).FirstOrDefault();
                                if (Check_PhanXuong == null)
                                {
                                    TempData["msgError"] = "<script>alert('Có lỗi khi import: Vui lòng kiểm tra phân xưởng: " + PhanXuong + ". Tại dòng " + (i + 1) + "');</script>";
                                    return RedirectToAction("Index", "ShowPeriod");
                                }

                                string ToLamViec = dt.Rows[i][4].ToString().Trim();
                                var CheckVTT = db_context.ToTheoDinhBiens.Where(x => x.TenTo == ToLamViec).FirstOrDefault();
                                if (CheckVTT == null)
                                {
                                    TempData["msgError"] = "<script>alert('Có lỗi khi import: Vui lòng kiểm tra tổ: " + ToLamViec + ". Tại dòng " + (i + 1) + "');</script>";
                                    return RedirectToAction("Index", "ShowPeriod");
                                }

                                string ViTri = dt.Rows[i][5].ToString().Trim();
                                var Check_ViTri = db_context.ViTriTheoDinhBiens.Where(x => x.TenViTri == ViTri).FirstOrDefault();
                                if (Check_ViTri == null)
                                {
                                    TempData["msgError"] = "<script>alert('Có lỗi khi import: Vui lòng kiểm tra vị trí: " + ViTri + ". Tại dòng " + (i + 1) + "');</script>";
                                    return RedirectToAction("Index", "ShowPeriod");
                                }

                                var Check_ThoiHan = db_context.ThoiHanBHLDDKs.Where(x => x.NhanSuID == NV.ID).FirstOrDefault();
                                if (Check_ThoiHan == null)
                                {
                                    System.Data.Entity.Core.Objects.ObjectParameter returnIDTHDK = new System.Data.Entity.Core.Objects.ObjectParameter("IDTHDK", typeof(int));
                                    db_context.ThoiHanBHLDDK_insertDS(NV.ID, NV.NgayVaoLam, Check_PB.IDPhongBan, Check_PhanXuong.IDPX, CheckVTT.IDT, Check_ViTri.IDVT, null, 1, returnIDTHDK);
                                    int IDTHDK = Convert.ToInt32(returnIDTHDK.Value);
                                    // Kiểm tra định viên vị trí BP/NM
                                    var DinhBien_NV = db_context.DinhBienBHLDDKs.Where(x => x.PhongBanID == Check_PB.IDPhongBan && x.PhanXuong == Check_PhanXuong.IDPX && x.ToLV == CheckVTT.IDT && x.ViTriLamViec == Check_ViTri.IDVT).FirstOrDefault();
                                    if (DinhBien_NV == null)
                                    {
                                        TempData["msgError"] = "<script>alert('Có lỗi khi import: Vui lòng kiểm tra vị trí không có trong định biên tại dòng " + (i + 1) + "');</script>";
                                        return RedirectToAction("Index", "ShowPeriod");
                                    }
                                    else
                                    {
                                        if (DinhBien_NV.PheDuyet_ID == 0)
                                        {
                                            TempData["msgError"] = "<script>alert('Định biên chưa được phê duyệt. Vui lòng liên hệ P. ATMT');</script>";
                                            return RedirectToAction("Index", "ShowPeriod");
                                        }
                                    }
                                    // Update định biên cho CBNV
                                    db_context.ThoiHanBHLDDK_update_db(IDTHDK, DinhBien_NV.IDDBDK);

                                    var DinhBien_BPNM_CT = db_context.DinhBienBHLDDKCTs.Where(x => x.DBDKID == DinhBien_NV.IDDBDK).ToList();
                                    foreach (var item2 in DinhBien_BPNM_CT)
                                    {
                                        db_context.ThoiHanBHLDDKCT_insert(IDTHDK, item2.BHLDID, item2.ThoiHan, null, null, item2.SoLuong, 28, 1, null);
                                    }

                                }
                                TempData["msgSuccess"] = "<script>alert('Import dữ liệu thành công " + dtc + " dòng');</script>";

                            }
                        }
                        else if (_DO.LoạiCN == 4)
                        {
                            for (int i = 7; i < dt.Rows.Count; i++)
                            {
                                string NhanVien = dt.Rows[i][0].ToString().Trim();
                                var NV = db_context.NhanViens.Where(x => x.MaNV == NhanVien).FirstOrDefault();
                                if (NV == null)
                                {
                                    TempData["msgError"] = "<script>alert('Có lỗi khi import: Vui lòng kiểm tra thông tin CBNV: " + NhanVien + ". Tại dòng " + (i + 1) + "');</script>";
                                    return RedirectToAction("Index", "ShowPeriod");
                                }
                                string TrangBi = dt.Rows[i][2].ToString().Trim();
                                var Check_TrangBi = db_context.TrangBiDKs.Where(x => x.TenTrangBi == TrangBi).FirstOrDefault();
                                if (Check_TrangBi == null)
                                {
                                    TempData["msgError"] = "<script>alert('Có lỗi khi import: Vui lòng kiểm tra trang bị: " + TrangBi + ". Tại dòng " + (i + 1) + "');</script>";
                                    return RedirectToAction("Index", "ShowPeriod");
                                }

                                string Size = dt.Rows[i][3].ToString().Trim();
                                var Check_Size = db_context.Sizes.Where(x => x.TenSize == Size).FirstOrDefault();
                                if (Check_Size == null)
                                {
                                    TempData["msgError"] = "<script>alert('Có lỗi khi import: Vui lòng kiểm tra size: " + Size + ". Tại dòng " + (i + 1) + "');</script>";
                                    return RedirectToAction("Index", "ShowPeriod");
                                }
                                var TH = db_context.ThoiHanBHLDDKs.Where(x => x.NhanSuID == NV.ID).FirstOrDefault();
                                var TH_CT = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == TH.IDTHDK && x.BHLDID == Check_TrangBi.IDTBDK).FirstOrDefault();
                                if (TH_CT != null)
                                {
                                    db_context.ThoiHanBHLDDKCT_update(TH_CT.IDTHDDKCT, TH_CT.BHLDID, TH_CT.ThoiHan, TH_CT.NgayNV, TH_CT.ThoiHanNTT, TH_CT.SoLuong, Check_Size.IDSize, 1, TH_CT.GhiChu);
                                }

                                TempData["msgSuccess"] = "<script>alert('Import dữ liệu thành công " + dtc + " dòng');</script>";
                                dtc++;
                            }

                        }

                    }
                    catch (Exception ex)
                    {
                        TempData["msgError"] = "<script>alert('Có lỗi khi import: Vui lòng kiểm tra lại dòng " + dtc + "');</script>";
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

            return RedirectToAction("Index", "ShowPeriod");
        }



        [HttpPost]
        public async Task<ActionResult> ImportExcelUpdate(PeriodicalperiodValidation _DO)
        {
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
                    DataTable dt = result.Tables[0];
                    reader.Close();
                    int dtc = 1;
                    try
                    {

                        for (int i = 1; i < dt.Rows.Count; i++)
                        {
                            dtc++;
                            string NhanVien = dt.Rows[i][0].ToString().Trim();
                            var NV = await db_context.NhanViens.Where(x => x.MaNV == NhanVien).FirstOrDefaultAsync();
                            if (NV == null)
                            {
                                TempData["msgError"] = "<script>alert('Có lỗi khi import: Vui lòng kiểm tra thông tin CBNV: " + NhanVien + ". Tại dòng " + (i + 1) + "');</script>";
                                return RedirectToAction("Index", "ShowPeriod");
                            }

                            string NhanVienDoi = dt.Rows[i][1].ToString().Trim();
                            var NVDoi = await db_context.NhanViens.Where(x => x.MaNV == NhanVienDoi).FirstOrDefaultAsync();
                            if (NVDoi == null)
                            {
                                TempData["msgError"] = "<script>alert('Có lỗi khi import: Vui lòng kiểm tra thông tin CBNV: " + NhanVienDoi + ". Tại dòng " + (i + 1) + "');</script>";
                                return RedirectToAction("Index", "ShowPeriod");
                            }

                            ThoiHanBHLDDK dinhky = await db_context.ThoiHanBHLDDKs.FirstOrDefaultAsync(x => x.NhanSuID == NV.ID);
                            if (dinhky == null)
                            {
                                TempData["msgError"] = "<script>alert('Có lỗi khi import: Vui lòng kiểm tra thông tin CBNV: " + NhanVien + ". Tại dòng " + (i + 1) + "');</script>";
                                return RedirectToAction("Index", "ShowPeriod");
                            }

                            ThoiHanBHLDDK dinhkyNVC = await db_context.ThoiHanBHLDDKs.FirstOrDefaultAsync(x => x.NhanSuID == NVDoi.ID);
                            if (dinhky == null)
                            {
                                continue;
                            }



                            List<ThoiHanBHLDDKCT> DinhBien_NVs = await db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == dinhky.IDTHDK).ToListAsync();
                            if (DinhBien_NVs.Count == 0)
                            {
                                continue;
                            }
                            else
                            {
                                foreach (var dinhBien in DinhBien_NVs)
                                {

                                    ThoiHanBHLDDKCT dinhBienCu = await db_context.ThoiHanBHLDDKCTs.FirstOrDefaultAsync(x => x.THDKID == dinhkyNVC.IDTHDK && x.BHLDID == dinhBien.BHLDID);


                                    if (dinhBienCu == null)
                                    {
                                        dinhBien.Size = dinhBien.Size ?? 28;
                                    }
                                    else
                                    {

                                        dinhBien.NgayNV = dinhBienCu.NgayNV;
                                        dinhBien.Size = dinhBienCu.Size ?? 28;
                                        dinhBien.ThoiHanNTT = dinhBienCu.NgayNV?.AddMonths(dinhBien.ThoiHan.Value);

                                    }

                                    db_context.ThoiHanBHLDDKCTs.AddOrUpdate(dinhBien);
                                }
                                NVDoi.NgayNghiViec = NV.NgayVaoLam ?? DateTime.Now;
                                NVDoi.IDTinhTrangLV = 0;
                                db_context.NhanViens.AddOrUpdate(NVDoi);
                                db_context.SaveChanges();
                                NV.IDTinhTrangLV = 1;
                                db_context.NhanViens.AddOrUpdate(NV);
                                db_context.SaveChanges();

                                TempData["msgSuccess"] = "<script>alert('Cập nhật thành công dòng " + dtc + "');</script>";

                            }

                        }


                    }
                    catch (Exception ex)
                    {
                        TempData["msgError"] = "<script>alert('Có lỗi khi import: Vui lòng kiểm tra lại dòng " + dtc + "');</script>";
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

            return RedirectToAction("Index", "ShowPeriod");
        }

        private List<PeriodicalperiodValidation> GetPeriodicalperiod(int? IDPhongBan)
        {
            var res = (from a in db_context.ThoiHanBHLDDKs.Where(x => x.NhanVien.IDTinhTrangLV == 1)
                       join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                       join ns in db_context.NhanViens on a.NhanSuID equals ns.ID
                       join vt in db_context.ViTriTheoDinhBiens on a.VTLVID equals vt.IDVT into ulist1
                       from vt in ulist1.DefaultIfEmpty()
                       join to in db_context.ToTheoDinhBiens on a.ToID equals to.IDT into ulist2
                       from to in ulist2.DefaultIfEmpty()
                       join px in db_context.PhanXuongTheoDinhBiens on a.PhanXuongID equals px.IDPX into ulist3
                       from px in ulist3.DefaultIfEmpty()
                       select new PeriodicalperiodValidation()
                       {
                           IDTHDK = a.IDTHDK,
                           NhanSuID = (int)a.NhanSuID,
                           MaNV = ns.MaNV,
                           HoTen = ns.HoTen,
                           NgayVaoLam = (DateTime?)a.NgayNhanViec ?? default,
                           PhongBanID = (int)a.PhongBanID,
                           TenPhongBan = pb.TenPhongBan,
                           VTLVID = (int)a.VTLVID,
                           TenVTLV = vt.TenViTri ?? default,
                           ToID = (int?)a.ToID ?? default,
                           TenTo = to.TenTo ?? default,
                           PhanXuongID = (int?)a.PhanXuongID ?? default,
                           TenPhanXuong = px.TenPhanXuong ?? default,
                           PheDuyetID = (int?)a.PheDuyetID ?? default,
                           DBDKID = (int?)a.DBDKID ?? default,
                       }).ToList();
            if (IDPhongBan != null)
            {
                res = res.Where(x => x.PhongBanID == IDPhongBan).ToList();
            }
            return res.OrderBy(x => x.MaNV).ToList();
        }

        public ActionResult Delete(int id, DateTime? begind, DateTime? endd)
        {
            var idthdk = db_context.ThoiHanBHLDDKs.Where(x => x.IDTHDK == id).FirstOrDefault();
            int IDPhongBan = Convert.ToInt32(idthdk.PhongBanID);
            var ct = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == id).ToList();
            try
            {

                foreach (var delete in ct)
                {
                    db_context.ThoiHanBHLDDKCT_delete(delete.IDTHDDKCT);

                }
                db_context.ThoiHanBHLDDK_delete(id);

                TempData["msgError"] = "<script>alert('Xóa dữ liệu thành công');</script>";
            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Xóa dữ liệu thất bại: Vui lòng xóa chi tiết trang bị BHLĐ');</script>";
            }
            return RedirectToAction("Index", "ShowPeriod", new { begind = begind, endd = endd, IDPhongBan = IDPhongBan });
        }

        private List<PeriodicalperiodDetaiValidation> GetDetai(int id)
        {

            var res = (from a in db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == id)
                       join dk in db_context.ThoiHanBHLDDKs on a.THDKID equals dk.IDTHDK
                       join bh in db_context.TrangBiDKs on a.BHLDID equals bh.IDTBDK
                       join s in db_context.Sizes on a.Size equals s.IDSize into ulist1
                       from s in ulist1.DefaultIfEmpty()
                       select new PeriodicalperiodDetaiValidation()
                       {
                           IDTHDDKCT = a.IDTHDDKCT,
                           THDKID = (int)a.THDKID,
                           BHLDID = (int)a.BHLDID,
                           TenBHLD = bh.TenTrangBi,
                           ThoiHan = (int)a.ThoiHan,
                           NgayNV = (DateTime?)a.NgayNV ?? default,
                           ThoiHanNTT = (DateTime?)a.ThoiHanNTT ?? default,
                           SoLuong = (int)a.SoLuong,
                           Size = (int?)a.Size ?? default,
                           TenSize = s.TenSize ?? default,
                           IDSD = (int?)a.IDSD ?? default,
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

                string fileNamemau = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\ThoiHanDK.xlsx";
                string fileNamemaunew = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\ThoiHanDK_Temp.xlsx";
                XLWorkbook Workbook = new XLWorkbook(fileNamemau);
                IXLWorksheet Worksheet = Workbook.Worksheet("DK");
                List<PeriodicalperiodValidation> Data = GetPeriodicalperiod(IDPhongBan);
                List<PeriodicalperiodDetaiValidation> Detai = null;
                List<PeriodicequipmentValidation> Equipment = GetEquipment();
                int row = 6, stt = 0, icol = 1;
                var Data_List = Data.OrderBy(x => x.MaNV).ToList();
                if (Data_List.Count > 0)
                {
                    string MNV = "";
                    foreach (var item in Data_List)
                    {
                        for (var i = 0; i < 1; i++)
                        {
                            Detai = GetDetai(item.IDTHDK).ToList();

                            foreach (var item1 in Detai)
                            {

                                if (MNV != item.MaNV || MNV == "")
                                {
                                    row++; stt++; icol = 1;
                                    Worksheet.Cell(row, icol).Value = item.MaNV;
                                    Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                    Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                    Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                                    MNV = item.MaNV;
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
                                    Worksheet.Cell(row, icol).Value = item.TenPhanXuong;
                                    Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                                    Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                    Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                                    //Worksheet.Range(row, icol, (row + ChiTiet.Count), icol).Merge();

                                    icol++;
                                    Worksheet.Cell(row, icol).Value = item.TenTo;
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
                                    //}
                                    int icol1 = 1; icol1++;

                                    if (item.IDTHDK == item1.THDKID)
                                    {
                                        icol++;
                                        Worksheet.Cell(row, (icol1 + 5)).Value = item1.TenBHLD;
                                        Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                                        Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.WrapText = true;

                                        icol++;
                                        Worksheet.Cell(row, (icol1 + 6)).Value = item1.SoLuong;
                                        Worksheet.Cell(row, (icol1 + 6)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 6)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 6)).Style.Alignment.WrapText = true;

                                        icol++;
                                        Worksheet.Cell(row, (icol1 + 7)).Value = item1.TenSize;
                                        Worksheet.Cell(row, (icol1 + 7)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 7)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 7)).Style.Alignment.WrapText = true;

                                        icol++;
                                        if (item1.NgayNV == DateTime.Parse("0001/01/01"))
                                        {
                                            Worksheet.Cell(row, (icol1 + 8)).Value = "";
                                        }
                                        else
                                        {
                                            Worksheet.Cell(row, (icol1 + 8)).Value = item1.ThoiHanNTT.AddMonths(-(item1.ThoiHan));
                                        }
                                        Worksheet.Cell(row, (icol1 + 8)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 8)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 8)).Style.Alignment.WrapText = true;
                                        Worksheet.Cell(row, (icol1 + 8)).Style.DateFormat.Format = "dd/MM/yyyy";

                                        icol++;
                                        Worksheet.Cell(row, (icol1 + 9)).Value = item1.ThoiHan;
                                        Worksheet.Cell(row, (icol1 + 9)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 9)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 9)).Style.Alignment.WrapText = true;

                                        icol++;
                                        if (item1.ThoiHanNTT == DateTime.Parse("0001/01/01"))
                                        {
                                            Worksheet.Cell(row, (icol1 + 10)).Value = "";
                                        }
                                        else
                                        {
                                            Worksheet.Cell(row, (icol1 + 10)).Value = item1.ThoiHanNTT;
                                        }
                                        Worksheet.Cell(row, (icol1 + 10)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 10)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 10)).Style.Alignment.WrapText = true;
                                        Worksheet.Cell(row, (icol1 + 10)).Style.DateFormat.Format = "dd/MM/yyyy";

                                        if (item1.IDSD == 1)
                                        {
                                            icol++;
                                            Worksheet.Cell(row, (icol1 + 11)).Value = "Đang sử dụng";
                                            Worksheet.Cell(row, (icol1 + 11)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 11)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 11)).Style.Alignment.WrapText = true;
                                        }
                                        else
                                        {
                                            icol++;
                                            Worksheet.Cell(row, (icol1 + 11)).Value = "Không sử dụng";
                                            Worksheet.Cell(row, (icol1 + 11)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 11)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 11)).Style.Alignment.WrapText = true;
                                        }
                                        icol++;
                                        Worksheet.Cell(row, (icol1 + 12)).Value = item1.GhiChu;
                                        Worksheet.Cell(row, (icol1 + 12)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 12)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 12)).Style.Alignment.WrapText = true;
                                    }
                                }
                                else
                                {
                                    row++; stt++; icol = 1;
                                    int icol1 = 1; icol1++;
                                    if (item.IDTHDK == item1.THDKID)
                                    {
                                        icol++;
                                        Worksheet.Cell(row, (icol1 + 5)).Value = item1.TenBHLD;
                                        Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                                        Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.WrapText = true;

                                        icol++;
                                        Worksheet.Cell(row, (icol1 + 6)).Value = item1.SoLuong;
                                        Worksheet.Cell(row, (icol1 + 6)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 6)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 6)).Style.Alignment.WrapText = true;

                                        icol++;
                                        Worksheet.Cell(row, (icol1 + 7)).Value = item1.TenSize;
                                        Worksheet.Cell(row, (icol1 + 7)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 7)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 7)).Style.Alignment.WrapText = true;

                                        icol++;
                                        if (item1.NgayNV == DateTime.Parse("0001/01/01"))
                                        {
                                            Worksheet.Cell(row, (icol1 + 8)).Value = "";
                                        }
                                        else
                                        {
                                            Worksheet.Cell(row, (icol1 + 8)).Value = item1.ThoiHanNTT.AddMonths(-(item1.ThoiHan));
                                        }
                                        Worksheet.Cell(row, (icol1 + 8)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 8)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 8)).Style.Alignment.WrapText = true;
                                        Worksheet.Cell(row, (icol1 + 8)).Style.DateFormat.Format = "dd/MM/yyyy";

                                        icol++;
                                        Worksheet.Cell(row, (icol1 + 9)).Value = item1.ThoiHan;
                                        Worksheet.Cell(row, (icol1 + 9)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 9)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 9)).Style.Alignment.WrapText = true;

                                        icol++;
                                        if (item1.ThoiHanNTT == DateTime.Parse("0001/01/01"))
                                        {
                                            Worksheet.Cell(row, (icol1 + 10)).Value = "";
                                        }
                                        else
                                        {
                                            Worksheet.Cell(row, (icol1 + 10)).Value = item1.ThoiHanNTT;
                                        }
                                        Worksheet.Cell(row, (icol1 + 10)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 10)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 10)).Style.Alignment.WrapText = true;
                                        Worksheet.Cell(row, (icol1 + 10)).Style.DateFormat.Format = "dd/MM/yyyy";

                                        if (item1.IDSD == 1)
                                        {
                                            icol++;
                                            Worksheet.Cell(row, (icol1 + 11)).Value = "Đang sử dụng";
                                            Worksheet.Cell(row, (icol1 + 11)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 11)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 11)).Style.Alignment.WrapText = true;
                                        }
                                        else
                                        {
                                            icol++;
                                            Worksheet.Cell(row, (icol1 + 11)).Value = "Không sử dụng";
                                            Worksheet.Cell(row, (icol1 + 11)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 11)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                            Worksheet.Cell(row, (icol1 + 11)).Style.Alignment.WrapText = true;
                                        }
                                        icol++;
                                        Worksheet.Cell(row, (icol1 + 12)).Value = item1.GhiChu;
                                        Worksheet.Cell(row, (icol1 + 12)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 12)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                        Worksheet.Cell(row, (icol1 + 12)).Style.Alignment.WrapText = true;
                                    }
                                }

                            }

                        }
                    }
                    //row = row - 2;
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

        public void DownExcelFile_THs(object sender, EventArgs e)
        {

            string filePath = Server.MapPath("~/Form files/BM_CapNhatTieuHao.xlsx");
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
        public ActionResult Updatedeadline()
        {
            List<PhongBan> pb = db_context.PhongBans.ToList();
            ViewBag.PBList = new SelectList(pb, "IDPhongBan", "TenPhongBan");
            return PartialView();
        }
        [HttpPost]


        public ActionResult Updatedeadline(DemarcationValidation _DO)
        {
            string filePath = string.Empty;
            int PhongBanID = 0;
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

                    int dtc = 7;
                    try
                    {


                        for (int i = 7; i < dt.Rows.Count; i++)
                        {
                            dtc++;
                            string NhanVien = dt.Rows[i][0].ToString().Trim();
                            var NV = db_context.NhanViens.Where(x => x.MaNV == NhanVien).FirstOrDefault();
                            if (NV == null)
                            {
                                TempData["msgError"] = "<script>alert('Có lỗi khi import: Vui lòng kiểm tra thông tin CBNV: " + NhanVien + ". Tại dòng " + (i + 1) + "');</script>";
                                return RedirectToAction("Index", "ShowPeriod");
                            }

                            string PhongBan = dt.Rows[i][2].ToString().Trim();
                            var Check_PB = db_context.PhongBans.Where(x => x.TenPhongBan == PhongBan).FirstOrDefault();
                            PhongBanID = Check_PB.IDPhongBan;
                            if (Check_PB == null)
                            {
                                TempData["msgError"] = "<script>alert('Có lỗi khi import: Vui lòng kiểm tra BP/NM: " + PhongBan + ". Tại dòng " + (i + 1) + "');</script>";
                                return RedirectToAction("Index", "ShowPeriod");
                            }
                            var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).FirstOrDefault();
                            var pbt = db_context.PhongBans.Where(x => x.IDPhongBan == nd.NhanVien.IDPhongBan).FirstOrDefault();
                            if (nd.IDQuyen != 1 && nd.IDQuyen != 8)
                            {
                                if (Check_PB.IDPhongBan != nd.BDAID && Check_PB.IDPhongBan != pbt.IDPhongBan)
                                {
                                    TempData["msgError"] = "<script>alert('Có lỗi khi import: Vui lòng kiểm tra thông tin CBNV: " + NhanVien + ". Tại dòng " + (i + 1) + "');</script>";
                                    return RedirectToAction("Index", "ShowPeriod");
                                }
                            }
                            string PhanXuong = dt.Rows[i][3].ToString().Trim();
                            var Check_PhanXuong = db_context.PhanXuongTheoDinhBiens.Where(x => x.TenPhanXuong == PhanXuong).FirstOrDefault();
                            if (Check_PhanXuong == null)
                            {
                                TempData["msgError"] = "<script>alert('Có lỗi khi import: Vui lòng kiểm tra phân xưởng: " + PhanXuong + ". Tại dòng " + (i + 1) + "');</script>";
                                return RedirectToAction("Index", "ShowPeriod");
                            }

                            string ToLamViec = dt.Rows[i][4].ToString().Trim();
                            var CheckVTT = db_context.ToTheoDinhBiens.Where(x => x.TenTo == ToLamViec).FirstOrDefault();
                            if (CheckVTT == null)
                            {
                                TempData["msgError"] = "<script>alert('Có lỗi khi import: Vui lòng kiểm tra tổ: " + ToLamViec + ". Tại dòng " + (i + 1) + "');</script>";
                                return RedirectToAction("Index", "ShowPeriod");
                            }

                            string ViTri = dt.Rows[i][5].ToString().Trim();
                            var Check_ViTri = db_context.ViTriTheoDinhBiens.Where(x => x.TenViTri == ViTri).FirstOrDefault();
                            if (Check_ViTri == null)
                            {
                                TempData["msgError"] = "<script>alert('Có lỗi khi import: Vui lòng kiểm tra vị trí: " + ViTri + ". Tại dòng " + (i + 1) + "');</script>";
                                return RedirectToAction("Index", "ShowPeriod");
                            }
                            string TrangBi = dt.Rows[i][6].ToString().Trim();
                            var Check_TrangBi = db_context.TrangBiDKs.Where(x => x.TenTrangBi == TrangBi).FirstOrDefault();
                            if (Check_TrangBi == null)
                            {
                                TempData["msgError"] = "<script>alert('Có lỗi khi import: Vui lòng kiểm tra trang bị: " + TrangBi + ". Tại dòng " + (i + 1) + "');</script>";
                                return RedirectToAction("Index", "ShowPeriod");
                            }
                            string THNT = dt.Rows[i][7].ToString().Trim();
                            string GhiChu = dt.Rows[i][8].ToString().Trim();
                            var check_dk = db_context.DinhBienBHLDDKs.Where(x => x.PhongBanID == Check_PB.IDPhongBan && x.PhanXuong == Check_PhanXuong.IDPX && x.ToLV == CheckVTT.IDT && x.ViTriLamViec == Check_ViTri.IDVT).FirstOrDefault();
                            if (check_dk != null)
                            {
                                if (check_dk.PheDuyet_ID == 0)
                                {
                                    TempData["msgError"] = "<script>alert('Định biên chưa được phê duyệt. Vui lòng liên hệ P. ATMT');</script>";
                                    return RedirectToAction("Index", "ShowPeriod");
                                }

                            }
                            if (check_dk == null)
                            {
                                TempData["msgError"] = "<script>alert('Có lỗi khi import: Vui lòng kiểm tra định biên vị trí. Tại dòng " + (i + 1) + "');</script>";
                                return RedirectToAction("Index", "ShowPeriod");
                            }
                            var check_dk_detai = db_context.DinhBienBHLDDKCTs.Where(x => x.DBDKID == check_dk.IDDBDK && x.BHLDID == Check_TrangBi.IDTBDK).FirstOrDefault();
                            if (check_dk_detai == null)
                            {
                                TempData["msgError"] = "<script>alert('Có lỗi khi import: Vui lòng kiểm tra trang bị: " + TrangBi + " không có trong định biên vị trí. Tại dòng " + (i + 1) + "');</script>";
                                return RedirectToAction("Index", "ShowPeriod");
                            }
                            if (THNT == "")
                            {
                                var check_TH = db_context.ThoiHanBHLDDKs.Where(x => x.NhanSuID == NV.ID).FirstOrDefault();
                                //Kiểm tra sự tồn tại trang bị BHLĐ
                                var Check_THCT = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == check_TH.IDTHDK && x.BHLDID == Check_TrangBi.IDTBDK).FirstOrDefault();
                                // Kiểm tra thời hạn
                                var Check_Date = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == check_TH.IDTHDK).ToList();

                                if (Check_TrangBi.IDTBDK == 80)
                                {
                                    //Kiểm tra thời hạn mũ
                                    var chekck_detai = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == check_TH.IDTHDK && x.BHLDID == 81 ||
                                                                                              x.THDKID == check_TH.IDTHDK && x.BHLDID == 85 ||
                                                                                              x.THDKID == check_TH.IDTHDK && x.BHLDID == 86 ||
                                                                                              x.THDKID == check_TH.IDTHDK && x.BHLDID == 87 ||
                                                                                              x.THDKID == check_TH.IDTHDK && x.BHLDID == 89).FirstOrDefault();
                                    if (chekck_detai != null)
                                    {
                                        if (Check_THCT != null)
                                        {
                                            if (Check_THCT.NgayNV == null)
                                            {
                                                db_context.ThoiHanBHLDDKCT_update(Check_THCT.IDTHDDKCT, check_dk_detai.BHLDID, check_dk_detai.ThoiHan, null, null, check_dk_detai.SoLuong, null, 1, GhiChu);
                                            }
                                            else
                                            {
                                                DateTime ThoiHanNT = (DateTime)Check_THCT.NgayNV;
                                                db_context.ThoiHanBHLDDKCT_update(Check_THCT.IDTHDDKCT, check_dk_detai.BHLDID, check_dk_detai.ThoiHan, Check_THCT.NgayNV, ThoiHanNT.AddMonths((int)check_dk_detai.ThoiHan), check_dk_detai.SoLuong, null, 1, GhiChu);
                                            }

                                        }
                                        else
                                        {
                                            if (chekck_detai.NgayNV == null)
                                            {
                                                db_context.ThoiHanBHLDDKCT_insert(check_TH.IDTHDK, check_dk_detai.BHLDID, check_dk_detai.ThoiHan, null, null, check_dk_detai.SoLuong, null, 1, GhiChu);
                                            }
                                            else
                                            {
                                                DateTime ThoiHanNT = (DateTime)chekck_detai.NgayNV;
                                                db_context.ThoiHanBHLDDKCT_insert(check_TH.IDTHDK, check_dk_detai.BHLDID, check_dk_detai.ThoiHan, chekck_detai.NgayNV, ThoiHanNT.AddMonths((int)check_dk_detai.ThoiHan), check_dk_detai.SoLuong, null, 1, GhiChu);
                                            }

                                        }
                                    }
                                    else if (Check_THCT == null && chekck_detai == null)
                                    {
                                        db_context.ThoiHanBHLDDKCT_insert(check_TH.IDTHDK, check_dk_detai.BHLDID, check_dk_detai.ThoiHan, null, null, check_dk_detai.SoLuong, null, 1, GhiChu);
                                    }

                                }
                                else if (Check_TrangBi.IDTBDK == 79)
                                {

                                    //Kiểm tra thời hạn giày BHLĐ thấp cổ
                                    var chekck_detai = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == check_TH.IDTHDK && x.BHLDID == 1 || x.THDKID == check_TH.IDTHDK && x.BHLDID == 2).FirstOrDefault();

                                    if (chekck_detai != null)
                                    {
                                        if (Check_THCT != null)
                                        {
                                            if (Check_THCT.NgayNV == null)
                                            {
                                                db_context.ThoiHanBHLDDKCT_update(Check_THCT.IDTHDDKCT, check_dk_detai.BHLDID, check_dk_detai.ThoiHan, null, null, check_dk_detai.SoLuong, null, 1, GhiChu);
                                            }
                                            else
                                            {
                                                DateTime ThoiHanNT = (DateTime)Check_THCT.NgayNV;
                                                db_context.ThoiHanBHLDDKCT_update(Check_THCT.IDTHDDKCT, check_dk_detai.BHLDID, check_dk_detai.ThoiHan, Check_THCT.NgayNV, ThoiHanNT.AddMonths((int)check_dk_detai.ThoiHan), check_dk_detai.SoLuong, null, 1, GhiChu);
                                            }

                                        }
                                        else
                                        {
                                            if (chekck_detai.NgayNV == null)
                                            {
                                                db_context.ThoiHanBHLDDKCT_insert(check_TH.IDTHDK, check_dk_detai.BHLDID, check_dk_detai.ThoiHan, null, null, check_dk_detai.SoLuong, null, 1, GhiChu);
                                            }
                                            else
                                            {
                                                DateTime ThoiHanNT = (DateTime)chekck_detai.NgayNV;
                                                db_context.ThoiHanBHLDDKCT_insert(check_TH.IDTHDK, check_dk_detai.BHLDID, check_dk_detai.ThoiHan, chekck_detai.NgayNV, ThoiHanNT.AddMonths((int)check_dk_detai.ThoiHan), check_dk_detai.SoLuong, null, 1, GhiChu);
                                            }

                                        }
                                    }
                                    else if (Check_THCT == null && chekck_detai == null)
                                    {
                                        db_context.ThoiHanBHLDDKCT_insert(check_TH.IDTHDK, check_dk_detai.BHLDID, check_dk_detai.ThoiHan, null, null, check_dk_detai.SoLuong, null, 1, GhiChu);
                                    }


                                }
                                else if (Check_TrangBi.IDTBDK == 78)
                                {
                                    //Kiểm tra thời hạn mặt nạ lọc bụi
                                    var chekck_detai = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == check_TH.IDTHDK && x.BHLDID == 44).FirstOrDefault();

                                    if (chekck_detai != null)
                                    {
                                        if (Check_THCT != null)
                                        {
                                            if (Check_THCT.NgayNV == null)
                                            {
                                                db_context.ThoiHanBHLDDKCT_update(Check_THCT.IDTHDDKCT, check_dk_detai.BHLDID, check_dk_detai.ThoiHan, null, null, check_dk_detai.SoLuong, null, 1, GhiChu);
                                            }
                                            else
                                            {
                                                DateTime ThoiHanNT = (DateTime)Check_THCT.NgayNV;
                                                db_context.ThoiHanBHLDDKCT_update(Check_THCT.IDTHDDKCT, check_dk_detai.BHLDID, check_dk_detai.ThoiHan, Check_THCT.NgayNV, ThoiHanNT.AddMonths((int)check_dk_detai.ThoiHan), check_dk_detai.SoLuong, null, 1, GhiChu);
                                            }

                                        }
                                        else
                                        {
                                            if (chekck_detai.NgayNV == null)
                                            {
                                                db_context.ThoiHanBHLDDKCT_insert(check_TH.IDTHDK, check_dk_detai.BHLDID, check_dk_detai.ThoiHan, null, null, check_dk_detai.SoLuong, null, 1, GhiChu);
                                            }
                                            else
                                            {
                                                DateTime ThoiHanNT = (DateTime)chekck_detai.NgayNV;
                                                db_context.ThoiHanBHLDDKCT_insert(check_TH.IDTHDK, check_dk_detai.BHLDID, check_dk_detai.ThoiHan, chekck_detai.NgayNV, ThoiHanNT.AddMonths((int)check_dk_detai.ThoiHan), check_dk_detai.SoLuong, null, 1, GhiChu);
                                            }

                                        }
                                    }
                                    else if (Check_THCT == null && chekck_detai == null)
                                    {
                                        db_context.ThoiHanBHLDDKCT_insert(check_TH.IDTHDK, check_dk_detai.BHLDID, check_dk_detai.ThoiHan, null, null, check_dk_detai.SoLuong, null, 1, GhiChu);
                                    }

                                }
                                else if (Check_TrangBi.IDTBDK != 78 || Check_TrangBi.IDTBDK != 79 || Check_TrangBi.IDTBDK != 80)
                                {
                                    if (Check_THCT != null)
                                    {
                                        if (Check_THCT.NgayNV == null)
                                        {
                                            db_context.ThoiHanBHLDDKCT_update(Check_THCT.IDTHDDKCT, check_dk_detai.BHLDID, check_dk_detai.ThoiHan, null, null, check_dk_detai.SoLuong, null, 1, GhiChu);
                                        }
                                        else
                                        {
                                            DateTime ThoiHanNT = (DateTime)Check_THCT.NgayNV;
                                            db_context.ThoiHanBHLDDKCT_update(Check_THCT.IDTHDDKCT, check_dk_detai.BHLDID, check_dk_detai.ThoiHan, Check_THCT.NgayNV, ThoiHanNT.AddMonths((int)check_dk_detai.ThoiHan), check_dk_detai.SoLuong, null, 1, GhiChu);
                                        }

                                    }
                                    else
                                    {
                                        db_context.ThoiHanBHLDDKCT_insert(check_TH.IDTHDK, check_dk_detai.BHLDID, check_dk_detai.ThoiHan, null, null, check_dk_detai.SoLuong, null, 1, GhiChu);

                                    }
                                }
                            }
                            else
                            {

                                DateTime ThoiHanNT = DateTime.ParseExact(THNT, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None);
                                var Check_TH = db_context.ThoiHanBHLDDKs.Where(x => x.NhanSuID == NV.ID).FirstOrDefault();
                                var Check_THCT = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == Check_TH.IDTHDK && x.BHLDID == Check_TrangBi.IDTBDK).FirstOrDefault();
                                if (Check_THCT != null)
                                {
                                    db_context.ThoiHanBHLDDKCT_update(Check_THCT.IDTHDDKCT, check_dk_detai.BHLDID, check_dk_detai.ThoiHan, ThoiHanNT, ThoiHanNT.AddMonths((int)check_dk_detai.ThoiHan), check_dk_detai.SoLuong, null, 1, GhiChu);
                                }
                                else
                                {
                                    db_context.ThoiHanBHLDDKCT_insert(Check_TH.IDTHDK, check_dk_detai.BHLDID, check_dk_detai.ThoiHan, ThoiHanNT, ThoiHanNT.AddMonths((int)check_dk_detai.ThoiHan), check_dk_detai.SoLuong, null, 1, GhiChu);
                                }
                            }



                        }
                        TempData["msgSuccess"] = "<script>alert('Import dữ liệu thành công');</script>";

                    }
                    catch (Exception ex)
                    {
                        TempData["msgSuccess"] = "<script>alert('Vui lòng kiểm tra thông tin dòng: " + dtc + "');</script>";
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

            return RedirectToAction("Index", "ShowPeriod", new { IDPhongBan = PhongBanID });
        }


        public ActionResult Up()
        {

            List<PhongBan> pb = db_context.PhongBans.ToList();
            ViewBag.PBList = new SelectList(pb, "IDPhongBan", "TenPhongBan");

            return PartialView();
        }
        [HttpPost]
        public ActionResult Up(PeriodicalperiodValidation _DO)
        {

            try
            {
                var check_ = db_context.ThoiHanBHLDDKs.Where(x => x.PheDuyetID == 0 && x.PhongBanID == _DO.PhongBanID).ToList();
                foreach (var item in check_)
                {
                    db_context.ThoiHanBHLDDK_updatePD(item.IDTHDK, 1);

                }


                TempData["msgError"] = "<script>alert('Cập nhật dữ liệu thành công');</script>";
            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Cập nhật dữ liệu thất bại: Vui lòng xóa chi tiết trang bị BHLĐ');</script>";
            }
            return RedirectToAction("Index", "ShowPeriod");
        }
        public ActionResult UpDate()
        {
            return PartialView();
        }
        [HttpPost]
        public ActionResult UpDate(PeriodicalperiodValidation _DO, DateTime? Begind, DateTime? Endd, int? LoạiCN)
        {
            int ID = 0;
            try
            {
                var NVM = db_context.DinhBienNVs.Where(x => x.NgayXuat >= Begind && x.NgayXuat <= Endd).ToList();
                if (LoạiCN == 1)
                {
                    foreach (var item in NVM)
                    {
                        var IDNV = db_context.NhanViens.Where(x => x.MaNV == item.MaNV).FirstOrDefault();
                        if (IDNV != null)
                        {
                            var ThoiHan = db_context.ThoiHanBHLDDKs.Where(x => x.NhanSuID == IDNV.ID).FirstOrDefault();
                            if (ThoiHan != null)
                            {
                                var TB_NVM = db_context.BHLĐXuat.Where(x => x.BDNVID == item.IDBDNV).ToList();
                                foreach (var item1 in TB_NVM)
                                {

                                    if (item1.BHLDID == 17)
                                    {
                                        if (item1.Size == 7)
                                        {
                                            var ThoiHan_CT = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == ThoiHan.IDTHDK && x.BHLDID == 85).FirstOrDefault();
                                            if (ThoiHan_CT != null)
                                            {
                                                // Định biên chưa cập nhật
                                                DateTime THNT = (DateTime)item.NgayXuat;
                                                // Định biên đã cập nhật
                                                DateTime TTHNTT = THNT.AddMonths((int)ThoiHan_CT.ThoiHan);
                                                db_context.ThoiHanBHLDDKCT_update(ThoiHan_CT.IDTHDDKCT, 85, ThoiHan_CT.ThoiHan, THNT, TTHNTT, ThoiHan_CT.SoLuong, 28, 1, null);
                                            }

                                        }
                                        else if (item1.Size == 8)
                                        {
                                            var ThoiHan_CT = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == ThoiHan.IDTHDK && x.BHLDID == 86).FirstOrDefault();
                                            if (ThoiHan_CT != null)
                                            {
                                                // Định biên chưa cập nhật
                                                DateTime THNT = (DateTime)item.NgayXuat;
                                                // Định biên đã cập nhật
                                                DateTime TTHNTT = THNT.AddMonths((int)ThoiHan_CT.ThoiHan);

                                                db_context.ThoiHanBHLDDKCT_update(ThoiHan_CT.IDTHDDKCT, 86, ThoiHan_CT.ThoiHan, THNT, TTHNTT, ThoiHan_CT.SoLuong, 28, 1, null);
                                            }

                                        }
                                        else if (item1.Size == 9)
                                        {
                                            var ThoiHan_CT = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == ThoiHan.IDTHDK && x.BHLDID == 87).FirstOrDefault();
                                            if (ThoiHan_CT != null)
                                            {
                                                // Định biên chưa cập nhật
                                                DateTime THNT = (DateTime)item.NgayXuat;
                                                // Định biên đã cập nhật
                                                DateTime TTHNTT = THNT.AddMonths((int)ThoiHan_CT.ThoiHan);

                                                db_context.ThoiHanBHLDDKCT_update(ThoiHan_CT.IDTHDDKCT, 87, ThoiHan_CT.ThoiHan, THNT, TTHNTT, ThoiHan_CT.SoLuong, 28, 1, null);
                                            }
                                        }
                                        else if (item1.Size == 10)
                                        {
                                            var ThoiHan_CT = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == ThoiHan.IDTHDK && x.BHLDID == 83).FirstOrDefault();
                                            if (ThoiHan_CT != null)
                                            {
                                                // Định biên chưa cập nhật
                                                DateTime THNT = (DateTime)item.NgayXuat;
                                                // Định biên đã cập nhật
                                                DateTime TTHNTT = THNT.AddMonths((int)ThoiHan_CT.ThoiHan);

                                                db_context.ThoiHanBHLDDKCT_update(ThoiHan_CT.IDTHDDKCT, 83, ThoiHan_CT.ThoiHan, THNT, TTHNTT, ThoiHan_CT.SoLuong, 28, 1, null);
                                            }
                                        }
                                        else if (item1.Size == 11)
                                        {
                                            var ThoiHan_CT = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == ThoiHan.IDTHDK && x.BHLDID == 94).FirstOrDefault();
                                            if (ThoiHan_CT != null)
                                            {
                                                // Định biên chưa cập nhật
                                                DateTime THNT = (DateTime)item.NgayXuat;
                                                // Định biên đã cập nhật
                                                DateTime TTHNTT = THNT.AddMonths((int)ThoiHan_CT.ThoiHan);

                                                db_context.ThoiHanBHLDDKCT_update(ThoiHan_CT.IDTHDDKCT, 94, ThoiHan_CT.ThoiHan, THNT, TTHNTT, ThoiHan_CT.SoLuong, 28, 1, null);
                                            }
                                        }
                                        else if (item1.Size == 12)
                                        {
                                            var ThoiHan_CT = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == ThoiHan.IDTHDK && x.BHLDID == 82).FirstOrDefault();
                                            if (ThoiHan_CT != null)
                                            {
                                                // Định biên chưa cập nhật
                                                DateTime THNT = (DateTime)item.NgayXuat;
                                                // Định biên đã cập nhật
                                                DateTime TTHNTT = THNT.AddMonths((int)ThoiHan_CT.ThoiHan);

                                                db_context.ThoiHanBHLDDKCT_update(ThoiHan_CT.IDTHDDKCT, 82, ThoiHan_CT.ThoiHan, THNT, TTHNTT, ThoiHan_CT.SoLuong, 28, 1, null);
                                            }
                                        }
                                        else if (item1.Size == 13)
                                        {
                                            var ThoiHan_CT = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == ThoiHan.IDTHDK && x.BHLDID == 89).FirstOrDefault();
                                            if (ThoiHan_CT != null)
                                            {
                                                // Định biên chưa cập nhật
                                                DateTime THNT = (DateTime)item.NgayXuat;
                                                // Định biên đã cập nhật
                                                DateTime TTHNTT = THNT.AddMonths((int)ThoiHan_CT.ThoiHan);

                                                db_context.ThoiHanBHLDDKCT_update(ThoiHan_CT.IDTHDDKCT, 89, ThoiHan_CT.ThoiHan, THNT, TTHNTT, ThoiHan_CT.SoLuong, 28, 1, null);
                                            }
                                        }

                                    }
                                    else
                                    {
                                        var ThoiHan_CT = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == ThoiHan.IDTHDK && x.BHLDID == item1.BHLDID).FirstOrDefault();
                                        if (ThoiHan_CT != null)
                                        {
                                            // Định biên chưa cập nhật
                                            DateTime THNT = (DateTime)item.NgayXuat;
                                            // Định biên đã cập nhật
                                            DateTime TTHNTT = THNT.AddMonths((int)ThoiHan_CT.ThoiHan);

                                            db_context.ThoiHanBHLDDKCT_update(ThoiHan_CT.IDTHDDKCT, item1.BHLDID, ThoiHan_CT.ThoiHan, THNT, TTHNTT, ThoiHan_CT.SoLuong, item1.Size, 1, null);
                                        }
                                    }

                                }
                            }
                        }


                    }
                }
                else if (LoạiCN == 2)
                {
                    foreach (var item in NVM)
                    {
                        var IDNV = db_context.NhanViens.Where(x => x.MaNV == item.MaNV).FirstOrDefault();
                        if (IDNV != null)
                        {
                            var ThoiHan = db_context.ThoiHanBHLDDKs.Where(x => x.NhanSuID == IDNV.ID).FirstOrDefault();
                            if (ThoiHan != null)
                            {
                                var TB_NVM = db_context.BHLĐXuat.Where(x => x.BDNVID == item.IDBDNV).ToList();
                                foreach (var item1 in TB_NVM)
                                {

                                    if (item1.BHLDID == 17)
                                    {
                                        if (item1.Size == 7)
                                        {
                                            var ThoiHan_CT = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == ThoiHan.IDTHDK && x.BHLDID == 85).FirstOrDefault();
                                            if (ThoiHan_CT != null)
                                            {
                                                // Định biên chưa cập nhật
                                                DateTime THNT = (DateTime)item.NgayXuat;
                                                // Định biên đã cập nhật
                                                DateTime TTHNTT = THNT.AddMonths((int)ThoiHan_CT.ThoiHan);

                                                db_context.ThoiHanBHLDDKCT_update(ThoiHan_CT.IDTHDDKCT, 85, ThoiHan_CT.ThoiHan, THNT, TTHNTT, ThoiHan_CT.SoLuong, 28, 1, null);
                                            }
                                        }
                                        else if (item1.Size == 8)
                                        {
                                            var ThoiHan_CT = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == ThoiHan.IDTHDK && x.BHLDID == 86).FirstOrDefault();
                                            if (ThoiHan_CT != null)
                                            {
                                                // Định biên chưa cập nhật
                                                DateTime THNT = (DateTime)item.NgayXuat;
                                                // Định biên đã cập nhật
                                                DateTime TTHNTT = THNT.AddMonths((int)ThoiHan_CT.ThoiHan);

                                                db_context.ThoiHanBHLDDKCT_update(ThoiHan_CT.IDTHDDKCT, 86, ThoiHan_CT.ThoiHan, THNT, TTHNTT, ThoiHan_CT.SoLuong, 28, 1, null);
                                            }
                                        }
                                        else if (item1.Size == 9)
                                        {
                                            var ThoiHan_CT = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == ThoiHan.IDTHDK && x.BHLDID == 87).FirstOrDefault();
                                            if (ThoiHan_CT != null)
                                            {
                                                // Định biên chưa cập nhật
                                                DateTime THNT = (DateTime)item.NgayXuat;
                                                // Định biên đã cập nhật
                                                DateTime TTHNTT = THNT.AddMonths((int)ThoiHan_CT.ThoiHan);

                                                db_context.ThoiHanBHLDDKCT_update(ThoiHan_CT.IDTHDDKCT, 87, ThoiHan_CT.ThoiHan, THNT, TTHNTT, ThoiHan_CT.SoLuong, 28, 1, null);
                                            }
                                        }
                                        else if (item1.Size == 10)
                                        {
                                            var ThoiHan_CT = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == ThoiHan.IDTHDK && x.BHLDID == 83).FirstOrDefault();
                                            if (ThoiHan_CT != null)
                                            {
                                                // Định biên chưa cập nhật
                                                DateTime THNT = (DateTime)item.NgayXuat;
                                                // Định biên đã cập nhật
                                                DateTime TTHNTT = THNT.AddMonths((int)ThoiHan_CT.ThoiHan);

                                                db_context.ThoiHanBHLDDKCT_update(ThoiHan_CT.IDTHDDKCT, 83, ThoiHan_CT.ThoiHan, THNT, TTHNTT, ThoiHan_CT.SoLuong, 28, 1, null);
                                            }
                                        }
                                        else if (item1.Size == 11)
                                        {
                                            var ThoiHan_CT = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == ThoiHan.IDTHDK && x.BHLDID == 94).FirstOrDefault();
                                            if (ThoiHan_CT != null)
                                            {
                                                // Định biên chưa cập nhật
                                                DateTime THNT = (DateTime)item.NgayXuat;
                                                // Định biên đã cập nhật
                                                DateTime TTHNTT = THNT.AddMonths((int)ThoiHan_CT.ThoiHan);

                                                db_context.ThoiHanBHLDDKCT_update(ThoiHan_CT.IDTHDDKCT, 94, ThoiHan_CT.ThoiHan, THNT, TTHNTT, ThoiHan_CT.SoLuong, 28, 1, null);
                                            }

                                        }
                                        else if (item1.Size == 12)
                                        {
                                            var ThoiHan_CT = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == ThoiHan.IDTHDK && x.BHLDID == 82).FirstOrDefault();
                                            if (ThoiHan_CT != null)
                                            {
                                                // Định biên chưa cập nhật
                                                DateTime THNT = (DateTime)item.NgayXuat;
                                                // Định biên đã cập nhật
                                                DateTime TTHNTT = THNT.AddMonths((int)ThoiHan_CT.ThoiHan);

                                                db_context.ThoiHanBHLDDKCT_update(ThoiHan_CT.IDTHDDKCT, 82, ThoiHan_CT.ThoiHan, THNT, TTHNTT, ThoiHan_CT.SoLuong, 28, 1, null);
                                            }

                                        }
                                        else if (item1.Size == 13)
                                        {
                                            var ThoiHan_CT = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == ThoiHan.IDTHDK && x.BHLDID == 89).FirstOrDefault();
                                            if (ThoiHan_CT != null)
                                            {
                                                // Định biên chưa cập nhật
                                                DateTime THNT = (DateTime)item.NgayXuat;
                                                // Định biên đã cập nhật
                                                DateTime TTHNTT = THNT.AddMonths((int)ThoiHan_CT.ThoiHan);

                                                db_context.ThoiHanBHLDDKCT_update(ThoiHan_CT.IDTHDDKCT, 89, ThoiHan_CT.ThoiHan, THNT, TTHNTT, ThoiHan_CT.SoLuong, 28, 1, null);
                                            }

                                        }

                                    }
                                    else if (item1.BHLDID == 82)
                                    {
                                        var ThoiHan_CT = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == ThoiHan.IDTHDK && x.BHLDID == 89).FirstOrDefault();
                                        if (ThoiHan_CT != null)
                                        {
                                            // Định biên chưa cập nhật
                                            DateTime THNT = (DateTime)item.NgayXuat;
                                            // Định biên đã cập nhật
                                            DateTime TTHNTT = THNT.AddMonths((int)ThoiHan_CT.ThoiHan);

                                            db_context.ThoiHanBHLDDKCT_update(ThoiHan_CT.IDTHDDKCT, ThoiHan_CT.BHLDID, ThoiHan_CT.ThoiHan, THNT, TTHNTT, ThoiHan_CT.SoLuong, 28, 1, null);
                                        }
                                    }
                                    else if (item1.BHLDID == 12)
                                    {
                                        var ThoiHan_CT = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == ThoiHan.IDTHDK && x.BHLDID == 11).FirstOrDefault();
                                        if (ThoiHan_CT != null)
                                        {
                                            // Định biên chưa cập nhật
                                            DateTime THNT = (DateTime)item.NgayXuat;
                                            // Định biên đã cập nhật
                                            DateTime TTHNTT = THNT.AddMonths((int)ThoiHan_CT.ThoiHan);

                                            db_context.ThoiHanBHLDDKCT_update(ThoiHan_CT.IDTHDDKCT, ThoiHan_CT.BHLDID, ThoiHan_CT.ThoiHan, THNT, TTHNTT, ThoiHan_CT.SoLuong, item1.Size, 1, null);
                                        }
                                    }
                                    else if (item1.BHLDID == 11)
                                    {
                                        var ThoiHan_CT = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == ThoiHan.IDTHDK && x.BHLDID == 12).FirstOrDefault();
                                        if (ThoiHan_CT != null)
                                        {
                                            // Định biên chưa cập nhật
                                            DateTime THNT = (DateTime)item.NgayXuat;
                                            // Định biên đã cập nhật
                                            DateTime TTHNTT = THNT.AddMonths((int)ThoiHan_CT.ThoiHan);

                                            db_context.ThoiHanBHLDDKCT_update(ThoiHan_CT.IDTHDDKCT, ThoiHan_CT.BHLDID, ThoiHan_CT.ThoiHan, THNT, TTHNTT, ThoiHan_CT.SoLuong, item1.Size, 1, null);
                                        }
                                    }

                                }
                            }
                        }


                    }
                }
                else if (LoạiCN == 3)
                {
                    var Update_Size = db_context.ThoiHanBHLDDKCTs.Where(x => x.Size == null || x.Size == 0).ToList();
                    foreach (var item in Update_Size)
                    {
                        var TB_ID = db_context.TrangBiDKs.Where(x => x.IDTBDK == item.BHLDID).FirstOrDefault();
                        if (TB_ID.LoaiSize == 1)
                        {
                            var Check_ = db_context.TrangBiDKs.Where(x => x.LoaiSize == 1).ToList();
                            foreach (var item1 in Check_)
                            {
                                var Check_1 = db_context.ThoiHanBHLDDKCTs.Where(x => x.BHLDID == item1.IDTBDK && x.THDKID == item.THDKID).FirstOrDefault();
                                if (Check_1 != null && Check_1.Size != null)
                                {
                                    db_context.ThoiHanBHLDDKCT_update(item.IDTHDDKCT, item.BHLDID, item.ThoiHan, item.NgayNV, item.ThoiHanNTT, item.SoLuong, Check_1.Size, 1, null);
                                }
                            }
                        }
                        else if (TB_ID.LoaiSize == 2)
                        {
                            var Check_ = db_context.TrangBiDKs.Where(x => x.LoaiSize == 2).ToList();
                            foreach (var item1 in Check_)
                            {
                                var Check_1 = db_context.ThoiHanBHLDDKCTs.Where(x => x.BHLDID == item1.IDTBDK && x.THDKID == item.THDKID).FirstOrDefault();
                                if (Check_1 != null && Check_1.Size != null)
                                {
                                    db_context.ThoiHanBHLDDKCT_update(item.IDTHDDKCT, item.BHLDID, item.ThoiHan, item.NgayNV, item.ThoiHanNTT, item.SoLuong, Check_1.Size, 1, null);
                                }
                            }
                        }
                        else if (TB_ID.LoaiSize == 3)
                        {
                            db_context.ThoiHanBHLDDKCT_update(item.IDTHDDKCT, item.BHLDID, item.ThoiHan, item.NgayNV, item.ThoiHanNTT, item.SoLuong, 28, 1, null);
                        }

                    }
                }
                else if (LoạiCN == 4)
                {
                    var ThoiHan = db_context.ThoiHanBHLDDKs.ToList();
                    foreach (var item in ThoiHan)
                    {
                        var ThoiHan_CT = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == item.IDTHDK).ToList();
                        foreach (var item1 in ThoiHan_CT)
                        {
                            ID = item1.IDTHDDKCT;
                            if (item1.BHLDID == 79)
                            {
                                var ThoiHan_Up = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == item.IDTHDK && x.BHLDID == 79).FirstOrDefault();
                                if (ThoiHan_Up != null)
                                {
                                    if (ThoiHan_Up.NgayNV == null || ThoiHan_Up.NgayNV == DateTime.Parse("0001/01/01"))
                                    {
                                        var ThoiHan_Update = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == item.IDTHDK && x.BHLDID == 1 ||
                                                                                      x.THDKID == item.IDTHDK && x.BHLDID == 2).FirstOrDefault();
                                        if (ThoiHan_Update != null)
                                        {

                                            if (ThoiHan_Update.NgayNV != null && ThoiHan_Update.NgayNV != DateTime.Parse("0001/01/01"))
                                            {
                                                DateTime THNT = (DateTime)ThoiHan_Update.NgayNV;
                                                DateTime THNTT = THNT.AddMonths(Convert.ToInt32(item1.ThoiHan));

                                                db_context.ThoiHanBHLDDKCT_update(item1.IDTHDDKCT, 79, item1.ThoiHan, THNT, THNTT, item1.SoLuong, 28, 1, null);
                                            }
                                        }
                                    }
                                }
                            }
                            else if (item1.BHLDID == 80)
                            {
                                var ThoiHan_Up = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == item.IDTHDK && x.BHLDID == 80).FirstOrDefault();
                                if (ThoiHan_Up != null)
                                {
                                    if (ThoiHan_Up.NgayNV == null || ThoiHan_Up.NgayNV == DateTime.Parse("0001/01/01"))
                                    {
                                        var ThoiHan_Update = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == item.IDTHDK && x.BHLDID == 81
                                                                                            || x.THDKID == item.IDTHDK && x.BHLDID == 82
                                                                                            || x.THDKID == item.IDTHDK && x.BHLDID == 83
                                                                                            || x.THDKID == item.IDTHDK && x.BHLDID == 85
                                                                                            || x.THDKID == item.IDTHDK && x.BHLDID == 86
                                                                                            || x.THDKID == item.IDTHDK && x.BHLDID == 87
                                                                                            || x.THDKID == item.IDTHDK && x.BHLDID == 89
                                                                                            || x.THDKID == item.IDTHDK && x.BHLDID == 92).FirstOrDefault();
                                        if (ThoiHan_Update != null)
                                        {
                                            if (ThoiHan_Update.NgayNV != null && ThoiHan_Update.NgayNV != DateTime.Parse("0001/01/01"))
                                            {
                                                DateTime THNT = (DateTime)ThoiHan_Update.NgayNV;
                                                DateTime THNTT = THNT.AddMonths(Convert.ToInt32(item1.ThoiHan));

                                                db_context.ThoiHanBHLDDKCT_update(item1.IDTHDDKCT, 80, item1.ThoiHan, THNT, THNTT, item1.SoLuong, 28, 1, null);
                                            }
                                        }
                                    }
                                }
                            }
                            else if (item1.BHLDID == 78)
                            {
                                var ThoiHan_Up = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == item.IDTHDK && x.BHLDID == 78).FirstOrDefault();
                                if (ThoiHan_Up != null)
                                {
                                    if (ThoiHan_Up.NgayNV == null || ThoiHan_Up.NgayNV == DateTime.Parse("0001/01/01"))
                                    {
                                        var ThoiHan_Update = db_context.ThoiHanBHLDDKCTs.Where(x => x.THDKID == item.IDTHDK && x.BHLDID == 44).FirstOrDefault();
                                        if (ThoiHan_Update != null)
                                        {
                                            if (ThoiHan_Update.NgayNV != null && ThoiHan_Update.NgayNV != DateTime.Parse("0001/01/01"))
                                            {
                                                DateTime THNT = (DateTime)ThoiHan_Update.NgayNV;
                                                DateTime THNTT = THNT.AddMonths(Convert.ToInt32(item1.ThoiHan));
                                                db_context.ThoiHanBHLDDKCT_update(item1.IDTHDDKCT, 78, item1.ThoiHan, THNT, THNTT, item1.SoLuong, 28, 1, null);
                                            }

                                        }

                                    }
                                }

                            }
                        }


                    }
                }
                else if (LoạiCN == 5)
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

                    var Th = db_context.DinhBienTHs.Where(x => x.NgayXuat >= Begind && x.NgayXuat <= Endd && x.TinhTrangID == 1).ToList();
                    foreach (var item in Th)
                    {
                        var th = db_context.ThoiHanBHLDDKs.Where(x => x.NhanSuID == item.NhanSuID).FirstOrDefault();
                        var Dk_ct = db_context.BHLDTHs.Where(x => x.DBTHID == item.IDDBTH && x.GhiChu == null || x.DBTHID == item.IDDBTH && x.GhiChu == "").ToList();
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
                }

                TempData["msgError"] = "<script>alert('Cập nhật thành công');</script>";
            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Có lỗi ở ID: " + ID + "');</script>";
            }
            return RedirectToAction("Index", "ShowPeriod");
        }

        public ActionResult Approve(int? id)
        {
            var ID_PhongBan = db_context.ThoiHanBHLDDKs.Where(x => x.IDTHDK == id).FirstOrDefault();
            try
            {
                db_context.ThoiHanBHLDDK_updatePD(id, 1);

                TempData["msgSuccess"] = "<script>alert('Phê duyệt thành công');</script>";
            }
            catch (Exception e)
            {

                TempData["msgSuccess"] = "<script>alert('Phê duyệt thất bại " + e.Message + " ');</script>";
            }

            return RedirectToAction("Index", "ShowPeriod", new { IDPhongBan = ID_PhongBan.PhongBanID, ID = ID_PhongBan.NhanSuID });
        }
        public ActionResult Cancel(int? id)
        {
            var ID_PhongBan = db_context.ThoiHanBHLDDKs.Where(x => x.IDTHDK == id).FirstOrDefault();
            try
            {
                db_context.ThoiHanBHLDDK_updatePD(id, 0);

                TempData["msgSuccess"] = "<script>alert('Phê duyệt thành công');</script>";
            }
            catch (Exception e)
            {

                TempData["msgSuccess"] = "<script>alert('Phê duyệt thất bại " + e.Message + " ');</script>";
            }

            return RedirectToAction("Index", "ShowPeriod", new { IDPhongBan = ID_PhongBan.PhongBanID, ID = ID_PhongBan.NhanSuID });
        }

    }
}