# Fruit Shop ASP.NET MVC

Ứng dụng quản lý sản phẩm và hãng sản xuất, xây dựng bằng ASP.NET MVC 5 và Entity Framework 6.

## Chức năng

- Xem danh sách sản phẩm và tìm theo đơn giá tối thiểu.
- Thêm sản phẩm, chọn hãng sản xuất và tải ảnh lên.
- Xem chi tiết, sửa và xác nhận xóa sản phẩm.
- Thống kê số sản phẩm theo từng hãng sản xuất.
- Quản lý danh sách hãng sản xuất.

## Công nghệ

- .NET Framework 4.8
- ASP.NET MVC 5.2.9
- Entity Framework 6.5.2
- SQL Server LocalDB

## Chạy ứng dụng

1. Cài Visual Studio với workload ASP.NET và .NET Framework 4.8 Developer Pack.
2. Mở `yt_ontapTX2/yt_ontapTX2.slnx` (hoặc trực tiếp `yt_ontapTX2/yt_ontapTX2/yt_ontapTX2.csproj`).
3. Khôi phục NuGet packages.
4. Tạo database `CuaHangTraiCay` trên `(localdb)\MSSQLLocalDB` với các bảng theo schema bên dưới.
5. Chạy ứng dụng bằng IIS Express.

Connection string nằm trong `yt_ontapTX2/yt_ontapTX2/Web.config`. Có thể chỉnh `data source` và `initial catalog` để dùng SQL Server hoặc database khác.

## Schema cơ sở dữ liệu

Ứng dụng cần bảng hãng sản xuất và bảng sản phẩm với các cột sau:

```sql
CREATE TABLE HangSanXuat (
    MaHang INT PRIMARY KEY,
    TenHang NVARCHAR(100)
);

CREATE TABLE SanPham (
    MaSP INT PRIMARY KEY,
    TenSP NVARCHAR(100) NOT NULL,
    SoLuong INT,
    DonGia DECIMAL(10, 2),
    HinhAnh NVARCHAR(50),
    MaHang INT REFERENCES HangSanXuat(MaHang)
);
```

Database mới tạo chưa có dữ liệu. Tạo hãng sản xuất trước, sau đó thêm sản phẩm trong ứng dụng. Ảnh sản phẩm được lưu trong `Content/images`; ứng dụng cần quyền ghi vào thư mục này.
