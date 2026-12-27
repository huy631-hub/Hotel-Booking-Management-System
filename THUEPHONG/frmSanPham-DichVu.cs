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
    public partial class frmSanPham_DichVu : DevExpress.XtraEditors.XtraForm
    {
        public frmSanPham_DichVu()
        {
            InitializeComponent();
        }
        SANPHAM _sanpham;
        bool _them;
        int _idsp;
        private void frmSanPham_DichVu_Load(object sender, EventArgs e)
        {
            _sanpham = new SANPHAM();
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
            chkDisabled.Enabled = t;
        }

        void _reset()
        {
            txtTen.Text = "";
            spinDonGia.EditValue = 0;
            chkDisabled.Checked = false;
        }

        void loadData()
        {
            gcDanhSach.DataSource = _sanpham.getAll();
            gvDanhSach.OptionsBehavior.Editable = false;
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            _them = true;
            showHideControl(false);
            _enabled(true);
            _reset();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            _them = false;
            _enabled(true);
            showHideControl(false);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn xóa không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                _sanpham.delete(_idsp);
            }
            loadData();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (_them)
            {
                tb_SanPham sp = new tb_SanPham();
                sp.TENSP = txtTen.Text;
                sp.DONGIA = double.Parse(spinDonGia.EditValue.ToString());
                sp.DISABLED = chkDisabled.Checked;
                _sanpham.add(sp);
            }
            else
            {
                tb_SanPham sp = _sanpham.getItem(_idsp);
                sp.TENSP = txtTen.Text;
                sp.DONGIA = double.Parse(spinDonGia.EditValue.ToString());
                sp.DISABLED = chkDisabled.Checked;
                _sanpham.update(sp);
            }
            _them = false;
            loadData();
            _enabled(false);
            showHideControl(true);
        }

        private void btnBoQua_Click(object sender, EventArgs e)
        {
            _them = false;
            showHideControl(true);
            _enabled(false);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void gvDanhSach_Click(object sender, EventArgs e)
        {
            if (gvDanhSach.RowCount > 0 && gvDanhSach.GetFocusedRowCellValue("IDSP") != null)
            {
                _idsp = int.Parse(gvDanhSach.GetFocusedRowCellValue("IDSP").ToString());
                txtTen.Text = gvDanhSach.GetFocusedRowCellValue("TENSP").ToString();
                spinDonGia.EditValue = gvDanhSach.GetFocusedRowCellValue("DONGIA").ToString();
                if (gvDanhSach.GetFocusedRowCellValue("DISABLED") != null)
                {
                    chkDisabled.Checked = bool.Parse(gvDanhSach.GetFocusedRowCellValue("DISABLED").ToString());
                }
                else
                {
                    chkDisabled.Checked = false;
                }
            }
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