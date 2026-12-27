using DataLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
   public class PHONG_THIETBI
    {
        Entities db;
        public PHONG_THIETBI()
        {
            db = Entities.CreateEntities();
        }

        public tb_Phong_ThietBi getItem(int idPhong, int idTB)
        {
            return db.tb_Phong_ThietBi.FirstOrDefault(x => x.IDPHONG == idPhong && x.IDTB == idTB);
        }

        // Lấy danh sách kèm Tên Phòng và Tên Thiết Bị để đổ lên lưới
        public dynamic getListFull()
        {
            var lst = (from ptb in db.tb_Phong_ThietBi
                       join p in db.tb_Phong on ptb.IDPHONG equals p.IDPHONG
                       join tb in db.tb_ThietBi on ptb.IDTB equals tb.IDTB
                       select new
                       {
                           ptb.IDPHONG,
                           TENPHONG = p.TENPHONG,
                           ptb.IDTB,
                           TENTB = tb.TENTB,
                           ptb.SOLUONG
                       }).ToList();
            return lst;
        }

        public void add(tb_Phong_ThietBi ptb)
        {
            try
            {
                db.tb_Phong_ThietBi.Add(ptb);
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi: " + ex.Message);
            }
        }

        public void update(tb_Phong_ThietBi ptb)
        {
            tb_Phong_ThietBi _ptb = db.tb_Phong_ThietBi.FirstOrDefault(x => x.IDPHONG == ptb.IDPHONG && x.IDTB == ptb.IDTB);
            _ptb.SOLUONG = ptb.SOLUONG;
            try
            {
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi: " + ex.Message);
            }
        }

        public void delete(int idPhong, int idTB)
        {
            tb_Phong_ThietBi _ptb = db.tb_Phong_ThietBi.FirstOrDefault(x => x.IDPHONG == idPhong && x.IDTB == idTB);
            db.tb_Phong_ThietBi.Remove(_ptb);
            try
            {
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi: " + ex.Message);
            }
        }
    }
}
