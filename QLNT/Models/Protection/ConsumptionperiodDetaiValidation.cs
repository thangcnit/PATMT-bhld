using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace QLNT.Models
{
    public class ConsumptionperiodDetaiValidation
    {
        public int IDTHT_CT { get; set; }

        public int THTID { get; set; }
        [Required(ErrorMessage = "Nhập trạng bị bảo hộ lao động")]
        public int BHLDID { get; set; }
        public string TenBHLD { get; set; }
        [Required(ErrorMessage = "Nhập thời hạn")]
        public int ThoiHan { get; set; }
        [Required(ErrorMessage = "Nhập ngày")]
        public DateTime ThoiHanNT { get; set; }

        public DateTime ThoiHanNTT { get; set; }
        public int SoLuong { get; set; }
        public int SizeID { get; set; }
        public string TenSize { get; set; }
        public DateTime THNT { get; set; }
        public int IDSD { get; set; }
        public string Tentinhtrang { get; set; }
        public string GhiChu { get; set; }
        public DateTime? Begind { get; set; }

        public DateTime? Endd { get; set; }
        public int PheDuyetID { get; set; }
    }
}