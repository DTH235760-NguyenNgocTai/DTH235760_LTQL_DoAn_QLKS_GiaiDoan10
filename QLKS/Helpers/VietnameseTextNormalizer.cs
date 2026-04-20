using System.Reflection;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace QLKS.Helpes
{
    internal static class VietnameseTextNormalizer
    {
        private static readonly (string From, string To)[] Replacements =
        {
            ("bA�n phải", "bên phải"),
            ("bA�n/ghi nhận", "bán/ghi nhận"),
            ("DA�ng dữ liệu", "Dòng dữ liệu"),
            ("dA�ng để", "dùng để"),
            ("Mãn hA�nh", "Màn hình"),
            ("mãn hA�nh", "màn hình"),
            ("Khung xem trước dA�ng để", "Khung xem trước dùng để"),
            ("LA� Minh C", "Lê Minh C"),
            ("LA� đặt trước", "Là đặt trước"),
            ("chi phA�", "chi phí"),
            ("diện tA�ch", "diện tích"),
            ("Diện tA�ch", "Diện tích"),
            ("tA�ch thành", "tách thành"),
            ("tA�ch riêng", "tách riêng"),
            ("riA�ng", "riêng"),
            ("đãng gA�i", "đóng gói"),
            ("gA�i thành", "gói thành"),
            ("nhâng", "nhúng"),
            ("đãy", "đây"),
            ("Đãy", "Đây"),
            ("trA�ng lịch", "trùng lịch"),
            ("gợi A�", "gợi ý"),
            ("Gợi A�", "Gợi ý"),
            ("Quản trị viA�n", "Quản trị viên"),
            ("Nhân viA�n", "Nhân viên"),
            ("nhân viA�n", "nhân viên"),
            ("Khách hA�ng", "Khách hàng"),
            ("khách hA�ng", "khách hàng"),
            ("KHA�CH HA�NG", "KHÁCH HÀNG"),
            ("KHA�CH", "KHÁCH"),
            ("Loại khách hA�ng", "Loại khách hàng"),
            ("Hồ sơ khách hA�ng", "Hồ sơ khách hàng"),
            ("Khách nước ngoA�i", "Khách nước ngoài"),
            ("Khách hA�ng: -", "Khách hàng: -"),
            ("Khách hA�ng:", "Khách hàng:"),
            ("Khách hA�ng", "Khách hàng"),
            ("Loại PHA�NG", "Loại PHÒNG"),
            ("LOẠI PHA�NG", "LOẠI PHÒNG"),
            ("phA�ng", "phòng"),
            ("PhA�ng", "Phòng"),
            ("PHA�NG", "PHÒNG"),
            ("danh sA�ch", "danh sách"),
            ("Danh sA�ch", "Danh sách"),
            ("sA�ch", "sách"),
            ("viA�n", "viên"),
            ("hA�ng", "hàng"),
            ("hA�nh", "hình"),
            ("hA�nh thức", "hình thức"),
            ("tA�n", "tên"),
            ("TA�n", "Tên"),
            ("tA�i khoản", "tài khoản"),
            ("TA�i khoản", "Tài khoản"),
            ("TA�i", "Tài"),
            ("Tài khoản của tA�i", "Tài khoản của tôi"),
            ("vai trA�", "vai trò"),
            ("Vai trA�", "Vai trò"),
            ("PhA�n", "Phân"),
            ("phA�n", "phân"),
            ("vA�", "và"),
            ("GiA�", "Giá"),
            ("giA�", "giá"),
            ("NgA�y", "Ngày"),
            ("ngA�y", "ngày"),
            ("ThA�ng", "Thông"),
            ("thA�ng", "thông"),
            ("thA�nh", "thành"),
            ("bA�o", "báo"),
            ("thA�c", "thác"),
            ("Khai thA�c", "Khai thác"),
            ("khai thA�c", "khai thác"),
            ("theo dA�i", "theo dõi"),
            ("Theo dA�i", "Theo dõi"),
            ("dA�i", "dõi"),
            ("HA�m nay", "Hôm nay"),
            ("hA�m nay", "hôm nay"),
            ("QuA�", "Quá"),
            ("RA�ng", "Ràng"),
            ("rA�ng", "ràng"),
            ("khA�a", "khóa"),
            ("KhA�a", "Khóa"),
            ("A�t", "ít"),
            ("cA�ch", "cách"),
            ("cA�c", "các"),
            ("cA�o", "cáo"),
            ("cA�n", "cần"),
            ("CA�n lại", "Còn lại"),
            ("CA�n", "Còn"),
            ("cA� thể", "có thể"),
            ("CA� thể", "Có thể"),
            ("cA�", "có"),
            ("chA�", "chú"),
            ("lA�m", "làm"),
            ("sA�ng", "sàng"),
            ("Sẵn sA�ng", "Sẵn sàng"),
            ("tA�c", "tác"),
            ("TA�m", "Tìm"),
            ("trA�ng", "trạng"),
            ("trA�nh", "trình"),
            ("xA�c", "xác"),
            ("BiA�n", "Biên"),
            ("ngoA�i", "ngoài"),
            ("NHA�N", "NHÂN"),
            ("phA�", "phí"),
            ("TA�y", "Tùy"),
            ("Quản lý tênh trạng", "Quản lý tình trạng"),
            ("Khong", "Không"),
            ("khong", "không"),
            ("Da them", "Đã thêm"),
            ("Da xoa", "Đã xóa"),
            ("Da lap", "Đã lập"),
            ("Da thanh toán", "Đã thanh toán"),
            ("Chua", "Chưa"),
            ("chua", "chưa"),
            ("Cho phep", "Cho phép"),
            ("cho phep", "cho phép"),
            ("Tra cuu", "Tra cứu"),
            ("Tao phieu", "Tạo phiếu"),
            ("Tao hoa don", "Tạo hóa đơn"),
            ("Lap hoa don", "Lập hóa đơn"),
            ("theo doi", "theo dõi"),
            ("xu ly", "xử lý"),
            ("ho so", "hồ sơ"),
            ("Ho so", "Hồ sơ"),
            ("bo loc", "bộ lọc"),
            ("khu vuc", "khu vực"),
            ("toa nha", "tòa nhà"),
            ("san sang", "sẵn sàng"),
            ("ghi nhan", "ghi nhận"),
            ("thuc hien", "thực hiện"),
            ("tiep tuc", "tiếp tục"),
            ("mac dinh", "mặc định"),
            ("giu nguyen", "giữ nguyên"),
            ("bo trong", "bỏ trống"),
            ("hoac", "hoặc"),
            ("truoc", "trước"),
            ("nhieu", "nhiều"),
            ("dong", "dòng"),
            ("thao tac", "thao tác"),
            ("du lieu", "dữ liệu"),
            ("dau vao", "đầu vào"),
            ("dang mo", "đang mở"),
            ("dang o", "đang ở"),
            ("dang lam", "đang làm"),
            ("mo ta", "mô tả"),
            ("Gia co ban", "Giá cơ bản"),
            ("Luong co ban", "Lương cơ bản"),
            ("Trang thai", "Trạng thái"),
            ("Phuong thuc", "Phương thức"),
            ("Ghi chu", "Ghi chú"),
            ("Dia chi", "Địa chỉ"),
            ("Gioi tinh", "Giới tính"),
            ("Ngay sinh", "Ngày sinh"),
            ("Ngay vao lam", "Ngày vào làm"),
            ("Lan đăng nhập cuoi", "Lần đăng nhập cuối"),
            ("Mã tả", "Mô tả"),
            ("Nu", "Nữ"),
            ("Khac", "Khác"),
            ("Viet", "Việt"),
            ("LA�m mới", "Làm mới"),
            ("BiA�n tập dữ liệu", "Biên tập dữ liệu"),
            ("Gợi A� nghiệp vụ", "Gợi ý nghiệp vụ"),
            ("Đường dẫn hA�nh", "Đường dẫn hình"),
            ("Bảo trA�", "Bảo trì"),
            ("Tạm khA�a", "Tạm khóa"),
            ("Đang lA�m", "Đang làm"),
            ("Sẵn sA�ng mở rộng", "Sẵn sàng mở rộng"),
            ("Tìm ma hóa đơn", "Tìm mã hóa đơn"),
            ("Tìm số phòng", "Tìm số phòng"),
            ("Tìm ", "Tìm "),
            ("Mãn hA�nh", "Màn hình"),
            ("ThA�ng tin", "Thông tin"),
            ("Không cA�", "Không có"),
            ("Cần cA�", "Cần có"),
            ("bA�n", "bên"),
            ("LA�", "Là")
        };

        public static string NormalizeText(string? text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return text ?? string.Empty;
            }

            string normalized = text;
            foreach ((string from, string to) in Replacements)
            {
                normalized = normalized.Replace(from, to, StringComparison.Ordinal);
            }

            normalized = Regex.Replace(normalized, "\\s{2,}", " ").Trim();
            return normalized;
        }

        public static void NormalizeControlTree(Control? root)
        {
            if (root == null)
            {
                return;
            }

            root.Text = NormalizeText(root.Text);
            NormalizePlaceholder(root);

            if (root is DataGridView grid)
            {
                foreach (DataGridViewColumn column in grid.Columns)
                {
                    column.HeaderText = NormalizeText(column.HeaderText);
                }
            }

            if (root is ToolStrip toolStrip)
            {
                NormalizeToolStripItems(toolStrip.Items);
            }

            if (root.ContextMenuStrip != null)
            {
                NormalizeToolStripItems(root.ContextMenuStrip.Items);
            }

            foreach (Control child in root.Controls)
            {
                NormalizeControlTree(child);
            }
        }

        public static void NormalizeToolStripItems(ToolStripItemCollection? items)
        {
            if (items == null)
            {
                return;
            }

            foreach (ToolStripItem item in items)
            {
                item.Text = NormalizeText(item.Text);
                if (item is ToolStripDropDownItem dropDownItem)
                {
                    NormalizeToolStripItems(dropDownItem.DropDownItems);
                }
            }
        }

        private static void NormalizePlaceholder(Control control)
        {
            PropertyInfo? property = control.GetType().GetProperty("PlaceholderText");
            if (property == null || !property.CanRead || !property.CanWrite || property.PropertyType != typeof(string))
            {
                return;
            }

            if (property.GetValue(control) is string placeholder)
            {
                property.SetValue(control, NormalizeText(placeholder));
            }
        }
    }
}
