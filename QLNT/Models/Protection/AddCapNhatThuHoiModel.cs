
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace QLNT.Models.Protection
{
    public class AddCapNhatThuHoiModel
    {
        public DateTime ngay_cap_nhat { get; set; }
        public int id_bhld { get; set; }
        public int so_luong { get; set; }
        public int so_luong_tieu_huy { get; set; }
        public int so_luong_tai_che { get; set; }
        public string ghi_chu { get; set; }
    }
}