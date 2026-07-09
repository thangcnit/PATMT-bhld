using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QLNT.Models
{
    public class ConsumedregularlyDetaiValidation
    {
        public int IDDBT_CT { get; set; }

        public int BHLDID { get; set; }
        public string TenBHLD { get; set; }

       
        public int DB_T_ID { get; set; }

        public int PhongBanID { get; set; }
        public DateTime NgayXuat { get; set; }
        public int SizeID { get; set; }
        public string TenSize{ get; set; }

        public int SoLuong { get; set; }

      
        public int ThoiHan { get; set; }

      
        public string GhiChu { get; set; }

        public int PheDuyetID { get; set; }
        public int IDUpload { get; set; }
        public int IDLoai { get; set; }
    }
}