using DataLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{

        public class LOAIPHONG
        {
            Entities db;

            public LOAIPHONG()
            {
                db = Entities.CreateEntities();
            }

            public tb_LoaiPhong getItem(int idloaiphong)
            {
                return db.tb_LoaiPhong.FirstOrDefault(x => x.IDLOAIPHONG == idloaiphong);
            }

            public List<tb_LoaiPhong> getAll()
            {
                return db.tb_LoaiPhong.ToList();
            }

            public void add(tb_LoaiPhong lp)
            {
                try
                {
                    db.tb_LoaiPhong.Add(lp);
                    db.SaveChanges();
                }
                catch (Exception ex)
                {
                    throw new Exception("Có lỗi xảy ra trong quá trình xử lý dữ liệu. " + ex.Message);
                }
            }

            public void update(tb_LoaiPhong lp)
            {
                tb_LoaiPhong _lp = db.tb_LoaiPhong.FirstOrDefault(x => x.IDLOAIPHONG == lp.IDLOAIPHONG);
                _lp.TENLOAIPHONG = lp.TENLOAIPHONG;
                _lp.DONGIA = lp.DONGIA;
                _lp.SONGUOI = lp.SONGUOI;
                _lp.SOGIUONG = lp.SOGIUONG;
                _lp.DISABLED = lp.DISABLED;
                try
                {
                    db.SaveChanges();
                }
                catch (Exception ex)
                {
                    throw new Exception("Có lỗi xảy ra trong quá trình xử lý dữ liệu. " + ex.Message);
                }
            }

            // Xóa mềm: đánh dấu DISABLED = true
            public void delete(int idloaiphong)
            {
                tb_LoaiPhong lp = db.tb_LoaiPhong.FirstOrDefault(x => x.IDLOAIPHONG == idloaiphong);
                lp.DISABLED = true;
                try
                {
                    db.SaveChanges();
                }
                catch (Exception ex)
                {
                    throw new Exception("Có lỗi xảy ra trong quá trình xử lý dữ liệu. " + ex.Message);
                }
            }
        }
    }

