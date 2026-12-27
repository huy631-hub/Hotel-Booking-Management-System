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
    public partial class frmPhong : DevExpress.XtraEditors.XtraForm
    {
        //11
        frmMain _main;
        public frmPhong(frmMain main)
        {
            InitializeComponent();
            this._main = main; // Gán giá trị
        }
        PHONG _phong;
        TANG _tang;
        LOAIPHONG _loaiphong;
        bool _them;
        int _idPhong;
        private void frmPhong_Load(object sender, EventArgs e)
        {
            _phong = new PHONG();
            _tang = new TANG();
            _loaiphong = new LOAIPHONG();

            loadCombo();
            loadData();
            showHideControl(true);
            _enabled(false);
            FontDanhMuc.ApDung(this);

        }
        void loadCombo()
        {
            cboTang.DataSource = _tang.getAll();
            cboTang.DisplayMember = "TENTANG";
            cboTang.ValueMember = "IDTANG";

            cboLoaiPhong.DataSource = _loaiphong.getAll();
            cboLoaiPhong.DisplayMember = "TENLOAIPHONG";
            cboLoaiPhong.ValueMember = "IDLOAIPHONG";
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
            cboTang.Enabled = t;
            cboLoaiPhong.Enabled = t;
            chkTrangThai.Enabled = t;
            chkDisabled.Enabled = t;
        }

        void _reset()
        {
            txtTen.Text = "";
            chkTrangThai.Checked = false;
            chkDisabled.Checked = false;
        }

        void loadData()
        {
            gcDanhSach.DataSource = _phong.getListFull();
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
                _phong.delete(_idPhong);
            }
            loadData();
            // Đặt đoạn này ở cuối hàm btnLuu_Click và btnXoa_Click
            if (_main != null)
            {
                _main.ShowRoom();
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (_them)
            {
                tb_Phong p = new tb_Phong();
                p.TENPHONG = txtTen.Text;
                p.TRANGTHAI = chkTrangThai.Checked;
                p.IDTANG = int.Parse(cboTang.SelectedValue.ToString());
                p.IDLOAIPHONG = int.Parse(cboLoaiPhong.SelectedValue.ToString());
                p.DISABLED = chkDisabled.Checked;
                _phong.add(p);
            }
            else
            {
                tb_Phong p = _phong.getItem(_idPhong);
                p.TENPHONG = txtTen.Text;
                p.TRANGTHAI = chkTrangThai.Checked;
                p.IDTANG = int.Parse(cboTang.SelectedValue.ToString());
                p.IDLOAIPHONG = int.Parse(cboLoaiPhong.SelectedValue.ToString());
                p.DISABLED = chkDisabled.Checked;
                _phong.update(p);
            }
            _them = false;
            loadData();
            _enabled(false);
            showHideControl(true);
            // Đặt đoạn này ở cuối hàm btnLuu_Click và btnXoa_Click
            if (_main != null)
            {
                _main.ShowRoom();
            }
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
            if (gvDanhSach.RowCount > 0 && gvDanhSach.GetFocusedRowCellValue("IDPHONG") != null)
            {
                _idPhong = int.Parse(gvDanhSach.GetFocusedRowCellValue("IDPHONG").ToString());
                var p = _phong.getItem(_idPhong);
                if (p != null)
                {
                    txtTen.Text = p.TENPHONG;
                    cboTang.SelectedValue = p.IDTANG;
                    cboLoaiPhong.SelectedValue = p.IDLOAIPHONG;
                    chkTrangThai.Checked = p.TRANGTHAI ?? false;
                    chkDisabled.Checked = p.DISABLED ?? false;
                }
            }
        }

        private void gvDanhSach_CustomDrawCell(object sender, DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs e)
        {
            if (e.Column.FieldName == "DISABLED" && e.CellValue != null && bool.Parse(e.CellValue.ToString()) == true)
            {
                Image img = Properties.Resources.icon_X_32x32; // Chỉnh lại theo tên icon trong Resources của bạn
                e.Graphics.DrawImage(img, e.Bounds.X, e.Bounds.Y);
                e.Handled = true;
            }
        }
    }
}