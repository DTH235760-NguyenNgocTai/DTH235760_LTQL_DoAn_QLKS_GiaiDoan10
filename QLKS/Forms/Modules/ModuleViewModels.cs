using QLKS.Enums;

namespace QLKS.Forms.Modules
{
    public sealed record LoaiPhongRow(int LoaiPhongId, string TenLoaiPhong, decimal GiaCoBan, int SoNguoiToiDa, double DienTich);
    public sealed record TangRow(int TangId, int SoTang);
    public sealed record KhachHangRow(int KhachHangId, string HoTen, GioiTinh GioiTinh, string? SoDienThoai, string? Email, string? CCCDPassport, string? QuocTich, string LoaiKhach);
    public sealed record LoaiKhachRow(int LoaiKhachHangId, string TenLoaiKhachHang, decimal TyLeUuDai, string? MoTa);
    public sealed record DatPhongRow(int DatPhongId, string MaDatPhong, string KhachHang, DateTime NgayDat, decimal TienCoc, TrangThaiDatPhong TrangThai, string SoPhong);
    public sealed record ChoNhanPhongRow(int ChiTietDatPhongId, int DatPhongId, string MaDatPhong, string KhachHang, string SoPhong, DateTime ThoiGianNhanDuKien, DateTime ThoiGianTraDuKien, decimal DonGia);
    public sealed record ChoTraPhongRow(int ChiTietNhanPhongId, int NhanPhongId, string MaNhanPhong, string KhachHang, string SoPhong, DateTime ThoiGianNhanThucTe, DateTime ThoiGianTraDuKien);
    public sealed record DichVuRow(int DichVuId, string MaDichVu, string TenDichVu, decimal DonGia, string DonViTinh, bool ConSuDung, string? MoTa);
    public sealed record SuDungDichVuRow(int SuDungDichVuId, int ChiTietDatPhongId, string Phong, string KhachHang, string DichVu, int SoLuong, decimal DonGia, DateTime ThoiGianSuDung, bool DaLapHoaDon);
    public sealed record ChoLapHoaDonRow(int DatPhongId, string MaDatPhong, string KhachHang, int SoPhongDaTra, decimal TienCoc, DateTime NgayDat);
    public sealed record HoaDonRow(int HoaDonId, int DatPhongId, string MaHoaDon, string KhachHang, DateTime NgayLap, decimal TongThanhToan, decimal DaThanhToan, TrangThaiHoaDon TrangThai);
    public sealed record ThanhToanRow(int ThanhToanId, int HoaDonId, string MaHoaDon, string KhachHang, decimal SoTien, PhuongThucThanhToan PhuongThucThanhToan, DateTime ThoiGianThanhToan, string? MaGiaoDich);
    public sealed record ThanhToanHoaDonRow(int HoaDonId, string MaHoaDon, string KhachHang, DateTime NgayLap, decimal TongThanhToan, decimal DaThanhToan, decimal ConLai, TrangThaiHoaDon TrangThai);
    public sealed record ThanhToanLichSuRow(int ThanhToanId, decimal SoTien, PhuongThucThanhToan PhuongThucThanhToan, DateTime ThoiGianThanhToan, string? MaGiaoDich, string? GhiChu);
    public sealed record NhanVienRow(int NhanVienId, string MaNhanVien, string HoTen, string ChucVu, string SoDienThoai, string Email, decimal LuongCoBan, TrangThaiLamViec TrangThaiLamViec);
    public sealed record ChucVuRow(int ChucVuId, string TenChucVu, string? MoTa);
    public sealed record TaiKhoanRow(int TaiKhoanId, int NhanVienId, int VaiTroId, string TenDangNhap, string NhanVien, string VaiTro, TrangThaiTaiKhoan TrangThai, DateTime? LanDangNhapCuoi, string? GhiChu);
    public sealed record VaiTroRow(int VaiTroId, string TenVaiTro, string? MoTa);
}
