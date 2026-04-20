using QLKS.Data.Entities.Nhom_TaiKhoan;

namespace QLKS.Helpes
{
    public static class SessionDangNhap
    {
        public static int TaiKhoanId { get; set; }
        public static int NhanVienId { get; set; }
        public static string TenDangNhap { get; set; } = string.Empty;
        public static string HoTenNhanVien { get; set; } = string.Empty;
        public static int VaiTroId { get; set; }
        public static string TenVaiTro { get; set; } = string.Empty;
        public static bool YeuCauDangNhapLai { get; set; }

        public static bool DaDangNhap => TaiKhoanId > 0;

        public static void GanThongTin(TaiKhoan taiKhoan)
        {
            if (taiKhoan == null)
            {
                return;
            }

            TaiKhoanId = taiKhoan.TaiKhoanId;
            NhanVienId = taiKhoan.NhanVienId;
            TenDangNhap = taiKhoan.TenDangNhap;
            HoTenNhanVien = taiKhoan.NhanVien?.HoTen ?? string.Empty;
            VaiTroId = taiKhoan.VaiTroId;
            TenVaiTro = taiKhoan.VaiTro?.TenVaiTro ?? string.Empty;
            YeuCauDangNhapLai = false;
        }

        public static void XoaThongTin(bool yeuCauDangNhapLai = false)
        {
            TaiKhoanId = 0;
            NhanVienId = 0;
            TenDangNhap = string.Empty;
            HoTenNhanVien = string.Empty;
            VaiTroId = 0;
            TenVaiTro = string.Empty;
            YeuCauDangNhapLai = yeuCauDangNhapLai;
        }
    }
}
