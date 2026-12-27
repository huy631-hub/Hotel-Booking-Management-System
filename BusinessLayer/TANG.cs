using DataLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
   public class TANG
    {
        Entities db;

        public TANG()
        {
            db = Entities.CreateEntities();
        }

        public tb_Tang getItem(int idtang)
        {
            return db.tb_Tang.FirstOrDefault(x => x.IDTANG == idtang);
        }

        public List<tb_Tang> getAll()
        {
            return db.tb_Tang.ToList();
        }

        public void add(tb_Tang tang)
        {
            try
            {
                db.tb_Tang.Add(tang);
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception("Có lỗi xảy ra trong quá trình xử lý dữ liệu. " + ex.Message);
            }
        }

        public void update(tb_Tang tang)
        {
            tb_Tang _tang = db.tb_Tang.FirstOrDefault(x => x.IDTANG == tang.IDTANG);
            _tang.TENTANG = tang.TENTANG;
            _tang.DISABLED = tang.DISABLED;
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
        public void delete(int idtang)
        {
            tb_Tang tang = db.tb_Tang.FirstOrDefault(x => x.IDTANG == idtang);
            tang.DISABLED = true;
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
