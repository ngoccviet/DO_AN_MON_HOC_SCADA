# Đồ án môn học SCADA

Kho lưu trữ các dự án thực hành SCADA, gồm dự án Siemens TIA Portal, ứng dụng giám sát bằng C# Windows Forms, bản vẽ điện và video minh họa.

## Cấu trúc

| Thư mục hoặc tệp | Nội dung |
| --- | --- |
| [CODE_TIA](CODE_TIA/) | Dự án TIA Portal về bài kết thúc học phần SCADA. |
| [HeTHONGCHANNUOI_DONE](HeTHONGCHANNUOI_DONE/) | Dự án TIA Portal cho hệ thống chăn nuôi, với tệp `HeTHONGCHANNUOI11.ap17`. |
| [CODE_VSSTUDIO](CODE_VSSTUDIO/) | Ứng dụng C# Windows Forms, kết nối SQL Server để đăng nhập, ghi và tra cứu dữ liệu. |
| [MACH_DAU_NOI_DONG_LUC](MACH_DAU_NOI_DONG_LUC/) | Bản vẽ DWG và tài liệu PDF về mạch đấu nối động lực. |
| [Video.mp4](Video.mp4) | Video minh họa, được lưu bằng Git LFS. |

## Mở dự án TIA Portal

1. Cài Siemens TIA Portal V17 hoặc phiên bản tương thích.
2. Giữ nguyên cấu trúc thư mục khi tải dự án về.
3. Mở tệp `.ap17` trong `CODE_TIA/codetia` hoặc `HeTHONGCHANNUOI_DONE` bằng TIA Portal.

## Chạy ứng dụng Windows Forms

1. Cài Visual Studio với bộ công cụ phát triển desktop .NET và .NET Framework 4.7.2 Developer Pack.
2. Mở `CODE_VSSTUDIO/434343/434343.sln` và khôi phục các gói NuGet.
3. Cấu hình SQL Server và cơ sở dữ liệu `BAI_THI_SCADA`. Chuỗi kết nối hiện được đặt trong `Form1.cs`, `Form4.cs` và `Formlogin.cs`; điều chỉnh tên máy chủ cho môi trường của bạn.
4. Kiểm tra các bảng được mã nguồn sử dụng, gồm `TaiKhoan`, `Bang1_CamBien` và `HeThong_AHU`, rồi build và chạy ứng dụng.

## Tải video bằng Git LFS

Cài Git LFS trước khi clone để lấy video đầy đủ. Nếu đã clone và chỉ thấy tệp con trỏ, chạy các lệnh sau trong thư mục kho

```bash
git lfs install
git lfs pull
```
