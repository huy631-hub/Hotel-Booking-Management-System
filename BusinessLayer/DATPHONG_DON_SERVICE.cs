using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using DataLayer;

namespace BusinessLayer
{
    // Danh sách dịch vụ được người dùng chọn trên Form.
    public sealed class MAT_HANG_DAT_PHONG_DON
    {
        public int IDSP { get; set; }
        public int SOLUONG { get; set; }
        public decimal DONGIA { get; set; }
    }

    public sealed class KET_QUA_DAT_PHONG_DON
    {
        public int IDDP { get; set; }
        public decimal TONGTIEN { get; set; }
    }

    /// <summary>
    /// Dùng một DbContext và một transaction cho toàn bộ phiếu đơn.
    /// Không gọi các hàm add() riêng lẻ của các BusinessLayer cũ,
    /// vì mỗi hàm đó SaveChanges() trong một DbContext khác nhau.
    /// </summary>
    public class DATPHONG_DON_SERVICE
    {

        public decimal CapNhatDichVu(
            int idDP,
            int idPhong,
            IList<MAT_HANG_DAT_PHONG_DON> danhSach,
            int idNguoiDung)
        {
            if (idDP <= 0 || idPhong <= 0 || idNguoiDung <= 0)
                throw new InvalidOperationException(
                    "Thông tin phiếu hoặc người dùng không hợp lệ.");

            var ds = (danhSach ??
                new List<MAT_HANG_DAT_PHONG_DON>()).ToList();

            // Kiểm tra dữ liệu đầu vào
            if (ds.Any(x =>
                x.IDSP <= 0 ||
                x.SOLUONG <= 0 ||
                x.DONGIA < 0))
            {
                throw new InvalidOperationException(
                    "Sản phẩm, số lượng hoặc đơn giá không hợp lệ.");
            }

            if (ds.GroupBy(x => x.IDSP).Any(g => g.Count() > 1))
            {
                throw new InvalidOperationException(
                    "Danh sách có sản phẩm trùng mã.");
            }

            // Sử dụng một transaction cho toàn bộ cập nhật
            using (var db = Entities.CreateEntities())
            using (var transaction = db.Database.BeginTransaction(
                IsolationLevel.Serializable))
            {
                // 1. Kiểm tra phiếu còn đang hoạt động
                var phieu = db.tb_DatPhong
                    .FirstOrDefault(x => x.IDDP == idDP);

                if (phieu == null ||
                    phieu.DISABLED == true ||
                    phieu.STATUS == true)
                {
                    throw new InvalidOperationException(
                        "Phiếu không tồn tại hoặc đã hoàn tất.");
                }

                // 2. Kiểm tra đúng phòng của phiếu
                var dsPhong = db.tb_DatPhong_CT
                    .Where(x =>
                        x.IDDP == idDP &&
                        x.IDPHONG == idPhong)
                    .ToList();

                if (dsPhong.Count != 1 ||
                    db.tb_DatPhong_CT.Count(x => x.IDDP == idDP) != 1)
                {
                    throw new InvalidOperationException(
                        "Phiếu không đúng một phòng hoặc đã chuyển phòng.");
                }

                var chiTiet = dsPhong[0];

                var phong = db.tb_Phong
                    .FirstOrDefault(x => x.IDPHONG == idPhong);

                if (phong == null || phong.TRANGTHAI != true)
                {
                    throw new InvalidOperationException(
                        "Phòng không còn ở trạng thái có khách.");
                }

                // 3. Lấy các dịch vụ đang lưu
                var dichVuCu = db.tb_DatPhong_SanPham
                    .Where(x =>
                        x.IDDP == idDP &&
                        x.IDDPCT == chiTiet.IDDPCT)
                    .ToList();

                if (dichVuCu.GroupBy(x => x.IDSP)
                    .Any(g => g.Count() > 1))
                {
                    throw new InvalidOperationException(
                        "Dữ liệu cũ có mã sản phẩm trùng.");
                }

                // 4. Thêm mới hoặc sửa số lượng
                foreach (var item in ds)
                {
                    var sp = db.tb_SanPham
                        .FirstOrDefault(x => x.IDSP == item.IDSP);

                    if (sp == null)
                    {
                        throw new InvalidOperationException(
                            "Không tìm thấy sản phẩm #" + item.IDSP);
                    }

                    var dongCu = dichVuCu
                        .FirstOrDefault(x => x.IDSP == item.IDSP);

                    if (dongCu != null)
                    {
                        // Dòng đã lưu: giữ nguyên đơn giá lịch sử
                        decimal giaCu = Convert.ToDecimal(
                            dongCu.DONGIA ?? 0);

                        if (giaCu != item.DONGIA)
                        {
                            throw new InvalidOperationException(
                                "Đơn giá cũ của " + sp.TENSP +
                                " không khớp dữ liệu đang sửa. " +
                                "Hãy mở lại Form.");
                        }

                        dongCu.SOLUONG = item.SOLUONG;
                        dongCu.THANHTIEN = Convert.ToDouble(
                            giaCu * item.SOLUONG);
                    }
                    else
                    {
                        // Sản phẩm mới: kiểm tra giá danh mục
                        if (sp.DISABLED == true ||
                            !sp.DONGIA.HasValue ||
                            Convert.ToDecimal(sp.DONGIA.Value)
                                != item.DONGIA)
                        {
                            throw new InvalidOperationException(
                                "Đơn giá hoặc trạng thái sản phẩm " +
                                sp.TENSP + " đã thay đổi.");
                        }

                        var dongMoi = new tb_DatPhong_SanPham
                        {
                            IDDP = idDP,
                            IDDPCT = chiTiet.IDDPCT,
                            IDPHONG = idPhong,
                            IDSP = item.IDSP,
                            SOLUONG = item.SOLUONG,
                            DONGIA = Convert.ToDouble(item.DONGIA),
                            THANHTIEN = Convert.ToDouble(
                                item.DONGIA * item.SOLUONG),
                            NGAY = DateTime.Now
                        };

                        db.tb_DatPhong_SanPham.Add(dongMoi);
                    }
                }

                // 5. Xóa những dịch vụ không còn trong danh sách
                foreach (var dongCu in dichVuCu)
                {
                    bool conTrongDanhSach =
                        ds.Any(x => x.IDSP == dongCu.IDSP);

                    if (!conTrongDanhSach)
                    {
                        db.tb_DatPhong_SanPham.Remove(dongCu);
                    }
                }

                // Lưu thay đổi của bảng dịch vụ trong transaction
                db.SaveChanges();

                // 6. Tính lại tiền phòng từ các dòng đã lưu
                decimal tienPhong = db.tb_DatPhong_CT
                    .Where(x => x.IDDP == idDP)
                    .ToList()
                    .Sum(x => Convert.ToDecimal(x.THANHTIEN ?? 0));

                // 7. Tính lại tổng tiền dịch vụ
                decimal tienDichVu = db.tb_DatPhong_SanPham
                    .Where(x => x.IDDP == idDP)
                    .ToList()
                    .Sum(x => Convert.ToDecimal(x.THANHTIEN ?? 0));

                decimal tongMoi = tienPhong + tienDichVu;

                // 8. Cập nhật tổng tiền của phiếu chính
                phieu.SOTIEN = Convert.ToDouble(tongMoi);
                phieu.UPDATE_DATE = DateTime.Now;
                phieu.UPDATE_BY = idNguoiDung;

                db.SaveChanges();

                // 9. Xác nhận toàn bộ giao dịch
                transaction.Commit();

                return tongMoi;
            }
        }

        public decimal XacNhanThanhToan(
            int idDP,
            int idPhong,
            decimal tongHienThi,
            int idNguoiDung)
        {
            // 1. Kiểm tra tham số
            if (idDP <= 0 || idPhong <= 0)
            {
                throw new InvalidOperationException(
                    "Mã phiếu hoặc mã phòng không hợp lệ.");
            }

            if (idNguoiDung <= 0 || tongHienThi < 0)
            {
                throw new InvalidOperationException(
                    "Thông tin thanh toán không hợp lệ.");
            }

            // 2. Mở DbContext và transaction
            using (var db = Entities.CreateEntities())
            using (var transaction =
                db.Database.BeginTransaction(
                    IsolationLevel.Serializable))
            {
                // 3. Lấy phiếu đặt phòng
                var phieu = db.tb_DatPhong
                    .FirstOrDefault(x => x.IDDP == idDP);

                if (phieu == null || phieu.DISABLED == true)
                {
                    throw new InvalidOperationException(
                        "Phiếu đặt phòng không tồn tại.");
                }

                // STATUS = true nghĩa là đã thanh toán
                if (phieu.STATUS != false)
                {
                    throw new InvalidOperationException(
                        "Phiếu đã thanh toán hoặc " +
                        "trạng thái không hợp lệ.");
                }

                // 4. Kiểm tra phòng hiện tại
                var phong = db.tb_Phong
                    .FirstOrDefault(x =>
                        x.IDPHONG == idPhong);

                if (phong == null ||
                    phong.DISABLED == true ||
                    phong.TRANGTHAI != true)
                {
                    throw new InvalidOperationException(
                        "Phòng không còn ở trạng thái có khách.");
                }

                // 5. Lấy chi tiết phòng của phiếu
                var danhSachPhong = db.tb_DatPhong_CT
                    .Where(x => x.IDDP == idDP)
                    .ToList();

                if (danhSachPhong.Count != 1)
                {
                    throw new InvalidOperationException(
                        "Chức năng này chỉ xử lý phiếu " +
                        "đặt phòng khách lẻ có một phòng.");
                }

                var chiTiet = danhSachPhong[0];

                if (chiTiet.IDPHONG != idPhong)
                {
                    throw new InvalidOperationException(
                        "Phòng của phiếu đã thay đổi. " +
                        "Vui lòng mở lại chức năng thanh toán.");
                }

                // Không giải phóng phòng nếu còn phiếu
                // chưa hoàn tất khác đang gắn với phòng này
                bool coPhieuKhac = db.tb_DatPhong_CT.Any(ct =>
                    ct.IDPHONG == idPhong &&
                    ct.IDDP != idDP &&
                    db.tb_DatPhong.Any(dp =>
                        dp.IDDP == ct.IDDP &&
                        dp.DISABLED != true &&
                        dp.STATUS != true));

                if (coPhieuKhac)
                {
                    throw new InvalidOperationException(
                        "Phòng có nhiều phiếu chưa hoàn tất. " +
                        "Cần kiểm tra dữ liệu trước khi trả phòng.");
                }

                // 6. Lấy tiền phòng đã lưu
                if (!chiTiet.THANHTIEN.HasValue)
                {
                    throw new InvalidOperationException(
                        "Chi tiết phòng chưa có thành tiền.");
                }

                decimal tienPhong =
                    Convert.ToDecimal(chiTiet.THANHTIEN.Value);

                if (tienPhong < 0)
                {
                    throw new InvalidOperationException(
                        "Tiền phòng không hợp lệ.");
                }

                // 7. Lấy dịch vụ đã lưu
                var danhSachDichVu = db.tb_DatPhong_SanPham
                    .Where(x => x.IDDP == idDP)
                    .ToList();

                decimal tienDichVu = 0;

                foreach (var sp in danhSachDichVu)
                {
                    if (sp.IDDPCT != chiTiet.IDDPCT)
                    {
                        throw new InvalidOperationException(
                            "Dịch vụ không khớp chi tiết đặt phòng.");
                    }

                    if (!sp.THANHTIEN.HasValue ||
                        sp.THANHTIEN.Value < 0)
                    {
                        throw new InvalidOperationException(
                            "Thành tiền dịch vụ không hợp lệ.");
                    }

                    tienDichVu +=
                        Convert.ToDecimal(sp.THANHTIEN.Value);
                }

                // 8. Tính tổng từ dữ liệu SQL Server
                decimal tongThanhToan =
                    tienPhong + tienDichVu;

                // 9. Đối chiếu với số tiền trên giao diện
                if (Math.Abs(
                    tongThanhToan - tongHienThi) > 0.01m)
                {
                    throw new InvalidOperationException(
                        "Tổng tiền trên Form khác SQL Server.\n" +
                        "Số tiền hiện tại: " +
                        tongThanhToan.ToString("N0") +
                        " VNĐ.\nVui lòng đóng và mở lại Form.");
                }

                // 10. Đánh dấu hoàn tất thanh toán
                phieu.STATUS = true;

                // Đồng bộ tổng tiền cuối cùng
                phieu.SOTIEN =
                    Convert.ToDouble(tongThanhToan);

                phieu.UPDATE_DATE = DateTime.Now;
                phieu.UPDATE_BY = idNguoiDung;

                // 11. Trả phòng
                phong.TRANGTHAI = false;

                // 12. Lưu toàn bộ thay đổi
                db.SaveChanges();

                // 13. Xác nhận giao dịch
                transaction.Commit();

                return tongThanhToan;
            }
        }

        public KET_QUA_DAT_PHONG_DON Luu(
            int idPhong, int idKhachHang,
            DateTime ngayNhan, DateTime ngayTra,
            int soNguoi, bool trangThai,
            string ghiChu, IList<MAT_HANG_DAT_PHONG_DON> danhSach,
            int idNguoiDung)
        {
            ngayNhan = ngayNhan.Date;
            ngayTra = ngayTra.Date;

            if (idPhong <= 0 || idKhachHang <= 0)
                throw new InvalidOperationException("Phòng hoặc khách hàng không hợp lệ.");
            if (ngayTra <= ngayNhan)
                throw new InvalidOperationException("Ngày trả phải sau ngày nhận.");
            if (soNguoi <= 0)
                throw new InvalidOperationException("Số người ở phải lớn hơn 0.");
            if (idNguoiDung <= 0)
                throw new InvalidOperationException("Mã người dùng không hợp lệ.");

            var ds = (danhSach ?? new List<MAT_HANG_DAT_PHONG_DON>()).ToList();
            if (ds.Any(x => x.IDSP <= 0 || x.SOLUONG <= 0 || x.DONGIA < 0))
                throw new InvalidOperationException("Dữ liệu sản phẩm hoặc số lượng không hợp lệ.");
            if (ds.GroupBy(x => x.IDSP).Any(g => g.Count() > 1))
                throw new InvalidOperationException("Danh sách sản phẩm có mã bị trùng.");

            using (var db = Entities.CreateEntities())
            using (var transaction = db.Database.BeginTransaction(IsolationLevel.Serializable))
            {
                // Đọc lại dữ liệu phòng khi nhấn Lưu, không tin trạng thái cũ trên giao diện.
                var phong = db.tb_Phong.FirstOrDefault(x => x.IDPHONG == idPhong);
                if (phong == null || phong.DISABLED == true)
                    throw new InvalidOperationException("Phòng đã bị xóa hoặc không tồn tại.");
                if (phong.TRANGTHAI == true)
                    throw new InvalidOperationException("Phòng hiện đã được đánh dấu có khách.");

                var loai = db.tb_LoaiPhong.FirstOrDefault(
                    x => x.IDLOAIPHONG == phong.IDLOAIPHONG);
                if (loai == null || loai.DISABLED == true || !loai.DONGIA.HasValue)
                    throw new InvalidOperationException("Phòng chưa có đơn giá hợp lệ.");

                // Trong mô hình có sẵn, tb_DatPhong_CT.DONGIA là int.
                decimal giaPhong = Convert.ToDecimal(loai.DONGIA.Value);
                if (giaPhong < 0 || giaPhong != Decimal.Truncate(giaPhong) || giaPhong > Int32.MaxValue)
                    throw new InvalidOperationException(
                        "Đơn giá phòng phải là số nguyên, không âm và nằm trong phạm vi int.");
                int donGiaPhong = Convert.ToInt32(giaPhong);

                if (loai.SONGUOI.HasValue && loai.SONGUOI.Value > 0 &&
                    soNguoi > loai.SONGUOI.Value)
                    throw new InvalidOperationException("Số khách vượt sức chứa của loại phòng.");

                var khach = db.tb_KhachHang.FirstOrDefault(x => x.IDKH == idKhachHang);
                if (khach == null || khach.DISABLED == true)
                    throw new InvalidOperationException("Khách hàng không tồn tại hoặc đã ngừng sử dụng.");

                var config = db.tb_Param.FirstOrDefault();
                if (config == null)
                    throw new InvalidOperationException("Chưa cấu hình mã công ty và đơn vị trong tb_Param.");

                // Phát hiện đặt trùng thời gian với phiếu chưa bị vô hiệu hóa.
                bool trungLich = db.tb_DatPhong_CT
                    .Where(ct => ct.IDPHONG == idPhong)
                    .Any(ct => db.tb_DatPhong.Any(dp =>
                        ct.IDDP == dp.IDDP &&
                        dp.DISABLED != true &&
                        dp.NGAYDATPHONG.HasValue &&
                        dp.NGAYTRAPHONG.HasValue &&
                        dp.NGAYDATPHONG < ngayTra &&
                        dp.NGAYTRAPHONG > ngayNhan));
                if (trungLich)
                    throw new InvalidOperationException("Phòng đã có phiếu đặt trùng thời gian.");

                // Kiểm tra giá sản phẩm ở DB chưa đổi so với lúc hiển thị trên Form.
                decimal tongDichVu = 0;
                foreach (var item in ds)
                {
                    var sp = db.tb_SanPham.FirstOrDefault(x => x.IDSP == item.IDSP);
                    if (sp == null || sp.DISABLED == true || !sp.DONGIA.HasValue)
                        throw new InvalidOperationException("Sản phẩm " + item.IDSP + " không hợp lệ.");
                    decimal giaDB = Convert.ToDecimal(sp.DONGIA.Value);
                    if (giaDB != item.DONGIA)
                        throw new InvalidOperationException("Đơn giá sản phẩm '" + sp.TENSP +
                            "' đã thay đổi. Hãy mở lại Form để cập nhật giá.");
                    tongDichVu += item.DONGIA * item.SOLUONG;
                }

                int soNgay = (ngayTra - ngayNhan).Days;
                decimal tienPhong = giaPhong * soNgay;
                decimal tongThanhToan = tienPhong + tongDichVu;

                // Lưu phiếu chính.
                var dpMoi = new tb_DatPhong
                {
                    IDKH = idKhachHang,
                    NGAYDATPHONG = ngayNhan,
                    NGAYTRAPHONG = ngayTra,
                    SONGUOIO = soNguoi,
                    STATUS = false,
                    THEODOAN = false,
                    DISABLED = false,
                    GHICHU = ghiChu ?? "",
                    IDUSER = idNguoiDung,
                    MACTY = config.MACTY,
                    MADVI = config.MADVI,
                    SOTIEN = Convert.ToDouble(tongThanhToan),
                    CREATED_DATE = DateTime.Now
                };
                db.tb_DatPhong.Add(dpMoi);
                db.SaveChanges();

                // Lưu đúng MỘT phòng của phiếu đơn.
                var ctMoi = new tb_DatPhong_CT
                {
                    IDDP = dpMoi.IDDP,
                    IDPHONG = idPhong,
                    SONGAYO = soNgay,
                    DONGIA = donGiaPhong,
                    THANHTIEN = Convert.ToDouble(tienPhong),
                    NGAY = DateTime.Now
                };
                db.tb_DatPhong_CT.Add(ctMoi);
                db.SaveChanges();

                // Lưu từng dòng sản phẩm, sử dụng IDDPCT thực tế vừa tạo.
                foreach (var item in ds)
                {
                    db.tb_DatPhong_SanPham.Add(new tb_DatPhong_SanPham
                    {
                        IDDP = dpMoi.IDDP,
                        IDDPCT = ctMoi.IDDPCT,
                        IDPHONG = idPhong,
                        IDSP = item.IDSP,
                        SOLUONG = item.SOLUONG,
                        DONGIA = Convert.ToDouble(item.DONGIA),
                        THANHTIEN = Convert.ToDouble(item.DONGIA * item.SOLUONG),
                        NGAY = DateTime.Now
                    });
                }

                // Cập nhật Gallery theo quy tắc đang dùng trong frmDatPhong cũ:
                // true = đã nhận đặt/không trống, false = trống.
                phong.TRANGTHAI = true;
                db.SaveChanges();
                transaction.Commit();

                return new KET_QUA_DAT_PHONG_DON
                {
                    IDDP = dpMoi.IDDP,
                    TONGTIEN = tongThanhToan
                };
            }
        }
    }
}
