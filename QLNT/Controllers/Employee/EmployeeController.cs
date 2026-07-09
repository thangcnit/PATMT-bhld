using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity.Core.Objects;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using QLNT.Models;

namespace QLNT.Controllers.Employee
{
    public class EmployeeController : Controller
    {
        // GET: Employee
        QLNhaThauEntities _db = new QLNhaThauEntities();
        public ActionResult Index()
        {

            return View();
        }
        public String GetToken()
        {
            string url = ConfigurationManager.AppSettings["LinkToken"];
            string username = "HPDQ26802";
            string password = "180701";
            var httpRequest = (HttpWebRequest)WebRequest.Create(url);
            httpRequest.Method = "POST";
            httpRequest.ContentType = "application/json";
            var data = @"{
                          ""username"":""" + username + @""",
                          ""password"":""" + password + @"""
                        }";
            using (var streamWriter = new StreamWriter(httpRequest.GetRequestStream()))
            {
                streamWriter.Write(data);
            }
            var token = "";
            try
            {
                WebResponse httpResponse = httpRequest.GetResponse();
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {

                    var result = streamReader.ReadToEnd();
                    JObject json = JObject.Parse(result);
                    var a = json["data"]["tokenLogin"].ToString();
                    token = a;
                }
            }
            catch (WebException webex)
            {
                WebResponse errResp = webex.Response;
                using (Stream respStream = errResp.GetResponseStream())
                {
                    StreamReader reader = new StreamReader(respStream);
                    string text = reader.ReadToEnd();
                }
            }
            return token;
        }
        //public List<Employees_API.data> GetAPI()
        //{
        //    var token = GetToken();
        //    string link = ConfigurationManager.AppSettings["LinkAPI"];
        //    using (var httpClient = new HttpClient())
        //    {
        //        try
        //        {
        //            // Thêm header Authorization
        //            httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        //            // Gửi request và nhận JSON
        //            var response = httpClient.GetAsync(link).Result;

        //            if (response.IsSuccessStatusCode)
        //            {
        //                var json = response.Content.ReadAsStringAsync().Result;

        //                // Xử lý JSON nếu không đúng chuẩn
        //                if (json.StartsWith("{\"data\":"))
        //                {
        //                    // Ví dụ: loại bỏ ký tự thừa
        //                    json = json.Remove(0, 36);
        //                    json = json.Replace("}]}", "}]}");
        //                }

        //                // Parse JSON thành danh sách đối tượng
        //                var list = JsonConvert.DeserializeObject<List<Employees_API.data>>(json);
        //                return list.ToList();
        //            }
        //            else
        //            {
        //                throw new Exception($"API call failed with status code: {response.StatusCode}");
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            // Ghi log lỗi
        //            Console.WriteLine($"Error: {ex.Message}");
        //            return new List<Employees_API.data>();
        //        }
        //    }
        //}

        List<Employees_API.data> GetAPI()
        {
            var GetTo = GetToken();
            string path = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\JsonHPDQ.json";
            string link = ConfigurationManager.AppSettings["LinkAPI"];
            using (WebClient webClient = new WebClient())
            {
                var token = "Bearer " + GetTo;

                webClient.Encoding = Encoding.UTF8;
                webClient.Headers.Add("Authorization", token);
                webClient.DownloadFile(link, path);
                var json = webClient.DownloadString(path);
                //Getdata(json);
                //Json khong dung chuan
                //=>Nen cat chuoi, cat chuoi the nay cu chuoi qua
                json = json.Remove(0, 36);
                json = json.Replace("}]}", "}]");
                var list = JsonConvert.DeserializeObject<List<Employees_API.data>>(json);
                return list.ToList();
            }

        }
        public string Getdata(string Content)
        {
            string pattern = "[^data$]]";
            Regex Title = new Regex(pattern);
            Match m = Title.Match(Content);
            if (m.Success)
                return m.ToString();
            return "";
        }
        public int GetIDPhongBan(string TenPB)
        {
            var model = _db.PhongBans.Where(x => x.TenPhongBan == TenPB).FirstOrDefault();
            if (model == null)
                return 0;
            return model.IDPhongBan;
        }
        public int GetIDViTri(string TenViTri)
        {
            var model = _db.Vitris.Where(x => x.TenViTri == TenViTri).FirstOrDefault();
            if (model == null)
                return 0;
            return model.IDViTri;
        }
        public static string convertToUnSign(string s)
        {
            Regex regex = new Regex("\\p{IsCombiningDiacriticalMarks}+");
            string temp = s.Normalize(NormalizationForm.FormD);
            return regex.Replace(temp, String.Empty).Replace('\u0111', 'd').Replace('\u0110', 'D');
        }
         public ActionResult Sync()
        {
            string MaNV, sMaNV;
            int IDViTri, IDPhongBan;
            int dtc = 0;
            string msg = "";
            if (Session["TK"] != null)
            {
                //NhanVien users = (NhanVien)Session["TK"];
                //List<NhanVien> LNV = _db.NhanViens.ToList();
                string _MaNV = Session["MaNV"].ToString();
                if (_MaNV == "HPDQ26802" || _MaNV == "HPDQ16961" || _MaNV == "HPDQ12806" || _MaNV == "HPDQ08986")
                {
                    List<Employees_API.data> listNV = GetAPI();
                    if (listNV.Count > 0)
                    {
                        foreach (var item in listNV)
                        {
                            if (item.manv != null)
                            {
                                MaNV = item.manv;
                                sMaNV = MaNV.Substring(0, 4);
                            
                                var rsnv = _db.NhanViens.Where(x => x.MaNV == MaNV).FirstOrDefault();
                                if (rsnv == null)
                                {
                                    if ((sMaNV == "HPDQ" && MaNV.Length==9) || (MaNV.Substring(0, 3) == "RAY") || (MaNV.Substring(0, 5) == "KCNHT") || (MaNV.Substring(0, 5) == "CBGPY"))
                                    //if ((MaNV.Substring(0, 3) == "RAY") || (MaNV.Substring(0, 5) == "KCNHT"))

                                    {
                                        ObjectParameter IDPhongBanout = new ObjectParameter("IDPhongBan", typeof(int));
                                        ObjectParameter IDViTriout = new ObjectParameter("IDViTri", typeof(int));
                                        IDPhongBan = GetIDPhongBan(item.phongban);
                                        if (IDPhongBan == 0)
                                        {
                                            _db.PhongBan_insert(IDPhongBanout, item.phongban);
                                            IDPhongBan = Convert.ToInt32(IDPhongBanout.Value);
                                        }
                                        IDViTri = GetIDViTri(item.vitri);
                                        if (IDViTri == 0)
                                        {
                                            _db.Vitri_insert(IDViTriout, item.vitri);
                                            IDViTri = Convert.ToInt32(IDViTriout.Value);
                                        }
                                        _db.Nhanvien_API_insert(MaNV, item.hoten, convertToUnSign(item.hoten), item.diachi, item.sodienthoai, DateTime.ParseExact(item.ngayvaolam, "dd/MM/yyyy", CultureInfo.InvariantCulture),null, IDPhongBan, item.tinhtranglamviec, IDViTri, item.cmnd);
                                    }
                                }
                                else
                                {
                                    if ((sMaNV == "HPDQ" && MaNV.Length == 9)|| (MaNV.Substring(0, 3) == "RAY") || (MaNV.Substring(0, 5) == "KCNHT") || (MaNV.Substring(0, 5) == "CBGPY"))
                                    //if ((MaNV.Substring(0, 3) == "RAY") || (MaNV.Substring(0, 5) == "KCNHT"))
                                    {
                                        ObjectParameter IDPhongBanout = new ObjectParameter("IDPhongBan", typeof(int));
                                        ObjectParameter IDViTriout = new ObjectParameter("IDViTri", typeof(int));
                                        IDPhongBan = GetIDPhongBan(item.phongban);
                                        if (IDPhongBan == 0)
                                        {
                                            _db.PhongBan_insert(IDPhongBanout, item.phongban);
                                            IDPhongBan = Convert.ToInt32(IDPhongBanout.Value);
                                        }
                                        IDViTri = GetIDViTri(item.vitri);
                                        if (IDViTri == 0)
                                        {
                                            _db.Vitri_insert(IDViTriout, item.vitri);
                                            IDViTri = Convert.ToInt32(IDViTriout.Value);
                                        }
                                        if (rsnv.IDPhongBan != IDPhongBan || rsnv.IDViTri != IDViTri || rsnv.IDTinhTrangLV != item.tinhtranglamviec)
                                        {
                                            if(rsnv.IDTinhTrangLV == 0)
                                            {
                                                if (item.ngaynghiviec == null)
                                                {
                                                    //_db.NhanSu_update(rsnv.ID, MaNV, item.hoten, "", IDPhongBan, rsnv.IDViTri, rsnv.NgayVaoLam, rsnv.IDTinhTrangLV );
                                                    _db.Nhanvien_API_update(MaNV, item.hoten, item.diachi, item.sodienthoai, null, IDPhongBan, 0, IDViTri);
                                                    dtc++;

                                                }
                                                else
                                                {
                                                    if (item.tinhtranglamviec == 0)
                                                    {
                                                        _db.Nhanvien_API_update(MaNV, item.hoten, item.diachi, item.sodienthoai, DateTime.ParseExact(item.ngaynghiviec, "dd/MM/yyyy", CultureInfo.InvariantCulture), IDPhongBan, 0, IDViTri);
                                                        if (rsnv.NgayCapNhat == null)
                                                        {
                                                            var NCN = DateTime.Now;
                                                            _db.Nhanvien_update_NCN(MaNV, NCN);
                                                        }
                                                        dtc++;

                                                    }

                                                }
                                            }
                                            else
                                            {
                                                if (item.ngaynghiviec == null)
                                                {
                                                    //_db.NhanSu_update(rsnv.ID, MaNV, item.hoten, "", IDPhongBan, rsnv.IDViTri, rsnv.NgayVaoLam, rsnv.IDTinhTrangLV );
                                                    _db.Nhanvien_API_update(MaNV, item.hoten, item.diachi, item.sodienthoai, null, IDPhongBan, item.tinhtranglamviec, IDViTri);
                                                    dtc++;

                                                }
                                                else
                                                {
                                                    if (item.tinhtranglamviec == 0)
                                                    {
                                                        _db.Nhanvien_API_update(MaNV, item.hoten, item.diachi, item.sodienthoai, DateTime.ParseExact(item.ngaynghiviec, "dd/MM/yyyy", CultureInfo.InvariantCulture), IDPhongBan, item.tinhtranglamviec, IDViTri);
                                                        if (rsnv.NgayCapNhat == null)
                                                        {
                                                            var NCN = DateTime.Now;
                                                            _db.Nhanvien_update_NCN(MaNV, NCN);
                                                        }
                                                        dtc++;

                                                    }

                                                }
                                            }
                                            

                                        }

                                    }
                                }
                            }

                        }
                        if (dtc != 0)
                        {
                            msg = "Cập nhật thông tin được " + dtc + " nhân viên";
                        }
                        TempData["msgSuccess"] = "<script>alert('" + msg + "');</script>";
                    }
                }
            }
            else
            {
                return RedirectToAction("", "Login");
            }
            return RedirectToAction("Index", "Listemployee");
        }
    }
}