using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataLayer;
using System.Data.Entity;//thêm-11/10/26
namespace BusinessLayer
{
   public class PHONG
    {
        Entities db;
        public PHONG()
        {
            db = Entities.CreateEntities();
        }

        public tb_Phong getItem(int idDP)
        {
            return db.tb_Phong.FirstOrDefault(x => x.IDPHONG == idDP);
        }
        /*public List<tb_Phong> getByTang(int idTang)
        {
            return db.tb_Phong.Where(x => x.IDTANG == idTang).ToList();
        }*/
        public List<tb_Phong> getByTang(int idTang)
        {
            return db.tb_Phong.AsNoTracking()
                     .Where(x => x.IDTANG == idTang && x.DISABLED != true)
                     .ToList();
        }
        public List<tb_Phong> getAll()
        {
            return db.tb_Phong.ToList();
        }

        // Lấy danh sách kèm Tên Tầng và Tên Loại Phòng để đổ lên lưới
        public dynamic getListFull()
        {
            var lst = (from p in db.tb_Phong
                       join t in db.tb_Tang on p.IDTANG equals t.IDTANG
                       join lp in db.tb_LoaiPhong on p.IDLOAIPHONG equals lp.IDLOAIPHONG
                       select new
                       {
                           p.IDPHONG,
                           p.TENPHONG,
                           p.TRANGTHAI,
                           p.IDTANG,
                           TENTANG = t.TENTANG,
                           p.IDLOAIPHONG,
                           TENLOAIPHONG = lp.TENLOAIPHONG,
                           p.DISABLED
                       }).ToList();
            return lst;
        }

        public void add(tb_Phong _phong)
        {
            try
            {
                db.tb_Phong.Add(_phong);
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception("Có lỗi xảy ra trong quá trình xử lý dữ liệu: " + ex.Message);
            }
        }

        public void update(tb_Phong _phong)
        {
            tb_Phong p = db.tb_Phong.FirstOrDefault(x => x.IDPHONG == _phong.IDPHONG);
            p.TENPHONG = _phong.TENPHONG;
            p.TRANGTHAI = _phong.TRANGTHAI;
            p.IDTANG = _phong.IDTANG;
            p.IDLOAIPHONG = _phong.IDLOAIPHONG;
            p.DISABLED = _phong.DISABLED;
            try
            {
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception("Có lỗi xảy ra trong quá trình xử lý dữ liệu: " + ex.Message);
            }
        }
        //11
        public void delete(int id)
        {
            tb_Phong p = db.tb_Phong.FirstOrDefault(x => x.IDPHONG == id);
            p.DISABLED = true;
            try
            {
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception("Có lỗi xảy ra trong quá trình xử lý dữ liệu: " + ex.Message);
            }
        }

        // Đổi trạng thái phòng: true = đã cho thuê (nhà đỏ), false = còn trống (nhà xanh)
        public void updateStatus(int? idphong, bool trangthai)
        {
            tb_Phong p = db.tb_Phong.FirstOrDefault(x => x.IDPHONG == idphong);
            if (p == null) return;              // không có phòng này thì thôi, tránh lỗi
            p.TRANGTHAI = trangthai;
            try
            {
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception("Có lỗi xảy ra trong quá trình xử lý dữ liệu: " + ex.Message);
            }
        }
    }
}
