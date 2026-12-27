using DataLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public class DATPHONG_CHITIET
    {
        Entities db;
        public DATPHONG_CHITIET()
        {
            db = Entities.CreateEntities();
        }
        public tb_DatPhong_CT getItem(int _id)
        {
            return db.tb_DatPhong_CT.FirstOrDefault(x => x.IDDPCT == _id);

        }
        //moi
        public List<tb_DatPhong_CT> getAllByDatPhong(int idDP)
        {
            return db.tb_DatPhong_CT.Where(x => x.IDDP == idDP).ToList();
        }
        public  tb_DatPhong_CT add(tb_DatPhong_CT _dpct)
        {
            try
            {
                db.tb_DatPhong_CT.Add(_dpct);
                db.SaveChanges();
                return _dpct;
            }
            catch (Exception ex)
            {

                throw new Exception("Có lỗi xảy ra trong quá trình xử lý dữ liệ." + ex.Message);
             }
        }    
        public void update(tb_DatPhong_CT _dpct)
        {
            tb_DatPhong_CT dpct = db.tb_DatPhong_CT.FirstOrDefault(x => x.IDDPCT == _dpct.IDDPCT);
            dpct.IDDP = _dpct.IDDP;
            dpct.IDPHONG = _dpct.IDPHONG;
            dpct.IDDPCT = _dpct.IDDPCT;
            dpct.NGAY = _dpct.NGAY;
            dpct.DONGIA = _dpct.DONGIA;
            dpct.SONGAYO = _dpct.SONGAYO;
            dpct.THANHTIEN = _dpct.THANHTIEN;
            try
            {
                db.SaveChanges();
            }
            catch (Exception ex)
            {

                throw new Exception("Có lỗi xảy ra trong quá trình sử lý dữ liệu. "+ex.Message);
            }
        }
        public void delete(int _idDP, int _idPhong)
        {
            try
            {
                tb_DatPhong_CT dpct = db.tb_DatPhong_CT
                    .FirstOrDefault(x =>
                        x.IDDP == _idDP &&
                        x.IDPHONG == _idPhong);

                // Không tìm thấy dữ liệu thì không thực hiện xóa
                if (dpct == null)
                {
                    return;
                }

                db.tb_DatPhong_CT.Remove(dpct);
                db.SaveChanges();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void deleteAll(int idDP)
        {
            List<tb_DatPhong_CT> lstDPCT = db.tb_DatPhong_CT.Where(x => x.IDDP == idDP ).ToList();
            try
            {
                db.tb_DatPhong_CT.RemoveRange(lstDPCT);
                db.SaveChanges();
            }
            catch (Exception ex)
            {

                throw new Exception("Có lỗi xảy ra trong quá trình sử lý dữ liệu" + ex.Message);
            }
        }
        public void deleteAllByPhong(int idDP, int _idPhong)
        {
            List<tb_DatPhong_CT> lstDPCT = db.tb_DatPhong_CT.Where(x => x.IDDP == idDP && x.IDPHONG==_idPhong).ToList();
            try
            {
                db.tb_DatPhong_CT.RemoveRange(lstDPCT);
                db.SaveChanges();
            }
            catch (Exception ex)
            {

                throw new Exception("Có lỗi xảy ra trong quá trình sử lý dữ liệu" + ex.Message);
            }
        }
    }
}
