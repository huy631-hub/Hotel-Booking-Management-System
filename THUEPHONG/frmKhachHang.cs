using BusinessLayer;
using DataLayer;
using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace THUEPHONG
{
    public partial class frmKhachHang : DevExpress.XtraEditors.XtraForm
    {
        public frmKhachHang()
        {
            InitializeComponent();
        }
        // Callback tùy chọn cho form đặt phòng đơn. Form cũ vẫn hoạt động.
        private readonly Action<int> _chonKhachHang;

        public frmKhachHang(Action<int> chonKhachHang) : this()
        {
            _chonKhachHang = chonKhachHang;
        }

        KHACHHANG _khachhang;
        bool _them;
        int _idkh;
        private void frmKhachHang_Load(object sender, EventArgs e)
        {
            _khachhang = new KHACHHANG();
            loadData();
            showHideControl(true);
            _enabled(false);
            FontDanhMuc.ApDung(this);

        }
        void showHideControl(bool t)
        {
            btnThem.Visible = t;
            btnSua.Visible = t;
            btnXoa.Visible = t;
            btnThoat.Visible = t;
            btnLuu.Visible = !t;
            btnBoQua.Visible = !t;
        }

        void _enabled(bool t)
        {
            txtTen.Enabled = t;
            txtCCCD.Enabled = t;
            txtDienThoai.Enabled = t;
            txtEmail.Enabled = t;
            txtDiaChi.Enabled = t;
            chkGioiTinh.Enabled = t;
            chkDisabled.Enabled = t;
        }

        void _reset()
        {
            txtTen.Text = "";
            txtCCCD.Text = "";
            txtDienThoai.Text = "";
            txtEmail.Text = "";
            txtDiaChi.Text = "";
            chkGioiTinh.Checked = false;
            chkDisabled.Checked = false;
        }

        void loadData()
        {
            gcDanhSach.DataSource = _khachhang.getAll();

            // Chỉ cột DEL (cột tự do) được tick, các cột còn lại chỉ xem
            gvDanhSach.OptionsBehavior.Editable = true;
            foreach (DevExpress.XtraGrid.Columns.GridColumn col in gvDanhSach.Columns)
                col.OptionsColumn.AllowEdit = false;
            if (gvDanhSach.Columns["DEL"] != null)
                gvDanhSach.Columns["DEL"].OptionsColumn.AllowEdit = true;
        }

        // Hiện thông tin dòng đang chọn xuống panel (có xử lý giá trị NULL)
        void showDetail()
        {
            if (gvDanhSach.RowCount > 0)
            {
                _idkh = int.Parse(gvDanhSach.GetFocusedRowCellValue("IDKH").ToString());
                txtTen.Text = gvDanhSach.GetFocusedRowCellValue("HOTEN")?.ToString();
                txtCCCD.Text = gvDanhSach.GetFocusedRowCellValue("CCCD")?.ToString();
                txtDienThoai.Text = gvDanhSach.GetFocusedRowCellValue("DIENTHOAI")?.ToString();
                txtEmail.Text = gvDanhSach.GetFocusedRowCellValue("EMAIL")?.ToString();
                txtDiaChi.Text = gvDanhSach.GetFocusedRowCellValue("DIACHI")?.ToString();
                chkGioiTinh.Checked = gvDanhSach.GetFocusedRowCellValue("GIOITINH")?.ToString() == "True";
                chkDisabled.Checked = gvDanhSach.GetFocusedRowCellValue("DISABLED")?.ToString() == "True";
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            _them = true;
            showHideControl(false);
            _enabled(true);
            _reset();
            txtTen.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (gvDanhSach.RowCount == 0) return;
            _them = false;
            _enabled(true);
            showHideControl(false);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            // Gom các dòng được tick ở cột DEL
            List<int> dsXoa = new List<int>();
            for (int i = 0; i < gvDanhSach.RowCount; i++)
            {
                object v = gvDanhSach.GetRowCellValue(i, "DEL");
                if (v != null && v.ToString() == "True")
                    dsXoa.Add(int.Parse(gvDanhSach.GetRowCellValue(i, "IDKH").ToString()));
            }

            // Không tick dòng nào thì xóa dòng đang chọn
            if (dsXoa.Count == 0 && gvDanhSach.RowCount > 0)
                dsXoa.Add(_idkh);
            if (dsXoa.Count == 0) return;

            if (MessageBox.Show("Bạn có chắc chắn xóa không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                foreach (int id in dsXoa)
                    _khachhang.delete(id);
                loadData();
                showDetail();
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTen.Text))
            {
                MessageBox.Show("Vui lòng nhập tên khách hàng.", "Thông báo");
                txtTen.Focus();
                return;
            }

            if (_them)
            {
                tb_KhachHang kh = new tb_KhachHang();
                kh.HOTEN = txtTen.Text;
                kh.CCCD = txtCCCD.Text;
                kh.DIENTHOAI = txtDienThoai.Text;
                kh.EMAIL = txtEmail.Text;
                kh.DIACHI = txtDiaChi.Text;
                kh.GIOITINH = chkGioiTinh.Checked;
                kh.DISABLED = chkDisabled.Checked;
                _khachhang.add(kh);
            }
            else
            {
                tb_KhachHang kh = _khachhang.getItem(_idkh);
                kh.HOTEN = txtTen.Text;
                kh.CCCD = txtCCCD.Text;
                kh.DIENTHOAI = txtDienThoai.Text;
                kh.EMAIL = txtEmail.Text;
                kh.DIACHI = txtDiaChi.Text;
                kh.GIOITINH = chkGioiTinh.Checked;
                kh.DISABLED = chkDisabled.Checked;
                _khachhang.update(kh);
            }
            _them = false;
            loadData();
            showHideControl(true);
            _enabled(false);
        }

        private void btnBoQua_Click(object sender, EventArgs e)
        {
            _them = false;
            showHideControl(true);
            _enabled(false);
            showDetail();           // trả panel về dòng đang chọn
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void gvDanhSach_Click(object sender, EventArgs e)
        {
            showDetail();
        }

        private void gvDanhSach_CustomDrawCell(object sender, DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs e)
        {
            if (e.Column.FieldName == "DISABLED" && e.CellValue != null && e.CellValue.ToString() == "True")
            {
                e.Appearance.DrawBackground(e.Cache, e.Bounds);   // giữ nền khi dòng được chọn

                Image img = Properties.Resources.icon_X_32x32;
                int size = 16;
                Rectangle r = new Rectangle(
                    e.Bounds.X + (e.Bounds.Width - size) / 2,
                    e.Bounds.Y + (e.Bounds.Height - size) / 2,
                    size, size);
                e.Graphics.DrawImage(img, r);

                e.Handled = true;
            }
        }

        private void gvDanhSach_DoubleClick(object sender, EventArgs e)
        {
            if (gvDanhSach.GetFocusedRowCellValue("IDKH") != null)
            {
                int idKh = int.Parse(gvDanhSach.GetFocusedRowCellValue("IDKH").ToString());
                if (_chonKhachHang != null)
                {
                    _chonKhachHang(idKh);
                    this.Close();
                    return;
                }

                // Giữ luồng chọn khách của frmDatPhong cũ.
                frmDatPhong objDP = Application.OpenForms["frmDatPhong"] as frmDatPhong;
                if (objDP != null)
                {
                    objDP.loadKH();
                    objDP.setKhachHang(idKh);
                    this.Close();
                }
            }
        }
    
    }
}