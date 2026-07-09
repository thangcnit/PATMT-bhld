using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QLNT.Models.Protection
{
    public class FileDurationValidation
    {
        public int IDUploadDuration { get; set; }
        public int PhongBanID { get; set; }
        public string TenPB { get; set; }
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

        public DateTime? Endd { get; set; }
    }
}