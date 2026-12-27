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
    public partial class frmLoaiPhong : DevExpress.XtraEditors.XtraForm
    {

        public frmLoaiPhong()
        {
            InitializeComponent();
        }
        LOAIPHONG _loaiphong;
        bool _them;
        int _idloaiphong;
        private void frmLoaiPhong_Load(object sender, EventArgs e)
        {
            _loaiphong = new LOAIPHONG();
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
            spinDonGia.Enabled = t;
            spinSoNguoi.Enabled = t;
            spinSoGiuong.Enabled = t;
            chkDisabled.Enabled = t;
        }

        void _reset()
        {
            txtTen.Text = "";
            spinDonGia.Value = 0;
            spinSoNguoi.Value = 0;
            spinSoGiuong.Value = 0;
            chkDisabled.Checked = false;
        }

        void loadData()
        {
            gcDanhSach.DataSource = _loaiphong.getAll();
            gvDanhSach.OptionsBehavior.Editable = false;
            gvDanhSach.OptionsView.ShowGroupPanel = false;
            showDetail();
        }

        // Hiện thông tin dòng đang chọn xuống panel (xử lý NULL)
        void showDetail()
        {
            if (gvDanhSach.RowCount > 0)
            {
                _idloaiphong = int.Parse(gvDanhSach.GetFocusedRowCellValue("IDLOAIPHONG").ToString());
                txtTen.Text = gvDanhSach.GetFocusedRowCellValue("TENLOAIPHONG")?.ToString();
                spinDonGia.Value = Convert.ToDecimal(gvDanhSach.GetFocusedRowCellValue("DONGIA") ?? 0);
                spinSoNguoi.Value = Convert.ToDecimal(gvDanhSach.GetFocusedRowCellValue("SONGUOI") ?? 0);
                spinSoGiuong.Value = Convert.ToDecimal(gvDanhSach.GetFocusedRowCellValue("SOGIUONG") ?? 0);
                chkDisabled.Checked = gvDanhSach.GetFocusedRowCellValue("DISABLED")?.ToString() == "True";
            }
            else
            {
                _reset();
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
            showHideControl(false);
            _enabled(true);
        }

    

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (gvDanhSach.RowCount == 0) return;
            if (MessageBox.Show("Bạn có chắc chắn xóa không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                _loaiphong.delete(_idloaiphong);
            }
            loadData();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTen.Text))
            {
                MessageBox.Show("Vui lòng nhập tên loại phòng.", "Thông báo");
                txtTen.Focus();
                return;
            }

            if (_them)
            {
                tb_LoaiPhong lp = new tb_LoaiPhong();
                lp.TENLOAIPHONG = txtTen.Text;
                lp.DONGIA = (int)spinDonGia.Value;
                lp.SONGUOI = (int)spinSoNguoi.Value;
                lp.SOGIUONG = (int)spinSoGiuong.Value;
                lp.DISABLED = chkDisabled.Checked;
                _loaiphong.add(lp);
            }
            else
            {
                tb_LoaiPhong lp = _loaiphong.getItem(_idloaiphong);
                lp.TENLOAIPHONG = txtTen.Text;
                lp.DONGIA = (int)spinDonGia.Value;
                lp.SONGUOI = (int)spinSoNguoi.Value;
                lp.SOGIUONG = (int)spinSoGiuong.Value;
                lp.DISABLED = chkDisabled.Checked;
                _loaiphong.update(lp);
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
            showDetail();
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
                e.Appearance.DrawBackground(e.Cache, e.Bounds);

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
    }
}

