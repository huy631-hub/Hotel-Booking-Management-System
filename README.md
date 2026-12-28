# Quản lý đặt phòng khách sạn Bảo Sơn
## Video bảo vệ khóa luận tốt nghiệp

**Trần Quang Huy – Đại học Kinh tế Quốc dân**

**Kết quả bảo vệ: 9.3/10**

[▶ Xem video thuyết trình và bảo vệ khóa luận](https://youtu.be/tndNOYKluFI)
**Hotel Booking Management System** · C# · WinForms · SQL Server · Crystal Reports

Tôi xây dựng ứng dụng này cho khóa luận tốt nghiệp ngành Hệ thống thông tin quản lý tại Đại học Kinh tế Quốc dân. Sau khi khảo sát quy trình lễ tân tại Khách sạn Quốc tế Bảo Sơn, tôi chọn sơ đồ phòng làm màn hình chính để nhân viên có thể tìm phòng trống và xử lý yêu cầu của khách ngay tại quầy.

![Sơ đồ phòng theo tầng tại quầy lễ tân](so-do-phong.png)

*Trong ảnh, 86 phòng đang trống và 14 phòng có khách. Mỗi hàng tương ứng với một tầng. Mái nhà màu xanh biểu thị phòng trống, mái đỏ biểu thị phòng đang có khách.*

[Thao tác tại quầy](#frontdesk) · [Khách đoàn](#group) · [Cơ sở dữ liệu](#data) · [Kiểm thử](#tests) · [Cài đặt](#setup)

<a id="frontdesk"></a>

## Từ sơ đồ phòng đến phiếu thanh toán

Nhấp chuột phải vào một phòng để đặt phòng, chuyển phòng, cập nhật dịch vụ hoặc thanh toán. Khi khách cần đổi phòng, lễ tân chọn phòng đích trong hộp thoại chuyển phòng.

<table>
<tr><th>Thao tác trên sơ đồ</th><th>Chuyển khách từ phòng 210</th></tr>
<tr>
<td width="43%" align="center"><img src="thao-tac-phong.png" alt="Menu chuột phải với bốn thao tác tại quầy" width="100%"></td>
<td width="57%" align="center"><img src="chuyen-phong.png" alt="Chọn phòng chuyển đến cho khách ở phòng 210" width="100%"></td>
</tr>
</table>

### Đặt phòng cho khách lẻ

Trong ví dụ dưới đây, khách ở **phòng 208** từ ngày 21 đến 22/11/2026. Giá một đêm là **4.000.000 đồng**. Khi chưa có dịch vụ phát sinh, tổng thanh toán bằng tiền phòng. Lễ tân có thể chọn thêm sản phẩm ở cột bên phải và kiểm tra từng khoản trước khi in phiếu.

![Phiếu đặt phòng 208, thời gian lưu trú, danh mục dịch vụ và tổng thanh toán](dat-phong-khach-le.png)

<details>
<summary><strong>Xem thêm giao diện quản lý loại phòng, dịch vụ và thiết bị</strong></summary>

**Loại phòng** · Khai báo đơn giá, sức chứa và số giường theo hạng phòng.

![Danh mục loại phòng](loai-phong.png)

**Sản phẩm và dịch vụ** · Quản lý đơn giá các mặt hàng xuất hiện trên phiếu đặt phòng.

![Danh mục sản phẩm và dịch vụ](dich-vu.png)

**Thiết bị** · Theo dõi số lượng thiết bị trong từng phòng.

![Danh sách thiết bị theo phòng](thiet-bi.png)

</details>

<a id="group"></a>

## Một đoàn khách, hai phòng, một hóa đơn

Lễ tân chọn người đại diện, nhập thời gian lưu trú rồi kéo các phòng trống vào cùng một phiếu. Mỗi dịch vụ lưu cả mã phiếu (`IDDP`) và mã phòng (`IDPHONG`). Nhờ đó, khi hai phòng cùng dùng dịch vụ, lễ tân vẫn đối chiếu được chi phí của từng phòng trước khi thu tiền cả đoàn.

Ví dụ từ hai ca kiểm thử `TC017` và `TC018`:

| Phòng | Hai đêm lưu trú | Dịch vụ | Thành tiền |
| :--- | ---: | ---: | ---: |
| 201 | 2 × 500.000 đ | 2 × 15.000 đ | 1.030.000 đ |
| 202 | 2 × 700.000 đ | 1 × 20.000 đ | 1.420.000 đ |
| **Cả đoàn** | **2.400.000 đ** | **50.000 đ** | **2.450.000 đ** |

Sau khi lễ tân xác nhận thanh toán, hệ thống ghi nhận **2.450.000 đồng** trên phiếu và chuyển cả hai phòng về trạng thái trống. Báo cáo doanh thu chỉ tính các phiếu đã thanh toán, theo ngày trả phòng.

<a id="data"></a>

## Thiết kế phần mềm

Tôi chia ứng dụng thành ba lớp. Giao diện **WinForms và DevExpress** nhận thao tác của lễ tân. Lớp nghiệp vụ kiểm tra ngày nhận, ngày trả, điều kiện đặt phòng và tính chi phí. Lớp dữ liệu dùng **Entity Framework** để đọc và ghi dữ liệu trên **SQL Server**.

Sơ đồ bên dưới gồm **13 bảng**. Ba bảng giao dịch ở trung tâm nghiệp vụ là `DATPHONG` (phiếu chung), `DATPHONG_CT` (các phòng thuộc phiếu) và `DATPHONG_SP` (dịch vụ theo phòng).

[![Mô hình quan hệ của 13 bảng trong cơ sở dữ liệu](co-so-du-lieu.png)](co-so-du-lieu.png)

<a id="tests"></a>

## Kiểm thử

**22/22 ca đạt** trong đợt kiểm thử ghi nhận ở khóa luận. Dưới đây là bốn tình huống có thể dùng để kiểm tra lại ứng dụng.

| Mã | Thao tác | Kết quả mong đợi |
| --- | --- | --- |
| `TC005` | Chọn ngày trả trước ngày nhận. | Ứng dụng yêu cầu sửa thời gian và không lưu phiếu. |
| `TC012` | Hai lễ tân trên hai máy cùng lưu yêu cầu đặt phòng 105. | Chỉ một yêu cầu thành công. Hệ thống từ chối yêu cầu còn lại. |
| `TC016` | In phiếu đặt phòng cho đoàn có ít nhất hai phòng. | Phiếu ghi đúng người đại diện, các phòng, dịch vụ và tổng tiền. |
| `TC022` | Xem doanh thu từ 01/11 đến 30/11. | Báo cáo tính cả phiếu trả lúc 23:59 ngày 30/11 và loại phiếu trả ngày 01/12. |

<a id="setup"></a>

## Cài đặt trên Windows

| Thành phần | Phiên bản hoặc yêu cầu |
| --- | --- |
| Visual Studio 2022 | Workload **.NET desktop development**, .NET Framework 4.7.2 Targeting Pack |
| SQL Server | SQL Server 2022 Express và SQL Server Management Studio (SSMS) |
| Giao diện | DevExpress WinForms 22.2 |
| Truy cập dữ liệu | Entity Framework, khôi phục qua NuGet |
| Báo cáo | SAP Crystal Reports for Visual Studio và Runtime tương thích với kiến trúc x86 hoặc x64 của ứng dụng |

### Khởi động dự án

1. Tải mã nguồn về máy.

   ```bash
   git clone https://github.com/huytranneu633/Hotel-Booking-Management-System.git
   cd Hotel-Booking-Management-System
   ```

2. **Chuẩn bị cơ sở dữ liệu.** Nếu bộ mã nguồn có tệp `.bacpac` trong thư mục `CSDL`, mở SSMS, kết nối máy chủ cục bộ và chọn **Databases → Import Data-tier Application**. Nếu thiếu tệp, cần chuẩn bị cơ sở dữ liệu mẫu đúng lược đồ trước khi chạy.
3. **Cấu hình kết nối.** Mở `App.config` của cả `THUEPHONG` và `DataLayer`. Cập nhật tên máy chủ và tên cơ sở dữ liệu để cả hai dự án trỏ đến cùng một nơi. Giữ nguyên phần metadata của Entity Framework nếu có.
4. **Khôi phục thư viện.** Mở `QUANLYTHUEPHONG.sln`, chọn **Restore NuGet Packages** và kiểm tra các tham chiếu DevExpress, CrystalDecisions.
5. **Chạy ứng dụng.** Chọn `THUEPHONG` → **Set as Startup Project**. Chạy **Clean Solution**, **Build Solution**, sau đó nhấn **F5**.

<details>
<summary><strong>Kiểm tra nhanh khi ứng dụng chưa chạy được</strong></summary>

| Hiện tượng | Kiểm tra |
| --- | --- |
| Không kết nối được SQL Server | Kiểm tra dịch vụ SQL Server, tên instance và tên cơ sở dữ liệu trong cả hai tệp cấu hình. |
| Thiếu thư viện khi biên dịch | Kiểm tra phiên bản DevExpress, các gói NuGet và bộ thư viện Crystal Reports. |
| Chạy được ứng dụng nhưng không mở được báo cáo | Kiểm tra tệp `.rpt`, phiên bản Runtime và kiến trúc x86/x64 của tiến trình. |

</details>

---

**[Trần Quang Huy](https://github.com/huytranneu633)** · Đại học Kinh tế Quốc dân · 2026

*Ảnh chụp ứng dụng và sơ đồ dữ liệu trích từ Chương 3 khóa luận tốt nghiệp, hình 3.12, 3.17, 3.24, 3.26, 3.28 và 3.32–3.34.*
