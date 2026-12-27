using BusinessLayer;
using DataLayer;
using DevExpress.Utils.Drawing;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraBars.Ribbon.ViewInfo;
using DevExpress.XtraEditors;
using DevExpress.XtraNavBar;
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
    public partial class frmMain : DevExpress.XtraEditors.XtraForm
    {
        public frmMain()
        {
            InitializeComponent();
            // Hai menu này chưa được nối sự kiện trong frmMain.Designer.cs.
            btnSPDV.ItemClick += btnSPDV_ItemClick;
            btnThanhToan.ItemClick += btnThanhToan_ItemClick;
        }
        TANG _tang;
        FUNC _func;
        PHONG _phong;
        GalleryItem item = null;
        private void frmMain_Load(object sender, EventArgs e)
        {
             _tang = new TANG();
            _phong = new PHONG();
            _func = new FUNC();
            leftMenu();
            SapXepLaiGiaoDien();
            ShowRoom();
           // FontDanhMuc.ApDung(this);
            CauHinhMenuDanhMuc();
            CauHinhGalleryPhong();
        }

        private void SapXepLaiGiaoDien()
        {
            // Tạm dừng bố trí để thay đổi các control
            splitContainer1.Panel2.SuspendLayout();

            // Thanh thống kê nằm ở phía trên
            pnlThongKe.Dock = DockStyle.Top;
            pnlThongKe.Height = 100;

            // Gallery chiếm phần còn lại
            gControl.Dock = DockStyle.Fill;

            // Sửa thứ tự Dock
            pnlThongKe.SendToBack();
            gControl.BringToFront();

            // Cập nhật lại bố cục
            splitContainer1.Panel2.ResumeLayout(true);
            splitContainer1.Panel2.PerformLayout();
        }

        private void CapNhatThongKePhong()
        {
            try
            {
                using (var db = Entities.CreateEntities())
                {
                    // 1. Lấy trạng thái những phòng còn sử dụng
                    var danhSachTrangThai = db.tb_Phong
                        .Where(p => p.DISABLED != true)
                        .Select(p => p.TRANGTHAI)
                        .ToList();

                    // 2. Tổng số phòng
                    int tongPhong = danhSachTrangThai.Count;

                    // 3. Số phòng trống
                    int soPhongTrong = danhSachTrangThai
                        .Count(trangThai => trangThai == false);

                    // 4. Số phòng đang có khách
                    int soPhongCoKhach = danhSachTrangThai
                        .Count(trangThai => trangThai == true);

                    // 5. Hiển thị kết quả
                    lblTongPhong.Text =
                        tongPhong.ToString("N0");

                    lblPhongTrong.Text =
                        soPhongTrong.ToString("N0");

                    lblPhongCoKhach.Text =
                        soPhongCoKhach.ToString("N0");
                }
            }
            catch (Exception ex)
            {
                lblTongPhong.Text = "—";
                lblPhongTrong.Text = "—";
                lblPhongCoKhach.Text = "—";

                MessageBox.Show(
                    "Không thể tải thống kê phòng:\n" +
                    ex.Message,
                    "Lỗi thống kê",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void toolStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
        void leftMenu()
        {
            navMain.BeginUpdate();

            try
            {
                // Xóa menu cũ
                navMain.Groups.Clear();
                navMain.Items.Clear();

                // Lấy danh sách nhóm theo thứ tự SORT
                var lsParent = _func.getParent()
                                    .OrderBy(x => x.SORT)
                                    .ToList();

                foreach (var parent in lsParent)
                {
                    NavBarGroup navGroup =
                        new NavBarGroup(parent.DESCRIPTION);

                    navGroup.Name = parent.FUNC_CODE;
                    navGroup.Tag = parent.FUNC_CODE;

                    // Gán icon theo mã nhóm
                    navGroup.ImageOptions.LargeImageIndex =
                        LayIconNhom(parent.FUNC_CODE);

                    navMain.Groups.Add(navGroup);

                    // Lấy chức năng con theo thứ tự SORT
                    var lsChild = _func.getChild(parent.FUNC_CODE)
                                       .OrderBy(x => x.SORT)
                                       .ToList();

                    foreach (var child in lsChild)
                    {
                        NavBarItem navItem =
                            new NavBarItem(child.DESCRIPTION);

                        navItem.Name = child.FUNC_CODE;
                        navItem.Tag = child.FUNC_CODE;

                        navItem.ImageOptions.SmallImageIndex = 0;

                        navMain.Items.Add(navItem);
                        navGroup.ItemLinks.Add(navItem);
                    }

                    navGroup.Expanded = true;
                }
            }
            finally
            {
                navMain.EndUpdate();
            }

        }

        public void ShowRoom()
        {
            _tang = new TANG();
            _phong = new PHONG();
            gControl.Gallery.Groups.Clear();//11
            var lsTang = _tang.getAll();
            gControl.Gallery.ItemImageLayout = ImageLayoutMode.ZoomInside;
            gControl.Gallery.ImageSize = new Size(64, 64);
            gControl.Gallery.ShowItemText = true;
            gControl.Gallery.ShowGroupCaption = true;
            foreach (var t in lsTang)
            {
                var galleryItem = new GalleryItemGroup();
                galleryItem.Caption = t.TENTANG;
                galleryItem.CaptionAlignment = GalleryItemGroupCaptionAlignment.Stretch;
                List<tb_Phong> lsPhong = _phong.getByTang(t.IDTANG);
                foreach (var p in lsPhong)
                {
                    var gc_item = new GalleryItem();
                    gc_item.Caption = p.TENPHONG;
                    gc_item.Value = p.IDPHONG;
                    if (p.TRANGTHAI==true)
                    {
                        gc_item.ImageOptions.Image = imageList3.Images[1];
                    }
                    else
                        gc_item.ImageOptions.Image = imageList3.Images[0];

                    galleryItem.Items.Add(gc_item);
                }
                gControl.Gallery.Groups.Add(galleryItem);
            }
            CapNhatThongKePhong();

        }
        private void navMain_LinkClicked(object sender, NavBarLinkEventArgs e)
        {
            string func_code = e.Link.Item.Tag.ToString();
            switch (func_code)
            {
                case "CONGTY":
                    {
                        frmCongTy frm = new frmCongTy();
                        frm.ShowDialog();
                        break;
                    }
                case "DONVI":
                    {
                        frmDonVi frm = new frmDonVi();
                        frm.ShowDialog();
                        break;
                    }
                case "DATPHONG":
                    {
                        frmDatPhong frm = new frmDatPhong();
                        frm.ShowDialog();
                        break;
                    }
                case "KHACHHANG":
                    {
                        frmKhachHang frm = new frmKhachHang();
                        frm.ShowDialog();
                        break;
                    }
                case "TANG":
                    {
                        frmTang frm = new frmTang();
                        frm.ShowDialog();
                        break;
                    }
                case "LOAIPHONG":
                    {
                        frmLoaiPhong frm = new frmLoaiPhong();
                        frm.ShowDialog();
                        break;
                    }
                case "SANPHAM":
                    {
                        frmSanPham_DichVu frm = new frmSanPham_DichVu();
                        frm.ShowDialog();
                        break;
                    }
                case "THIETBI":
                    {
                        frmThietBi frm = new frmThietBi();
                        frm.ShowDialog();
                        break;
                    }

                case "PHONG_THIETBI":
                    {
                        frmPhong_ThietBi frm = new frmPhong_ThietBi();
                        frm.ShowDialog();
                        break;
                    }
                case "PHONG":
                    {
                        // Truyền 'this' (tức là form Main hiện tại) sang cho form Phòng
                        frmPhong frm = new frmPhong(this);
                        frm.ShowDialog();
                        break;
                    }
            }
        }
        private int LayIconNhom(string funcCode)
        {
            switch (funcCode)
            {
                case "LETAN":
                    return 0;

                case "QLPHONG":
                    return 1;

                case "DVTHIETBI":
                    return 2;

                case "DANHMUC":
                    return 3;

                case "HETHONG":
                    return 4;

                default:
                    return -1;
            }
        }
        private void CauHinhMenuDanhMuc()
        {

            Color mauXanh = Color.FromArgb(23, 54, 93);
            Color mauNen = Color.FromArgb(226, 236, 248);
            Color mauVien = Color.FromArgb(182, 201, 223);

            Font fontMenu = new Font(
         "Times New Roman", 12F, FontStyle.Regular);

            Font fontNhom = new Font(
                "Times New Roman", 13F, FontStyle.Bold);

            // Cấu hình các nhóm chức năng
            foreach (NavBarGroup group in navMain.Groups)
            {
                group.Appearance.BackColor = mauNen;
                group.Appearance.BorderColor = mauVien;
                group.Appearance.ForeColor = mauXanh;
                group.Appearance.Font = fontNhom;

                group.Appearance.Options.UseBackColor = true;
                group.Appearance.Options.UseBorderColor = true;
                group.Appearance.Options.UseForeColor = true;
                group.Appearance.Options.UseFont = true;
            }

            // Cấu hình các chức năng con
            foreach (NavBarItem item in navMain.Items)
            {
                item.Appearance.Font = fontMenu;
                item.Appearance.ForeColor = mauXanh;

                item.Appearance.Options.UseFont = true;
                item.Appearance.Options.UseForeColor = true;
            }
        }

        private void CauHinhGalleryPhong()
        {
            // =====================================
            // 1. HIỂN THỊ TÊN TẦNG VÀ SỐ PHÒNG
            // =====================================
            gControl.Gallery.ShowGroupCaption = true;
            gControl.Gallery.ShowItemText = true;
            gControl.Gallery.ShowItemImage = true;

            // =====================================
            // 2. KÍCH THƯỚC HÌNH PHÒNG
            // =====================================
            gControl.Gallery.ImageSize = new Size(64, 56);
            gControl.Gallery.FixedImageSize = true;
            gControl.Gallery.UseMaxImageSize = false;

            // Giữ tỷ lệ hình ảnh, hạn chế méo hình
            gControl.Gallery.ItemImageLayout =
                DevExpress.Utils.Drawing.ImageLayoutMode.ZoomInside;

            // =====================================
            // 3. KHOẢNG CÁCH
            // =====================================
            gControl.Gallery.DistanceBetweenItems = 12;
            gControl.Gallery.DistanceItemImageToText = 5;

            // Tự điều chỉnh số cột theo chiều rộng Gallery
            gControl.Gallery.AutoFitColumns = true;

            // =====================================
            // 4. FONT VÀ MÀU SỐ PHÒNG
            // =====================================
       

            // =====================================
            // 5. FONT VÀ MÀU TÊN TẦNG
            // =====================================
            var chuTang =
                gControl.Gallery.Appearance.GroupCaption;

            chuTang.Font = new Font(
                "Times New Roman", 13F, FontStyle.Bold);

            chuTang.ForeColor = Color.FromArgb(23, 54, 93);
            chuTang.Options.UseFont = true;
            chuTang.Options.UseForeColor = true;
        }

        private void btnHeThong_Click(object sender, EventArgs e)
        {

        }

        private void btnBaoCao_Click(object sender, EventArgs e)
        {
            using (var frm = new frmBaoCaoDoanhThu())
            {
                frm.ShowDialog(this);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void popupMenu1_Popup(object sender, EventArgs e)
        {
            // Không giữ lại phòng đã chọn trước đó nếu click vùng trống.
            item = null;
            Point point = gControl.PointToClient(Control.MousePosition);
            RibbonHitInfo hitInfo = gControl.CalcHitInfo(point);
            if (hitInfo.InGalleryItem || hitInfo.HitTest == RibbonHitTest.GalleryImage)
                item = hitInfo.GalleryItem;
        }

        private void btnDatPhong_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (item == null || item.Value == null)
            {
                MessageBox.Show("Vui lòng nhấn chuột phải đúng vào một phòng.");
                return;
            }

            int idPhong;
            if (!Int32.TryParse(item.Value.ToString(), out idPhong))
            {
                MessageBox.Show("Không đọc được mã phòng.");
                return;
            }

            using (frmDatPhongDon frm = new frmDatPhongDon(idPhong))
            {
                frm.ShowDialog(this);
            }
            ShowRoom(); // Làm mới biểu tượng phòng sau khi lưu.
        }

        private bool ThuLayPhongDangChon(out int idPhong)
        {
            idPhong = 0;
            if (item == null || item.Value == null ||
                !Int32.TryParse(item.Value.ToString(), out idPhong) || idPhong <= 0)
            {
                MessageBox.Show("Hãy nhấp chuột phải đúng vào phòng cần thao tác.",
                    "Chưa chọn phòng", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
            return true;
        }

        private void btnChuyenPhong_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            // Kiểm tra đã nhấn chuột phải vào phòng chưa
            if (item == null || item.Value == null)
            {
                MessageBox.Show(
                    "Vui lòng chọn phòng cần chuyển.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // Lấy ID phòng từ Gallery
            int idPhongNguon;

            if (!int.TryParse(
                item.Value.ToString(),
                out idPhongNguon))
            {
                MessageBox.Show(
                    "Không lấy được mã phòng hiện tại.");
                return;
            }

            // Mở Form chuyển phòng
            using (frmChuyenPhong frm =
                new frmChuyenPhong(idPhongNguon))
            {
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    // Cập nhật lại biểu tượng phòng
                    ShowRoom();
                }
            }
        }

        private void btnSPDV_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
           
        }

        private void btnThanhToan_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
        
        }

        private void btnSPDV_ItemClick_1(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

        
                // Lấy phòng đã nhấp chuột phải
                if (item == null || item.Value == null)
                {
                    MessageBox.Show(
                        "Vui lòng chọn phòng cần cập nhật dịch vụ.");
                    return;
                }

                int idPhong;

                if (!int.TryParse(item.Value.ToString(), out idPhong))
                {
                    MessageBox.Show("Không xác định được mã phòng.");
                    return;
                }

                // Mở lại Form Đặt phòng đơn ở chế độ cập nhật
                using (frmDatPhongDon frm =
                    new frmDatPhongDon(idPhong, true))
                {
                    frm.ShowDialog(this);
                }

                // Làm mới danh sách phòng
                ShowRoom();
            
        }

        private void btnThanhToan_ItemClick_1(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            // Kiểm tra phòng đang được chọn
            if (item == null || item.Value == null)
            {
                MessageBox.Show(
                    "Vui lòng chọn phòng cần thanh toán.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            int idPhong;

            if (!int.TryParse(
                item.Value.ToString(), out idPhong))
            {
                MessageBox.Show(
                    "Không xác định được mã phòng.");
                return;
            }

            // Mở Form Đặt phòng đơn ở chế độ thanh toán
            using (frmDatPhongDon frm =
                new frmDatPhongDon(idPhong, false, true))
            {
                frm.ShowDialog(this);
            }

            // Cập nhật màu và trạng thái phòng
            ShowRoom();
        }
    }
}