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
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace QLNT.Controllers.Protection
{
    public class ShowConsumController : Controller
    {
        QLNhaThauEntities db_context = new QLNhaThauEntities();
        // GET: ShowConsum
        public ActionResult Index(int? page, int? IDPhongBan)
        {
            List<PhongBan> pb1 = db_context.PhongBans.ToList();
            if (IDPhongBan == null) IDPhongBan = 0;
            ViewBag.PBList = new SelectList(pb1, "IDPhongBan", "TenPhongBan", IDPhongBan);

            var nd = db_context.NguoiDungs.Where(x => x.IDNguoiDung == MyAuthentication.IDNguoidung).SingleOrDefault();
            var pbt = db_context.PhongBans.Where(x => x.IDPhongBan == nd.NhanVien.IDPhongBan).SingleOrDefault();


            var res = (from a in db_context.ThoiHanBHLĐ_T
                       join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                       join to in db_context.ToTheoDinhBiens on a.ToID equals to.IDT into ulist2
                       from to in ulist2.DefaultIfEmpty()
                       join px in db_context.PhanXuongTheoDinhBiens on a.PhanXuongID equals px.IDPX into ulist3
                       from px in ulist3.DefaultIfEmpty()
                       select new ConsumptionperiodValidation()
                       {
                           IDTHT = a.IDTHT,
                           PhongBanID = (int)a.PhongBanID,
                           PhanXuongID = (int)a.PhanXuongID,
                           TenPhanXuong = px.TenPhanXuong,
                           TenPhongBan = pb.TenPhongBan,
                           ToID = (int?)a.ToID ?? default,
                           TenTo = to.TenTo,
                           PheDuyetID = (int?)a.PheDuyetID ?? default
                       });
            if (nd.IDQuyen == 1 || nd.IDQuyen == 8)
            {
                res = res.Where(x => x.PhongBanID == IDPhongBan);
            }
            else
            {
                if (nd.BDAID == IDPhongBan)
                {
                    res = res.Where(x => x.PhongBanID == nd.BDAID);
                }
                else
                {
                    res = res.Where(x => x.PhongBanID == pbt.IDPhongBan);
                }

            }

            if (page == null) page = 1;
            int pageSize = 30;
            int pageNumber = ((int)(page ?? 1));
            return View(res.OrderBy(x => x.ToID).ToList().ToPagedList(pageNumber, pageSize));
        }


        public async Task<ActionResult> UpdateSize(int? IDPhongBan)
        {
            List<PhongBan> pb1 = db_context.PhongBans.ToList();
            if (IDPhongBan == null) IDPhongBan = 0;
            List<ThoiHanBHLĐ_T> danhSachDinhBiens = await db_context.ThoiHanBHLĐ_T.Where(x => x.PhongBanID == IDPhongBan).ToListAsync();

            foreach (var dinhBien in danhSachDinhBiens)
            {
                List<ThoiHanBHLĐ_T_CT> danhSachDinhBienCT = await db_context.ThoiHanBHLĐ_T_CT.Where(x => x.THTID == dinhBien.IDTHT).ToListAsync();
                foreach (var dinhBienCT in danhSachDinhBienCT)
                {
                    if(dinhBienCT.SizeID == null)
                    {
                        dinhBienCT.SizeID = 28;
                        db_context.ThoiHanBHLĐ_T_CT.AddOrUpdate(dinhBienCT);
                        await db_context.SaveChangesAsync();
                    }
                }
            }
            TempData["msgSuccess"] = "<script>alert('Cập nhật thành công!');</script>";
            return RedirectToAction("Index", "ShowConsum");
        }

        public ActionResult UpdatePheDuyet( int? IDPhongBan)
        {
            QLNT.Models.NguoiDung user;
            if (Session["TK"] != null)
            {
                user = ((QLNT.Models.NguoiDung)Session["TK"]);
                if(user.IDQuyen == 8 || user.IDQuyen == 1 || user.IDQuyen == 16)
                {
                    if (user.IDQuyen == 16) IDPhongBan = user.BDAID;
                    if (IDPhongBan == null) IDPhongBan = 0;
                    if (IDPhongBan == 0)
                    {
                        TempData["msgSuccess"] = "<script>alert('Vui lòng chọn BP/NM cần phê duyệt');</script>";

                        return RedirectToAction("Index", "ShowConsum");
                    }
                    else
                    {
                        var data = db_context.ThoiHanBHLĐ_T.Where(x => x.PhongBanID == IDPhongBan);
                        if (data.Count() > 0)
                        {
                            foreach (var item in data)
                            {
                                if(item.PheDuyetID == 0)
                                {
                                    item.PheDuyetID = 1;
                                    db_context.ThoiHanBHLĐ_T.AddOrUpdate(item);
                                }
                                
                            }
                            db_context.SaveChanges();
                            TempData["msgSuccess"] = "<script>alert('Cập nhật phê duyệt thành công!');</script>";
                            return RedirectToAction("Index", "ShowConsum");
                        }
                        else
                        {
                            TempData["msgSuccess"] = "<script>alert('Vui lòng chọn BP/NM cần phê duyệt');</script>";

                            return RedirectToAction("Index", "ShowConsum");
                        }
                    }
                }
                else
                {
                    TempData["msgSuccess"] = "<script>alert('Bạn không có quyền');</script>";
                return RedirectToAction("Index", "ShowConsum");
                }

  
                
            }
            else
            {
                TempData["msgSuccess"] = "<script>alert('Bạn không có quyền');</script>";
                return RedirectToAction("Index", "ShowConsum");
            }
                
           
        }
        public ActionResult Delete(int id)
        {
            var IDPhongBan = db_context.ThoiHanBHLĐ_T.Where(x => x.IDTHT == id).FirstOrDefault();
            try
            {

                var idbhldx = db_context.ThoiHanBHLĐ_T_CT.Where(x => x.THTID == id).ToList();
                foreach (var x in idbhldx)
                {
                    db_context.ThoiHanBHLĐ_T_CT_delete(x.IDTHT_CT);
                }
                db_context.ThoiHanBHLĐ_T_delete(id);
            }
            catch (Exception e)
            {
                TempData["msgError"] = "<script>alert('Xóa dữ liệu thất bại: Vui lòng xóa chi tiết trang bị BHLĐ');</script>";
            }
            return RedirectToAction("Index", "ShowConsum", new { IDPhongBan = IDPhongBan.PhongBanID });
        }
        public ActionResult ImportExcel()
        {
            return PartialView();
        }

        [HttpPost]
        public ActionResult ImportExcel(ConsumptionperiodValidation _DO)
        {
            int IDPhongBan = 0;
            string filePath = string.Empty;
            QLNT.Models.NguoiDung user;
            if (Session["TK"] != null)
            {
                user = ((QLNT.Models.NguoiDung)Session["TK"]);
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
                        string S = "";
                        string GhiChu = "";
                        int ID = 0;
                        string LoaiBH = "";
                        int Check_ = 0;
                        try
                        {
                            for (int i = 4; i < dt.Rows.Count; i++)
                            {
                                var aa = dt.Rows[i][0].ToString();
                                if (dt.Rows[i][0].ToString() != "")
                                {
                                    string PhongBan = dt.Rows[i][0].ToString().Trim();
                                    var CheckPB = db_context.PhongBans.Where(x => x.TenPhongBan == PhongBan).FirstOrDefault();
                                    if (CheckPB == null)
                                    {
                                        if (ID != 0)
                                        {
                                            db_context.ThoiHanBHLĐ_T_CT_delete(ID);
                                            db_context.ThoiHanBHLĐ_T_delete(ID);
                                        }
                                        TempData["msgSuccess"] = "<script>alert('Vui kiểm tra BP/NM tại dòng : " + (i + 1) + " ');</script>";

                                        return RedirectToAction("Index", "ShowConsum");
                                    }
                                    IDPhongBan = CheckPB.IDPhongBan;
                                    string PhanXuong = dt.Rows[i][1].ToString().Trim();
                                    var CheckPX = db_context.PhanXuongTheoDinhBiens.Where(x => x.TenPhanXuong == PhanXuong).FirstOrDefault();
                                    if (CheckPX == null)
                                    {
                                        if (ID != 0)
                                        {
                                            db_context.ThoiHanBHLĐ_T_CT_delete(ID);
                                            db_context.ThoiHanBHLĐ_T_delete(ID);
                                        }
                                        TempData["msgSuccess"] = "<script>alert('Vui kiểm tra Phân xưởng tại dòng : " + (i + 1) + " ');</script>";

                                        return RedirectToAction("Index", "ShowConsum");
                                    }

                                    string To = dt.Rows[i][2].ToString().Trim();
                                    var CheckT = db_context.ToTheoDinhBiens.Where(x => x.TenTo == To).FirstOrDefault();
                                    if (CheckT == null)
                                    {
                                        if (ID != 0)
                                        {
                                            db_context.ThoiHanBHLĐ_T_CT_delete(ID);
                                            db_context.ThoiHanBHLĐ_T_delete(ID);
                                        }
                                        TempData["msgSuccess"] = "<script>alert('Vui kiểm tra tổ tại dòng : " + (i + 1) + " ');</script>";

                                        return RedirectToAction("Index", "ShowConsum");
                                    }


                                    var Check = db_context.ThoiHanBHLĐ_T.Where(x => x.PhongBanID == CheckPB.IDPhongBan && x.ToID == CheckT.IDT && x.PhanXuongID == CheckPX.IDPX).FirstOrDefault();
                                    if (Check == null)
                                    {

                                        System.Data.Entity.Core.Objects.ObjectParameter returnIDTHT = new System.Data.Entity.Core.Objects.ObjectParameter("IDTHT", typeof(int));
                                        db_context.ThoiHanBHLĐ_T_insertDS(CheckPB.IDPhongBan, CheckPX.IDPX, CheckT.IDT, 0, returnIDTHT);
                                        int IDTHT = Convert.ToInt32(returnIDTHT.Value);
                                        ID = IDTHT;

                                        LoaiBH = dt.Rows[i][3].ToString().Trim();
                                        var CheckLBHLĐ = db_context.TrangBiDKs.Where(x => x.TenTrangBi == LoaiBH).FirstOrDefault();

                                        if (CheckLBHLĐ == null)
                                        {
                                            if (ID != 0)
                                            {
                                                db_context.ThoiHanBHLĐ_T_CT_delete(ID);
                                                db_context.ThoiHanBHLĐ_T_delete(ID);
                                            }
                                            TempData["msgSuccess"] = "<script>alert('Vui kiểm tra tên trang bị BHLĐ: " + LoaiBH + "  tại dòng  " + (i + 1) + "');</script>";

                                            return RedirectToAction("Index", "ShowConsum");
                                        }

                                        ĐVT = dt.Rows[i][4].ToString().Trim();
                                        S_SL = dt.Rows[i][5].ToString().Trim();
                                        S = dt.Rows[i][6].ToString().Trim();
                                        var Check_Size = db_context.Sizes.Where(x => x.TenSize == S).FirstOrDefault();
                                        if (Check_Size == null)
                                        {
                                            if (ID != 0)
                                            {
                                                db_context.ThoiHanBHLĐ_T_CT_delete(ID);
                                                db_context.ThoiHanBHLĐ_T_delete(ID);
                                            }
                                            TempData["msgSuccess"] = "<script>alert('Vui kiểm tra Size: " + S + "  tại dòng  " + (i + 1) + "');</script>";

                                            return RedirectToAction("Index", "ShowConsum");
                                        }
                                        if ((user.IDQuyen != 8 && user.IDQuyen != 1 || user.IDQuyen != 16))
                                        {
                                            T_TH = dt.Rows[i][7].ToString().Trim();

                                            GhiChu = dt.Rows[i][8].ToString().Trim();

                                            db_context.ThoiHanBHLĐ_T_CT_insert(IDTHT, CheckLBHLĐ.IDTBDK, Convert.ToInt32(T_TH), null, null, Convert.ToInt32(S_SL), Check_Size.IDSize, GhiChu);
                                            Check_ = 0;
                                        }
                                        else
                                        {
                                            string TH_NT = dt.Rows[i][7].ToString().Trim().Split(' ')[0].Replace("/", "-");
                                            if (TH_NT == "" && (user.IDQuyen != 8 && user.IDQuyen != 1 || user.IDQuyen != 16))
                                            {
                                                T_TH = dt.Rows[i][8].ToString().Trim();

                                                GhiChu = dt.Rows[i][9].ToString().Trim();

                                                db_context.ThoiHanBHLĐ_T_CT_insert(IDTHT, CheckLBHLĐ.IDTBDK, Convert.ToInt32(T_TH), null, null, Convert.ToInt32(S_SL), Check_Size.IDSize, GhiChu);
                                            }
                                            else
                                            {
                                                if(TH_NT == "")
                                                {
                                                    db_context.ThoiHanBHLĐ_T_CT_insert(IDTHT, CheckLBHLĐ.IDTBDK, Convert.ToInt32(T_TH), null, null, Convert.ToInt32(S_SL), Check_Size.IDSize, GhiChu);
                                                }
                                                else
                                                {
                                                    DateTime ThoiHanNhanTruoc = DateTime.ParseExact(TH_NT, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None);

                                                    T_TH = dt.Rows[i][8].ToString().Trim();

                                                    DateTime ThoiHanNhanTT = ThoiHanNhanTruoc.AddMonths(Convert.ToInt32(T_TH));
                                                    GhiChu = dt.Rows[i][9].ToString().Trim();

                                                    var aaa = db_context.ThoiHanBHLĐ_T_CT_insert(IDTHT, CheckLBHLĐ.IDTBDK, Convert.ToInt32(T_TH), ThoiHanNhanTruoc, ThoiHanNhanTT, Convert.ToInt32(S_SL), Check_Size.IDSize, GhiChu);
                                                }

                                                
                                            }

                                            Check_ = 0;
                                        }

                                    }
                                    else
                                    {
                                        Check.PheDuyetID = 0;
                                        db_context.ThoiHanBHLĐ_T.AddOrUpdate(Check);
                                        db_context.SaveChanges();
                                        Check_ = 1;
                                        ID = Check.IDTHT;
                                        LoaiBH = dt.Rows[i][3].ToString().Trim();
                                        var CheckLBHLĐ = db_context.TrangBiDKs.Where(x => x.TenTrangBi == LoaiBH).FirstOrDefault();

                                        if (CheckLBHLĐ == null)
                                        {

                                            TempData["msgSuccess"] = "<script>alert('Vui kiểm tra tên trang bị BHLĐ: " + LoaiBH + "  tại dòng  " + (i + 1) + "');</script>";

                                            return RedirectToAction("Index", "ShowConsum");
                                        }


                                        ĐVT = dt.Rows[i][4].ToString().Trim();
                                        S_SL = dt.Rows[i][5].ToString().Trim();
                                        S = dt.Rows[i][6].ToString().Trim();
                                        var Check_Size = db_context.Sizes.Where(x => x.TenSize == S).FirstOrDefault();
                                        if (Check_Size == null)
                                        {

                                            TempData["msgSuccess"] = "<script>alert('Vui kiểm tra Size: " + S + "  tại dòng  " + (i + 1) + "');</script>";

                                            return RedirectToAction("Index", "ShowConsum");
                                        }
                                        string TH_NT = dt.Rows[i][7].ToString().Trim().Split(' ')[0].Replace("/", "-");

                                        var ID_CT = db_context.ThoiHanBHLĐ_T_CT.Where(x => x.THTID == Check.IDTHT && x.BHLDID == CheckLBHLĐ.IDTBDK).FirstOrDefault();
                                        if (ID_CT != null)
                                        {

                                            if (user.IDQuyen != 8 && user.IDQuyen != 1 || user.IDQuyen != 16)
                                            {
                                                T_TH = dt.Rows[i][7].ToString().Trim();
                                                GhiChu = dt.Rows[i][8].ToString().Trim();

                                                db_context.ThoiHanBHLĐ_T_CT_update(ID_CT.IDTHT_CT, Check.IDTHT, CheckLBHLĐ.IDTBDK, Convert.ToInt32(T_TH), ID_CT.ThoiHanNT, ID_CT.ThoiHanNTT, Convert.ToInt32(S_SL), Check_Size.IDSize, GhiChu);
                                            }
                                            else
                                            {


                                                if (TH_NT == "" && (user.IDQuyen != 8 && user.IDQuyen != 1 || user.IDQuyen != 16))
                                                {

                                                    T_TH = dt.Rows[i][8].ToString().Trim();
                                                    GhiChu = dt.Rows[i][9].ToString().Trim();

                                                    db_context.ThoiHanBHLĐ_T_CT_update(ID_CT.IDTHT_CT, Check.IDTHT, CheckLBHLĐ.IDTBDK, Convert.ToInt32(T_TH), ID_CT.ThoiHanNT, ID_CT.ThoiHanNTT, Convert.ToInt32(S_SL), Check_Size.IDSize, GhiChu);
                                                }
                                                else
                                                {
                                                    if(TH_NT == "")
                                                    {
                                                        db_context.ThoiHanBHLĐ_T_CT_update(ID_CT.IDTHT_CT, Check.IDTHT, CheckLBHLĐ.IDTBDK, Convert.ToInt32(T_TH), ID_CT.ThoiHanNT, ID_CT.ThoiHanNTT, Convert.ToInt32(S_SL), Check_Size.IDSize, GhiChu);
                                                    }
                                                    else
                                                    {
                                                        DateTime ThoiHanNhanTruoc = DateTime.ParseExact(TH_NT, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None);
                                                        T_TH = dt.Rows[i][8].ToString().Trim();

                                                        DateTime ThoiHanNhanTT = ThoiHanNhanTruoc.AddMonths(Convert.ToInt32(T_TH));
                                                        GhiChu = dt.Rows[i][9].ToString().Trim();

                                                        db_context.ThoiHanBHLĐ_T_CT_update(ID_CT.IDTHT_CT, Check.IDTHT, CheckLBHLĐ.IDTBDK, Convert.ToInt32(T_TH), ThoiHanNhanTruoc, ThoiHanNhanTT, Convert.ToInt32(S_SL), Check_Size.IDSize, GhiChu);

                                                    }
                                                    
                                                }
                                            }
                                        }
                                        else
                                        {
                                            if (user.IDQuyen != 8 && user.IDQuyen != 1 || user.IDQuyen != 16)
                                            {
                                                T_TH = dt.Rows[i][7].ToString().Trim();
                                                GhiChu = dt.Rows[i][8].ToString().Trim();

                                                db_context.ThoiHanBHLĐ_T_CT_insert(ID, CheckLBHLĐ.IDTBDK, Convert.ToInt32(T_TH), null, null, Convert.ToInt32(S_SL), Check_Size.IDSize, GhiChu);
                                            }
                                            else
                                            {
                                                if (TH_NT == "" && (user.IDQuyen != 8 && user.IDQuyen != 1 || user.IDQuyen != 16))
                                                {

                                                    T_TH = dt.Rows[i][8].ToString().Trim();
                                                    GhiChu = dt.Rows[i][9].ToString().Trim();

                                                    db_context.ThoiHanBHLĐ_T_CT_insert(ID, CheckLBHLĐ.IDTBDK, Convert.ToInt32(T_TH), null, null, Convert.ToInt32(S_SL), Check_Size.IDSize, GhiChu);
                                                }
                                                else
                                                {
                                                    if(TH_NT == "")
                                                    {
                                                        db_context.ThoiHanBHLĐ_T_CT_insert(ID, CheckLBHLĐ.IDTBDK, Convert.ToInt32(T_TH), null, null, Convert.ToInt32(S_SL), Check_Size.IDSize, GhiChu);
                                                    }
                                                    else
                                                    {
                                                        DateTime ThoiHanNhanTruoc = DateTime.ParseExact(TH_NT, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None);
                                                        T_TH = dt.Rows[i][8].ToString().Trim();

                                                        DateTime ThoiHanNhanTT = ThoiHanNhanTruoc.AddMonths(Convert.ToInt32(T_TH));
                                                        GhiChu = dt.Rows[i][9].ToString().Trim();

                                                        db_context.ThoiHanBHLĐ_T_CT_insert(ID, CheckLBHLĐ.IDTBDK, Convert.ToInt32(T_TH), ThoiHanNhanTruoc, ThoiHanNhanTT, Convert.ToInt32(S_SL), Check_Size.IDSize, GhiChu);
                                                    }
                                                    
                                                }
                                            }

                                        }
                                    }
                                }



                                //không điền dòng tiếp theo
                                else
                                {
                                    if (Check_ == 0)
                                    {
                                        LoaiBH = dt.Rows[i][3].ToString().Trim();
                                        var CheckLBHLĐ = db_context.TrangBiDKs.Where(x => x.TenTrangBi == LoaiBH).FirstOrDefault();

                                        if (CheckLBHLĐ == null)
                                        {
                                            if (ID != 0)
                                            {
                                                db_context.ThoiHanBHLĐ_T_CT_delete(ID);
                                                db_context.ThoiHanBHLĐ_T_delete(ID);
                                            }
                                            TempData["msgSuccess"] = "<script>alert('Vui kiểm tra tên trang bị BHLĐ: " + LoaiBH + "  tại dòng  " + (i + 1) + "');</script>";

                                            return RedirectToAction("Index", "ShowConsum");
                                        }

                                        ĐVT = dt.Rows[i][4].ToString().Trim();
                                        S_SL = dt.Rows[i][5].ToString().Trim();
                                        S = dt.Rows[i][6].ToString().Trim();
                                        var Check_Size = db_context.Sizes.Where(x => x.TenSize == S).FirstOrDefault();
                                        if (Check_Size == null)
                                        {
                                            if (ID != 0)
                                            {
                                                db_context.ThoiHanBHLĐ_T_CT_delete(ID);
                                                db_context.ThoiHanBHLĐ_T_delete(ID);
                                            }
                                            TempData["msgSuccess"] = "<script>alert('Vui kiểm tra Size: " + S + "  tại dòng  " + (i + 1) + "');</script>";

                                            return RedirectToAction("Index", "ShowConsum");
                                        }

                                        string TH_NT = dt.Rows[i][7].ToString().Trim().Split(' ')[0].Replace("/", "-");

                                        var ID_CT = db_context.ThoiHanBHLĐ_T_CT.Where(x => x.THTID == ID && x.BHLDID == CheckLBHLĐ.IDTBDK).FirstOrDefault();
                                        if (ID_CT != null)
                                        {
                                            if(user.IDQuyen != 8 && user.IDQuyen != 1 || user.IDQuyen != 16)
                                            {
                                                T_TH = dt.Rows[i][7].ToString().Trim();
                                                GhiChu = dt.Rows[i][8].ToString().Trim();

                                                db_context.ThoiHanBHLĐ_T_CT_update(ID_CT.IDTHT_CT, ID, CheckLBHLĐ.IDTBDK, Convert.ToInt32(T_TH), ID_CT.ThoiHanNT, ID_CT.ThoiHanNTT, Convert.ToInt32(S_SL), Check_Size.IDSize, GhiChu);
                                            }
                                            else
                                            {
                                                if (TH_NT == "" && (user.IDQuyen != 8 && user.IDQuyen != 1 || user.IDQuyen != 16))
                                                {

                                                    T_TH = dt.Rows[i][8].ToString().Trim();
                                                    GhiChu = dt.Rows[i][9].ToString().Trim();

                                                    
                                                }
                                                else
                                                {
                                                    if(TH_NT == "")
                                                    {
                                                        db_context.ThoiHanBHLĐ_T_CT_update(ID_CT.IDTHT_CT, ID, CheckLBHLĐ.IDTBDK, Convert.ToInt32(T_TH), ID_CT.ThoiHanNT, ID_CT.ThoiHanNTT, Convert.ToInt32(S_SL), Check_Size.IDSize, GhiChu);
                                                    }
                                                    else
                                                    {
                                                        DateTime ThoiHanNhanTruoc = DateTime.ParseExact(TH_NT, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None);
                                                        T_TH = dt.Rows[i][8].ToString().Trim();

                                                        DateTime ThoiHanNhanTT = ThoiHanNhanTruoc.AddMonths(Convert.ToInt32(T_TH));
                                                        GhiChu = dt.Rows[i][9].ToString().Trim();

                                                        db_context.ThoiHanBHLĐ_T_CT_update(ID_CT.IDTHT_CT, ID, CheckLBHLĐ.IDTBDK, Convert.ToInt32(T_TH), ThoiHanNhanTruoc, ThoiHanNhanTT, Convert.ToInt32(S_SL), Check_Size.IDSize, GhiChu);
                                                    }
                                                    
                                                }
                                            }
                                            
                                        }
                                        else
                                        {
                                            if(user.IDQuyen != 8 && user.IDQuyen != 1 || user.IDQuyen != 16)
                                            {
                                                T_TH = dt.Rows[i][7].ToString().Trim();
                                                GhiChu = dt.Rows[i][8].ToString().Trim();

                                                db_context.ThoiHanBHLĐ_T_CT_insert(ID, CheckLBHLĐ.IDTBDK, Convert.ToInt32(T_TH), null, null, Convert.ToInt32(S_SL), Check_Size.IDSize, GhiChu);
                                            }
                                            else
                                            {
                                                if (TH_NT == "" && (user.IDQuyen != 8 && user.IDQuyen != 1 || user.IDQuyen != 16))
                                                {

                                                    T_TH = dt.Rows[i][8].ToString().Trim();
                                                    GhiChu = dt.Rows[i][9].ToString().Trim();

                                                    db_context.ThoiHanBHLĐ_T_CT_insert(ID, CheckLBHLĐ.IDTBDK, Convert.ToInt32(T_TH), null, null, Convert.ToInt32(S_SL), Check_Size.IDSize, GhiChu);
                                                }
                                                else
                                                {
                                                    if(TH_NT == "")
                                                    {
                                                        db_context.ThoiHanBHLĐ_T_CT_insert(ID, CheckLBHLĐ.IDTBDK, Convert.ToInt32(T_TH), null, null, Convert.ToInt32(S_SL), Check_Size.IDSize, GhiChu);
                                                    }
                                                    else
                                                    {
                                                        DateTime ThoiHanNhanTruoc = DateTime.ParseExact(TH_NT, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None);
                                                        T_TH = dt.Rows[i][8].ToString().Trim();

                                                        DateTime ThoiHanNhanTT = ThoiHanNhanTruoc.AddMonths(Convert.ToInt32(T_TH));
                                                        GhiChu = dt.Rows[i][9].ToString().Trim();

                                                        db_context.ThoiHanBHLĐ_T_CT_insert(ID, CheckLBHLĐ.IDTBDK, Convert.ToInt32(T_TH), ThoiHanNhanTruoc, ThoiHanNhanTT, Convert.ToInt32(S_SL), Check_Size.IDSize, GhiChu);
                                                    }
                                                    
                                                }

                                            }
                                            

                                        }


                                    }
                                    else
                                    {
                                        LoaiBH = dt.Rows[i][3].ToString().Trim();
                                        var CheckLBHLĐ = db_context.TrangBiDKs.Where(x => x.TenTrangBi == LoaiBH).FirstOrDefault();

                                        if (CheckLBHLĐ == null)
                                        {
                                            if (ID != 0)
                                            {
                                                db_context.ThoiHanBHLĐ_T_CT_delete(ID);
                                                db_context.ThoiHanBHLĐ_T_delete(ID);
                                            }
                                            TempData["msgSuccess"] = "<script>alert('Vui kiểm tra tên trang bị BHLĐ: " + LoaiBH + "  tại dòng  " + (i + 1) + "');</script>";

                                            return RedirectToAction("Index", "ShowConsum");
                                        }

                                        ĐVT = dt.Rows[i][4].ToString().Trim();
                                        S_SL = dt.Rows[i][5].ToString().Trim();
                                        S = dt.Rows[i][6].ToString().Trim();
                                        var Check_Size = db_context.Sizes.Where(x => x.TenSize == S).FirstOrDefault();
                                        if (Check_Size == null)
                                        {
                                            if (ID != 0)
                                            {
                                                db_context.ThoiHanBHLĐ_T_CT_delete(ID);
                                                db_context.ThoiHanBHLĐ_T_delete(ID);
                                            }
                                            TempData["msgSuccess"] = "<script>alert('Vui kiểm tra Size: " + S + "  tại dòng  " + (i + 1) + "');</script>";

                                            return RedirectToAction("Index", "ShowConsum");
                                        }
                                        string TH_NT = dt.Rows[i][7].ToString().Trim().Split(' ')[0].Replace("/", "-");

                                        var ID_CT = db_context.ThoiHanBHLĐ_T_CT.Where(x => x.THTID == ID && x.BHLDID == CheckLBHLĐ.IDTBDK).FirstOrDefault();
                                        if (ID_CT != null)
                                        {
                                            if(user.IDQuyen != 8 && user.IDQuyen != 1 || user.IDQuyen != 16)
                                            {
                                                T_TH = dt.Rows[i][7].ToString().Trim();
                                                GhiChu = dt.Rows[i][8].ToString().Trim();

                                                db_context.ThoiHanBHLĐ_T_CT_update(ID_CT.IDTHT_CT, ID, CheckLBHLĐ.IDTBDK, Convert.ToInt32(T_TH), ID_CT.ThoiHanNT, ID_CT.ThoiHanNTT, Convert.ToInt32(S_SL), Check_Size.IDSize, GhiChu);
                                            }
                                            else
                                            {
                                                if (TH_NT == "" && (user.IDQuyen != 8 && user.IDQuyen != 1 || user.IDQuyen != 16))
                                                {

                                                    T_TH = dt.Rows[i][8].ToString().Trim();
                                                    GhiChu = dt.Rows[i][9].ToString().Trim();

                                                    db_context.ThoiHanBHLĐ_T_CT_update(ID_CT.IDTHT_CT, ID, CheckLBHLĐ.IDTBDK, Convert.ToInt32(T_TH), ID_CT.ThoiHanNT, ID_CT.ThoiHanNTT, Convert.ToInt32(S_SL), Check_Size.IDSize, GhiChu);
                                                }
                                                else
                                                {
                                                    if(TH_NT == "")
                                                    {
                                                        db_context.ThoiHanBHLĐ_T_CT_update(ID_CT.IDTHT_CT, ID, CheckLBHLĐ.IDTBDK, Convert.ToInt32(T_TH), ID_CT.ThoiHanNT, ID_CT.ThoiHanNTT, Convert.ToInt32(S_SL), Check_Size.IDSize, GhiChu);
                                                    }
                                                    else
                                                    {
                                                        DateTime ThoiHanNhanTruoc = DateTime.ParseExact(TH_NT, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None);
                                                        T_TH = dt.Rows[i][8].ToString().Trim();

                                                        DateTime ThoiHanNhanTT = ThoiHanNhanTruoc.AddMonths(Convert.ToInt32(T_TH));
                                                        GhiChu = dt.Rows[i][9].ToString().Trim();

                                                        db_context.ThoiHanBHLĐ_T_CT_update(ID_CT.IDTHT_CT, ID, CheckLBHLĐ.IDTBDK, Convert.ToInt32(T_TH), ThoiHanNhanTruoc, ThoiHanNhanTT, Convert.ToInt32(S_SL), Check_Size.IDSize, GhiChu);
                                                    }
                                                   
                                                }
                                            }
                                            
                                        }
                                        else
                                        {
                                            if(user.IDQuyen != 8 && user.IDQuyen != 1 || user.IDQuyen != 16)
                                            {
                                                T_TH = dt.Rows[i][7].ToString().Trim();
                                                GhiChu = dt.Rows[i][8].ToString().Trim();

                                                db_context.ThoiHanBHLĐ_T_CT_insert(ID, CheckLBHLĐ.IDTBDK, Convert.ToInt32(T_TH), null, null, Convert.ToInt32(S_SL), Check_Size.IDSize, GhiChu);
                                            }
                                            else
                                            {
                                                if (TH_NT == "" && (user.IDQuyen != 8 && user.IDQuyen != 1 || user.IDQuyen != 16))
                                                {

                                                    T_TH = dt.Rows[i][8].ToString().Trim();
                                                    GhiChu = dt.Rows[i][9].ToString().Trim();

                                                    db_context.ThoiHanBHLĐ_T_CT_insert(ID, CheckLBHLĐ.IDTBDK, Convert.ToInt32(T_TH), null, null, Convert.ToInt32(S_SL), Check_Size.IDSize, GhiChu);
                                                }
                                                else
                                                {
                                                    if(TH_NT == "")
                                                    {
                                                        db_context.ThoiHanBHLĐ_T_CT_insert(ID, CheckLBHLĐ.IDTBDK, Convert.ToInt32(T_TH), null, null, Convert.ToInt32(S_SL), Check_Size.IDSize, GhiChu);
                                                    }
                                                    else
                                                    {
                                                        DateTime ThoiHanNhanTruoc = DateTime.ParseExact(TH_NT, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None);
                                                        T_TH = dt.Rows[i][8].ToString().Trim();

                                                        DateTime ThoiHanNhanTT = ThoiHanNhanTruoc.AddMonths(Convert.ToInt32(T_TH));
                                                        GhiChu = dt.Rows[i][9].ToString().Trim();

                                                        db_context.ThoiHanBHLĐ_T_CT_insert(ID, CheckLBHLĐ.IDTBDK, Convert.ToInt32(T_TH), ThoiHanNhanTruoc, ThoiHanNhanTT, Convert.ToInt32(S_SL), Check_Size.IDSize, GhiChu);
                                                    }
                                                   
                                                }
                                            }
                                            

                                        }
                                    }
                                }

                            }
                            TempData["msgSuccess"] = "<script>alert('Import dữ liệu thành công');</script>";

                        }
                        catch (Exception ex)
                        {
                            if (ID != 0)
                            {
                                db_context.ThoiHanBHLĐ_T_CT_delete(ID);
                                db_context.ThoiHanBHLĐ_T_delete(ID);
                            }

                            TempData["msgSuccess"] = "<script>alert('Vui kiểm tra lại:');</script>";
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
            }
            else
            {
                TempData["msgSuccess"] = "<script>alert('Vui lòng đăng nhập trước');</script>";
            }

            return RedirectToAction("Index", "ShowConsum", new { IDPhongBan = IDPhongBan });
        }


        public ActionResult Edit(int id)
        {
            var res = (from a in db_context.ThoiHanBHLĐ_T.Where(x => x.IDTHT == id)
                       select new ConsumptionperiodValidation()
                       {
                           IDTHT = a.IDTHT,
                           PhongBanID = (int)a.PhongBanID,
                           PhanXuongID = (int)a.PhanXuongID,
                           ToID = (int?)a.ToID ?? default,
                       }).ToList();
            ConsumptionperiodValidation DO = new ConsumptionperiodValidation();

            if (res.Count > 0)
            {
                foreach (var a in res)
                {
                    DO.IDTHT = a.IDTHT;
                    DO.PhongBanID = (int)a.PhongBanID;
                    DO.PhanXuongID = (int)a.PhanXuongID;
                    DO.ToID = (int?)a.ToID ?? default;
                }
                List<PhongBan> pb = db_context.PhongBans.ToList();
                ViewBag.PBList = new SelectList(pb, "IDPhongBan", "TenPhongBan");

                List<ToTheoDinhBien> to = db_context.ToTheoDinhBiens.ToList();
                ViewBag.TList = new SelectList(to, "IDT", "TenTo");

                List<PhanXuongTheoDinhBien> px = db_context.PhanXuongTheoDinhBiens.ToList();
                ViewBag.PXList = new SelectList(px, "IDPX", "TenPhanXuong");
            }
            else
            {
                return HttpNotFound();
            }
            return PartialView(DO);
        }
        [HttpPost]
        public ActionResult Edit(ConsumptionperiodValidation _DO)
        {
            try
            {
                db_context.ThoiHanBHLĐ_T_update(_DO.IDTHT, _DO.PhongBanID, _DO.PhanXuongID, _DO.ToID);


                TempData["msgSuccess"] = "<script>alert('Cập nhập thành công');</script>";
            }
            catch (Exception e)
            {
                TempData["msgSuccess"] = "<script>alert('Cập nhập thất bại " + e.Message + " ');</script>";
            }

            return RedirectToAction("Index", "ShowConsum", new { IDPhongBan = _DO.PhongBanID });
        }
        public ActionResult Approve(int? id, int? page)
        {
            var ID_PhongBan = db_context.ThoiHanBHLĐ_T.Where(x => x.IDTHT == id).FirstOrDefault();
            try
            {
                db_context.ThoiHanBHLĐ_T_PD(id, 1);
                TempData["msgSuccess"] = "<script>alert('Phê duyệt thành công');</script>";
            }
            catch (Exception e)
            {

                TempData["msgSuccess"] = "<script>alert('Phê duyệt thất bại " + e.Message + " ');</script>";
            }

            return RedirectToAction("Index", "ShowConsum", new { IDPhongBan = ID_PhongBan.PhongBanID, page = page });
        }
        public ActionResult Cancel(int? id, int? page)
        {
            var ID_PhongBan = db_context.ThoiHanBHLĐ_T.Where(x => x.IDTHT == id).FirstOrDefault();
            try
            {
                db_context.ThoiHanBHLĐ_T_PD(id, 0);
                TempData["msgSuccess"] = "<script>alert('Phê duyệt thành công');</script>";
            }
            catch (Exception e)
            {

                TempData["msgSuccess"] = "<script>alert('Phê duyệt thất bại " + e.Message + " ');</script>";
            }

            return RedirectToAction("Index", "ShowConsum", new { IDPhongBan = ID_PhongBan.PhongBanID, page = page });
        }


        private List<ConsumptionperiodValidation> GetPeriodicalperiod(int? IDPhongBan)
        {
            List<PhongBan> pb1 = db_context.PhongBans.ToList();
            if (IDPhongBan == null) IDPhongBan = 0;
            ViewBag.PBList = new SelectList(pb1, "IDPhongBan", "TenPhongBan", IDPhongBan);
            if(IDPhongBan == 0)
            {
                var res = (from a in db_context.ThoiHanBHLĐ_T
                           join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                           join to in db_context.ToTheoDinhBiens on a.ToID equals to.IDT into ulist2
                           from to in ulist2.DefaultIfEmpty()
                           join px in db_context.PhanXuongTheoDinhBiens on a.PhanXuongID equals px.IDPX into ulist3
                           from px in ulist3.DefaultIfEmpty()
                           select new ConsumptionperiodValidation()
                           {
                               IDTHT = a.IDTHT,
                               PhongBanID = (int)a.PhongBanID,
                               PhanXuongID = (int)a.PhanXuongID,
                               TenPhanXuong = px.TenPhanXuong,
                               TenPhongBan = pb.TenPhongBan,
                               ToID = (int?)a.ToID ?? default,
                               TenTo = to.TenTo,
                               PheDuyetID = (int?)a.PheDuyetID ?? default
                           }).ToList();
                return res.OrderBy(x => x.ToID).ToList();

            }
            else
            {
                var res = (from a in db_context.ThoiHanBHLĐ_T.Where(x => x.PhongBanID == IDPhongBan)
                           join pb in db_context.PhongBans on a.PhongBanID equals pb.IDPhongBan
                           join to in db_context.ToTheoDinhBiens on a.ToID equals to.IDT into ulist2
                           from to in ulist2.DefaultIfEmpty()
                           join px in db_context.PhanXuongTheoDinhBiens on a.PhanXuongID equals px.IDPX into ulist3
                           from px in ulist3.DefaultIfEmpty()
                           select new ConsumptionperiodValidation()
                           {
                               IDTHT = a.IDTHT,
                               PhongBanID = (int)a.PhongBanID,
                               PhanXuongID = (int)a.PhanXuongID,
                               TenPhanXuong = px.TenPhanXuong,
                               TenPhongBan = pb.TenPhongBan,
                               ToID = (int?)a.ToID ?? default,
                               TenTo = to.TenTo,
                               PheDuyetID = (int?)a.PheDuyetID ?? default
                           }).ToList();
                return res.OrderBy(x => x.ToID).ToList();
            }

               
        }
        private List<ConsumptionperiodDetaiValidation> GetDetai(int id)
        {

            var res = (from a in db_context.ThoiHanBHLĐ_T_CT.Where(x => x.THTID == id)
                       join th in db_context.ThoiHanBHLĐ_T on a.THTID equals th.IDTHT
                       join bh in db_context.TrangBiDKs on a.BHLDID equals bh.IDTBDK
                       select new ConsumptionperiodDetaiValidation()
                       {
                           IDTHT_CT = a.IDTHT_CT,
                           THTID = (int)th.IDTHT,
                           PheDuyetID = (int)th.PheDuyetID,
                           BHLDID = (int)a.BHLDID,
                           TenBHLD = bh.TenTrangBi,
                           ThoiHan = (int)a.ThoiHan,
                           ThoiHanNT = (DateTime?)a.ThoiHanNT ?? default,
                           ThoiHanNTT = (DateTime?)a.ThoiHanNTT ?? default,
                           SoLuong = (int)a.SoLuong,
                           SizeID = (int?)a.SizeID ?? default,
                           GhiChu = a.GhiChu,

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

                string fileNamemau = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\BM_EX_BP.xlsx";
                string fileNamemaunew = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\BM_EX_BP_Temp.xlsx";
                XLWorkbook Workbook = new XLWorkbook(fileNamemau);
                IXLWorksheet Worksheet = Workbook.Worksheet("BP");
                List<ConsumptionperiodValidation> Data = GetPeriodicalperiod(IDPhongBan);
                List<ConsumptionperiodDetaiValidation> Detai = null;
                List<PeriodicequipmentValidation> Equipment = GetEquipment();
                int row = 6, stt = 0, icol = 1;
                var Data_List = Data.OrderBy(x => x.ToID).ToList();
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

                        icol++;
                        Worksheet.Cell(row, icol).Value = item.TenPhanXuong;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                        PhanXuong = item.TenPhanXuong;
                        //Worksheet.Range(row, icol, (row + ChiTiet.Count), icol).Merge();

                        icol++;
                        Worksheet.Cell(row, icol).Value = item.TenTo;
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;
                        To = item.TenTo;
                        //Worksheet.Range(row, icol, (row + ChiTiet.Count), icol).Merge();

                        icol++;
                        Worksheet.Cell(row, icol).Value = "Không vị trí làm việc";
                        Worksheet.Cell(row, icol).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        Worksheet.Cell(row, icol).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        Worksheet.Cell(row, icol).Style.Alignment.WrapText = true;


                        Detai = GetDetai(item.IDTHT).ToList();

                        foreach (var item1 in Detai)
                        {
                            int icol1 = 1; icol1++;

                            if (item.IDTHT == item1.THTID)
                            {
                                icol++;
                                Worksheet.Cell(row, (icol1 + 3)).Value = item1.TenBHLD;
                                Worksheet.Cell(row, (icol1 + 3)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                                Worksheet.Cell(row, (icol1 + 3)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                Worksheet.Cell(row, (icol1 + 3)).Style.Alignment.WrapText = true;

                                var DVT = db_context.TrangBiDKs.Where(x => x.IDTBDK == item1.BHLDID).FirstOrDefault();
                                if (DVT.DonViTinh == null)
                                {
                                    icol++;
                                    Worksheet.Cell(row, (icol1 + 4)).Value = "";
                                    Worksheet.Cell(row, (icol1 + 4)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                    Worksheet.Cell(row, (icol1 + 4)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                    Worksheet.Cell(row, (icol1 + 4)).Style.Alignment.WrapText = true;
                                }
                                else
                                {
                                    icol++;
                                    Worksheet.Cell(row, (icol1 + 4)).Value = DVT.DonViTinh;
                                    Worksheet.Cell(row, (icol1 + 4)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                    Worksheet.Cell(row, (icol1 + 4)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                    Worksheet.Cell(row, (icol1 + 4)).Style.Alignment.WrapText = true;
                                }


                                icol++;
                                Worksheet.Cell(row, (icol1 + 5)).Value = item1.SoLuong;
                                Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                Worksheet.Cell(row, (icol1 + 5)).Style.Alignment.WrapText = true;

                                icol++;
                                if (item1.ThoiHanNT == DateTime.Parse("0001/01/01"))
                                {
                                    Worksheet.Cell(row, (icol1 + 6)).Value = "";
                                }
                                else
                                {
                                    Worksheet.Cell(row, (icol1 + 6)).Value = item1.ThoiHanNT;
                                }
                                Worksheet.Cell(row, (icol1 + 6)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row, (icol1 + 6)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                Worksheet.Cell(row, (icol1 + 6)).Style.Alignment.WrapText = true;
                                Worksheet.Cell(row, (icol1 + 6)).Style.DateFormat.Format = "dd-MM-yyyy";

                                icol++;
                                Worksheet.Cell(row, (icol1 + 7)).Value = item1.ThoiHan;
                                Worksheet.Cell(row, (icol1 + 7)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row, (icol1 + 7)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                Worksheet.Cell(row, (icol1 + 7)).Style.Alignment.WrapText = true;

                                icol++;
                                if (item1.ThoiHanNTT == DateTime.Parse("0001/01/01"))
                                {
                                    Worksheet.Cell(row, (icol1 + 8)).Value = "";
                                }
                                else
                                {
                                    Worksheet.Cell(row, (icol1 + 8)).Value = item1.ThoiHanNTT;
                                }
                                Worksheet.Cell(row, (icol1 + 8)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row, (icol1 + 8)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                Worksheet.Cell(row, (icol1 + 8)).Style.Alignment.WrapText = true;
                                Worksheet.Cell(row, (icol1 + 8)).Style.DateFormat.Format = "dd-MM-yyyy";

                                icol++;
                                Worksheet.Cell(row, (icol1 + 9)).Value = item1.GhiChu;
                                Worksheet.Cell(row, (icol1 + 9)).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                Worksheet.Cell(row, (icol1 + 9)).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                Worksheet.Cell(row, (icol1 + 9)).Style.Alignment.WrapText = true;
                                row++;
                            }
                        }
                    }
                    //row = row - 2;
                    Worksheet.Range("A6:K" + (row)).Style.Font.SetFontName("Times New Roman");
                    Worksheet.Range("A7:K" + (row)).Style.Font.SetFontSize(13);
                    Worksheet.Range("A7:K" + (row)).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    Worksheet.Range("A7:K" + (row)).Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                    //Worksheet.Cell("A3").Value = "Ngày xuất file: " + DateTime.Now.Date.ToString("dd/MM/yyyy");
                    Workbook.SaveAs(fileNamemaunew);
                   
                    var IDPB = db_context.PhongBans.Where(x => x.IDPhongBan == IDPhongBan).FirstOrDefault();
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                    string fileName = (IDPB == null? "Tất cả BP":IDPB.TenPhongBan) + ".xlsx";
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
                }
                else
                {

                    //Worksheet.Cell("A1").Value = "Ngày xuất file: " + DateTime.Now.Date.ToString("dd/MM/yyyy");
                    Workbook.SaveAs(fileNamemaunew);
                    var IDPB = db_context.PhongBans.Where(x => x.IDPhongBan == IDPhongBan).FirstOrDefault();
                    byte[] fileBytes = System.IO.File.ReadAllBytes(fileNamemaunew);
                    string fileName = (IDPB == null ? "Tất cả BP" : IDPB.TenPhongBan) + ".xlsx";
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