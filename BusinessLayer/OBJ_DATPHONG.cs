using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
   public class OBJ_DATPHONG
    {
        public int IDDP { get; set; }
        public int IDKH { get; set; }
        public string HOTEN { get; set; }
        public int IDUSER { get; set; }
        public DateTime? NGAYDATPHONG { get; set; }
        public DateTime? NGAYTRAPHONG { get; set; }
        public string MACTY { get; set; }
        public string MADVI { get; set; }
        public int? SONGUOIO { get; set; }
        public double? SOTIEN { get; set; }
        public bool? STATUS { get; set; }
        public bool? THEODOAN { get; set; }
        public bool? DISABLED { get; set; }
        public string GHICHU { get; set; }







        //public string TENPHONG { set; get; }
        //public double DONGIA { set; get; }
        //public bool STATUS { set; get; }
        //public int IDTANG { set; get; }
        //public int IDLOAIPHONG { set; get; }
        //public bool DISABLED { set; get; }
        //public string TENTANG { set; get; }
        //public string TENLOAIPHONG { set; get; }

    }
}
