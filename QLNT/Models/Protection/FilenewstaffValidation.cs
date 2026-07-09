using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QLNT.Models.Protection
{
    public class FilenewstaffValidation
    {
        public int IDUpload { get; set; }
        public int PhongBanID { get; set; }
        public string TenPB { get; set; }
        public int NhanVien_TK { get; set; }
        public int TenFile { get; set; }
        public string TenLBHLĐ { get; set; }
        public string FilePath { get; set; }
        public DateTime NgayTK { get; set; }
        public int TPBP { get; set; }
        public int TKTPBP { get; set; }
        public string TenTPBP { get; set; }
        public DateTime? NgayKDBP { get; set; }
        public int NVAT { get; set; }
        public int TKNVAT { get; set; }
        public string TenNVAT { get; set; }
        public DateTime? NgayKDNVAT { get; set; }
        public int TPAT { get; set; }
        public int TKTPAT { get; set; }
        public string TenTPAT { get; set; }
        public DateTime? NgayKDTPAT { get; set; }
        public string GhiChu { get; set; }
        public DateTime? Begind { get; set; }
        public HttpPostedFileBase ApproveFile { get; set; }
        public int IDDBDK { get; set; }
        public int IDDBTH { get; set; }
        public string Tu { get; set; }
        public string Den { get; set; }
        public int BHLDID { get; set; }
        public int Size { get; set; }
        public int Soluong { get; set; }
        public int STT { get; set; }
        public DateTime? Endd { get; set; }

        public int IDDSTK { get; set; }
        public int? NhanSuID { get; set; }
        public int IDTT { get; set; }
    }
}