using CrystalDecisions.CrystalReports.Engine;
using DataLayer;
using DevExpress.XtraEditors;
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
    public partial class frmBaoCaoDoanhThu : DevExpress.XtraEditors.XtraForm
    {
        private ReportDocument _baoCao;
        public frmBaoCaoDoanhThu()
        {
            
            InitializeComponent();
        }

        private DataTable LayDuLieuDoanhThu(
            DateTime tuNgay,
            DateTime denNgay)
        {
            // Chuẩn hóa khoảng thời gian
            tuNgay = tuNgay.Date;

            // Lấy tới trước 00:00 của ngày kế tiếp
            // để bao gồm toàn bộ ngày kết thúc
            DateTime denNgayExclusive = denNgay.Date.AddDays(1);

            // Tạo DataTable có cấu trúc đúng với XSD
            DataTable dt = new DataTable("DoanhThu");

            dt.Columns.Add("MaPhieu", typeof(int));
            dt.Columns.Add("KhachHang", typeof(string));
            dt.Columns.Add("NgayDat", typeof(DateTime));
            dt.Columns.Add("NgayTra", typeof(DateTime));
            dt.Columns.Add("SoTien", typeof(decimal));

            using (var db = Entities.CreateEntities())
            {
                // 1. Lấy các phiếu đã hoàn tất thanh toán
                var danhSachPhieu = db.tb_DatPhong
                    .Where(p =>
                        p.STATUS == true &&
                        p.DISABLED != true &&
                        p.NGAYTRAPHONG >= tuNgay &&
                        p.NGAYTRAPHONG < denNgayExclusive)
                    .OrderBy(p => p.NGAYTRAPHONG)
                    .ThenBy(p => p.IDDP)
                    .Select(p => new
                    {
                        p.IDDP,
                        p.IDKH,
                        p.NGAYDATPHONG,
                        p.NGAYTRAPHONG,
                        p.SOTIEN
                    })
                    .ToList();

                // 2. Lấy tên khách hàng
                var khachHang = db.tb_KhachHang
                    .Select(k => new
                    {
                        k.IDKH,
                        k.HOTEN
                    })
                    .ToList()
                    .ToDictionary(
                        k => k.IDKH,
                        k => k.HOTEN);

                // 3. Đưa dữ liệu vào DataTable
                foreach (var phieu in danhSachPhieu)
                {
                    if (!phieu.SOTIEN.HasValue ||
                        !phieu.NGAYTRAPHONG.HasValue)
                    {
                        throw new Exception(
                            "Phiếu #" + phieu.IDDP +
                            " thiếu số tiền hoặc ngày trả phòng.");
                    }

                    int idKhach = Convert.ToInt32(phieu.IDKH);

                    string tenKhach;

                    if (!khachHang.TryGetValue(
                        idKhach, out tenKhach))
                    {
                        tenKhach = "(Không xác định)";
                    }

                    object ngayDat = phieu.NGAYDATPHONG.HasValue
                        ? (object)phieu.NGAYDATPHONG.Value
                        : DBNull.Value;

                    dt.Rows.Add(
                        phieu.IDDP,
                        tenKhach,
                        ngayDat,
                        phieu.NGAYTRAPHONG.Value,
                        Convert.ToDecimal(phieu.SOTIEN.Value)
                    );
                }
            }

            return dt;
        }

        private void frmBaoCaoDoanhThu_Load(object sender, EventArgs e)
        {
            // Ngày mặc định theo yêu cầu
            dtTuNgay.Value = new DateTime(2026, 11, 1);
            dtDenNgay.Value = new DateTime(2026, 11, 12);

            // Chưa hiển thị báo cáo trước khi nhấn Xem
            crystalReportViewer1.ReportSource = null;
        }

        private void btnXemBaoCao_Click(object sender, EventArgs e)
        {
            DateTime tuNgay = dtTuNgay.Value.Date;
            DateTime denNgay = dtDenNgay.Value.Date;

            // 1. Kiểm tra khoảng thời gian
            if (tuNgay > denNgay)
            {
                MessageBox.Show(
                    "Từ ngày không được lớn hơn đến ngày.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            ReportDocument baoCaoMoi = null;

            try
            {
                // 2. Lấy dữ liệu từ SQL Server
                DataTable duLieu =
                    LayDuLieuDoanhThu(tuNgay, denNgay);

                // 3. Nếu không có dữ liệu
                if (duLieu.Rows.Count == 0)
                {
                    crystalReportViewer1.ReportSource = null;

                    if (_baoCao != null)
                    {
                        _baoCao.Close();
                        _baoCao.Dispose();
                        _baoCao = null;
                    }

                    MessageBox.Show(
                        "Không có phiếu đã thanh toán " +
                        "trong khoảng thời gian đã chọn.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                // 4. Xác định đường dẫn báo cáo
                string duongDan = Path.Combine(
                    Application.StartupPath,
                    "rptBaoCaoDoanhThu.rpt");

                if (!File.Exists(duongDan))
                {
                    throw new FileNotFoundException(
                        "Không tìm thấy file báo cáo:\n" +
                        duongDan);
                }

                // 5. Nạp Crystal Report
                baoCaoMoi = new ReportDocument();
                baoCaoMoi.Load(duongDan);

                // 6. Gán dữ liệu thực tế cho báo cáo
                baoCaoMoi.SetDataSource(duLieu);

                // 7. Truyền khoảng ngày vào Report
                baoCaoMoi.SetParameterValue("TuNgay", tuNgay);
                baoCaoMoi.SetParameterValue("DenNgay", denNgay);

                // 8. Giải phóng báo cáo đang xem trước đó
                crystalReportViewer1.ReportSource = null;

                if (_baoCao != null)
                {
                    _baoCao.Close();
                    _baoCao.Dispose();
                }

                // 9. Hiển thị báo cáo mới
                _baoCao = baoCaoMoi;
                baoCaoMoi = null;

                crystalReportViewer1.ReportSource = _baoCao;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tạo báo cáo doanh thu:\n" +
                    ex.Message,
                    "Lỗi báo cáo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                if (baoCaoMoi != null)
                {
                    baoCaoMoi.Close();
                    baoCaoMoi.Dispose();
                }
            }
        }

        private void frmBaoCaoDoanhThu_FormClosed(object sender, FormClosedEventArgs e)
        {
            crystalReportViewer1.ReportSource = null;

            if (_baoCao != null)
            {
                _baoCao.Close();
                _baoCao.Dispose();
                _baoCao = null;
            }
        }
    }
}