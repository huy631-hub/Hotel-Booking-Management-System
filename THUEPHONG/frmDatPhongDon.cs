using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using BusinessLayer;
using DataLayer;
using DevExpress.Utils;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;

namespace THUEPHONG
{
    public partial class frmDatPhongDon : DevExpress.XtraEditors.XtraForm
    {
        private readonly int _idPhong;
        private string _tenPhong = "";
        private decimal _giaPhong;
        private DataTable _bangDichVu;
        private bool _dangNap;
        private bool _daLuu;
        private bool _dangLuu;
        private int _idDP;

        private readonly bool _cheDoCapNhatDichVu = false;

        private readonly bool _cheDoThanhToan = false;

        private bool _daThanhToan = false;

        // Giữ nguyên số tiền phòng đã lưu trong SQL Server
        private decimal _tienPhongDaLuu = 0;

        // Constructor mặc định dành cho Visual Studio Designer.
        public frmDatPhongDon()
        {
            InitializeComponent();

            // Designer hiện tại CHƯA gắn những sự kiện này.
            this.Load += frmDatPhongDon_Load;
            btnLuu.Click += btnLuu_Click;
            BtnIn.Click += BtnIn_Click;
            btnThoat.Click += btnThoat_Click;
            btnAddNew.Click += btnAddNew_Click;
            dtNgayDat.ValueChanged += Ngay_ValueChanged;
            dtNgayTra.ValueChanged += Ngay_ValueChanged;
            gvSanPham.DoubleClick += gvSanPham_DoubleClick;
            gvSPDV.CellValueChanged += gvSPDV_CellValueChanged;
            gvSPDV.KeyDown += gvSPDV_KeyDown;
        }

        // frmMain truyền IDPHONG từ ô Gallery đã nhấn chuột phải.
        public frmDatPhongDon(int idPhong) : this()
        {
            _idPhong = idPhong;
        }

        public frmDatPhongDon(int idPhong, bool capNhatDichVu)
            : this(idPhong)
        {
            _cheDoCapNhatDichVu = capNhatDichVu;
        }

        public frmDatPhongDon(
            int idPhong,
            bool capNhatDichVu,
            bool thanhToan)
            : this(idPhong, capNhatDichVu)
        {
            if (capNhatDichVu && thanhToan)
            {
                throw new ArgumentException(
                    "Không thể mở đồng thời chế độ cập nhật " +
                    "dịch vụ và thanh toán.");
            }

            _cheDoThanhToan = thanhToan;
        }


        private void frmDatPhongDon_Load(object sender, EventArgs e)
        {
            _dangNap = true;
            try
            {
                if (_idPhong <= 0)
                    throw new InvalidOperationException("Không có ID phòng được truyền từ frmMain.");

                var phong = new PHONG().getItem(_idPhong);
                if (phong == null || phong.DISABLED == true)
                    throw new InvalidOperationException("Không tìm thấy phòng hoặc phòng đã bị vô hiệu hóa.");

                if (_cheDoCapNhatDichVu || _cheDoThanhToan)
                {
                    if (phong.TRANGTHAI != true)
                    {
                        throw new InvalidOperationException(
                            "Phòng đang trống, không có phiếu để cập nhật dịch vụ.");
                    }
                }
                else
                {
                    if (phong.TRANGTHAI == true)
                    {
                        throw new InvalidOperationException(
                            "Phòng này đang có khách, không thể đặt mới.");
                    }
                }


                var loai = new LOAIPHONG().getItem(phong.IDLOAIPHONG);
                if (loai == null || !loai.DONGIA.HasValue)
                    throw new InvalidOperationException("Phòng chưa có loại phòng hoặc đơn giá.");

                _giaPhong = Convert.ToDecimal(loai.DONGIA.Value);
                if (_giaPhong < 0 || _giaPhong != Decimal.Truncate(_giaPhong) ||
                    _giaPhong > Int32.MaxValue)
                    throw new InvalidOperationException("Giá phòng không phù hợp với cột int DONGIA.");
                _tenPhong = phong.TENPHONG ?? "";
                string nhanPhong = _tenPhong.StartsWith("Phòng", StringComparison.OrdinalIgnoreCase)
                    ? _tenPhong : "Phòng " + _tenPhong;
                lblPhong.Text = nhanPhong + " - " + _giaPhong.ToString("N0") + " đ/ngày";
                lblHuy.Text = "";

                cboKhachHang.DropDownStyle = ComboBoxStyle.DropDownList;
                cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
                dtNgayDat.Value = DateTime.Today;
                dtNgayTra.Value = DateTime.Today.AddDays(1);
                spSoNguoi.EditValue = 1;
                txtGhiChu.Text = "";
                txtThanhTien.ReadOnly = true;

                TaoBangDichVu();
                LoadKhachHang();
                LoadSanPham();
                LoadTrangThai();
                CauHinhGrid();


                if (_cheDoCapNhatDichVu || _cheDoThanhToan)
                {
                    // Tải thông tin và SP-DV đã lưu
                    TaiPhieuVaDichVuDaLuu();

                    _daLuu = true;

                    if (_cheDoThanhToan)
                    {
                        CauHinhCheDoThanhToan();
                    }
                    else
                    {
                        this.Text = "Cập nhật sản phẩm - dịch vụ";

                        btnLuu.Text = "Lưu cập nhật";
                        btnLuu.Enabled = true;
                        BtnIn.Enabled = true;

                        cboKhachHang.Enabled = false;
                        dtNgayDat.Enabled = false;
                        dtNgayTra.Enabled = false;
                        spSoNguoi.Enabled = false;
                        cboTrangThai.Enabled = false;
                        txtGhiChu.ReadOnly = true;
                        btnAddNew.Enabled = false;

                        gcSanPham.Enabled = true;
                        gcSPDV.Enabled = true;
                    }
                }
                else
                {
                    // Giữ nguyên chế độ đặt phòng mới
                    _daLuu = false;
                    _idDP = 0;
                    cboTrangThai.SelectedValue = false;
                    cboTrangThai.Enabled = false;
                    btnLuu.Enabled = true;
                    BtnIn.Enabled = false;

                    this.Text = "Đặt phòng khách lẻ";
                }

            }
            catch (Exception ex)
            {
                btnLuu.Enabled = false;
                BtnIn.Enabled = false;
                MessageBox.Show(ex.Message, "Không thể đặt phòng",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                _dangNap = false;
                TinhTongTien();
            }

                    

        }

        private void CauHinhCheDoThanhToan()
        {
            this.Text = "Thanh toán và trả phòng";

            // Khóa thông tin khách hàng
            cboKhachHang.Enabled = false;
            btnAddNew.Enabled = false;

            // Khóa ngày ở, số người và trạng thái
            dtNgayDat.Enabled = false;
            dtNgayTra.Enabled = false;
            spSoNguoi.Enabled = false;
            cboTrangThai.SelectedValue = false;
            cboTrangThai.Enabled = false;

            // Khóa ghi chú
            txtGhiChu.ReadOnly = true;

            // Chỉ xem sản phẩm - dịch vụ
            gcSanPham.Enabled = false;
            gcSPDV.Enabled = false;

            // Tổng tiền không cho sửa
            txtThanhTien.ReadOnly = true;

            // Tận dụng nút Lưu làm nút thanh toán
            btnLuu.Text = "Xác nhận thanh toán";
            btnLuu.Enabled = true;

            // Vẫn cho phép in phiếu
            BtnIn.Enabled = true;

            // Hiển thị tổng tiền đang có
            TinhTongTien();
        }

        private void LoadKhachHang(int idKhachCanChon = 0)
        {
            var ds = new KHACHHANG().getAll()
                .Where(k => k.DISABLED != true).ToList();
            cboKhachHang.DataSource = ds;
            cboKhachHang.DisplayMember = "HOTEN";
            cboKhachHang.ValueMember = "IDKH";
            if (idKhachCanChon > 0 && ds.Any(k => k.IDKH == idKhachCanChon))
                cboKhachHang.SelectedValue = idKhachCanChon;
            else
                cboKhachHang.SelectedIndex = -1;
        }

        private void LoadSanPham()
        {
            gcSanPham.DataSource = new SANPHAM().getAll()
                .Where(p => p.DISABLED != true).ToList();
            gvSanPham.OptionsBehavior.Editable = false;
            gvSanPham.OptionsView.ShowGroupPanel = false;
        }

        private void TaiPhieuVaDichVuDaLuu()
        {
            using (var db = Entities.CreateEntities())
            {
                // 1. Tìm chi tiết đặt phòng chưa hoàn tất

                var danhSachCT = db.tb_DatPhong_CT
                    .Where(ct =>
                        ct.IDPHONG == _idPhong &&
                        db.tb_DatPhong.Any(phieuDatPhong =>
                            phieuDatPhong.IDDP == ct.IDDP &&
                            phieuDatPhong.DISABLED != true &&
                            phieuDatPhong.STATUS != true))
                    .ToList();


                if (danhSachCT.Count == 0)
                    throw new Exception(
                        "Không tìm thấy phiếu đang hoạt động của phòng.");

                if (danhSachCT.Count > 1)
                    throw new Exception(
                        "Có nhiều phiếu chưa hoàn tất của phòng này.");

                var ctPhong = danhSachCT[0];

                if (!ctPhong.IDDP.HasValue)
                    throw new Exception("Không có mã phiếu đặt phòng.");

                _idDP = ctPhong.IDDP.Value;

                // Chỉ xử lý phiếu khách lẻ một phòng
                if (db.tb_DatPhong_CT.Count(
                    x => x.IDDP == _idDP) != 1)
                {
                    throw new Exception(
                        "Phiếu có nhiều phòng. Hãy cập nhật từ chức năng đặt phòng nhóm.");
                }

                // 2. Lấy thông tin phiếu
                var dp = db.tb_DatPhong
                    .FirstOrDefault(x => x.IDDP == _idDP);

                if (dp == null ||
                    !dp.NGAYDATPHONG.HasValue ||
                    !dp.NGAYTRAPHONG.HasValue ||
                    !ctPhong.THANHTIEN.HasValue)
                {
                    throw new Exception(
                        "Phiếu đặt phòng thiếu thông tin cần thiết.");
                }

                // 3. Đưa dữ liệu trở lại Form
                LoadKhachHang(dp.IDKH);

                dtNgayDat.Value = dp.NGAYDATPHONG.Value;
                dtNgayTra.Value = dp.NGAYTRAPHONG.Value;

                spSoNguoi.EditValue = dp.SONGUOIO ?? 1;
                cboTrangThai.SelectedValue = dp.STATUS ?? false;
                txtGhiChu.Text = dp.GHICHU ?? "";

                // Lấy GIÁ PHÒNG ĐÃ LƯU, không lấy giá mới
                _giaPhong = Convert.ToDecimal(
                    ctPhong.DONGIA ?? 0);

                string tenPhongHienThi = _tenPhong.StartsWith(
                    "Phòng", StringComparison.OrdinalIgnoreCase)
                    ? _tenPhong
                    : "Phòng " + _tenPhong;

                lblPhong.Text = tenPhongHienThi + " - " +
                    _giaPhong.ToString("N0") + " đ/ngày";

                _tienPhongDaLuu = Convert.ToDecimal(
                    ctPhong.THANHTIEN.Value);

                // 4. Lấy sản phẩm/dịch vụ của phiếu
                var danhSachSP = db.tb_DatPhong_SanPham
                    .Where(x =>
                        x.IDDP == _idDP &&
                        x.IDDPCT == ctPhong.IDDPCT)
                    .ToList();

                if (danhSachSP.GroupBy(x => x.IDSP)
                    .Any(g => g.Count() > 1))
                {
                    throw new Exception(
                        "Dữ liệu có sản phẩm trùng mã. Cần kiểm tra trước khi cập nhật.");
                }

                _bangDichVu.Clear();

                foreach (var item in danhSachSP)
                {
                    var sp = db.tb_SanPham
                        .FirstOrDefault(x => x.IDSP == item.IDSP);

                    DataRow row = _bangDichVu.NewRow();

                    row["IDSP"] = item.IDSP;
                    row["TENSP"] = sp == null
                        ? "Sản phẩm #" + item.IDSP
                        : sp.TENSP;

                    row["IDPHONG"] = _idPhong;
                    row["TENPHONG"] = _tenPhong;
                    row["SOLUONG"] = item.SOLUONG ?? 0;

                    // Giữ lại đơn giá của dịch vụ đã lưu
                    decimal donGia = Convert.ToDecimal(
                        item.DONGIA ?? 0);

                    row["DONGIA"] = donGia;
                    row["THANHTIEN"] =
                        donGia * Convert.ToInt32(row["SOLUONG"]);

                    _bangDichVu.Rows.Add(row);
                }

                // 5. Hiển thị mã phiếu

                TinhTongTien();
            }
        }

        private void LoadTrangThai()
        {
            cboTrangThai.DataSource = TRANGTHAI.getList();
            cboTrangThai.DisplayMember = "_display";
            cboTrangThai.ValueMember = "_value";
            cboTrangThai.SelectedValue = false; // 'Chưa hoàn tất' theo TRANGTHAI.cs
        }

        private void TaoBangDichVu()
        {
            _bangDichVu = new DataTable("DichVuDatPhongDon");
            _bangDichVu.Columns.Add("IDSP", typeof(int));
            _bangDichVu.Columns.Add("TENSP", typeof(string));
            _bangDichVu.Columns.Add("IDPHONG", typeof(int));
            _bangDichVu.Columns.Add("TENPHONG", typeof(string));
            _bangDichVu.Columns.Add("SOLUONG", typeof(int));
            _bangDichVu.Columns.Add("DONGIA", typeof(decimal));
            _bangDichVu.Columns.Add("THANHTIEN", typeof(decimal));
            gcSPDV.DataSource = _bangDichVu;
        }

        private void CauHinhGrid()
        {
            gvSPDV.OptionsView.ShowGroupPanel = false;
            gvSPDV.OptionsBehavior.Editable = true;
            foreach (GridColumn col in gvSPDV.Columns)
            {
                col.OptionsColumn.AllowEdit = col.FieldName == "SOLUONG";
                if (col.FieldName == "DONGIA" || col.FieldName == "THANHTIEN")
                {
                    col.DisplayFormat.FormatType = FormatType.Numeric;
                    col.DisplayFormat.FormatString = "N0";
                }
            }
            foreach (GridColumn col in gvSanPham.Columns)
            {
                if (col.FieldName == "DONGIA")
                {
                    col.DisplayFormat.FormatType = FormatType.Numeric;
                    col.DisplayFormat.FormatString = "N0";
                }
            }
        }

        private void btnAddNew_Click(object sender, EventArgs e)
        {
            int selectedId = 0;
            using (var frm = new frmKhachHang(idKh => selectedId = idKh))
                frm.ShowDialog(this);
            LoadKhachHang(selectedId);
        }

        private void Ngay_ValueChanged(object sender, EventArgs e)
        {
            if (!_dangNap && !_daLuu) TinhTongTien();
        }

        private void gvSanPham_DoubleClick(object sender, EventArgs e)
        {
            if ((_daLuu && !_cheDoCapNhatDichVu) ||
         _bangDichVu == null ||
         gvSanPham.FocusedRowHandle < 0)
                return;
            object idValue = gvSanPham.GetFocusedRowCellValue("IDSP");
            object giaValue = gvSanPham.GetFocusedRowCellValue("DONGIA");
            object tenValue = gvSanPham.GetFocusedRowCellValue("TENSP");
            if (idValue == null || idValue == DBNull.Value ||
                giaValue == null || giaValue == DBNull.Value)
                return;

            int idSP = Convert.ToInt32(idValue);
            decimal donGia = Convert.ToDecimal(giaValue);
            if (donGia < 0) return;
            string tenSP = Convert.ToString(tenValue) ?? "";

            DataRow existing = _bangDichVu.Rows.Cast<DataRow>()
                .FirstOrDefault(r => Convert.ToInt32(r["IDSP"]) == idSP);
            if (existing == null)
            {
                var row = _bangDichVu.NewRow();
                row["IDSP"] = idSP;
                row["TENSP"] = tenSP;
                row["IDPHONG"] = _idPhong;
                row["TENPHONG"] = _tenPhong;
                row["SOLUONG"] = 1;
                row["DONGIA"] = donGia;
                row["THANHTIEN"] = donGia;
                _bangDichVu.Rows.Add(row);
            }
            else
            {
                int soLuong = Convert.ToInt32(existing["SOLUONG"]) + 1;
                existing["SOLUONG"] = soLuong;
                decimal giaDaLuu =
                    Convert.ToDecimal(existing["DONGIA"]);

                existing["THANHTIEN"] = soLuong * giaDaLuu;
            }
            TinhTongTien();
        }

        private void gvSPDV_CellValueChanged(object sender, CellValueChangedEventArgs e)
        {
            if (_dangNap ||
                (_daLuu && !_cheDoCapNhatDichVu) ||
                e.Column.FieldName != "SOLUONG")
                return;
            DataRow row = gvSPDV.GetDataRow(e.RowHandle);
            if (row == null) return;
            int soLuong = Convert.ToInt32(row["SOLUONG"]);
            if (soLuong < 1)
            {
                MessageBox.Show("Số lượng phải >= 1. Muốn xóa, chọn dòng và nhấn Delete.");
                row["SOLUONG"] = 1;
                soLuong = 1;
            }
            row["THANHTIEN"] = soLuong * Convert.ToDecimal(row["DONGIA"]);
            TinhTongTien();
        }

        private void gvSPDV_KeyDown(object sender, KeyEventArgs e)
        {
            if ((_daLuu && !_cheDoCapNhatDichVu) ||
     e.KeyCode != Keys.Delete ||
     gvSPDV.FocusedRowHandle < 0)
                return;
            DataRow row = gvSPDV.GetFocusedDataRow();
            if (row == null) return;
            if (MessageBox.Show("Xóa sản phẩm đang chọn?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _bangDichVu.Rows.Remove(row);
                TinhTongTien();
            }
            e.Handled = true;
        }

        private decimal TinhTongTien()
        {
            int soDem = Math.Max(
        0,
        (dtNgayTra.Value.Date -
         dtNgayDat.Value.Date).Days);

            decimal tienPhong;

            if (_cheDoCapNhatDichVu || _cheDoThanhToan)
            {
                tienPhong = _tienPhongDaLuu;
            }
            else
            {
                // Chế độ đặt phòng mới
                tienPhong = _giaPhong * soDem;
            }

            decimal tienDichVu = 0;

            if (_bangDichVu != null)
            {
                foreach (DataRow row in _bangDichVu.Rows)
                {
                    if (row.RowState == DataRowState.Deleted)
                        continue;

                    int soLuong =
                        Convert.ToInt32(row["SOLUONG"]);

                    decimal donGia =
                        Convert.ToDecimal(row["DONGIA"]);

                    tienDichVu += soLuong * donGia;
                }
            }

            decimal tongTien = tienPhong + tienDichVu;

            txtThanhTien.Text = tongTien.ToString("N0");

            return tongTien;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            // CHẾ ĐỘ THANH TOÁN
            if (_cheDoThanhToan)
            {
                XuLyXacNhanThanhToan();
                return;
            }

            if (_cheDoCapNhatDichVu)
            {
                LuuCapNhatDichVu();
                return;
            }

            if (_dangLuu || _daLuu) return;
            _dangLuu = true;
            btnLuu.Enabled = false;
            try
            {
                gvSPDV.CloseEditor();
                if (!gvSPDV.UpdateCurrentRow())
                    throw new InvalidOperationException("Dữ liệu số lượng sản phẩm chưa hợp lệ.");

                int idKH;
                if (cboKhachHang.SelectedValue == null ||
                    !Int32.TryParse(cboKhachHang.SelectedValue.ToString(), out idKH))
                    throw new InvalidOperationException("Hãy chọn khách hàng.");
                int soNguoi = Convert.ToInt32(spSoNguoi.EditValue);
                if (soNguoi < 1) throw new InvalidOperationException("Số người ở phải >= 1.");
                if (dtNgayTra.Value.Date <= dtNgayDat.Value.Date)
                    throw new InvalidOperationException("Ngày trả phải sau ngày nhận.");
                if (cboTrangThai.SelectedValue == null)
                    throw new InvalidOperationException("Hãy chọn trạng thái.");
                bool trangThai = Convert.ToBoolean(cboTrangThai.SelectedValue);

                var danhSach = _bangDichVu.Rows.Cast<DataRow>()
                    .Select(row => new MAT_HANG_DAT_PHONG_DON
                    {
                        IDSP = Convert.ToInt32(row["IDSP"]),
                        SOLUONG = Convert.ToInt32(row["SOLUONG"]),
                        DONGIA = Convert.ToDecimal(row["DONGIA"])
                    }).ToList();

                // Theo mã frmDatPhong.cs hiện tại, IDUSER được đặt mặc định bằng 1.
                // Cần thay bằng ID tài khoản đăng nhập khi hệ thống có xác thực.
                const int idNguoiDung = 1;

                var service = new DATPHONG_DON_SERVICE();
                KET_QUA_DAT_PHONG_DON ketQua = service.Luu(
                    _idPhong, idKH,
                    dtNgayDat.Value, dtNgayTra.Value,
                    soNguoi, trangThai, txtGhiChu.Text.Trim(),
                    danhSach, idNguoiDung);

                _idDP = ketQua.IDDP;
                _daLuu = true;
                txtThanhTien.Text = ketQua.TONGTIEN.ToString("N0");
                BtnIn.Enabled = true;

                cboKhachHang.Enabled = false;
                dtNgayDat.Enabled = false;
                dtNgayTra.Enabled = false;
                spSoNguoi.Enabled = false;
                cboTrangThai.Enabled = false;
                txtGhiChu.ReadOnly = true;
                btnAddNew.Enabled = false;
                gcSanPham.Enabled = false;
                gcSPDV.Enabled = false;

                MessageBox.Show("Đặt phòng thành công. Mã phiếu: " + _idDP +
                    "\nTổng tiền: " + ketQua.TONGTIEN.ToString("N0") + " VNĐ",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể lưu phiếu:\n" + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _dangLuu = false;
                if (!_daLuu) btnLuu.Enabled = true;
            }
        }

        private void XuLyXacNhanThanhToan()
        {
            // Ngăn nhấn thanh toán nhiều lần
            if (_dangLuu || _daThanhToan || _idDP <= 0)
                return;

            // Lấy số tiền đang hiển thị
            decimal tongHienThi = TinhTongTien();

            // Xác nhận với nhân viên
            DialogResult xacNhan = MessageBox.Show(
                "XÁC NHẬN THANH TOÁN\n\n" +
                "Phòng: " + _tenPhong + "\n" +
                "Mã phiếu: " + _idDP + "\n" +
                "Số tiền: " +
                tongHienThi.ToString("N0") + " VNĐ\n\n" +
                "Bạn xác nhận đã nhận đủ tiền từ khách " +
                "và hoàn tất trả phòng?",
                "Xác nhận thanh toán",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (xacNhan != DialogResult.Yes)
                return;

            _dangLuu = true;
            btnLuu.Enabled = false;

            try
            {
                // Gọi BusinessLayer xử lý
                var service = new DATPHONG_DON_SERVICE();

                // Tạm sử dụng giống hệ thống hiện tại
                const int idNguoiDung = 1;

                decimal tongDaThanhToan =
                    service.XacNhanThanhToan(
                        _idDP,
                        _idPhong,
                        tongHienThi,
                        idNguoiDung);

                // Đánh dấu đã hoàn tất trên Form
                _daThanhToan = true;

                cboTrangThai.SelectedValue = true;

                txtThanhTien.Text =
                    tongDaThanhToan.ToString("N0");

                // Không cho thanh toán lại
                btnLuu.Enabled = false;

                // Vẫn cho phép in phiếu
                BtnIn.Enabled = true;

                MessageBox.Show(
                    "THANH TOÁN THÀNH CÔNG!\n\n" +
                    "Mã phiếu: " + _idDP + "\n" +
                    "Phòng: " + _tenPhong + "\n" +
                    "Tổng thanh toán: " +
                    tongDaThanhToan.ToString("N0") +
                    " VNĐ\n\n" +
                    "Phòng đã được chuyển sang trạng thái trống.",
                    "Hoàn tất thanh toán",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể hoàn tất thanh toán:\n" +
                    ex.Message,
                    "Lỗi thanh toán",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                _dangLuu = false;

                // Chỉ cho phép thử lại nếu chưa thanh toán
                if (!_daThanhToan && !this.IsDisposed)
                {
                    btnLuu.Enabled = true;
                }
            }
        }

        private void LuuCapNhatDichVu()
        {
            if (_dangLuu || _idDP <= 0)
                return;

            _dangLuu = true;
            btnLuu.Enabled = false;

            try
            {
                // Kết thúc chỉnh sửa ô số lượng
                gvSPDV.CloseEditor();

                if (!gvSPDV.UpdateCurrentRow())
                {
                    throw new Exception(
                        "Số lượng sản phẩm chưa hợp lệ.");
                }

                // Đọc lại danh sách SP-DV trên Form
                var danhSach = _bangDichVu.Rows
                    .Cast<DataRow>()
                    .Where(row =>
                        row.RowState != DataRowState.Deleted)
                    .Select(row => new MAT_HANG_DAT_PHONG_DON
                    {
                        IDSP = Convert.ToInt32(row["IDSP"]),
                        SOLUONG = Convert.ToInt32(row["SOLUONG"]),
                        DONGIA = Convert.ToDecimal(row["DONGIA"])
                    })
                    .ToList();

                // Kiểm tra số lượng
                if (danhSach.Any(x => x.SOLUONG <= 0))
                {
                    throw new Exception(
                        "Số lượng sản phẩm phải lớn hơn 0.");
                }

                // Gọi BusinessLayer cập nhật dữ liệu thật
                var service = new DATPHONG_DON_SERVICE();

                // ID người dùng tạm giữ giống code hiện tại
                const int idNguoiDung = 1;

                decimal tongMoi = service.CapNhatDichVu(
                    _idDP,
                    _idPhong,
                    danhSach,
                    idNguoiDung);

                // Hiển thị tổng tiền sau khi lưu
                txtThanhTien.Text = tongMoi.ToString("N0");

                MessageBox.Show(
                    "Cập nhật sản phẩm - dịch vụ thành công!\n\n" +
                    "Mã phiếu: " + _idDP + "\n" +
                    "Tổng thanh toán: " +
                    tongMoi.ToString("N0") + " VNĐ",
                    "Thành công",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể cập nhật dịch vụ:\n" +
                    ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                _dangLuu = false;
                btnLuu.Enabled = true;
            }
        }

        private void BtnIn_Click(object sender, EventArgs e)
        {
            if (_idDP <= 0 || !_daLuu)
            {
                MessageBox.Show("Bạn cần lưu phiếu trước khi in.");
                return;
            }
            using (var frm = new FrmInPhieu(_idDP))
                frm.ShowDialog(this);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void gvSPDV_DoubleClick(object sender, EventArgs e)
        {

                // Kiểm tra có cho phép xóa hay không
                if (_dangNap ||
                    (_daLuu && !_cheDoCapNhatDichVu) ||
                    _bangDichVu == null)
                {
                    return;
                }

                // Chỉ xử lý khi nhấp đúp vào dòng dữ liệu
                var hitInfo = gvSPDV.CalcHitInfo(
                    gcSPDV.PointToClient(Control.MousePosition));

                if (hitInfo.RowHandle < 0 ||
                    (!hitInfo.InRow && !hitInfo.InRowCell))
                {
                    return;
                }

                DataRow row = gvSPDV.GetDataRow(hitInfo.RowHandle);

                if (row == null)
                    return;

                string tenSP = Convert.ToString(row["TENSP"]);

                DialogResult xacNhan = MessageBox.Show(
                    "Bạn có chắc chắn muốn xóa sản phẩm:\n\n" +
                    tenSP + "\n\n" +
                    "Sản phẩm sẽ bị xóa khỏi danh sách. " +
                    "Thay đổi chỉ được ghi vào SQL Server sau khi nhấn Lưu.",
                    "Xác nhận xóa sản phẩm",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (xacNhan != DialogResult.Yes)
                    return;

                // Xóa dòng khỏi DataTable đang hiển thị
                _bangDichVu.Rows.Remove(row);

                // Tính lại tổng thanh toán
                TinhTongTien();
            

        }
    }
}
