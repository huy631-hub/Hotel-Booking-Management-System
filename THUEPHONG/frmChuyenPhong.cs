using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using BusinessLayer;
using DataLayer;

namespace THUEPHONG
{
    public partial class frmChuyenPhong : DevExpress.XtraEditors.XtraForm
    {


        // Constructor không tham số dành cho Visual Studio Designer.
        public frmChuyenPhong()
        {
            InitializeComponent();
        }
        private readonly int _idPhongNguon;
        PHONG _phong;
        public frmChuyenPhong(int idPhongNguon) : this()
        {
            _idPhongNguon = idPhongNguon;
        }



        private void frmChuyenPhong_Load_1(object sender, EventArgs e)
        {

            try
            {
                // Kiểm tra mã phòng truyền từ frmMain
                if (_idPhongNguon <= 0)
                {
                    throw new Exception(
                        "Không xác định được phòng hiện tại.");
                }

                using (var db = Entities.CreateEntities())
                {
                    // 1. Lấy phòng hiện tại
                    var phongNguon = db.tb_Phong
                        .FirstOrDefault(p =>
                            p.IDPHONG == _idPhongNguon);

                    if (phongNguon == null ||
                        phongNguon.DISABLED == true)
                    {
                        throw new Exception(
                            "Phòng hiện tại không tồn tại.");
                    }

                    // Chỉ chuyển phòng đang có khách
                    if (phongNguon.TRANGTHAI != true)
                    {
                        throw new Exception(
                            "Phòng hiện tại đang trống, " +
                            "không thể chuyển phòng.");
                    }

                    // Hiển thị tên phòng


                    var loaiPhong = db.tb_LoaiPhong
                        .FirstOrDefault(x =>
                            x.IDLOAIPHONG == phongNguon.IDLOAIPHONG);

                    string tenLoaiPhong = "Chưa xác định";

                    if (loaiPhong != null)
                    {
                        tenLoaiPhong = loaiPhong.TENLOAIPHONG;
                    }

                    lblPhong.Text = phongNguon.TENPHONG
                        + " - " + tenLoaiPhong;

                    // Kiểm tra dữ liệu đang lấy được
             
                    //var loaiPhongNguon = db.tb_LoaiPhong
                    //    .FirstOrDefault(x =>
                    //        x.IDLOAIPHONG == phongNguon.IDLOAIPHONG);

                    //string tenLoaiPhong = loaiPhongNguon != null
                    //    ? loaiPhongNguon.TENLOAIPHONG
                    //    : "Chưa xác định";

                    //lblPhong.Text =
                    //    phongNguon.TENPHONG + " - " + tenLoaiPhong;
                    //lblPhong.Text = phongNguon.TENPHONG;

                    // 2. Kiểm tra có phiếu chưa hoàn tất
                    bool coPhieu = db.tb_DatPhong_CT.Any(ct =>
                        ct.IDPHONG == _idPhongNguon &&
                        db.tb_DatPhong.Any(dp =>
                            ct.IDDP == dp.IDDP &&
                            dp.DISABLED != true &&
                            dp.STATUS != true));

                    if (!coPhieu)
                    {
                        throw new Exception(
                            "Phòng không có phiếu đặt phòng " +
                            "chưa hoàn tất.");
                    }

                    // 3. Lấy danh sách phòng trống-cùng loại
                    var danhSachPhong = db.tb_Phong
                        .Where(p =>
                            p.IDPHONG != _idPhongNguon &&
                            p.DISABLED != true &&
                            p.TRANGTHAI != true &&
                            p.IDLOAIPHONG == phongNguon.IDLOAIPHONG)
                        .Select(p => new
                        {
                            p.IDPHONG,
                            p.TENPHONG,

                            TENTANG = db.tb_Tang
                                .Where(t => t.IDTANG == p.IDTANG)
                                .Select(t => t.TENTANG)
                                .FirstOrDefault(),

                            TENLOAIPHONG = db.tb_LoaiPhong
                                .Where(l =>
                                    l.IDLOAIPHONG == p.IDLOAIPHONG)
                                .Select(l => l.TENLOAIPHONG)
                                .FirstOrDefault()
                        })
                        .OrderBy(p => p.TENPHONG)
                        .ToList();

                    // Gắn dữ liệu vào LookUpEdit
                    cboPhongDen.Properties.DataSource = danhSachPhong;

                    cboPhongDen.Properties.DisplayMember = "TENPHONG";
                    cboPhongDen.Properties.ValueMember = "IDPHONG";

                    // Xóa cấu hình cột mặc định
                    cboPhongDen.Properties.Columns.Clear();

                    // Tạo ba cột hiển thị
                    cboPhongDen.Properties.Columns.Add(
                        new DevExpress.XtraEditors.Controls.LookUpColumnInfo(
                            "TENPHONG", "Phòng", 90));

                    cboPhongDen.Properties.Columns.Add(
                        new DevExpress.XtraEditors.Controls.LookUpColumnInfo(
                            "TENTANG", "Tầng", 110));

                    cboPhongDen.Properties.Columns.Add(
                        new DevExpress.XtraEditors.Controls.LookUpColumnInfo(
                            "TENLOAIPHONG", "Loại phòng", 170));

                    // Thiết lập giao diện danh sách
                    cboPhongDen.Properties.ShowHeader = true;
                    cboPhongDen.Properties.ShowFooter = false;
                    cboPhongDen.Properties.PopupWidth = 470;
                    cboPhongDen.Properties.DropDownRows = 10;
                    cboPhongDen.Properties.NullText =
                        "-- Chọn phòng chuyển đến --";

                    // Chưa chọn phòng khi mở Form
                    cboPhongDen.EditValue = null;

                    // Không có phòng phù hợp
                    if (danhSachPhong.Count == 0)
                    {
                        btnChuyenPhong.Enabled = false;

                        MessageBox.Show(
                            "Không có phòng trống cùng loại để chuyển.",
                            "Thông báo",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }


                    // 4. Đổ dữ liệu vào ComboBox
                    cboPhongDen.Properties.DataSource = danhSachPhong;
                    cboPhongDen.Properties.DisplayMember = "TENPHONG";
                    cboPhongDen.Properties.ValueMember = "IDPHONG";
                    cboPhongDen.EditValue = null;

                    // Mặc định chưa chọn phòng
                    cboPhongDen.EditValue = null;

                    if (danhSachPhong.Count == 0)
                    {
                        btnChuyenPhong.Enabled = false;

                        MessageBox.Show(
                            "Hiện không có phòng trống để chuyển.",
                            "Thông báo",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                btnChuyenPhong.Enabled = false;

                MessageBox.Show(
                    "Không thể tải chức năng chuyển phòng:\n" +
                    ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnChuyenPhong_Click(object sender, EventArgs e)
        {

           
                // =========================================
                // 1. KIỂM TRA PHÒNG CHUYỂN ĐẾN
                // =========================================

                if (cboPhongDen.EditValue == null ||
                    cboPhongDen.EditValue == DBNull.Value)
                {
                    MessageBox.Show(
                        "Vui lòng chọn phòng chuyển đến.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                int idPhongDen;

                if (!int.TryParse(
                    cboPhongDen.EditValue.ToString(),
                    out idPhongDen))
                {
                    MessageBox.Show(
                        "Mã phòng chuyển đến không hợp lệ.");
                    return;
                }

                if (idPhongDen <= 0 ||
                    idPhongDen == _idPhongNguon)
                {
                    MessageBox.Show(
                        "Phòng chuyển đến không hợp lệ.");
                    return;
                }

                // =========================================
                // 2. XÁC NHẬN CHUYỂN PHÒNG
                // =========================================

                DialogResult xacNhan = MessageBox.Show(
                    "Bạn có chắc chắn muốn chuyển phòng?\n\n" +
                    "Phòng hiện tại: " + lblPhong.Text + "\n" +
                    "Phòng chuyển đến: " + cboPhongDen.Text + "\n\n" +
                    "Đơn giá đã lưu sẽ được giữ nguyên.",
                    "Xác nhận chuyển phòng",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (xacNhan != DialogResult.Yes)
                    return;

                btnChuyenPhong.Enabled = false;

                try
                {
                    // =========================================
                    // 3. MỞ TRANSACTION
                    // =========================================

                    using (var db = Entities.CreateEntities())
                    using (var transaction =
                        db.Database.BeginTransaction(
                            IsolationLevel.Serializable))
                    {
                        // =========================================
                        // 4. KIỂM TRA HAI PHÒNG
                        // =========================================

                        var phongNguon = db.tb_Phong
                            .FirstOrDefault(p =>
                                p.IDPHONG == _idPhongNguon);

                        var phongDen = db.tb_Phong
                            .FirstOrDefault(p =>
                                p.IDPHONG == idPhongDen);

                        if (phongNguon == null || phongDen == null)
                        {
                            throw new Exception(
                                "Không tìm thấy phòng nguồn hoặc phòng đích.");
                        }

                        if (phongNguon.DISABLED == true ||
                            phongDen.DISABLED == true)
                        {
                            throw new Exception(
                                "Phòng nguồn hoặc phòng đích đã bị vô hiệu hóa.");
                        }

                        if (phongNguon.TRANGTHAI != true)
                        {
                            throw new Exception(
                                "Phòng hiện tại không còn ở trạng thái có khách.");
                        }

                        if (phongDen.TRANGTHAI == true)
                        {
                            throw new Exception(
                                "Phòng chuyển đến đã có khách.");
                        }

                        // =========================================
                        // 5. KIỂM TRA CÙNG LOẠI PHÒNG
                        // =========================================

                        if (phongNguon.IDLOAIPHONG !=
                            phongDen.IDLOAIPHONG)
                        {
                            throw new Exception(
                                "Chỉ được chuyển sang phòng cùng loại.\n" +
                                "Vui lòng chọn phòng khác.");
                        }

                        // =========================================
                        // 6. LẤY CHI TIẾT ĐẶT PHÒNG
                        // =========================================

                        var danhSachChiTiet = db.tb_DatPhong_CT
                            .Where(ct =>
                                ct.IDPHONG == _idPhongNguon &&
                                db.tb_DatPhong.Any(dp =>
                                    dp.IDDP == ct.IDDP &&
                                    dp.DISABLED != true &&
                                    dp.STATUS != true))
                            .ToList();

                        if (danhSachChiTiet.Count == 0)
                        {
                            throw new Exception(
                                "Không tìm thấy phiếu đặt phòng đang hoạt động.");
                        }

                        if (danhSachChiTiet.Count > 1)
                        {
                            throw new Exception(
                                "Phòng có nhiều phiếu chưa hoàn tất.\n" +
                                "Cần xác định đúng phiếu trước khi chuyển.");
                        }

                        var chiTiet = danhSachChiTiet[0];

                        if (!chiTiet.IDDP.HasValue)
                        {
                            throw new Exception(
                                "Chi tiết đặt phòng không có mã phiếu.");
                        }

                        int idDP = chiTiet.IDDP.Value;

                        // =========================================
                        // 7. KIỂM TRA THÔNG TIN PHIẾU
                        // =========================================

                        var phieu = db.tb_DatPhong
                            .FirstOrDefault(dp =>
                                dp.IDDP == idDP);

                        if (phieu == null ||
                            !phieu.NGAYDATPHONG.HasValue ||
                            !phieu.NGAYTRAPHONG.HasValue)
                        {
                            throw new Exception(
                                "Phiếu đặt phòng thiếu thông tin ngày ở.");
                        }

                        DateTime ngayNhan =
                            phieu.NGAYDATPHONG.Value;

                        DateTime ngayTra =
                            phieu.NGAYTRAPHONG.Value;

                        if (ngayTra <= ngayNhan)
                        {
                            throw new Exception(
                                "Thời gian lưu trú không hợp lệ.");
                        }

                        // =========================================
                        // 8. KIỂM TRA LỊCH PHÒNG ĐÍCH
                        // =========================================

                        bool trungLich = db.tb_DatPhong_CT
                            .Any(ct =>
                                ct.IDPHONG == idPhongDen &&
                                db.tb_DatPhong.Any(dp =>
                                    dp.IDDP == ct.IDDP &&
                                    dp.DISABLED != true &&
                                    dp.STATUS != true &&
                                    dp.NGAYDATPHONG < ngayTra &&
                                    dp.NGAYTRAPHONG > ngayNhan));

                        if (trungLich)
                        {
                            throw new Exception(
                                "Phòng chuyển đến có lịch đặt trùng thời gian.");
                        }

                        // =========================================
                        // 9. CHUYỂN CHI TIẾT SANG PHÒNG MỚI
                        // =========================================

                        chiTiet.IDPHONG = idPhongDen;

                        // Giữ nguyên:
                        // IDDP, IDDPCT, SONGAYO
                        // DONGIA, THANHTIEN

                        // =========================================
                        // 10. CẬP NHẬT SẢN PHẨM - DỊCH VỤ
                        // =========================================

                        var danhSachSanPham = db.tb_DatPhong_SanPham
                            .Where(sp =>
                                sp.IDDP == idDP &&
                                sp.IDDPCT == chiTiet.IDDPCT)
                            .ToList();

                        foreach (var sp in danhSachSanPham)
                        {
                            sp.IDPHONG = idPhongDen;
                        }

                        // =========================================
                        // 11. CẬP NHẬT TRẠNG THÁI PHÒNG
                        // =========================================

                        phongNguon.TRANGTHAI = false;
                        phongDen.TRANGTHAI = true;

                        // =========================================
                        // 12. CẬP NHẬT THỜI GIAN CHỈNH SỬA
                        // =========================================

                        phieu.UPDATE_DATE = DateTime.Now;

                        // =========================================
                        // 13. LƯU TOÀN BỘ THAY ĐỔI
                        // =========================================

                        db.SaveChanges();

                        transaction.Commit();

                        // =========================================
                        // 14. THÔNG BÁO THÀNH CÔNG
                        // =========================================

                        MessageBox.Show(
                            "Chuyển phòng thành công!\n\n" +
                            "Phòng cũ: " + phongNguon.TENPHONG + "\n" +
                            "Phòng mới: " + phongDen.TENPHONG + "\n" +
                            "Mã phiếu: " + idDP,
                            "Thông báo",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Không thể chuyển phòng:\n" + ex.Message,
                        "Lỗi chuyển phòng",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
                finally
                {
                    if (!this.IsDisposed)
                    {
                        btnChuyenPhong.Enabled = true;
                    }
                }
            }

        }
    }

