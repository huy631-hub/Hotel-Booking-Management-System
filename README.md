<div align="center">

# Hotel Booking Management System

**Quản lý đặt phòng tại Khách sạn Quốc tế Bảo Sơn**

!\[C Sharp](https://img.shields.io/badge/C%23-512BD4?style=flat-square)
!\[Windows Forms](https://img.shields.io/badge/Windows\_Forms-005A9E?style=flat-square)
!\[.NET Framework](https://img.shields.io/badge/.NET\_Framework-4.7.2-563D9C?style=flat-square)
!\[SQL Server](https://img.shields.io/badge/SQL\_Server-2022-A4262C?style=flat-square)

[Demo nghiệp vụ](#demo) · [Kiến trúc](#architecture) · [Kiểm thử](#tests) · [Cài đặt](#setup) · [Hướng phát triển](#forecast)

</div>

**Hai lễ tân cùng thấy phòng 105 còn trống và cùng nhấn Lưu. Ai đặt được phòng?**

Trong ca kiểm thử `TC012`, hệ thống chỉ chấp nhận một yêu cầu. Lễ tân còn lại nhận thông báo từ chối và hệ thống không tạo phiếu trùng. Đây là một trong những tình huống tôi dùng để kiểm tra phần mềm quản lý đặt phòng cho khách lẻ và khách đoàn trong khóa luận tốt nghiệp tại Đại học Kinh tế Quốc dân.

|3 lớp ứng dụng|13 bảng dữ liệu|22/22 ca kiểm thử đạt|
|:-:|:-:|:-:|
|Giao diện, nghiệp vụ, dữ liệu|Từ danh mục phòng đến chi tiết dịch vụ|Theo báo cáo kiểm thử của khóa luận|

<a id="demo"></a>

## Một đoàn khách, hai phòng, một hóa đơn

Khi khách đoàn dùng chung một phiếu đặt, lễ tân cần biết **phòng nào sử dụng dịch vụ nào** và **cả đoàn phải trả bao nhiêu**. Hai ca kiểm thử `TC017` và `TC018` minh họa cách đối chiếu từng khoản.

|Phòng|Tiền phòng|Dịch vụ phát sinh|Thành tiền|
|-|-:|-:|-:|
|201|2 × 500.000 đ|2 × 15.000 đ|1.030.000 đ|
|202|2 × 700.000 đ|1 × 20.000 đ|1.420.000 đ|
|**Cả đoàn**|**2.400.000 đ**|**50.000 đ**|**2.450.000 đ**|

1. **Đặt phòng.** Lễ tân chọn người đại diện và thêm phòng 201, 202 vào cùng một phiếu.
2. **Ghi nhận dịch vụ.** Mỗi dòng dịch vụ lưu cả mã phiếu `IDDP` và mã phòng `IDPHONG`. Khi mở lại phiếu, lễ tân có thể đối chiếu riêng 30.000 đ của phòng 201 và 20.000 đ của phòng 202.
3. **Thanh toán.** Hệ thống ghi nhận tổng tiền 2.450.000 đ, đánh dấu phiếu đã thanh toán và trả cả hai phòng về trạng thái trống.
4. **Đối soát.** Báo cáo doanh thu tính phiếu theo ngày trả phòng và loại các phiếu chưa thanh toán.

> Số liệu minh họa lấy từ kịch bản kiểm thử. Để thử lại trên máy, dùng dữ liệu mẫu với hai phòng trống và mức giá tương ứng.

<a id="architecture"></a>

## Kiến trúc và dữ liệu

```mermaid
flowchart TD
    UI\["Giao diện · C# WinForms và DevExpress"] --> BL\["Nghiệp vụ · Đặt phòng, dịch vụ, thanh toán"]
    BL --> DAL\["Truy cập dữ liệu · Entity Framework"]
    DAL --> DB\[("SQL Server")]
    UI --> RP\["Phiếu và báo cáo · SAP Crystal Reports"]
```

Ba lớp ứng dụng tách thao tác trên biểu mẫu khỏi quy tắc nghiệp vụ và truy vấn dữ liệu. Ví dụ, khi lễ tân lập phiếu, giao diện thu nhận thông tin khách và phòng. Lớp nghiệp vụ kiểm tra thời gian lưu trú và điều kiện đặt phòng trước khi lớp dữ liệu lưu giao dịch.

<details>
<summary><strong>Xem 13 bảng và vai trò của từng nhóm</strong></summary>

|Nhóm|Bảng|Vai trò|
|-|-|-|
|Người dùng và khách hàng|`USER`, `KHACHHANG`, `CONGTY`|Quản lý tài khoản, khách hàng và doanh nghiệp|
|Danh mục dịch vụ|`DONVI`, `SANPHAM`|Lưu đơn vị tính và sản phẩm dịch vụ|
|Phòng và thiết bị|`TANG`, `LOAIPHONG`, `PHONG`, `THIETBI`, `PHONG\_THIETBI`|Phân loại phòng theo tầng, hạng phòng và thiết bị|
|Giao dịch|`DATPHONG`, `DATPHONG\_CT`, `DATPHONG\_SP`|Lưu phiếu, các phòng thuộc phiếu và dịch vụ phát sinh theo phòng|

</details>

<a id="tests"></a>

## Kiểm thử nghiệp vụ

Bảng dưới đây trích các tình huống từ bộ 22 ca kiểm thử trong khóa luận. Kết quả phản ánh lần kiểm thử được ghi nhận trong báo cáo, không phải kết quả chạy tự động trên mỗi commit.

|Mã|Tình huống|Điều kiện đạt|
|-|-|-|
|`TC005`|Ngày trả không sau ngày nhận|Chặn thao tác lưu và yêu cầu sửa thời gian.|
|`TC012`|Hai lễ tân cùng đặt phòng 105 trên hai máy|Chỉ một yêu cầu thành công, không phát sinh phiếu trùng.|
|`TC016`|In phiếu đặt cho đoàn có nhiều phòng|Phiếu thể hiện đúng người đại diện, danh sách phòng, dịch vụ và tổng tiền.|
|`TC017–018`|Hai phòng dùng dịch vụ khác nhau|Phân bổ đúng chi phí từng phòng và thanh toán đúng tổng tiền đoàn.|
|`TC022`|Lọc doanh thu từ 01/11 đến 30/11|Tính cả phiếu trả lúc 23:59 ngày 30/11, loại phiếu trả ngày 01/12.|

<a id="setup"></a>

## Chạy trên Windows

### Môi trường phát triển theo khóa luận

|Thành phần|Phiên bản hoặc yêu cầu|
|-|-|
|Visual Studio 2022|Workload **.NET desktop development**, .NET Framework 4.7.2 Targeting Pack|
|SQL Server|SQL Server 2022 Express và SQL Server Management Studio (SSMS)|
|Giao diện|DevExpress WinForms 22.2|
|Truy cập dữ liệu|Entity Framework, khôi phục qua NuGet|
|Báo cáo|SAP Crystal Reports for Visual Studio và Runtime tương thích với kiến trúc x86 hoặc x64 của ứng dụng|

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

|Hiện tượng|Kiểm tra|
|-|-|
|Không kết nối được SQL Server|Kiểm tra dịch vụ SQL Server, tên instance và tên cơ sở dữ liệu trong cả hai tệp cấu hình.|
|Thiếu thư viện khi biên dịch|Kiểm tra phiên bản DevExpress, các gói NuGet và bộ thư viện Crystal Reports.|
|Chạy được ứng dụng nhưng không mở được báo cáo|Kiểm tra tệp `.rpt`, phiên bản Runtime và kiến trúc x86/x64 của tiến trình.|

</details>

> Khi chia sẻ bản demo, chỉ dùng dữ liệu giả lập. Giữ thông tin đăng nhập, bản sao dữ liệu khách hàng và khóa bản quyền thư viện ngoài Git.

<a id="forecast"></a>

## Hướng phát triển · Dự báo nhu cầu phòng

**Câu hỏi tiếp theo của tôi là mỗi ngày trong tuần tới khách sạn cần chuẩn bị bao nhiêu phòng?** Đây là đề xuất phát triển sau khóa luận, chưa tích hợp vào ứng dụng.

Tôi dự định dùng Python và pandas để tính số phòng có khách theo từng ngày lưu trú. Một phiếu đoàn có thể gồm nhiều phòng, nên đếm số phiếu sẽ làm sai lệch nhu cầu thực tế. Tôi sẽ dùng số phòng của cùng thứ tuần trước làm mốc so sánh, thử mô hình với scikit-learn và đánh giá trên các tuần tiếp theo bằng sai số tuyệt đối trung bình (MAE), tính theo số phòng mỗi ngày.

\---

[**Trần Quang Huy**](https://github.com/huytranneu633) · Hệ thống thông tin quản lý · Đại học Kinh tế Quốc dân · Khóa luận tốt nghiệp 2026

