using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace THUEPHONG
{
    public partial class FrmInPhieu : Form
    {
        private ReportDocument _report;
        private readonly int _idDatPhong;

        public FrmInPhieu()
        {


            InitializeComponent();
            this.Load += FrmInPhieu_Load;
            this.FormClosed += FrmInPhieu_FormClosed;
        }
        public FrmInPhieu(int idDatPhong) : this()
        {
            _idDatPhong = idDatPhong;
        }
        private DataSet1 LayDuLieuThuc(int idDP)
        {
            if (idDP <= 0)
                throw new Exception("Mã đặt phòng không hợp lệ.");

            // Lấy thông tin chung của phiếu
            string sqlThongTin = @"
                SELECT
                    DP.IDDP,
                    KH.HOTEN,
                    KH.DIACHI,
                    KH.DIENTHOAI,
                    DP.NGAYDATPHONG,
                    DP.NGAYTRAPHONG,
                    DP.GHICHU,
                    DP.CREATED_DATE,
                    DP.SOTIEN
                FROM tb_DatPhong DP
                LEFT JOIN tb_KhachHang KH
                    ON KH.IDKH = DP.IDKH
                WHERE DP.IDDP = " + idDP;

            DataTable tbThongTin =
                MyFuntions.laydulieu(sqlThongTin);

            if (tbThongTin == null || tbThongTin.Rows.Count == 0)
            {
                throw new Exception(
                    "Không tìm thấy phiếu đặt phòng ID = " + idDP
                );
            }

            DataRow thongTin = tbThongTin.Rows[0];

            if (thongTin.IsNull("NGAYDATPHONG") ||
                thongTin.IsNull("NGAYTRAPHONG"))
            {
                throw new Exception(
                    "Phiếu đặt phòng chưa có đầy đủ ngày nhận/trả.");
            }

            // Lấy danh sách phòng đã đặt
            string sqlPhong = @"
                SELECT
                    CT.IDDPCT,
                    CT.IDPHONG,
                    P.TENPHONG,
                    CT.SONGAYO,
                    CT.DONGIA,
                    CT.THANHTIEN
                FROM tb_DatPhong_CT CT
                LEFT JOIN tb_Phong P
                    ON P.IDPHONG = CT.IDPHONG
                WHERE CT.IDDP = " + idDP + @"
                ORDER BY CT.IDDPCT";

            DataTable tbPhong =
                MyFuntions.laydulieu(sqlPhong);

            // Lấy danh sách sản phẩm và dịch vụ
            string sqlSanPham = @"
                SELECT
                    DS.IDDPCT,
                    DS.IDSP,
                    SP.TENSP,
                    DS.SOLUONG,
                    DS.DONGIA,
                    DS.THANHTIEN
                FROM tb_DatPhong_SanPham DS
                LEFT JOIN tb_SanPham SP
                    ON SP.IDSP = DS.IDSP
                WHERE DS.IDDP = " + idDP + @"
                ORDER BY DS.IDDPCT, DS.IDSP";

            DataTable tbSanPham =
                MyFuntions.laydulieu(sqlSanPham);

            if (tbPhong == null || tbSanPham == null)
            {
                throw new Exception(
                    "Không thể lấy chi tiết phòng hoặc dịch vụ.");
            }

            // Tạo DataSet đúng cấu trúc file .xsd
            DataSet1 ds = new DataSet1();

            DataTable dt = ds.Tables["ChiTietPhieu"];

            if (dt == null)
            {
                throw new Exception(
                    "Không tìm thấy bảng ChiTietPhieu trong DataSet.");
            }

            string tenKH = thongTin.IsNull("HOTEN")
                ? ""
                : Convert.ToString(thongTin["HOTEN"]);

            string ghiChi = thongTin.IsNull("GHICHU")
                ? ""
                : Convert.ToString(thongTin["GHICHU"]);

            DateTime ngayDat = Convert.ToDateTime(
                thongTin["NGAYDATPHONG"]);

            DateTime ngayTra = Convert.ToDateTime(
                thongTin["NGAYTRAPHONG"]);

            DateTime ngayLap = thongTin.IsNull("CREATED_DATE")
                ? DateTime.Now
                : Convert.ToDateTime(thongTin["CREATED_DATE"]);

            int thuTu = 0;
            int sttDichVu = 0;

            // Hàm thêm một dòng vào DataSet báo cáo
            void ThemDong(
                string noiDung,
                int soLuong,
                decimal donGia,
                decimal thanhTien,
                int nhom)
            {
                DataRow row = dt.NewRow();

                // Thông tin chung
                row["SoPhieu"] = idDP.ToString();
                row["TenKhachHang"] = tenKH;
                row["NgayDat"] = ngayDat;
                row["NgayTra"] = ngayTra;

                // Chưa xác nhận tên cột tương ứng
                // trong bảng tb_KhachHang

                row["DiaChi"] = thongTin.IsNull("DIACHI")
                    ? ""
                    : Convert.ToString(thongTin["DIACHI"]);

                row["DienThoai"] = thongTin.IsNull("DIENTHOAI")
                    ? ""
                    : Convert.ToString(thongTin["DIENTHOAI"]);


                row["GhiChi"] = ghiChi;
                row["NgayLap"] = ngayLap;
                row["NguoiLap"] = "";

                // Thông tin chi tiết
                row["STT"] = nhom == 1
                    ? "(*)"
                    : (++sttDichVu).ToString();

                row["NoiDung"] = noiDung;
                row["SoLuong"] = soLuong;
                row["DonGia"] = donGia;
                row["ThanhTien"] = thanhTien;

                row["LoaiDong"] = nhom == 1
                    ? "PHONG"
                    : "DICHVU";

                row["NhomThuTu"] = nhom;
                row["ThuTu"] = ++thuTu;

                dt.Rows.Add(row);
            }

            // ===================================================
            // 2. NHÓM 1: TIỀN PHÒNG
            // ===================================================

            // ==========================================
            // HIỂN THỊ PHÒNG VÀ SP-DV THEO TỪNG PHÒNG
            // ==========================================

            foreach (DataRow phong in tbPhong.Rows)
            {
                // Lấy mã chi tiết đặt phòng
                int idDPCT = Convert.ToInt32(phong["IDDPCT"]);

                // Lấy tên phòng
                string tenPhong = phong.IsNull("TENPHONG")
                    ? ""
                    : Convert.ToString(phong["TENPHONG"]).Trim();

                if (string.IsNullOrWhiteSpace(tenPhong))
                {
                    tenPhong = "Phòng #" +
                        Convert.ToString(phong["IDPHONG"]);
                }
                else if (!tenPhong.StartsWith(
                    "Phòng", StringComparison.OrdinalIgnoreCase))
                {
                    tenPhong = "Phòng " + tenPhong;
                }

                int soNgay = Convert.ToInt32(phong["SONGAYO"]);
                decimal donGia = Convert.ToDecimal(phong["DONGIA"]);

                decimal thanhTien = phong.IsNull("THANHTIEN")
                    ? soNgay * donGia
                    : Convert.ToDecimal(phong["THANHTIEN"]);

                // 1. Thêm dòng phòng vào báo cáo
                ThemDong(
                    tenPhong,
                    soNgay,
                    donGia,
                    thanhTien,
                    1
                );

                // 2. Lấy SP-DV thuộc ĐÚNG phòng này
                var dichVuCuaPhong = tbSanPham.AsEnumerable()
                    .Where(sp =>
                        !sp.IsNull("IDDPCT") &&
                        Convert.ToInt32(sp["IDDPCT"]) == idDPCT)
                    .ToList();

                // 3. Thêm dịch vụ ngay bên dưới phòng
                foreach (DataRow sp in dichVuCuaPhong)
                {
                    string tenSP = sp.IsNull("TENSP")
                        ? ""
                        : Convert.ToString(sp["TENSP"]).Trim();

                    if (string.IsNullOrWhiteSpace(tenSP))
                    {
                        tenSP = "Sản phẩm #" +
                            Convert.ToString(sp["IDSP"]);
                    }

                    int soLuong = Convert.ToInt32(sp["SOLUONG"]);
                    decimal giaSP = Convert.ToDecimal(sp["DONGIA"]);

                    decimal tienSP = sp.IsNull("THANHTIEN")
                        ? soLuong * giaSP
                        : Convert.ToDecimal(sp["THANHTIEN"]);

                    ThemDong(
                        tenSP,
                        soLuong,
                        giaSP,
                        tienSP,
                        2
                    );
                }
            }

            // Không được âm thầm bỏ qua dịch vụ
            // nếu mã IDDPCT không khớp với phòng nào.
            bool coDichVuKhongKhop = tbSanPham.AsEnumerable()
                .Any(sp =>
                    sp.IsNull("IDDPCT") ||
                    !tbPhong.AsEnumerable().Any(phong =>
                        Convert.ToInt32(phong["IDDPCT"]) ==
                        Convert.ToInt32(sp["IDDPCT"])));

            if (coDichVuKhongKhop)
            {
                throw new Exception(
                    "Có dịch vụ không liên kết với phòng " +
                    "trong phiếu. Hãy kiểm tra IDDPCT " +
                    "trong bảng tb_DatPhong_SanPham.");
            }


            // ===================================================
            // 3. NHÓM 2: SẢN PHẨM VÀ DỊCH VỤ
            // ===================================================

            foreach (DataRow sp in tbSanPham.Rows)
            {
                string tenSP = sp.IsNull("TENSP")
                    ? ""
                    : Convert.ToString(sp["TENSP"]).Trim();

                if (string.IsNullOrWhiteSpace(tenSP))
                {
                    tenSP = "Sản phẩm #" +
                        Convert.ToString(sp["IDSP"]);
                }

                int soLuong = Convert.ToInt32(
                    sp["SOLUONG"]);

                decimal donGia = Convert.ToDecimal(
                    sp["DONGIA"]);

                decimal thanhTien = sp.IsNull("THANHTIEN")
                    ? soLuong * donGia
                    : Convert.ToDecimal(sp["THANHTIEN"]);

                ThemDong(
                    tenSP,
                    soLuong,
                    donGia,
                    thanhTien,
                    2
                );
            }

            if (dt.Rows.Count == 0)
            {
                throw new Exception(
                    "Phiếu đặt phòng không có phòng hoặc dịch vụ.");
            }

            // Kiểm tra số dòng trước khi in
            System.Diagnostics.Debug.WriteLine(
                "IDDP: " + idDP);

            System.Diagnostics.Debug.WriteLine(
                "Số phòng: " + tbPhong.Rows.Count);

            System.Diagnostics.Debug.WriteLine(
                "Số dòng dịch vụ: " + tbSanPham.Rows.Count);

            foreach (DataRow row in dt.Rows)
            {
                System.Diagnostics.Debug.WriteLine(
                    row["NoiDung"] + " - " +
                    row["ThanhTien"]);
            }

            return ds;
        }

        // ===================================================
        // 4. NẠP DỮ LIỆU VÀO CRYSTAL REPORTS
        // ===================================================

        private void FrmInPhieu_Load(
            object sender, EventArgs e)
        {
            try
            {
                // Dữ liệu thật, không dùng dữ liệu mẫu
                DataSet1 ds =
                    LayDuLieuThuc(_idDatPhong);

                string path = Path.Combine(
                    Application.StartupPath,
                    "rptPhieuDatPhong.rpt"
                );

                if (!File.Exists(path))
                {
                    throw new FileNotFoundException(
                        "Không tìm thấy báo cáo: " + path);
                }

                _report = new ReportDocument();
                _report.Load(path);

                _report.SetDataSource(ds);

                crystalReportViewer1.ReportSource = _report;
                crystalReportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể in phiếu đặt phòng.\n\n" +
                    ex.Message,
                    "Lỗi báo cáo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ===================================================
        // 5. GIẢI PHÓNG REPORT KHI ĐÓNG FORM
        // ===================================================

        private void FrmInPhieu_FormClosed(
            object sender, FormClosedEventArgs e)
        {
            crystalReportViewer1.ReportSource = null;

            if (_report != null)
            {
                _report.Close();
                _report.Dispose();
                _report = null;
            }
        }
     
    }

}

