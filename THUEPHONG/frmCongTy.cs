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
using BusinessLayer;
using DataLayer;
using System;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
namespace THUEPHONG
{
    public partial class frmCongTy : DevExpress.XtraEditors.XtraForm
    {
        public frmCongTy()
        {
            InitializeComponent();
        }
        CONGTY _congty;
        bool _them;
        string _macty;
        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void DoiFontToanBo(Control cha)
        {
            Font fontMoi = new Font("Times New Roman", 12F);

            foreach (Control control in cha.Controls)
            {
                // Đổi font của control
                control.Font = fontMoi;

                // DevExpress GroupControl
                if (control is GroupControl)
                {
                    GroupControl group = (GroupControl)control;

                    group.AppearanceCaption.Font = fontMoi;
                    group.AppearanceCaption.Options.UseFont = true;
                }

                // DevExpress GridControl
                if (control is GridControl)
                {
                    GridControl grid = (GridControl)control;

                    foreach (var view in grid.ViewCollection)
                    {
                        GridView gv = view as GridView;

                        if (gv == null)
                            continue;

                        // Chữ trong các dòng dữ liệu
                        gv.Appearance.Row.Font = fontMoi;
                        gv.Appearance.Row.Options.UseFont = true;

                        // Chữ trong tiêu đề cột
                        gv.Appearance.HeaderPanel.Font = fontMoi;
                        gv.Appearance.HeaderPanel.Options.UseFont = true;

                        // Chữ trong dòng nhóm
                        gv.Appearance.GroupRow.Font = fontMoi;
                        gv.Appearance.GroupRow.Options.UseFont = true;

                        // Chữ trong chân bảng
                        gv.Appearance.FooterPanel.Font = fontMoi;
                        gv.Appearance.FooterPanel.Options.UseFont = true;

                        // Dòng dữ liệu được chọn
                        gv.Appearance.FocusedRow.Font = fontMoi;
                        gv.Appearance.FocusedRow.Options.UseFont = true;
                    }
                }

                // ToolStrip chứa các nút Thêm, Sửa, Xóa...
                if (control is ToolStrip)
                {
                    ToolStrip tool = (ToolStrip)control;

                    foreach (ToolStripItem item in tool.Items)
                    {
                        item.Font = fontMoi;
                    }
                }

                // Tìm và đổi font các control bên trong
                if (control.HasChildren)
                {
                    DoiFontToanBo(control);
                }
            }
        }

        private void frmCongTy_Load(object sender, EventArgs e)
        {
            _congty = new CONGTY();
            loadData();
            showHideControl(true);
            _enabled(true);
            txtMa.Enabled = true;


            this.Font = new Font("Times New Roman", 12F);
            DoiFontToanBo(this);
            gvDanhSach.RowHeight = 30;
            gvDanhSach.ColumnPanelRowHeight = 32;
            foreach (DevExpress.XtraGrid.Columns.GridColumn col
    in gvDanhSach.Columns)
            {
                col.AppearanceHeader.Font =
                    new Font("Times New Roman", 12F, FontStyle.Bold);

                col.AppearanceHeader.Options.UseFont = true;

                col.AppearanceCell.Font =
                    new Font("Times New Roman", 12F);

                col.AppearanceCell.Options.UseFont = true;
            }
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
            txtDienThoai.Enabled = t;
            txtFax.Enabled = t;
            txtEmail.Enabled = t;
            txtDiaChi.Enabled = t;
            chkDisabled.Enabled = t;
        }

        void _reset()
        {
            txtMa.Text = "";
            txtTen.Text = "";
            txtDienThoai.Text = "";
            txtFax.Text = "";
            txtEmail.Text = "";
            txtDiaChi.Text = "";
            chkDisabled.Checked = false;
        }
        void loadData()
        {
            gcDanhSach.DataSource = _congty.getAll();
            gvDanhSach.OptionsBehavior.Editable = false;
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            _them = true;
            txtMa.Enabled = true;
            showHideControl(false);
            _enabled(true);
            _reset();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            _them = false;
            _enabled(true);
            txtMa.Enabled = false;
            showHideControl(false);

        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Bạn có chắc chắn xóa không?","Thông báo",MessageBoxButtons.YesNo,MessageBoxIcon.Warning)==DialogResult.Yes)
            {
                _congty.delete(_macty);
            }
            loadData();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (_them)
            {
                tb_CongTy cty = new tb_CongTy();
                cty.MACTY = txtMa.Text;
                cty.TENCTY = txtTen.Text;
                cty.DIACHI = txtDiaChi.Text;
                cty.DIENTHOAI = txtDienThoai.Text;
                cty.FAX = txtFax.Text;
                cty.EMAIL = txtEmail.Text;
                cty.DISABLED = chkDisabled.Checked;
                _congty.add(cty);
            }
            else
            {
                tb_CongTy cty = _congty.getItem(_macty);
                cty.TENCTY = txtTen.Text;
                cty.DIACHI = txtDiaChi.Text;
                cty.DIENTHOAI = txtDienThoai.Text;
                cty.FAX = txtFax.Text;
                cty.EMAIL = txtEmail.Text;
                cty.DISABLED = chkDisabled.Checked;
                _congty.update(cty);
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
            txtMa.Enabled = false;
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void gvDanhSach_Click(object sender, EventArgs e)
        {
            if (gvDanhSach.RowCount > 0)
            {
                _macty = gvDanhSach.GetFocusedRowCellValue("MACTY").ToString();
                txtMa.Text = gvDanhSach.GetFocusedRowCellValue("MACTY").ToString();
                txtTen.Text = gvDanhSach.GetFocusedRowCellValue("TENCTY").ToString();
                txtDienThoai.Text = gvDanhSach.GetFocusedRowCellValue("DIENTHOAI").ToString();
                txtFax.Text = gvDanhSach.GetFocusedRowCellValue("FAX").ToString();
                txtEmail.Text = gvDanhSach.GetFocusedRowCellValue("EMAIL").ToString();
                txtDiaChi.Text = gvDanhSach.GetFocusedRowCellValue("DIACHI").ToString();
                chkDisabled.Checked = bool.Parse(gvDanhSach.GetFocusedRowCellValue("DISABLED").ToString());
            }
        }

        private void gvDanhSach_CustomDrawCell(object sender, DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs e)
        {
            if (e.Column.Name == "DISABLED" && bool.Parse(e.CellValue.ToString()) == true)
            {
                Image img = Properties.Resources.icon_X_32x32;
                e.Graphics.DrawImage(img, e.Bounds.X, e.Bounds.Y);
                e.Handled = true;
            }
        }
    }
}