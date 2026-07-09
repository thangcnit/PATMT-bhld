
using Org.BouncyCastle.Crypto;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;

namespace QLNT.Models.Protection
{
    internal class PeriodicalDetailGetData
    {

        public int IDTHDDKCT { get; set; }

        public int THDKID { get; set; }

        public int BHLDID { get; set; }
        public string TenBHLD { get; set; }

        public int ThoiHan { get; set; }

        public string ThoiGianNhanTruoc { get; set; }

        public string ThoiGianNhanTiepTheo { get; set; }

        public int SoLuong { get; set; }
        public int Size { get; set; }
        public int IDSize { get; set; }
        public string TenSize { get; set; }
        public string GhiChu { get; set; }
        public int IDSD { get; set; }
        public string Tentinhtrang { get; set; }
       


    }
}