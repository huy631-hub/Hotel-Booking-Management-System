using BusinessLayer;
using DataLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace THUEPHONG
{
    public partial class frmTang : DevExpress.XtraEditors.XtraForm
    {
        public frmTang()
        {
            InitializeComponent();
        }
        TANG _tang;
        bool _them;
        int _idtang;
        private void btnThem_Click(object sender, EventArgs e)
        {
            _them = true;
            showHideControl(false);
            _enabled(true);
            _reset();
            txtTen.Focus();
        }

        private void frmTang_Load(object sender, EventArgs e)
        {
            _tang = new TANG();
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
            chkDisabled.Enabled = t;
        }

        void _reset()
        {
            txtTen.Text = "";
            chkDisabled.Checked = false;
        }

        void loadData()
        {
            gcDanhSach.DataSource = _tang.getAll();
            gvDanhSach.OptionsBehavior.Editable = false;
            gvDanhSach.OptionsView.ShowGroupPanel = false;
            showDetail();
        }

        // Hiện thông tin dòng đang chọn xuống panel (xử lý NULL)
        void showDetail()
        {
            if (gvDanhSach.RowCount > 0)
            {
                _idtang = int.Parse(gvDanhSach.GetFocusedRowCellValue("IDTANG").ToString());
                txtTen.Text = gvDanhSach.GetFocusedRowCellValue("TENTANG")?.ToString();
                chkDisabled.Checked = gvDanhSach.GetFocusedRowCellValue("DISABLED")?.ToString() == "True";
            }
            else
            {
                _reset();
            }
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
                _tang.delete(_idtang);
            }
            loadData();
        }

      

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTen.Text))
            {
                MessageBox.Show("Vui lòng nhập tên tầng.", "Thông báo");
                txtTen.Focus();
                return;
            }

            if (_them)
            {
                tb_Tang tang = new tb_Tang();
                tang.TENTANG = txtTen.Text;
                tang.DISABLED = chkDisabled.Checked;
                _tang.add(tang);
            }
            else
            {
                tb_Tang tang = _tang.getItem(_idtang);
                tang.TENTANG = txtTen.Text;
                tang.DISABLED = chkDisabled.Checked;
                _tang.update(tang);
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

        private void gcDanhSach_Click(object sender, EventArgs e)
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
