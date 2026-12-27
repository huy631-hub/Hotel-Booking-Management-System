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
    public partial class frmPhong_ThietBi : DevExpress.XtraEditors.XtraForm
    {
        public frmPhong_ThietBi()
        {
            InitializeComponent();
        }
        PHONG_THIETBI _phong_thietbi;
        PHONG _phong;
        THIETBI _thietbi;
        bool _them;
        int _idPhong;
        int _idTB;
        private void frmPhong_ThietBi_Load(object sender, EventArgs e)
        {
            _phong_thietbi = new PHONG_THIETBI();
            _phong = new PHONG();
            _thietbi = new THIETBI();

            loadCombo();
            loadData();
            showHideControl(true);
            _enabled(false);
            FontDanhMuc.ApDung(this);

        }
        void loadCombo()
        {
            cboPhong.DataSource = _phong.getAll();
            cboPhong.DisplayMember = "TENPHONG";
            cboPhong.ValueMember = "IDPHONG";

            cboThietBi.DataSource = _thietbi.getAll();
            cboThietBi.DisplayMember = "TENTB";
            cboThietBi.ValueMember = "IDTB";
        }

        void showHideControl(bool t)
        {
            btnThem.Visible = t;
            btnSua.Visible = t;
            btnXoa.Visible = t;
            btnThoat.Visible = t;

            // Nếu có nút Lưu/Bỏ qua
            // btnLuu.Visible = !t;
            // btnBoQua.Visible = !t;
        }

        void _enabled(bool t)
        {
            // Khi sửa thì không được phép đổi mã Phòng và mã Thiết Bị (chỉ được sửa Số Lượng)
            cboPhong.Enabled = _them ? t : false;
            cboThietBi.Enabled = _them ? t : false;
            spinSoLuong.Enabled = t;
        }

        void _reset()
        {
            spinSoLuong.EditValue = 1;
        }

        void loadData()
        {
            gcDanhSach.DataSource = _phong_thietbi.getListFull();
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
            showHideControl(false);
            _enabled(true); // Cbo sẽ tự khóa nhờ logic trong hàm _enabled
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn xóa không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                _phong_thietbi.delete(_idPhong, _idTB);
            }
            loadData();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (_them)
            {
                tb_Phong_ThietBi ptb = new tb_Phong_ThietBi();
                ptb.IDPHONG = int.Parse(cboPhong.SelectedValue.ToString());
                ptb.IDTB = int.Parse(cboThietBi.SelectedValue.ToString());
                ptb.SOLUONG = int.Parse(spinSoLuong.EditValue.ToString());
                _phong_thietbi.add(ptb);
            }
            else
            {
                tb_Phong_ThietBi ptb = _phong_thietbi.getItem(_idPhong, _idTB);
                ptb.SOLUONG = int.Parse(spinSoLuong.EditValue.ToString());
                _phong_thietbi.update(ptb);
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
            if (gvDanhSach.RowCount > 0 && gvDanhSach.GetFocusedRowCellValue("IDPHONG") != null)
            {
                _idPhong = int.Parse(gvDanhSach.GetFocusedRowCellValue("IDPHONG").ToString());
                _idTB = int.Parse(gvDanhSach.GetFocusedRowCellValue("IDTB").ToString());

                cboPhong.SelectedValue = _idPhong;
                cboThietBi.SelectedValue = _idTB;
                spinSoLuong.EditValue = gvDanhSach.GetFocusedRowCellValue("SOLUONG").ToString();
            }
        }

        private void gvDanhSach_CustomDrawCell(object sender, DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs e)
        {

        }
    }
}