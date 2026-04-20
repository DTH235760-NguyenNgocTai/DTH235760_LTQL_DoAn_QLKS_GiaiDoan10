using Microsoft.EntityFrameworkCore;
using QLKS.Data.Entities.Nhom_DatNhanTraPhong;
using QLKS.Data.Entities.Nhom_DichVu;
using QLKS.Data.Entities.Nhom_HoaDon_ThanhToan;
using QLKS.Data.Entities.Nhom_KhachHang;
using QLKS.Data.Entities.Nhom_NhanVien;
using QLKS.Data.Entities.Nhom_Phong;
using QLKS.Data.Entities.Nhom_TaiKhoan;
using QLKS.Data.QLKSDbContext;
using QLKS.Enums;
using QLKS.Forms.Modules;
using QLKS.Helpes;
using QLKS.Services.Nhom_Dat_Nhan_TraPhong;
using QLKS.Services.Nhom_DichVu;
using QLKS.Services.Nhom_HoaDon_ThanhToan;
using QLKS.Services.Nhom_Khachhang;
using QLKS.Services.Nhom_NhanVien;
using QLKS.Services.Nhom_Phong;
using QLKS.Services.Nhom_TaiKhoan;

namespace QLKS.Forms
{
    public partial class frmMain
    {
        private Form TaoFormLoaiPhong()
        {
            return new frmCrudModule<LoaiPhongRow>(
                "LOẠI PHÒNG",
                "Danh mục loại phòng",
                "Quản lý giá cơ bản, sức chứa và diện tích cho từng loại phòng trong khách sạn.",
                "Loại phòng",
                ModuleUiFactory.GetAccentColor("loaiphong"),
                new[]
                {
                    new ModuleFeatureItem("Quy tắc", "Không xóa loại phòng đang được gắn vào phòng."),
                    new ModuleFeatureItem("Vận hành", "Cập nhật giá, sức chứa và diện tích để đồng bộ với đặt phòng.")
                },
                () => new LoaiPhongService().LayDanhSach()
                    .Select(x => new LoaiPhongRow(x.LoaiPhongId, x.TenLoaiPhong, x.GiaCoBan, x.SoNguoiToiDa, x.DienTich))
                    .ToList(),
                items => new ModuleStatItem[]
                {
                    new("Tổng loại", items.Count.ToString(), "Loại phòng đang sử dụng"),
                    new("Giá cao nhất", items.Count == 0 ? "0" : items.Max(x => x.GiaCoBan).ToString("N0"), "Giá cơ bản tối đa"),
                    new("Sức chứa max", items.Count == 0 ? "0" : items.Max(x => x.SoNguoiToiDa).ToString(), "Số người tối đa")
                },
                item => $"{item.TenLoaiPhong} {item.GiaCoBan} {item.SoNguoiToiDa} {item.DienTich}",
                addHandler: isAdmin ? owner => LuuLoaiPhong(owner, null) : null,
                editHandler: isAdmin ? (owner, item) => LuuLoaiPhong(owner, item) : null,
                deleteHandler: isAdmin ? (owner, item) => XoaLoaiPhong(owner, item) : null);
        }

        private Form TaoFormTang()
        {
            return new frmCrudModule<TangRow>(
                "TẦNG",
                "Danh mục tầng",
                "Sắp xếp phòng theo tầng và khu vực khai thác trong tòa nhà.",
                "Tầng",
                ModuleUiFactory.GetAccentColor("tang"),
                new[]
                {
                    new ModuleFeatureItem("Ràng buộc", "Không xóa tầng nếu vẫn còn phòng đang thuộc tầng đó."),
                    new ModuleFeatureItem("Điều hướng", "Tầng sẽ được sử dụng trong bộ lọc và hiển thị phòng.")
                },
                () => new TangService().LayDanhSach().Select(x => new TangRow(x.TangId, x.SoTang)).ToList(),
                items => new ModuleStatItem[]
                {
                    new("Tổng tầng", items.Count.ToString(), "Số tầng đang quản lý"),
                    new("Tầng cao nhất", items.Count == 0 ? "0" : items.Max(x => x.SoTang).ToString(), "Giá trị tầng lớn nhất")
                },
                item => $"Tầng {item.SoTang}",
                addHandler: isAdmin ? owner => LuuTang(owner, null) : null,
                editHandler: isAdmin ? (owner, item) => LuuTang(owner, item) : null,
                deleteHandler: isAdmin ? (owner, item) => XoaTang(owner, item) : null);
        }

        private Form TaoFormKhachHang()
        {
            return new frmCrudModule<KhachHangRow>(
                "KHA�CH HA�NG",
                "Hồ sơ khách hA�ng",
                "Quản lý thông tin liA�n lạc, CCCD/Passport và loại khách hA�ng để phục vụ đặt phòng và hóa đơn.",
                "Khách hA�ng",
                ModuleUiFactory.GetAccentColor("khachhang"),
                new[]
                {
                    new ModuleFeatureItem("Tiếp nhận", "Lễ tân có thể them nhanh khách hA�ng ngay khi đặt phòng."),
                    new ModuleFeatureItem("Tra cứu", "TA�m theo ten, so dien thoai, email hoac CCCD/Passport.")
                },
                () => new KhachHangService().LayDanhSach()
                    .Select(x => new KhachHangRow(
                        x.KhachHangId,
                        x.HoTen,
                        x.GioiTinh,
                        x.SoDienThoai,
                        x.Email,
                        x.CCCD_Passport,
                        x.QuocTich,
                        x.LoaiKhachHang.TenLoaiKhachHang))
                    .ToList(),
                items => new ModuleStatItem[]
                {
                    new("Tổng khach", items.Count.ToString(), "Hồ sơ khách hA�ng hiện cA�"),
                    new("Co dien thoai", items.Count(x => !string.IsNullOrWhiteSpace(x.SoDienThoai)).ToString(), "San sang liA�n hệ"),
                    new("Khách nước ngoA�i", items.Count(x => !string.IsNullOrWhiteSpace(x.QuocTich) && !x.QuocTich!.Contains("Viet", StringComparison.OrdinalIgnoreCase)).ToString(), "Thống kA� tạm")
                },
                item => $"{item.HoTen} {item.SoDienThoai} {item.Email} {item.CCCDPassport} {item.LoaiKhach} {item.QuocTich}",
                addHandler: owner => LuuKhachHang(owner, null),
                editHandler: (owner, item) => LuuKhachHang(owner, item),
                deleteHandler: isAdmin ? (owner, item) => XoaKhachHang(owner, item) : null);
        }

        private Form TaoFormLoaiKhach()
        {
            return new frmCrudModule<LoaiKhachRow>(
                "LOẠI KHA�CH",
                "Loại khách hA�ng",
                "PhA�n hạng khách hA�ng và tỷ lệ ưu đãi ap dung khi lap hóa đơn.",
                "Loại khách",
                ModuleUiFactory.GetAccentColor("loaikhach"),
                new[]
                {
                    new ModuleFeatureItem("Ưu đãi", "Tỷ lệ ưu đãi được tru tu dong khi tao hóa đơn."),
                    new ModuleFeatureItem("Bảo vệ", "Khong xoa neu loại khách đang được gan cho khách hA�ng.")
                },
                () => new LoaiKhachHangService().LayDanhSach()
                    .Select(x => new LoaiKhachRow(x.LoaiKhachHangId, x.TenLoaiKhachHang, x.TyLeUuDai, x.MoTa))
                    .ToList(),
                items => new ModuleStatItem[]
                {
                    new("Tổng loai", items.Count.ToString(), "Loại khách hiện cA�"),
                    new("Ưu đãi cao nhất", items.Count == 0 ? "0%" : $"{items.Max(x => x.TyLeUuDai):0.##}%", "Tỷ lệ ưu đãi tối đa")
                },
                item => $"{item.TenLoaiKhachHang} {item.TyLeUuDai} {item.MoTa}",
                addHandler: isAdmin ? owner => LuuLoaiKhach(owner, null) : null,
                editHandler: isAdmin ? (owner, item) => LuuLoaiKhach(owner, item) : null,
                deleteHandler: isAdmin ? (owner, item) => XoaLoaiKhach(owner, item) : null);
        }

        private Form TaoFormDatPhong()
        {
            return new frmCrudModule<DatPhongRow>(
                "DAT PHONG",
                "Nghiep vu đặt phòng",
                "Tạo đặt phòng, giu lich phong và ghi nhận tiền cọc theo nhu cau của khach.",
                "Đặt phòng",
                ModuleUiFactory.GetAccentColor("datphong"),
                new[]
                {
                    new ModuleFeatureItem("Đặt mới", "Cho phép chọn nhiều phòng trong cùng một phiếu đặt."),
                    new ModuleFeatureItem("Hủy đặt", "Khi hủy sẽ cập nhật lại trạng thái phòng nếu hợp lệ.")
                },
                LayDanhSachDatPhongRows,
                items => new ModuleStatItem[]
                {
                    new("Tổng phiếu", items.Count.ToString(), "Phiếu đặt phòng trong hệ thống"),
                    new("Đang đặt", items.Count(x => x.TrangThai == TrangThaiDatPhong.DangDat).ToString(), "Phiếu chưa hủy"),
                    new("Tiền cọc", items.Sum(x => x.TienCoc).ToString("N0"), "Tổng tiền cọc đã ghi nhận")
                },
                item => $"{item.MaDatPhong} {item.KhachHang} {item.SoPhong}",
                extraActions: new ModuleActionDefinition<DatPhongRow>[]
                {
                    new("Tạo phieu", (owner, _) => MoDialogDatPhong(owner)) { RequireSelection = false, FillColor = ModuleUiFactory.GetAccentColor("datphong") },
                    new("Hủy dat", (owner, item) => item != null && HuyDatPhong(owner, item)) { FillColor = Color.FromArgb(239, 68, 68) }
                });
        }

        private Form TaoFormNhanPhong()
        {
            return new frmCrudModule<ChoNhanPhongRow>(
                "NHAN PHONG",
                "Check-in",
                "Danh sách phòng đã đặt sẵn sàng nhận khách. Chọn từng dòng để thực hiện check-in.",
                "Cho nhận phòng",
                ModuleUiFactory.GetAccentColor("nhanphong"),
                new[]
                {
                    new ModuleFeatureItem("Nhận phòng", "Khi check-in thành công phòng sẽ chuyển sang trạng thái đang ở."),
                    new ModuleFeatureItem("Người lập", "Phiếu nhận phòng sẽ gán với nhân viên đang thao tác.")
                },
                LayDanhSachChoNhanPhongRows,
                items => new ModuleStatItem[]
                {
                    new("Cho nhận", items.Count.ToString(), "Phòng sẵn sàng check-in"),
                    new("Hôm nay", items.Count(x => x.ThoiGianNhanDuKien.Date == DateTime.Today).ToString(), "Lịch nhận trong ngày")
                },
                item => $"{item.MaDatPhong} {item.KhachHang} {item.SoPhong}",
                extraActions: new ModuleActionDefinition<ChoNhanPhongRow>[]
                {
                    new("Nhận phòng", (owner, item) => item != null && NhanPhong(owner, item)) { FillColor = ModuleUiFactory.GetAccentColor("nhanphong") }
                });
        }

        private Form TaoFormTraPhong()
        {
            return new frmCrudModule<ChoTraPhongRow>(
                "TRA PHONG",
                "Check-out",
                "Danh sách phòng đang ở có thể trả phòng và đưa về trạng thái đang dọn.",
                "Cho trả phòng",
                ModuleUiFactory.GetAccentColor("traphong"),
                new[]
                {
                    new ModuleFeatureItem("Trả phòng", "Khi trả phòng thành công phòng sẽ chuyển sang trạng thái đang dọn."),
                    new ModuleFeatureItem("Dọn phòng", "Sau khi dọn xong có thể xác nhận để mở phòng lại.")
                },
                LayDanhSachChoTraPhongRows,
                items => new ModuleStatItem[]
                {
                    new("Đang ở", items.Count.ToString(), "Phòng đang lưu trú"),
                    new("Quá hạn dự kiến", items.Count(x => x.ThoiGianTraDuKien < DateTime.Now).ToString(), "Cần ưu tiên xử lý")
                },
                item => $"{item.MaNhanPhong} {item.KhachHang} {item.SoPhong}",
                extraActions: new ModuleActionDefinition<ChoTraPhongRow>[]
                {
                    new("Trả phòng", (owner, item) => item != null && TraPhong(owner, item)) { FillColor = ModuleUiFactory.GetAccentColor("traphong") }
                });
        }

        private Form TaoFormDichVu()
        {
            return new frmCrudModule<DichVuRow>(
                "DICH VU",
                "Danh mục dịch vụ",
                "Quản lý danh mục dịch vụ bổ sung, đơn giá, đơn vị tính và trạng thái sử dụng.",
                "Dịch vụ",
                ModuleUiFactory.GetAccentColor("dichvu"),
                new[]
                {
                    new ModuleFeatureItem("Danh mục", "Chỉ admin được tạo, sửa hoặc xóa dịch vụ."),
                    new ModuleFeatureItem("Khai thác", "Lễ tân và thu ngân có thể theo dõi để ghi nhận sử dụng.")
                },
                () => new DichVuService().LayDanhSach()
                    .Select(x => new DichVuRow(x.DichVuId, x.MaDichVu, x.TenDichVu, x.DonGia, x.DonViTinh, x.ConSuDung, x.MoTa))
                    .ToList(),
                items => new ModuleStatItem[]
                {
                    new("Tổng DV", items.Count.ToString(), "Dịch vụ trong hệ thống"),
                    new("Đang mở", items.Count(x => x.ConSuDung).ToString(), "Có thể bán/ghi nhận"),
                    new("Giá cao nhất", items.Count == 0 ? "0" : items.Max(x => x.DonGia).ToString("N0"), "Đơn giá tối đa")
                },
                item => $"{item.MaDichVu} {item.TenDichVu} {item.DonViTinh} {item.MoTa}",
                addHandler: isAdmin ? owner => LuuDichVu(owner, null) : null,
                editHandler: isAdmin ? (owner, item) => LuuDichVu(owner, item) : null,
                deleteHandler: isAdmin ? (owner, item) => XoaDichVu(owner, item) : null);
        }

        private Form TaoFormSuDungDichVu()
        {
            return new frmCrudModule<SuDungDichVuRow>(
                "SỬ DỤNG DV",
                "Phát sinh dịch vụ",
                "Ghi nhận dịch vụ phát sinh trong thời gian khách đang lưu trú và chưa lập hóa đơn.",
                "Sử dụng dịch vụ",
                ModuleUiFactory.GetAccentColor("sudungdichvu"),
                new[]
                {
                    new ModuleFeatureItem("Ghi nhận", "Chỉ áp dụng cho phòng đang ở và dịch vụ còn sử dụng."),
                    new ModuleFeatureItem("Hóa đơn", "Mục đã lập hóa đơn sẽ không cho sửa hoặc xóa.")
                },
                () => new SuDungDichVuService().LayDanhSach()
                    .Select(x => new SuDungDichVuRow(
                        x.SuDungDichVuId,
                        x.ChiTietDatPhongId,
                        x.ChiTietDatPhong.Phong.SoPhong,
                        x.ChiTietDatPhong.DatPhong.KhachHang.HoTen,
                        x.DichVu.TenDichVu,
                        x.SoLuong,
                        x.DonGia,
                        x.ThoiGianSuDung,
                        x.DaLapHoaDon))
                    .ToList(),
                items => new ModuleStatItem[]
                {
                    new("Tổng phát sinh", items.Count.ToString(), "Lượt sử dụng dịch vụ"),
                    new("Chưa lập HD", items.Count(x => !x.DaLapHoaDon).ToString(), "Có thể chỉnh sửa"),
                    new("Doanh số tạm", items.Sum(x => x.SoLuong * x.DonGia).ToString("N0"), "Tổng giá trị phát sinh")
                },
                item => $"{item.Phong} {item.KhachHang} {item.DichVu}",
                editHandler: (owner, item) => LuuSuDungDichVu(owner, item),
                deleteHandler: (owner, item) => XoaSuDungDichVu(owner, item),
                extraActions: new ModuleActionDefinition<SuDungDichVuRow>[]
                {
                    new("Thêm DV", (owner, _) => LuuSuDungDichVu(owner, null)) { RequireSelection = false, FillColor = ModuleUiFactory.GetAccentColor("sudungdichvu") }
                });
        }

        private Form TaoFormHoaDon()
        {
            return new frmCrudModule<HoaDonRow>(
                "HÓA ĐƠN",
                "Tổng hợp hóa đơn",
                "Lập hóa đơn cho đặt phòng đã tra, theo dõi tổng thanh toán, tiền đã thu và trạng thái.",
                "Hóa đơn",
                ModuleUiFactory.GetAccentColor("hoadon"),
                new[]
                {
                    new ModuleFeatureItem("Lập hóa đơn", "Hệ thống tự tính tiền phòng, dịch vụ, ưu đãi và trừ tiền cọc."),
                    new ModuleFeatureItem("Hủy hóa đơn", "Chỉ hủy được hóa đơn chưa có giao dịch thanh toán.")
                },
                LayDanhSachHoaDonRows,
                items => new ModuleStatItem[]
                {
                    new("Tổng hóa đơn", items.Count.ToString(), "Hóa đơn đã tao"),
                    new("Chưa thu du", items.Count(x => x.TrangThai != TrangThaiHoaDon.ThanhToanThanhCong && x.TrangThai != TrangThaiHoaDon.DaHuy).ToString(), "Can tiếp tục thanh toán"),
                    new("Doanh thu", items.Where(x => x.TrangThai != TrangThaiHoaDon.DaHuy).Sum(x => x.TongThanhToan).ToString("N0"), "Tổng gia tri hóa đơn")
                },
                item => $"{item.MaHoaDon} {item.KhachHang}",
                deleteHandler: isAdmin ? (owner, item) => HuyHoaDon(owner, item) : null,
                extraActions: new ModuleActionDefinition<HoaDonRow>[]
                {
                    new("Lập HD", (owner, _) => LapHoaDon(owner)) { RequireSelection = false, FillColor = ModuleUiFactory.GetAccentColor("hoadon") }
                });
        }

        private Form TaoFormThanhToan()
        {
            return new frmThanhToanModule(isAdmin);
        }

        private Form TaoFormNhanVien()
        {
            return new frmCrudModule<NhanVienRow>(
                "NHÂN VIÊN",
                "Hồ sơ nhân sự",
                "Quản lý thông tin nhân viên, chức vụ, mức lương và trạng thái làm việc.",
                "Nhân viên",
                ModuleUiFactory.GetAccentColor("nhanvien"),
                new[]
                {
                    new ModuleFeatureItem("Tài khoản", "Nhân viên có thể được gán 1 tài khoản hệ thống."),
                    new ModuleFeatureItem("Ràng buộc", "Không xóa được nhân viên đã phát sinh nghiệp vụ.")
                },
                () => new NhanVienService().LayDanhSach()
                    .Select(x => new NhanVienRow(
                        x.NhanVienId,
                        x.MaNhanVien,
                        x.HoTen,
                        x.ChucVu.TenChucVu,
                        x.SoDienThoai,
                        x.Email,
                        x.LuongCoBan,
                        x.TrangThaiLamViec))
                    .ToList(),
                items => new ModuleStatItem[]
                {
                    new("Tổng NV", items.Count.ToString(), "Nhân sự trong hệ thống"),
                    new("Đang làm", items.Count(x => x.TrangThaiLamViec == TrangThaiLamViec.DangLam).ToString(), "Nhân viên đang hoạt động"),
                    new("Lương max", items.Count == 0 ? "0" : items.Max(x => x.LuongCoBan).ToString("N0"), "Lương cơ bản cao nhất")
                },
                item => $"{item.MaNhanVien} {item.HoTen} {item.ChucVu} {item.Email}",
                addHandler: isAdmin ? owner => LuuNhanVien(owner, null) : null,
                editHandler: isAdmin ? (owner, item) => LuuNhanVien(owner, item) : null,
                deleteHandler: isAdmin ? (owner, item) => XoaNhanVien(owner, item) : null);
        }

        private Form TaoFormChucVu()
        {
            return new frmCrudModule<ChucVuRow>(
                "CHỨC VỤ",
                "Danh mục chức vụ",
                "Quản lý chức vụ nhân sự để gán cho nhân viên trong hệ thống.",
                "Chức vụ",
                ModuleUiFactory.GetAccentColor("chucvu"),
                new[]
                {
                    new ModuleFeatureItem("Danh mục", "Admin có thể tạo và cập nhật chức vụ để phân bổ nhân sự."),
                    new ModuleFeatureItem("Bảo vệ", "Không xóa được chức vụ đang được nhân viên sử dụng.")
                },
                () => new ChucVuService().LayDanhSach().Select(x => new ChucVuRow(x.ChucVuId, x.TenChucVu, x.MoTa)).ToList(),
                items => new ModuleStatItem[]
                {
                    new("Tổng chức vụ", items.Count.ToString(), "Danh mục chức vụ"),
                    new("Co mã tả", items.Count(x => !string.IsNullOrWhiteSpace(x.MoTa)).ToString(), "Chức vụ đã dien mã tả")
                },
                item => $"{item.TenChucVu} {item.MoTa}",
                addHandler: isAdmin ? owner => LuuChucVu(owner, null) : null,
                editHandler: isAdmin ? (owner, item) => LuuChucVu(owner, item) : null,
                deleteHandler: isAdmin ? (owner, item) => XoaChucVu(owner, item) : null);
        }

        private Form TaoFormTaiKhoan()
        {
            return new frmCrudModule<TaiKhoanRow>(
                "TÀI KHOẢN",
                isAdmin ? "Quản lý tài khoản" : "Tài khoản của tôi",
                "Theo dõi tên đăng nhập, vai trò, trạng thái và xử lý mật khẩu tài khoản.",
                "Tài khoản",
                ModuleUiFactory.GetAccentColor("taikhoan"),
                new[]
                {
                    new ModuleFeatureItem("Phân quyền", "Admin quản lý toàn bộ tài khoản, nhân viên chỉ xem tài khoản của mình."),
                    new ModuleFeatureItem("Bảo mật", "Có thể đổi hoặc đặt lại mật khẩu từ màn hình này.")
                },
                LayDanhSachTaiKhoanRows,
                items => new ModuleStatItem[]
                {
                    new("Tổng TK", items.Count.ToString(), "Tài khoản đang hiển thị"),
                    new("Hoạt động", items.Count(x => x.TrangThai == TrangThaiTaiKhoan.HoatDong).ToString(), "Cho phép đăng nhập"),
                    new("Tạm khóa", items.Count(x => x.TrangThai == TrangThaiTaiKhoan.TamKhoa).ToString(), "Đang bị khóa")
                },
                item => $"{item.TenDangNhap} {item.NhanVien} {item.VaiTro}",
                addHandler: isAdmin ? owner => LuuTaiKhoan(owner, null) : null,
                editHandler: isAdmin ? (owner, item) => LuuTaiKhoan(owner, item) : null,
                deleteHandler: isAdmin ? (owner, item) => XoaTaiKhoan(owner, item) : null,
                extraActions: new ModuleActionDefinition<TaiKhoanRow>[]
                {
                    new(isAdmin ? "Đặt lại MK" : "Đổi MK", (owner, item) => item != null && DoiMatKhauTaiKhoan(owner, item))
                    {
                        FillColor = ModuleUiFactory.GetAccentColor("taikhoan")
                    }
                });
        }

        private Form TaoFormVaiTro()
        {
            return new frmCrudModule<VaiTroRow>(
                "VAI TRÒ",
                "Phân quyền hệ thống",
                "Quản lý danh mục vai trò để cấp quyền cho tài khoản trong hệ thống.",
                "Vai trò",
                ModuleUiFactory.GetAccentColor("vaitro"),
                new[]
                {
                    new ModuleFeatureItem("Danh mục", "Vai trò được sử dụng khi tạo tài khoản."),
                    new ModuleFeatureItem("Bảo vệ", "Khong xoa được vai trò đã gan với tài khoản.")
                },
                () => new VaiTroService().LayDanhSach().Select(x => new VaiTroRow(x.VaiTroId, x.TenVaiTro, x.MoTa)).ToList(),
                items => new ModuleStatItem[]
                {
                    new("Tổng vai trò", items.Count.ToString(), "Vai trò trong hệ thống"),
                    new("Có mô tả", items.Count(x => !string.IsNullOrWhiteSpace(x.MoTa)).ToString(), "Vai trò đã có mô tả")
                },
                item => $"{item.TenVaiTro} {item.MoTa}",
                addHandler: isAdmin ? owner => LuuVaiTro(owner, null) : null,
                editHandler: isAdmin ? (owner, item) => LuuVaiTro(owner, item) : null,
                deleteHandler: isAdmin ? (owner, item) => XoaVaiTro(owner, item) : null);
        }

        private List<DatPhongRow> LayDanhSachDatPhongRows()
        {
            return new DatPhongService().LayDanhSach()
                .Select(x => new DatPhongRow(
                    x.DatPhongId,
                    x.MaDatPhong,
                    x.KhachHang.HoTen,
                    x.NgayDat,
                    x.TienCoc,
                    x.TrangThai,
                    string.Join(", ", x.ChiTietDatPhongs.Select(ct => ct.Phong.SoPhong))))
                .ToList();
        }

        private List<ChoNhanPhongRow> LayDanhSachChoNhanPhongRows()
        {
            return new DatPhongService().LayDanhSach()
                .SelectMany(x => x.ChiTietDatPhongs
                    .Where(ct => ct.TrangThai == TrangThaiChiTietDatPhong.DaDat)
                    .Select(ct => new ChoNhanPhongRow(
                        ct.ChiTietDatPhongId,
                        x.DatPhongId,
                        x.MaDatPhong,
                        x.KhachHang.HoTen,
                        ct.Phong.SoPhong,
                        ct.ThoiGianNhanDuKien,
                        ct.ThoiGianTraDuKien,
                        ct.DonGia)))
                .OrderBy(x => x.ThoiGianNhanDuKien)
                .ToList();
        }

        private List<ChoTraPhongRow> LayDanhSachChoTraPhongRows()
        {
            using QLKSDbContext context = new QLKSDbContext();

            return context.ChiTietNhanPhongs
                .Include(x => x.NhanPhong)
                .Include(x => x.ChiTietDatPhong)
                    .ThenInclude(x => x.DatPhong)
                        .ThenInclude(x => x.KhachHang)
                .Include(x => x.ChiTietDatPhong)
                    .ThenInclude(x => x.Phong)
                .Include(x => x.ChiTietTraPhongs)
                .Where(x => !x.ChiTietTraPhongs.Any() && x.ChiTietDatPhong.TrangThai == TrangThaiChiTietDatPhong.DangO)
                .OrderBy(x => x.ThoiGianNhanThucTe)
                .Select(x => new ChoTraPhongRow(
                    x.ChiTietNhanPhongId,
                    x.NhanPhongId,
                    x.NhanPhong.MaNhanPhong,
                    x.ChiTietDatPhong.DatPhong.KhachHang.HoTen,
                    x.ChiTietDatPhong.Phong.SoPhong,
                    x.ThoiGianNhanThucTe,
                    x.ChiTietDatPhong.ThoiGianTraDuKien))
                .ToList();
        }

        private List<HoaDonRow> LayDanhSachHoaDonRows()
        {
            return new HoaDonService().LayDanhSach()
                .Select(x => new HoaDonRow(
                    x.HoaDonId,
                    x.DatPhongId,
                    x.MaHoaDon,
                    x.KhachHang.HoTen,
                    x.NgayLap,
                    x.TongThanhToan,
                    x.ThanhToans.Sum(tt => tt.SoTien),
                    x.TrangThai))
                .ToList();
        }

        private List<TaiKhoanRow> LayDanhSachTaiKhoanRows()
        {
            List<TaiKhoan> danhSach = new TaiKhoanService().LayDanhSach();
            if (!isAdmin && SessionDangNhap.TaiKhoanId > 0)
            {
                danhSach = danhSach.Where(x => x.TaiKhoanId == SessionDangNhap.TaiKhoanId).ToList();
            }

            return danhSach
                .Select(x => new TaiKhoanRow(
                    x.TaiKhoanId,
                    x.NhanVienId,
                    x.VaiTroId,
                    x.TenDangNhap,
                    x.NhanVien.HoTen,
                    x.VaiTro.TenVaiTro,
                    x.TrangThai,
                    x.LanDangNhapCuoi,
                    x.GhiChu))
                .ToList();
        }

        private bool LuuLoaiPhong(IWin32Window owner, LoaiPhongRow? row)
        {
            List<ModuleEditorField> fields = new List<ModuleEditorField>
            {
                new("TenLoaiPhong", "Tên loại phòng", ModuleEditorFieldType.Text) { Required = true, Value = row?.TenLoaiPhong },
                new("GiaCoBan", "Giá cơ bản", ModuleEditorFieldType.Decimal) { Required = true, Value = row?.GiaCoBan ?? 0, Maximum = 500_000_000, Increment = 100_000 },
                new("SoNguoiToiDa", "Số người tối đa", ModuleEditorFieldType.Integer) { Required = true, Value = row?.SoNguoiToiDa ?? 2, Minimum = 1, Maximum = 20 },
                new("DienTich", "Diện tích (m2)", ModuleEditorFieldType.Decimal) { Required = true, Value = row == null ? 25 : (decimal)row.DienTich, Minimum = 1, Maximum = 1_000, Increment = 1, DecimalPlaces = 1 }
            };

            if (!ShowEditor(owner, row == null ? "Thêm loại phòng" : "Sửa loại phòng", "Nhập đầy đủ thông tin loại phòng.", ModuleUiFactory.GetAccentColor("loaiphong"), fields, out IReadOnlyDictionary<string, object?> values))
            {
                return false;
            }

            LoaiPhong entity = new LoaiPhong
            {
                LoaiPhongId = row?.LoaiPhongId ?? 0,
                TenLoaiPhong = GetString(values, "TenLoaiPhong"),
                GiaCoBan = GetDecimal(values, "GiaCoBan"),
                SoNguoiToiDa = GetInt(values, "SoNguoiToiDa"),
                DienTich = (double)GetDecimal(values, "DienTich")
            };

            LoaiPhongService service = new LoaiPhongService();
            bool thanhCong = row == null ? service.ThemLoaiPhong(entity) : service.SuaLoaiPhong(entity);
            return ShowOperationResult(thanhCong, row == null ? "Đã thêm loại phòng." : "Đã cập nhật loại phòng.");
        }

        private bool XoaLoaiPhong(IWin32Window owner, LoaiPhongRow row)
        {
            return XacNhanVaThucThi($"Xóa loại phòng '{row.TenLoaiPhong}'?", () => new LoaiPhongService().XoaLoaiPhong(row.LoaiPhongId), "Đã xóa loại phòng.");
        }

        private bool LuuTang(IWin32Window owner, TangRow? row)
        {
            List<ModuleEditorField> fields = new List<ModuleEditorField>
            {
                new("SoTang", "Số tầng", ModuleEditorFieldType.Integer) { Required = true, Value = row?.SoTang ?? 1, Minimum = 1, Maximum = 200 }
            };

            if (!ShowEditor(owner, row == null ? "Thêm tầng" : "Sửa tầng", "Nhập thông tin tầng.", ModuleUiFactory.GetAccentColor("tang"), fields, out IReadOnlyDictionary<string, object?> values))
            {
                return false;
            }

            Tang entity = new Tang
            {
                TangId = row?.TangId ?? 0,
                SoTang = GetInt(values, "SoTang")
            };

            TangService service = new TangService();
            bool thanhCong = row == null ? service.ThemTang(entity) : service.SuaTang(entity);
            return ShowOperationResult(thanhCong, row == null ? "Đã thêm tầng." : "Đã cập nhật tầng.");
        }

        private bool XoaTang(IWin32Window owner, TangRow row)
        {
            return XacNhanVaThucThi($"Xóa tầng {row.SoTang}?", () => new TangService().XoaTang(row.TangId), "Đã xóa tầng.");
        }

        private bool LuuKhachHang(IWin32Window owner, KhachHangRow? row)
        {
            List<ModuleEditorField> fields = new List<ModuleEditorField>
            {
                new("HoTen", "Họ tên", ModuleEditorFieldType.Text) { Required = true, Value = row?.HoTen },
                new("NgaySinh", "Ngày sinh", ModuleEditorFieldType.OptionalDateTime) { Value = row == null ? null : LayNgaySinhKhachHang(row.KhachHangId) },
                new("GioiTinh", "Giới tính", ModuleEditorFieldType.Option) { Value = row?.GioiTinh ?? GioiTinh.Nam, Options = TaoEnumOptions<GioiTinh>() },
                new("CCCD", "CCCD", ModuleEditorFieldType.Text) { Value = row?.CCCDPassport },
                new("SoDienThoai", "Số điện thoại", ModuleEditorFieldType.Text) { Value = row?.SoDienThoai },
                new("Email", "Email", ModuleEditorFieldType.Text) { Value = row?.Email },
                new("DiaChi", "Địa chỉ", ModuleEditorFieldType.MultilineText) { Value = row == null ? string.Empty : LayDiaChiKhachHang(row.KhachHangId) },
                new("QuocTich", "Quốc tịch", ModuleEditorFieldType.Text) { Value = row?.QuocTich ?? "Viet Nam" },
                new("LoaiKhachHangId", "Loại khách", ModuleEditorFieldType.Option) { Required = true, Value = row == null ? TaoLoaiKhachHangOptions().FirstOrDefault()?.Value : LayLoaiKhachId(row.KhachHangId), Options = TaoLoaiKhachHangOptions() }
            };

            if (!ShowEditor(owner, row == null ? "Thêm khách hàng" : "Sửa khách hàng", "Cập nhật hồ sơ khách hàng.", ModuleUiFactory.GetAccentColor("khachhang"), fields, out IReadOnlyDictionary<string, object?> values))
            {
                return false;
            }

            KhachHang entity = new KhachHang
            {
                KhachHangId = row?.KhachHangId ?? 0,
                HoTen = GetString(values, "HoTen"),
                NgaySinh = GetNullableDate(values, "NgaySinh"),
                GioiTinh = GetOption<GioiTinh>(values, "GioiTinh"),
                CCCD_Passport = NullIfEmpty(GetString(values, "CCCD")),
                SoDienThoai = NullIfEmpty(GetString(values, "SoDienThoai")),
                Email = NullIfEmpty(GetString(values, "Email")),
                DiaChi = NullIfEmpty(GetString(values, "DiaChi")),
                QuocTich = NullIfEmpty(GetString(values, "QuocTich")),
                LoaiKhachHangId = GetInt(values, "LoaiKhachHangId")
            };

            KhachHangService service = new KhachHangService();
            bool thanhCong = row == null ? service.ThemKhachHang(entity) : service.SuaKhachHang(entity);
            return ShowOperationResult(thanhCong, row == null ? "Đã thêm khách hàng." : "Đã cập nhật khách hàng.");
        }

        private bool XoaKhachHang(IWin32Window owner, KhachHangRow row)
        {
            return XacNhanVaThucThi($"Xóa khách hàng '{row.HoTen}'?", () => new KhachHangService().XoaKhachHang(row.KhachHangId), "Đã xóa khách hàng.");
        }

        private bool LuuLoaiKhach(IWin32Window owner, LoaiKhachRow? row)
        {
            List<ModuleEditorField> fields = new List<ModuleEditorField>
            {
                new("TenLoaiKhachHang", "Tên loại khách", ModuleEditorFieldType.Text) { Required = true, Value = row?.TenLoaiKhachHang },
                new("TyLeUuDai", "Tỷ lệ ưu đãi (%)", ModuleEditorFieldType.Decimal) { Required = true, Value = row?.TyLeUuDai ?? 0, Minimum = 0, Maximum = 100, DecimalPlaces = 2, Increment = 1 },
                new("MoTa", "Mô tả", ModuleEditorFieldType.MultilineText) { Value = row?.MoTa }
            };

            if (!ShowEditor(owner, row == null ? "Thêm loại khách" : "Sửa loại khách", "Khai báo nhóm khách hàng và ưu đãi.", ModuleUiFactory.GetAccentColor("loaikhach"), fields, out IReadOnlyDictionary<string, object?> values))
            {
                return false;
            }

            LoaiKhachHang entity = new LoaiKhachHang
            {
                LoaiKhachHangId = row?.LoaiKhachHangId ?? 0,
                TenLoaiKhachHang = GetString(values, "TenLoaiKhachHang"),
                TyLeUuDai = GetDecimal(values, "TyLeUuDai"),
                MoTa = NullIfEmpty(GetString(values, "MoTa"))
            };

            LoaiKhachHangService service = new LoaiKhachHangService();
            bool thanhCong = row == null ? service.ThemLoaiKhachHang(entity) : service.SuaLoaiKhachHang(entity);
            return ShowOperationResult(thanhCong, row == null ? "Đã thêm loại khách." : "Đã cập nhật loại khách.");
        }

        private bool XoaLoaiKhach(IWin32Window owner, LoaiKhachRow row)
        {
            return XacNhanVaThucThi($"Xóa loại khách '{row.TenLoaiKhachHang}'?", () => new LoaiKhachHangService().XoaLoaiKhachHang(row.LoaiKhachHangId), "Đã xóa loại khách.");
        }

        private bool MoDialogDatPhong(IWin32Window owner)
        {
            using frmDatPhongEditor dialog = new frmDatPhongEditor();
            return dialog.ShowDialog(owner) == DialogResult.OK;
        }

        private bool HuyDatPhong(IWin32Window owner, DatPhongRow row)
        {
            return XacNhanVaThucThi($"Hủy phiếu đặt '{row.MaDatPhong}'?", () => new DatPhongService().HuyDatPhong(row.DatPhongId), "Đã hủy phiếu đặt.");
        }

        private bool NhanPhong(IWin32Window owner, ChoNhanPhongRow row)
        {
            int? nhanVienId = LayNhanVienThucThi();
            if (!nhanVienId.HasValue)
            {
                MessageBox.Show("Không tìm thấy nhân viên đang làm để lập phiếu nhận phòng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            List<ModuleEditorField> fields = new List<ModuleEditorField>
            {
                new("ThoiGianNhan", "Thời gian nhận thực tế", ModuleEditorFieldType.DateTime) { Required = true, Value = DateTime.Now }
            };

            if (!ShowEditor(owner, "Nhận phòng", $"Nhận phòng {row.SoPhong} cho khách {row.KhachHang}.", ModuleUiFactory.GetAccentColor("nhanphong"), fields, out IReadOnlyDictionary<string, object?> values))
            {
                return false;
            }

            bool thanhCong = new NhanPhongService().TaoPhieuNhanPhong(nhanVienId.Value, new List<int> { row.ChiTietDatPhongId }, GetDate(values, "ThoiGianNhan"));
            return ShowOperationResult(thanhCong, "Đã nhận phòng thành công.");
        }

        private bool TraPhong(IWin32Window owner, ChoTraPhongRow row)
        {
            int? nhanVienId = LayNhanVienThucThi();
            if (!nhanVienId.HasValue)
            {
                MessageBox.Show("Không tìm thấy nhân viên đang làm để lập phiếu trả phòng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            List<ModuleEditorField> fields = new List<ModuleEditorField>
            {
                new("ThoiGianTra", "Thời gian trả thực tế", ModuleEditorFieldType.DateTime) { Required = true, Value = DateTime.Now }
            };

            if (!ShowEditor(owner, "Trả phòng", $"Trả phòng {row.SoPhong} của khách {row.KhachHang}.", ModuleUiFactory.GetAccentColor("traphong"), fields, out IReadOnlyDictionary<string, object?> values))
            {
                return false;
            }

            bool thanhCong = new TraPhongService().TaoPhieuTraPhong(nhanVienId.Value, new List<int> { row.ChiTietNhanPhongId }, GetDate(values, "ThoiGianTra"));
            return ShowOperationResult(thanhCong, "Da trả phòng thanh cong.");
        }

        private bool LuuDichVu(IWin32Window owner, DichVuRow? row)
        {
            List<ModuleEditorField> fields = new List<ModuleEditorField>
            {
                new("MaDichVu", "Mã dịch vụ", ModuleEditorFieldType.Text) { Required = true, Value = row?.MaDichVu },
                new("TenDichVu", "Tên dịch vụ", ModuleEditorFieldType.Text) { Required = true, Value = row?.TenDichVu },
                new("DonGia", "Đơn giá", ModuleEditorFieldType.Decimal) { Required = true, Value = row?.DonGia ?? 0, Maximum = 500_000_000, Increment = 1_000 },
                new("DonViTinh", "Đơn vị tính", ModuleEditorFieldType.Text) { Required = true, Value = row?.DonViTinh },
                new("ConSuDung", "Còn sử dụng", ModuleEditorFieldType.Boolean) { Value = row?.ConSuDung ?? true, Placeholder = "Còn sử dụng" },
                new("MoTa", "Mô tả", ModuleEditorFieldType.MultilineText) { Value = row?.MoTa }
            };

            if (!ShowEditor(owner, row == null ? "Thêm dịch vụ" : "Sửa dịch vụ", "Cập nhật danh mục dịch vụ.", ModuleUiFactory.GetAccentColor("dichvu"), fields, out IReadOnlyDictionary<string, object?> values))
            {
                return false;
            }

            DichVu entity = new DichVu
            {
                DichVuId = row?.DichVuId ?? 0,
                MaDichVu = GetString(values, "MaDichVu"),
                TenDichVu = GetString(values, "TenDichVu"),
                DonGia = GetDecimal(values, "DonGia"),
                DonViTinh = GetString(values, "DonViTinh"),
                ConSuDung = GetBool(values, "ConSuDung"),
                MoTa = NullIfEmpty(GetString(values, "MoTa"))
            };

            DichVuService service = new DichVuService();
            bool thanhCong = row == null ? service.ThemDichVu(entity) : service.SuaDichVu(entity);
            return ShowOperationResult(thanhCong, row == null ? "Đã thêm dịch vụ." : "Đã cập nhật dịch vụ.");
        }

        private bool XoaDichVu(IWin32Window owner, DichVuRow row)
        {
            return XacNhanVaThucThi($"Xóa dịch vụ '{row.TenDichVu}'?", () => new DichVuService().XoaDichVu(row.DichVuId), "Đã xóa dịch vụ.");
        }

        private bool LuuSuDungDichVu(IWin32Window owner, SuDungDichVuRow? row)
        {
            IReadOnlyList<ModuleEditorOption> chiTietOptions = TaoChiTietDangOOptions();
            IReadOnlyList<ModuleEditorOption> dichVuOptions = TaoDichVuOptions();

            if (chiTietOptions.Count == 0 || dichVuOptions.Count == 0)
            {
                MessageBox.Show("Không có phòng đang ở hoặc dịch vụ đang mở để ghi nhận.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

            List<ModuleEditorField> fields = new List<ModuleEditorField>
            {
                new("ChiTietDatPhongId", "Phòng đang ở", ModuleEditorFieldType.Option) { Required = true, Value = row?.ChiTietDatPhongId ?? chiTietOptions[0].Value, Options = chiTietOptions },
                new("DichVuId", "Dịch vụ", ModuleEditorFieldType.Option) { Required = true, Value = row == null ? dichVuOptions[0].Value : LayDichVuId(row.SuDungDichVuId), Options = dichVuOptions },
                new("SoLuong", "Số lượng", ModuleEditorFieldType.Integer) { Required = true, Value = row?.SoLuong ?? 1, Minimum = 1, Maximum = 1_000 },
                new("DonGia", "Đơn giá", ModuleEditorFieldType.Decimal) { Required = true, Value = row?.DonGia ?? 0, Maximum = 500_000_000, Increment = 1_000 },
                new("ThoiGianSuDung", "Thời gian sử dụng", ModuleEditorFieldType.DateTime) { Required = true, Value = row?.ThoiGianSuDung ?? DateTime.Now }
            };

            if (!ShowEditor(owner, row == null ? "Thêm sử dụng dịch vụ" : "Sửa sử dụng dịch vụ", "Ghi nhận dịch vụ phát sinh cho phòng đang ở.", ModuleUiFactory.GetAccentColor("sudungdichvu"), fields, out IReadOnlyDictionary<string, object?> values))
            {
                return false;
            }

            SuDungDichVu entity = new SuDungDichVu
            {
                SuDungDichVuId = row?.SuDungDichVuId ?? 0,
                ChiTietDatPhongId = GetInt(values, "ChiTietDatPhongId"),
                DichVuId = GetInt(values, "DichVuId"),
                SoLuong = GetInt(values, "SoLuong"),
                DonGia = GetDecimal(values, "DonGia"),
                ThoiGianSuDung = GetDate(values, "ThoiGianSuDung")
            };

            SuDungDichVuService service = new SuDungDichVuService();
            bool thanhCong = row == null ? service.ThemSuDungDichVu(entity) : service.SuaSuDungDichVu(entity);
            return ShowOperationResult(thanhCong, row == null ? "Đã thêm sử dụng dịch vụ." : "Đã cập nhật sử dụng dịch vụ.");
        }

        private bool XoaSuDungDichVu(IWin32Window owner, SuDungDichVuRow row)
        {
            return XacNhanVaThucThi($"Xóa phát sinh dịch vụ '{row.DichVu}' của phòng {row.Phong}?", () => new SuDungDichVuService().XoaSuDungDichVu(row.SuDungDichVuId), "Đã xóa sử dụng dịch vụ.");
        }

        private bool LapHoaDon(IWin32Window owner)
        {
            List<ModuleEditorOption> options = TaoDatPhongChoLapHoaDonOptions().ToList();
            if (options.Count == 0)
            {
                MessageBox.Show("Không có đặt phòng nào đủ điều kiện lập hóa đơn.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

            int? nhanVienId = LayNhanVienThucThi();
            if (!nhanVienId.HasValue)
            {
                MessageBox.Show("Không tìm thấy nhân viên đang làm để lập hóa đơn.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            List<ModuleEditorField> fields = new List<ModuleEditorField>
            {
                new("DatPhongId", "Đặt phòng cần lập hóa đơn", ModuleEditorFieldType.Option) { Required = true, Value = options[0].Value, Options = options }
            };

            if (!ShowEditor(owner, "Lập hóa đơn", "Chọn đặt phòng đã tra để lập hóa đơn.", ModuleUiFactory.GetAccentColor("hoadon"), fields, out IReadOnlyDictionary<string, object?> values))
            {
                return false;
            }

            bool thanhCong = new HoaDonService().TaoHoaDon(GetInt(values, "DatPhongId"), nhanVienId.Value);
            return ShowOperationResult(thanhCong, "Đã lập hóa đơn thành công.");
        }

        private bool HuyHoaDon(IWin32Window owner, HoaDonRow row)
        {
            return XacNhanVaThucThi($"Hủy hóa đơn '{row.MaHoaDon}'?", () => new HoaDonService().HuyHoaDon(row.HoaDonId), "Đã hủy hóa đơn.");
        }

        private bool LuuThanhToan(IWin32Window owner, ThanhToanRow? row)
        {
            IReadOnlyList<ModuleEditorOption> hoaDonOptions = TaoHoaDonCanThanhToanOptions();
            if (hoaDonOptions.Count == 0)
            {
                MessageBox.Show("Không có hóa đơn nào cần thanh toán.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

            List<ModuleEditorField> fields = new List<ModuleEditorField>
            {
                new("HoaDonId", "Hóa đơn", ModuleEditorFieldType.Option) { Required = true, Value = row?.HoaDonId ?? hoaDonOptions[0].Value, Options = hoaDonOptions },
                new("SoTien", "Số tiền", ModuleEditorFieldType.Decimal) { Required = true, Value = row?.SoTien ?? 0, Minimum = 1, Maximum = 500_000_000, Increment = 1_000 },
                new("PhuongThuc", "Phương thức", ModuleEditorFieldType.Option) { Required = true, Value = row?.PhuongThucThanhToan ?? PhuongThucThanhToan.TienMat, Options = TaoEnumOptions<PhuongThucThanhToan>() },
                new("ThoiGian", "Thời gian thanh toán", ModuleEditorFieldType.DateTime) { Required = true, Value = row?.ThoiGianThanhToan ?? DateTime.Now },
                new("MaGiaoDich", "Mã giao dịch", ModuleEditorFieldType.Text) { Value = row?.MaGiaoDich },
                new("GhiChu", "Ghi chú", ModuleEditorFieldType.MultilineText) { Value = row == null ? string.Empty : LayGhiChuThanhToan(row.ThanhToanId) }
            };

            if (!ShowEditor(owner, row == null ? "Thu tiền" : "Sửa giao dịch thanh toán", "Nhập thông tin giao dịch thanh toán.", ModuleUiFactory.GetAccentColor("thanhtoan"), fields, out IReadOnlyDictionary<string, object?> values))
            {
                return false;
            }

            ThanhToan entity = new ThanhToan
            {
                ThanhToanId = row?.ThanhToanId ?? 0,
                HoaDonId = GetInt(values, "HoaDonId"),
                SoTien = GetDecimal(values, "SoTien"),
                PhuongThucThanhToan = GetOption<PhuongThucThanhToan>(values, "PhuongThuc"),
                ThoiGianThanhToan = GetDate(values, "ThoiGian"),
                MaGiaoDich = NullIfEmpty(GetString(values, "MaGiaoDich")),
                GhiChu = NullIfEmpty(GetString(values, "GhiChu"))
            };

            ThanhToanService service = new ThanhToanService();
            bool thanhCong = row == null ? service.ThemThanhToan(entity) : service.SuaThanhToan(entity);
            return ShowOperationResult(thanhCong, row == null ? "Đã ghi nhận thanh toán." : "Đã cập nhật giao dịch thanh toán.");
        }

        private bool XoaThanhToan(IWin32Window owner, ThanhToanRow row)
        {
            return XacNhanVaThucThi($"Xóa giao dịch thanh toán của hóa đơn '{row.MaHoaDon}'?", () => new ThanhToanService().XoaThanhToan(row.ThanhToanId), "Đã xóa giao dịch thanh toán.");
        }

        private bool LuuNhanVien(IWin32Window owner, NhanVienRow? row)
        {
            List<ModuleEditorField> fields = new List<ModuleEditorField>
            {
                new("MaNhanVien", "Mã nhân viên", ModuleEditorFieldType.Text)
                {
                    Value = row?.MaNhanVien ?? "Tự động sinh khi lưu",
                    ReadOnly = true
                },
                new("HoTen", "Họ tên", ModuleEditorFieldType.Text) { Required = true, Value = row?.HoTen },
                new("NgaySinh", "Ngày sinh", ModuleEditorFieldType.DateTime) { Required = true, Value = row == null ? DateTime.Today.AddYears(-22) : LayNgaySinhNhanVien(row.NhanVienId) },
                new("GioiTinh", "Giới tính", ModuleEditorFieldType.Option) { Required = true, Value = row == null ? GioiTinh.Nam : LayGioiTinhNhanVien(row.NhanVienId), Options = TaoEnumOptions<GioiTinh>() },
                new("SoDienThoai", "Số điện thoại", ModuleEditorFieldType.Text) { Required = true, Value = row?.SoDienThoai },
                new("Email", "Email", ModuleEditorFieldType.Text) { Required = true, Value = row?.Email },
                new("DiaChi", "Địa chỉ", ModuleEditorFieldType.MultilineText) { Required = true, Value = row == null ? string.Empty : LayDiaChiNhanVien(row.NhanVienId) },
                new("CCCD", "CCCD", ModuleEditorFieldType.Text) { Required = true, Value = row == null ? string.Empty : LayCccdNhanVien(row.NhanVienId) },
                new("ChucVuId", "Chức vụ", ModuleEditorFieldType.Option) { Required = true, Value = row == null ? TaoChucVuOptions().FirstOrDefault()?.Value : LayChucVuIdNhanVien(row.NhanVienId), Options = TaoChucVuOptions() },
                new("NgayVaoLam", "Ngày vào làm", ModuleEditorFieldType.DateTime) { Required = true, Value = row == null ? DateTime.Today : LayNgayVaoLamNhanVien(row.NhanVienId) },
                new("LuongCoBan", "Lương cơ bản", ModuleEditorFieldType.Decimal) { Required = true, Value = row?.LuongCoBan ?? 0, Maximum = 500_000_000, Increment = 500_000 },
                new("TrangThaiLamViec", "Trạng thái", ModuleEditorFieldType.Option) { Required = true, Value = row?.TrangThaiLamViec ?? TrangThaiLamViec.DangLam, Options = TaoEnumOptions<TrangThaiLamViec>() },
                new("GhiChu", "Ghi chú", ModuleEditorFieldType.MultilineText) { Value = row == null ? string.Empty : LayGhiChuNhanVien(row.NhanVienId) }
            };

            string moTaNhanVien = row == null
                ? "Cập nhật thông tin nhân viên. Hệ thống sẽ tự sinh mã nhân viên và tài khoản."
                : "Cập nhật thông tin nhân viên.";

            if (!ShowEditor(owner, row == null ? "Thêm nhân viên" : "Sửa nhân viên", moTaNhanVien, ModuleUiFactory.GetAccentColor("nhanvien"), fields, out IReadOnlyDictionary<string, object?> values))
            {
                return false;
            }

            NhanVien entity = new NhanVien
            {
                NhanVienId = row?.NhanVienId ?? 0,
                MaNhanVien = GetString(values, "MaNhanVien"),
                HoTen = GetString(values, "HoTen"),
                NgaySinh = GetDate(values, "NgaySinh"),
                GioiTinh = GetOption<GioiTinh>(values, "GioiTinh"),
                SoDienThoai = GetString(values, "SoDienThoai"),
                Email = GetString(values, "Email"),
                DiaChi = GetString(values, "DiaChi"),
                CCCD = GetString(values, "CCCD"),
                ChucVuId = GetInt(values, "ChucVuId"),
                NgayVaoLam = GetDate(values, "NgayVaoLam"),
                LuongCoBan = GetDecimal(values, "LuongCoBan"),
                TrangThaiLamViec = GetOption<TrangThaiLamViec>(values, "TrangThaiLamViec"),
                GhiChu = NullIfEmpty(GetString(values, "GhiChu"))
            };

            NhanVienService service = new NhanVienService();
            TaiKhoan? taiKhoanDuocTao = null;
            bool thanhCong = row == null
                ? service.ThemNhanVien(entity, out taiKhoanDuocTao)
                : service.SuaNhanVien(entity);

            if (row == null && thanhCong)
            {
                string tenDangNhap = taiKhoanDuocTao?.TenDangNhap ?? entity.MaNhanVien;
                string matKhauMacDinh = NhanVienService.TaoMatKhauMacDinh(entity.NgaySinh);

                return ShowOperationResult(
                    true,
                    $"Đã thêm nhân viên.\nMã nhân viên: {entity.MaNhanVien}\nTên đăng nhập: {tenDangNhap}\nMật khẩu mặc định: {matKhauMacDinh}");
            }

            return ShowOperationResult(thanhCong, row == null ? "Đã thêm nhân viên." : "Đã cập nhật nhân viên.");
        }

        private bool XoaNhanVien(IWin32Window owner, NhanVienRow row)
        {
            return XacNhanVaThucThi($"Xóa nhân viên '{row.HoTen}'?", () => new NhanVienService().XoaNhanVien(row.NhanVienId), "Đã xóa nhân viên.");
        }

        private bool LuuChucVu(IWin32Window owner, ChucVuRow? row)
        {
            List<ModuleEditorField> fields = new List<ModuleEditorField>
            {
                new("TenChucVu", "Tên chức vụ", ModuleEditorFieldType.Text) { Required = true, Value = row?.TenChucVu },
                new("MoTa", "Mô tả", ModuleEditorFieldType.MultilineText) { Value = row?.MoTa }
            };

            if (!ShowEditor(owner, row == null ? "Thêm chức vụ" : "Sửa chức vụ", "Nhập thông tin chức vụ.", ModuleUiFactory.GetAccentColor("chucvu"), fields, out IReadOnlyDictionary<string, object?> values))
            {
                return false;
            }

            ChucVu entity = new ChucVu
            {
                ChucVuId = row?.ChucVuId ?? 0,
                TenChucVu = GetString(values, "TenChucVu"),
                MoTa = NullIfEmpty(GetString(values, "MoTa"))
            };

            ChucVuService service = new ChucVuService();
            bool thanhCong = row == null ? service.ThemChucVu(entity) : service.SuaChucVu(entity);
            return ShowOperationResult(thanhCong, row == null ? "Da them chức vụ." : "Da cập nhật chức vụ.");
        }

        private bool XoaChucVu(IWin32Window owner, ChucVuRow row)
        {
            return XacNhanVaThucThi($"Xóa chức vụ '{row.TenChucVu}'?", () => new ChucVuService().XoaChucVu(row.ChucVuId), "Da xoa chức vụ.");
        }

        private bool LuuTaiKhoan(IWin32Window owner, TaiKhoanRow? row)
        {
            IReadOnlyList<ModuleEditorOption> nhanVienOptions = TaoNhanVienOptions(row?.NhanVienId);
            IReadOnlyList<ModuleEditorOption> vaiTroOptions = TaoVaiTroOptions();

            if (nhanVienOptions.Count == 0 || vaiTroOptions.Count == 0)
            {
                MessageBox.Show("Cần có vai trò và nhân viên đang làm chưa có tài khoản trước khi tạo tài khoản.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

            List<ModuleEditorField> fields = new List<ModuleEditorField>
            {
                new("TenDangNhap", "Tên đăng nhập", ModuleEditorFieldType.Text) { Required = true, Value = row?.TenDangNhap },
                new("MatKhau", row == null ? "Mật khẩu" : "Mật khẩu mới (bỏ trống nếu giữ nguyên)", ModuleEditorFieldType.Password) { Required = row == null, Value = string.Empty },
                new("NhanVienId", "Nhân viên", ModuleEditorFieldType.Option) { Required = true, Value = row?.NhanVienId ?? nhanVienOptions[0].Value, Options = nhanVienOptions },
                new("VaiTroId", "Vai trò", ModuleEditorFieldType.Option) { Required = true, Value = row?.VaiTroId ?? vaiTroOptions[0].Value, Options = vaiTroOptions },
                new("TrangThai", "Trạng thái", ModuleEditorFieldType.Option) { Required = true, Value = row?.TrangThai ?? TrangThaiTaiKhoan.HoatDong, Options = TaoEnumOptions<TrangThaiTaiKhoan>() },
                new("GhiChu", "Ghi chú", ModuleEditorFieldType.MultilineText) { Value = row?.GhiChu }
            };

            if (!ShowEditor(owner, row == null ? "Thêm tài khoản" : "Sửa tài khoản", "Nhập thông tin tài khoản hệ thống.", ModuleUiFactory.GetAccentColor("taikhoan"), fields, out IReadOnlyDictionary<string, object?> values))
            {
                return false;
            }

            TaiKhoan entity = new TaiKhoan
            {
                TaiKhoanId = row?.TaiKhoanId ?? 0,
                TenDangNhap = GetString(values, "TenDangNhap"),
                MatKhau = GetString(values, "MatKhau"),
                NhanVienId = GetInt(values, "NhanVienId"),
                VaiTroId = GetInt(values, "VaiTroId"),
                TrangThai = GetOption<TrangThaiTaiKhoan>(values, "TrangThai"),
                GhiChu = NullIfEmpty(GetString(values, "GhiChu"))
            };

            TaiKhoanService service = new TaiKhoanService();
            bool thanhCong = row == null ? service.ThemTaiKhoan(entity) : service.SuaTaiKhoan(entity);
            return ShowOperationResult(thanhCong, row == null ? "Đã thêm tài khoản." : "Đã cập nhật tài khoản.");
        }

        private bool XoaTaiKhoan(IWin32Window owner, TaiKhoanRow row)
        {
            return XacNhanVaThucThi($"Xóa tài khoản '{row.TenDangNhap}'?", () => new TaiKhoanService().XoaTaiKhoan(row.TaiKhoanId), "Đã xóa tài khoản.");
        }

        private bool DoiMatKhauTaiKhoan(IWin32Window owner, TaiKhoanRow row)
        {
            List<ModuleEditorField> fields = new List<ModuleEditorField>
            {
                new("MatKhauMoi", "Mật khẩu moi", ModuleEditorFieldType.Password) { Required = true, Value = string.Empty }
            };

            if (!ShowEditor(owner, isAdmin ? $"Đặt lại mật khẩu: {row.TenDangNhap}" : "Đổi mật khẩu", "Nhập mật khẩu mới cho tài khoản.", ModuleUiFactory.GetAccentColor("taikhoan"), fields, out IReadOnlyDictionary<string, object?> values))
            {
                return false;
            }

            bool thanhCong = new TaiKhoanService().DoiMatKhau(row.TaiKhoanId, GetString(values, "MatKhauMoi"));
            return ShowOperationResult(thanhCong, "Đã cập nhật mật khẩu.");
        }

        private bool LuuVaiTro(IWin32Window owner, VaiTroRow? row)
        {
            List<ModuleEditorField> fields = new List<ModuleEditorField>
            {
                new("TenVaiTro", "Tên vai trò", ModuleEditorFieldType.Text) { Required = true, Value = row?.TenVaiTro },
                new("MoTa", "Mô tả", ModuleEditorFieldType.MultilineText) { Value = row?.MoTa }
            };

            if (!ShowEditor(owner, row == null ? "Thêm vai trò" : "Sửa vai trò", "Cập nhật danh mục vai trò.", ModuleUiFactory.GetAccentColor("vaitro"), fields, out IReadOnlyDictionary<string, object?> values))
            {
                return false;
            }

            VaiTro entity = new VaiTro
            {
                VaiTroId = row?.VaiTroId ?? 0,
                TenVaiTro = GetString(values, "TenVaiTro"),
                MoTa = NullIfEmpty(GetString(values, "MoTa"))
            };

            VaiTroService service = new VaiTroService();
            bool thanhCong = row == null ? service.ThemVaiTro(entity) : service.SuaVaiTro(entity);
            return ShowOperationResult(thanhCong, row == null ? "Đã thêm vai trò." : "Đã cập nhật vai trò.");
        }

        private bool XoaVaiTro(IWin32Window owner, VaiTroRow row)
        {
            return XacNhanVaThucThi($"Xóa vai trò '{row.TenVaiTro}'?", () => new VaiTroService().XoaVaiTro(row.VaiTroId), "Đã xóa vai trò.");
        }

        private static string? NullIfEmpty(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }

        private bool ShowEditor(IWin32Window owner, string title, string description, Color accent, IReadOnlyList<ModuleEditorField> fields, out IReadOnlyDictionary<string, object?> values)
        {
            using frmModuleEditor dialog = new frmModuleEditor(
                VietnameseTextNormalizer.NormalizeText(title),
                VietnameseTextNormalizer.NormalizeText(description),
                accent,
                fields);
            if (dialog.ShowDialog(owner) == DialogResult.OK)
            {
                values = dialog.Values;
                return true;
            }

            values = new Dictionary<string, object?>();
            return false;
        }

        private bool XacNhanVaThucThi(string question, Func<bool> action, string successMessage)
        {
            if (MessageBox.Show(
                VietnameseTextNormalizer.NormalizeText(question),
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return false;
            }

            bool thanhCong = action();
            return ShowOperationResult(thanhCong, successMessage);
        }

        private bool ShowOperationResult(bool thanhCong, string successMessage)
        {
            if (thanhCong)
            {
                MessageBox.Show(VietnameseTextNormalizer.NormalizeText(successMessage), "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return true;
            }

            MessageBox.Show(
                "Thao tác không thành công. Vui lòng kiểm tra ràng buộc nghiệp vụ hoặc dữ liệu đầu vào.",
                "Không thành công",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return false;
        }

        private static string GetString(IReadOnlyDictionary<string, object?> values, string key)
        {
            return values.TryGetValue(key, out object? value) ? value?.ToString()?.Trim() ?? string.Empty : string.Empty;
        }

        private static int GetInt(IReadOnlyDictionary<string, object?> values, string key)
        {
            return values.TryGetValue(key, out object? value) ? Convert.ToInt32(value) : 0;
        }

        private static decimal GetDecimal(IReadOnlyDictionary<string, object?> values, string key)
        {
            return values.TryGetValue(key, out object? value) ? Convert.ToDecimal(value) : 0;
        }

        private static DateTime GetDate(IReadOnlyDictionary<string, object?> values, string key)
        {
            return values.TryGetValue(key, out object? value) && value is DateTime date ? date : DateTime.Now;
        }

        private static DateTime? GetNullableDate(IReadOnlyDictionary<string, object?> values, string key)
        {
            return values.TryGetValue(key, out object? value) ? value as DateTime? ?? (value is DateTime date ? date : null) : null;
        }

        private static bool GetBool(IReadOnlyDictionary<string, object?> values, string key)
        {
            return values.TryGetValue(key, out object? value) && value is bool selected && selected;
        }

        private static T GetOption<T>(IReadOnlyDictionary<string, object?> values, string key) where T : struct
        {
            if (!values.TryGetValue(key, out object? value) || value == null)
            {
                return default;
            }

            return value is T typed ? typed : (T)Enum.Parse(typeof(T), value.ToString()!);
        }

        private IReadOnlyList<ModuleEditorOption> TaoLoaiKhachHangOptions()
        {
            return new LoaiKhachHangService().LayDanhSachChoComboBox()
                .Select(x => new ModuleEditorOption(x.LoaiKhachHangId, $"{x.TenLoaiKhachHang} ({x.TyLeUuDai:0.##}%)"))
                .ToList();
        }

        private IReadOnlyList<ModuleEditorOption> TaoChucVuOptions()
        {
            return new ChucVuService().LayDanhSachChoComboBox()
                .Select(x => new ModuleEditorOption(x.ChucVuId, x.TenChucVu))
                .ToList();
        }

        private IReadOnlyList<ModuleEditorOption> TaoVaiTroOptions()
        {
            VaiTroService service = new VaiTroService();
            service.DamBaoVaiTroMacDinh();

            return service.LayDanhSachChoComboBox()
                .Select(x => new ModuleEditorOption(x.VaiTroId, x.TenVaiTro))
                .ToList();
        }

        private IReadOnlyList<ModuleEditorOption> TaoNhanVienOptions(int? includeNhanVienId = null)
        {
            List<NhanVien> danhSach = new NhanVienService().LayDanhSachDangLam()
                .Where(x => x.TaiKhoan == null || (includeNhanVienId.HasValue && x.NhanVienId == includeNhanVienId.Value))
                .ToList();

            if (includeNhanVienId.HasValue && danhSach.All(x => x.NhanVienId != includeNhanVienId.Value))
            {
                NhanVien? selected = new NhanVienService().LayTheoId(includeNhanVienId.Value);
                if (selected != null)
                {
                    danhSach.Add(selected);
                }
            }

            return danhSach
                .OrderBy(x => x.HoTen)
                .Select(x => new ModuleEditorOption(x.NhanVienId, $"{x.MaNhanVien} - {x.HoTen}"))
                .ToList();
        }

        private IReadOnlyList<ModuleEditorOption> TaoDichVuOptions()
        {
            return new DichVuService().LayDanhSachChoComboBox()
                .Select(x => new ModuleEditorOption(x.DichVuId, $"{x.TenDichVu} - {x.DonGia:N0}"))
                .ToList();
        }

        private IReadOnlyList<ModuleEditorOption> TaoChiTietDangOOptions()
        {
            using QLKSDbContext context = new QLKSDbContext();

            return context.ChiTietDatPhongs
                .Include(x => x.DatPhong)
                    .ThenInclude(x => x.KhachHang)
                .Include(x => x.Phong)
                .Where(x => x.TrangThai == TrangThaiChiTietDatPhong.DangO)
                .OrderBy(x => x.Phong.SoPhong)
                .Select(x => new ModuleEditorOption(x.ChiTietDatPhongId, $"{x.Phong.SoPhong} - {x.DatPhong.KhachHang.HoTen}"))
                .ToList();
        }

        private IReadOnlyList<ModuleEditorOption> TaoDatPhongChoLapHoaDonOptions()
        {
            using QLKSDbContext context = new QLKSDbContext();

            return context.DatPhongs
                .Include(x => x.KhachHang)
                .Include(x => x.ChiTietDatPhongs)
                    .ThenInclude(x => x.SuDungDichVus)
                .Where(x => x.ChiTietDatPhongs.Any(ct =>
                    ct.TrangThai == TrangThaiChiTietDatPhong.DaTra &&
                    (!ct.DaLapHoaDon || ct.SuDungDichVus.Any(sd => !sd.DaLapHoaDon))))
                .OrderByDescending(x => x.NgayDat)
                .Select(x => new ModuleEditorOption(x.DatPhongId, $"{x.MaDatPhong} - {x.KhachHang.HoTen}"))
                .ToList();
        }

        private IReadOnlyList<ModuleEditorOption> TaoHoaDonCanThanhToanOptions()
        {
            return new HoaDonService().LayDanhSach()
                .Where(x => x.TrangThai != TrangThaiHoaDon.DaHuy && x.TongThanhToan > x.ThanhToans.Sum(tt => tt.SoTien))
                .Select(x => new ModuleEditorOption(
                    x.HoaDonId,
                    $"{x.MaHoaDon} - {x.KhachHang.HoTen} - CA�n lại {(x.TongThanhToan - x.ThanhToans.Sum(tt => tt.SoTien)):N0}"))
                .ToList();
        }

        private static IReadOnlyList<ModuleEditorOption> TaoEnumOptions<T>() where T : struct, Enum
        {
            return Enum.GetValues<T>()
                .Select(x => new ModuleEditorOption(x, ModuleUiFactory.GetEnumText(x)))
                .ToList();
        }

        private int? LayNhanVienThucThi()
        {
            if (SessionDangNhap.NhanVienId > 0)
            {
                return SessionDangNhap.NhanVienId;
            }

            try
            {
                return new NhanVienService().LayDanhSachDangLam().FirstOrDefault()?.NhanVienId;
            }
            catch
            {
                return null;
            }
        }

        private static DateTime? LayNgaySinhKhachHang(int khachHangId) => new KhachHangService().LayTheoId(khachHangId)?.NgaySinh;
        private static string LayDiaChiKhachHang(int khachHangId) => new KhachHangService().LayTheoId(khachHangId)?.DiaChi ?? string.Empty;
        private static int LayLoaiKhachId(int khachHangId) => new KhachHangService().LayTheoId(khachHangId)?.LoaiKhachHangId ?? 0;
        private static int LayDichVuId(int suDungDichVuId) => new SuDungDichVuService().LayTheoId(suDungDichVuId)?.DichVuId ?? 0;
        private static string LayGhiChuThanhToan(int thanhToanId) => new ThanhToanService().LayTheoId(thanhToanId)?.GhiChu ?? string.Empty;
        private static DateTime LayNgaySinhNhanVien(int nhanVienId) => new NhanVienService().LayTheoId(nhanVienId)?.NgaySinh ?? DateTime.Today.AddYears(-22);
        private static GioiTinh LayGioiTinhNhanVien(int nhanVienId) => new NhanVienService().LayTheoId(nhanVienId)?.GioiTinh ?? GioiTinh.Nam;
        private static string LayDiaChiNhanVien(int nhanVienId) => new NhanVienService().LayTheoId(nhanVienId)?.DiaChi ?? string.Empty;
        private static string LayCccdNhanVien(int nhanVienId) => new NhanVienService().LayTheoId(nhanVienId)?.CCCD ?? string.Empty;
        private static int LayChucVuIdNhanVien(int nhanVienId) => new NhanVienService().LayTheoId(nhanVienId)?.ChucVuId ?? 0;
        private static DateTime LayNgayVaoLamNhanVien(int nhanVienId) => new NhanVienService().LayTheoId(nhanVienId)?.NgayVaoLam ?? DateTime.Today;
        private static string LayGhiChuNhanVien(int nhanVienId) => new NhanVienService().LayTheoId(nhanVienId)?.GhiChu ?? string.Empty;
    }
}



