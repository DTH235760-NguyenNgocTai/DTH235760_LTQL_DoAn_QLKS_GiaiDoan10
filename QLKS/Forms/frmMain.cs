using System.ComponentModel;
using Guna.UI2.WinForms;
using QLKS.Forms.Modules;
using QLKS.Forms.Pages;
using QLKS.Helpes;
using QLKS.Services.Nhom_TaiKhoan;

namespace QLKS.Forms
{
    public partial class frmMain : Form
    {
        private const int ChieuCaoNutMenu = 42;
        private const int ChieuCaoNutCon = 38;
        private const int KhoangCachGiuaCacNut = 8;
        private const int LeTraiNutCon = 14;
        private const int KhoangCachGiuaNutVaNhomCon = 6;
        private const int KhoangCachGiuaCacNutCon = 6;

        private readonly List<MenuDefinition> menuDefinitions = new();
        private readonly Dictionary<string, Guna2Button> menuButtons = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, Guna2Button> groupHeaderButtons = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, Panel> groupWrappers = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, Panel> groupChildPanels = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, string> groupTitles = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, string> menuToGroupMap = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, List<string>> groupToKeysMap = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, bool> groupExpandedStates = new(StringComparer.OrdinalIgnoreCase);
        private readonly ContextMenuStrip accountMenu = new();

        private Guna2BorderlessForm? borderlessForm;
        private Guna2DragControl? dragControl;
        private Form? currentChildForm;
        private Image? accountAvatarImage;

        private bool isAdmin = true;
        private string currentMenuKey = "home";
        private string tenDangNhap = "admin";
        private string hoTen = "Quản trị viên";
        private string tenVaiTro = "Admin";

        public frmMain()
        {
            InitializeComponent();
            DoubleBuffered = true;

            TaoDanhSachMenu();
            ApDungThongTinNguoiDung();
            TaiLaiMenuBenTrai();
            VietnameseTextNormalizer.NormalizeControlTree(this);
            VietnameseTextNormalizer.NormalizeToolStripItems(accountMenu.Items);

            if (LaCheDoThietKe())
            {
                return;
            }

            KhoiTaoThongTinNguoiDung();
            TaoMenuTaiKhoan();
            KhoiTaoKhungRuntime();
            ApDungThongTinNguoiDung();
            TaiLaiMenuBenTrai();
            VietnameseTextNormalizer.NormalizeControlTree(this);
            VietnameseTextNormalizer.NormalizeToolStripItems(accountMenu.Items);

            Load += frmMain_Load;
        }

        private void frmMain_Load(object? sender, EventArgs e)
        {
            if (LaCheDoThietKe())
            {
                return;
            }

            HienThiModule(currentMenuKey);
        }

        private static bool LaCheDoThietKe()
        {
            return DesignTimeHelper.IsInDesignMode();
        }

        private bool DangMoTrongDesignerAnToan()
        {
            return DesignTimeHelper.IsInDesignMode(this);
        }

        private void KhoiTaoKhungRuntime()
        {
            if (DangMoTrongDesignerAnToan())
            {
                return;
            }

            components ??= new Container();

            try
            {
                borderlessForm = new Guna2BorderlessForm(components)
                {
                    BorderRadius = 14,
                    ContainerControl = this,
                    TransparentWhileDrag = true
                };

                dragControl = new Guna2DragControl(components)
                {
                    TargetControl = pnHeader,
                    UseTransparentDrag = true
                };
            }
            catch
            {
                borderlessForm = null;
                dragControl = null;
            }
        }

        private void KhoiTaoThongTinNguoiDung()
        {
            if (!string.IsNullOrWhiteSpace(SessionDangNhap.TenDangNhap))
            {
                tenDangNhap = SessionDangNhap.TenDangNhap;
            }

            if (!string.IsNullOrWhiteSpace(SessionDangNhap.HoTenNhanVien))
            {
                hoTen = SessionDangNhap.HoTenNhanVien;
            }

            try
            {
                if (SessionDangNhap.TaiKhoanId > 0)
                {
                    var taiKhoan = new TaiKhoanService().LayTheoId(SessionDangNhap.TaiKhoanId);
                    if (taiKhoan != null)
                    {
                        tenDangNhap = taiKhoan.TenDangNhap;
                        hoTen = taiKhoan.NhanVien?.HoTen ?? hoTen;
                        tenVaiTro = taiKhoan.VaiTro?.TenVaiTro ?? tenVaiTro;
                    }
                }
            }
            catch
            {
            }

            if (SessionDangNhap.VaiTroId > 0)
            {
                isAdmin = SessionDangNhap.VaiTroId == 1;
            }
            else
            {
                isAdmin = LaVaiTroAdmin(tenVaiTro) || string.IsNullOrWhiteSpace(SessionDangNhap.TenDangNhap);
            }

            if (!isAdmin && string.IsNullOrWhiteSpace(tenVaiTro))
            {
                tenVaiTro = "Nhân viên";
            }
        }

        private static bool LaVaiTroAdmin(string vaiTro)
        {
            return vaiTro.Contains("admin", StringComparison.OrdinalIgnoreCase) ||
                   vaiTro.Contains("quản lý", StringComparison.OrdinalIgnoreCase) ||
                   vaiTro.Contains("quản lý", StringComparison.OrdinalIgnoreCase);
        }

        private void ApDungThongTinNguoiDung()
        {
            lblTenNguoiDung.Text = hoTen;
            lblVaiTroNguoiDung.Text = isAdmin ? "Admin" : string.IsNullOrWhiteSpace(tenVaiTro) ? "Nhân viên" : tenVaiTro;
            CapNhatAnhDaiDienTaiKhoan();
        }

        private static string LayChuCaiDaiDien(string fullName, string fallback)
        {
            string source = string.IsNullOrWhiteSpace(fullName) ? fallback : fullName;
            string[] words = source.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (words.Length >= 2)
            {
                return $"{char.ToUpperInvariant(words[0][0])}{char.ToUpperInvariant(words[1][0])}";
            }

            if (words.Length == 1 && words[0].Length >= 2)
            {
                return words[0][..2].ToUpperInvariant();
            }

            return "TK";
        }

        private void TaoDanhSachMenu()
        {
            menuDefinitions.Clear();
            menuDefinitions.Add(new MenuDefinition("home", "Trang chủ", "Tổng quan hệ thống", false));
            menuDefinitions.Add(new MenuDefinition("phong", "Phòng", "Quản lý tình trạng phòng hiện tại", false));
            menuDefinitions.Add(new MenuDefinition("loaiphong", "Loại phòng", "Danh mục loại phòng", true));
            menuDefinitions.Add(new MenuDefinition("tang", "Tầng", "Danh mục tầng", true));
            menuDefinitions.Add(new MenuDefinition("khachhang", "Khách hàng", "Hồ sơ khách hàng", false));
            menuDefinitions.Add(new MenuDefinition("loaikhach", "Loại khách hàng", "Phân loại khách hàng", true));
            menuDefinitions.Add(new MenuDefinition("datphong", "Đặt phòng", "Quản lý nghiệp vụ đặt phòng", false));
            menuDefinitions.Add(new MenuDefinition("nhanphong", "Nhận phòng", "Thực hiện check-in", false));
            menuDefinitions.Add(new MenuDefinition("traphong", "Trả phòng", "Thực hiện check-out", false));
            menuDefinitions.Add(new MenuDefinition("dichvu", "Dịch vụ", "Danh mục dịch vụ", false));
            menuDefinitions.Add(new MenuDefinition("sudungdichvu", "Sử dụng dịch vụ", "Phát sinh dịch vụ", false));
            menuDefinitions.Add(new MenuDefinition("hoadon", "Hóa đơn", "Tổng hợp hóa đơn", false));
            menuDefinitions.Add(new MenuDefinition("thanhtoan", "Thanh toán", "Xử lý giao dịch thanh toán", false));
            menuDefinitions.Add(new MenuDefinition("nhanvien", "Nhân viên", "Quản lý nhân sự", true));
            menuDefinitions.Add(new MenuDefinition("chucvu", "Chức vụ", "Danh mục chức vụ", true));
            menuDefinitions.Add(new MenuDefinition("taikhoan", "Tài khoản", "Quản lý tài khoản", true));
            menuDefinitions.Add(new MenuDefinition("vaitro", "Vai trò", "Phân quyền hệ thống", true));
        }

        private void TaoMenuTaiKhoan()
        {
            accountMenu.Items.Clear();
            accountMenu.Items.Add(isAdmin ? "Tài khoản" : "Tài khoản của tôi", null, QuanLyTaiKhoan_Click);
            accountMenu.Items.Add("Đổi ảnh đại diện", null, DoiAnhDaiDien_Click);
            if (AvatarStorageHelper.HasAvatar(SessionDangNhap.NhanVienId))
            {
                accountMenu.Items.Add("Xóa ảnh đại diện", null, XoaAnhDaiDien_Click);
            }

            accountMenu.Items.Add(new ToolStripSeparator());
            accountMenu.Items.Add("Đăng xuất", null, DangXuat_Click);
            VietnameseTextNormalizer.NormalizeToolStripItems(accountMenu.Items);
        }

        private void CapNhatAnhDaiDienTaiKhoan()
        {
            accountAvatarImage?.Dispose();
            accountAvatarImage = null;

            btnTaiKhoan.BorderThickness = 0;
            btnTaiKhoan.BorderColor = Color.Transparent;
            btnTaiKhoan.FillColor = Color.FromArgb(31, 41, 55);
            btnTaiKhoan.Image = null;
            btnTaiKhoan.ImageSize = new Size(0, 0);
            btnTaiKhoan.Text = LayChuCaiDaiDien(hoTen, tenDangNhap);

            if (LaCheDoThietKe() || SessionDangNhap.NhanVienId <= 0)
            {
                return;
            }

            accountAvatarImage = AvatarStorageHelper.LoadAvatar(SessionDangNhap.NhanVienId);
            if (accountAvatarImage == null)
            {
                return;
            }

            btnTaiKhoan.Text = string.Empty;
            btnTaiKhoan.FillColor = Color.White;
            btnTaiKhoan.BorderColor = Color.FromArgb(226, 232, 240);
            btnTaiKhoan.BorderThickness = 1;
            btnTaiKhoan.Image = accountAvatarImage;
            btnTaiKhoan.ImageAlign = HorizontalAlignment.Center;
            btnTaiKhoan.ImageSize = new Size(34, 34);
        }

        private void TaiLaiMenuBenTrai()
        {
            flpMenu.SuspendLayout();

            menuButtons.Clear();
            groupHeaderButtons.Clear();
            groupWrappers.Clear();
            groupChildPanels.Clear();
            groupTitles.Clear();
            menuToGroupMap.Clear();
            groupToKeysMap.Clear();
            flpMenu.Controls.Clear();

            ThemNutMenuDon("home");
            ThemNhomMenu("nhomPhong", "Quản lý phòng", "phong", "loaiphong", "tang");
            ThemNhomMenu("nhomKhachHang", "Khách hàng", "khachhang", "loaikhach");
            ThemNhomMenu("nhomLuuTru", "Lưu trú", "datphong", "nhanphong", "traphong");
            ThemNhomMenu("nhomDichVu", "Dịch vụ", "dichvu", "sudungdichvu");
            ThemNhomMenu("nhomThanhToan", "Thanh toán", "hoadon", "thanhtoan");
            ThemNhomMenu("nhomHeThong", "Hệ thống", "nhanvien", "chucvu", "taikhoan", "vaitro");

            flpMenu.ResumeLayout(true);

            if (!menuButtons.ContainsKey(currentMenuKey))
            {
                currentMenuKey = menuButtons.Keys.FirstOrDefault() ?? "home";
            }

            DamBaoNhomDangChonDuocMo();
            CapNhatThongTinTrang();
            CapNhatTrangThaiMenu();
            CapNhatChieuRongMenu();
            VietnameseTextNormalizer.NormalizeControlTree(this);
        }

        private void ThemNutMenuDon(string key)
        {
            MenuDefinition? definition = LayMenuTheoKey(key);
            if (definition == null || (!isAdmin && definition.AdminOnly))
            {
                return;
            }

            Guna2Button button = TaoNutMenu(definition, false);
            button.Margin = new Padding(0, 0, 0, KhoangCachGiuaCacNut);
            button.Click += (_, _) => HienThiModule(definition.Key);

            menuButtons[definition.Key] = button;
            flpMenu.Controls.Add(button);
        }

        private void ThemNhomMenu(string groupId, string title, params string[] itemKeys)
        {
            List<MenuDefinition> definitions = itemKeys
                .Select(LayMenuTheoKey)
                .Where(x => x != null && (isAdmin || !x.AdminOnly))
                .Cast<MenuDefinition>()
                .ToList();

            if (definitions.Count == 0)
            {
                return;
            }

            groupTitles[groupId] = title;
            groupToKeysMap[groupId] = definitions.Select(x => x.Key).ToList();

            if (!groupExpandedStates.ContainsKey(groupId))
            {
                groupExpandedStates[groupId] = true;
            }

            Panel wrapper = new Panel
            {
                BackColor = Color.Transparent,
                Margin = new Padding(0, 0, 0, KhoangCachGiuaCacNut),
                Padding = Padding.Empty,
                Size = new Size(TinhChieuRongMenu(), ChieuCaoNutMenu)
            };

            Guna2Button headerButton = TaoNutNhom(groupId, title);
            headerButton.Location = new Point(0, 0);
            headerButton.Click += (_, _) => DaoTrangThaiNhom(groupId);

            Panel childPanel = new Panel
            {
                BackColor = Color.Transparent,
                Location = new Point(0, ChieuCaoNutMenu + KhoangCachGiuaNutVaNhomCon),
                Padding = Padding.Empty,
                Visible = groupExpandedStates[groupId]
            };

            int top = 0;
            foreach (MenuDefinition definition in definitions)
            {
                Guna2Button childButton = TaoNutMenu(definition, true);
                childButton.Location = new Point(LeTraiNutCon, top);
                childButton.Click += (_, _) => HienThiModule(definition.Key);

                menuButtons[definition.Key] = childButton;
                menuToGroupMap[definition.Key] = groupId;
                childPanel.Controls.Add(childButton);

                top += ChieuCaoNutCon + KhoangCachGiuaCacNutCon;
            }

            headerButton.Size = new Size(wrapper.Width, ChieuCaoNutMenu);
            childPanel.Size = new Size(wrapper.Width, Math.Max(0, top - KhoangCachGiuaCacNutCon));

            wrapper.Controls.Add(childPanel);
            wrapper.Controls.Add(headerButton);

            groupWrappers[groupId] = wrapper;
            groupHeaderButtons[groupId] = headerButton;
            groupChildPanels[groupId] = childPanel;

            flpMenu.Controls.Add(wrapper);
            CapNhatKichThuocNhom(groupId);
        }

        private Guna2Button TaoNutMenu(MenuDefinition definition, bool laNutCon)
        {
            Guna2Button button = new Guna2Button
            {
                Animated = true,
                BackColor = Color.Transparent,
                BorderColor = Color.FromArgb(225, 229, 235),
                BorderRadius = laNutCon ? 12 : 14,
                BorderThickness = 1,
                Cursor = Cursors.Hand,
                FillColor = Color.White,
                Font = new Font("Segoe UI", laNutCon ? 9.75F : 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(31, 41, 55),
                Margin = Padding.Empty,
                Padding = new Padding(laNutCon ? 18 : 16, 0, 16, 0),
                Size = new Size(220, laNutCon ? ChieuCaoNutCon : ChieuCaoNutMenu),
                Tag = definition.Key,
                Text = definition.Text,
                TextAlign = HorizontalAlignment.Left
            };

            button.HoverState.BorderColor = Color.FromArgb(147, 197, 253);
            button.HoverState.FillColor = Color.FromArgb(239, 246, 255);
            button.HoverState.ForeColor = Color.FromArgb(29, 78, 216);

            return button;
        }

        private Guna2Button TaoNutNhom(string groupId, string title)
        {
            Guna2Button button = new Guna2Button
            {
                Animated = true,
                BackColor = Color.Transparent,
                BorderColor = Color.FromArgb(225, 229, 235),
                BorderRadius = 14,
                BorderThickness = 1,
                Cursor = Cursors.Hand,
                FillColor = Color.FromArgb(249, 250, 251),
                Font = new Font("Segoe UI", 10.25F, FontStyle.Bold),
                ForeColor = Color.FromArgb(17, 24, 39),
                Margin = Padding.Empty,
                Padding = new Padding(16, 0, 16, 0),
                Size = new Size(220, ChieuCaoNutMenu),
                Tag = groupId,
                Text = title,
                TextAlign = HorizontalAlignment.Left
            };

            button.HoverState.BorderColor = Color.FromArgb(209, 213, 219);
            button.HoverState.FillColor = Color.FromArgb(243, 244, 246);
            button.HoverState.ForeColor = Color.FromArgb(17, 24, 39);

            return button;
        }

        private void DaoTrangThaiNhom(string groupId)
        {
            groupExpandedStates[groupId] = !groupExpandedStates.TryGetValue(groupId, out bool expanded) || !expanded;
            CapNhatKichThuocNhom(groupId);
            CapNhatTrangThaiMenu();
        }

        private void CapNhatKichThuocNhom(string groupId)
        {
            if (!groupWrappers.TryGetValue(groupId, out Panel? wrapper) ||
                !groupHeaderButtons.TryGetValue(groupId, out Guna2Button? headerButton) ||
                !groupChildPanels.TryGetValue(groupId, out Panel? childPanel))
            {
                return;
            }

            bool expanded = groupExpandedStates.TryGetValue(groupId, out bool state) && state;
            int width = wrapper.Width;
            int childWidth = Math.Max(160, width - LeTraiNutCon);
            int top = 0;

            foreach (Control control in childPanel.Controls)
            {
                control.Location = new Point(LeTraiNutCon, top);
                control.Size = new Size(childWidth, ChieuCaoNutCon);
                top += ChieuCaoNutCon + KhoangCachGiuaCacNutCon;
            }

            int childHeight = top > 0 ? top - KhoangCachGiuaCacNutCon : 0;

            headerButton.Location = new Point(0, 0);
            headerButton.Size = new Size(width, ChieuCaoNutMenu);

            childPanel.Location = new Point(0, ChieuCaoNutMenu + KhoangCachGiuaNutVaNhomCon);
            childPanel.Size = new Size(width, expanded ? childHeight : 0);
            childPanel.Visible = expanded;

            wrapper.Height = expanded && childHeight > 0
                ? ChieuCaoNutMenu + KhoangCachGiuaNutVaNhomCon + childHeight
                : ChieuCaoNutMenu;

            CapNhatTieuDeNutNhom(groupId);
        }

        private void CapNhatTieuDeNutNhom(string groupId)
        {
            if (!groupHeaderButtons.TryGetValue(groupId, out Guna2Button? button) ||
                !groupTitles.TryGetValue(groupId, out string? title))
            {
                return;
            }

            bool expanded = groupExpandedStates.TryGetValue(groupId, out bool state) && state;
            button.Text = expanded ? $"v  {title}" : $">  {title}";
        }

        private void DamBaoNhomDangChonDuocMo()
        {
            if (!menuToGroupMap.TryGetValue(currentMenuKey, out string? groupId))
            {
                return;
            }

            groupExpandedStates[groupId] = true;
            CapNhatKichThuocNhom(groupId);
        }

        private void CapNhatTrangThaiMenu()
        {
            foreach ((string key, Guna2Button button) in menuButtons)
            {
                bool dangChon = string.Equals(key, currentMenuKey, StringComparison.OrdinalIgnoreCase);
                button.FillColor = dangChon ? Color.FromArgb(29, 126, 229) : Color.White;
                button.ForeColor = dangChon ? Color.White : Color.FromArgb(31, 41, 55);
                button.BorderColor = dangChon ? Color.FromArgb(29, 126, 229) : Color.FromArgb(225, 229, 235);
            }

            foreach ((string groupId, Guna2Button button) in groupHeaderButtons)
            {
                bool expanded = groupExpandedStates.TryGetValue(groupId, out bool state) && state;
                bool containsSelectedItem = groupToKeysMap.TryGetValue(groupId, out List<string>? keys) &&
                                            keys.Any(key => string.Equals(key, currentMenuKey, StringComparison.OrdinalIgnoreCase));

                button.FillColor = containsSelectedItem
                    ? Color.FromArgb(239, 246, 255)
                    : expanded
                        ? Color.FromArgb(249, 250, 251)
                        : Color.White;

                button.BorderColor = containsSelectedItem
                    ? Color.FromArgb(147, 197, 253)
                    : Color.FromArgb(225, 229, 235);

                button.ForeColor = containsSelectedItem
                    ? Color.FromArgb(29, 78, 216)
                    : Color.FromArgb(17, 24, 39);

                CapNhatTieuDeNutNhom(groupId);
            }
        }

        private void CapNhatThongTinTrang()
        {
            MenuDefinition definition = menuDefinitions.FirstOrDefault(x => x.Key == currentMenuKey) ?? menuDefinitions[0];
            lbTieuDeTrang.Text = definition.Text;
            lbMoTaTrang.Text = definition.Description;
        }

        private MenuDefinition? LayMenuTheoKey(string key)
        {
            return menuDefinitions.FirstOrDefault(x => x.Key.Equals(key, StringComparison.OrdinalIgnoreCase));
        }

        private int TinhChieuRongMenu()
        {
            int width = flpMenu.ClientSize.Width;
            if (width <= 0)
            {
                width = flpMenu.Width;
            }

            return Math.Max(220, width - 6);
        }

        private void CapNhatChieuRongMenu()
        {
            int menuWidth = TinhChieuRongMenu();

            foreach (Control control in flpMenu.Controls)
            {
                control.Width = menuWidth;
            }

            foreach (string groupId in groupWrappers.Keys.ToList())
            {
                CapNhatKichThuocNhom(groupId);
            }
        }

        private void flpMenu_SizeChanged(object? sender, EventArgs e)
        {
            CapNhatChieuRongMenu();
        }

        private void btnTaiKhoan_Click(object? sender, EventArgs e)
        {
            accountMenu.Show(btnTaiKhoan, new Point(0, btnTaiKhoan.Height));
        }

        private void DoiAnhDaiDien_Click(object? sender, EventArgs e)
        {
            if (SessionDangNhap.NhanVienId <= 0)
            {
                MessageBox.Show(
                    "Tài khoản hiện tại chưa liên kết với nhân viên nên chưa thể cập nhật ảnh đại diện.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            using OpenFileDialog dialog = new OpenFileDialog
            {
                Title = "Chọn ảnh đại diện",
                Filter = "Tệp ảnh|*.png;*.jpg;*.jpeg;*.bmp;*.gif",
                CheckFileExists = true,
                Multiselect = false
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            if (!AvatarStorageHelper.SaveAvatar(SessionDangNhap.NhanVienId, dialog.FileName, out string errorMessage))
            {
                MessageBox.Show(
                    VietnameseTextNormalizer.NormalizeText(errorMessage),
                    "Không thể lưu ảnh",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            ApDungThongTinNguoiDung();
            TaoMenuTaiKhoan();
            MessageBox.Show("Đã cập nhật ảnh đại diện.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void XoaAnhDaiDien_Click(object? sender, EventArgs e)
        {
            if (SessionDangNhap.NhanVienId <= 0)
            {
                return;
            }

            if (MessageBox.Show(
                "Bạn muốn xóa ảnh đại diện hiện tại?",
                "Xóa ảnh đại diện",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            if (!AvatarStorageHelper.DeleteAvatar(SessionDangNhap.NhanVienId, out string errorMessage))
            {
                MessageBox.Show(
                    VietnameseTextNormalizer.NormalizeText(errorMessage),
                    "Không thể xóa ảnh",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            ApDungThongTinNguoiDung();
            TaoMenuTaiKhoan();
            MessageBox.Show("Đã xóa ảnh đại diện.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void QuanLyTaiKhoan_Click(object? sender, EventArgs e)
        {
            HienThiModule("taikhoan");
        }

        private void DangXuat_Click(object? sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn muốn đăng xuất khỏi hệ thống?", "Đăng xuất", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            SessionDangNhap.XoaThongTin(true);
            Close();
        }

        private void HienThiModule(string key)
        {
            MenuDefinition definition = LayMenuTheoKey(key) ?? menuDefinitions[0];
            currentMenuKey = definition.Key;

            DamBaoNhomDangChonDuocMo();
            CapNhatThongTinTrang();
            CapNhatTrangThaiMenu();

            if (LaCheDoThietKe())
            {
                return;
            }

            if (currentChildForm != null)
            {
                currentChildForm.Close();
                currentChildForm.Dispose();
                currentChildForm = null;
            }

            try
            {
                currentChildForm = TaoFormTheoModule(definition.Key);
                currentChildForm.TopLevel = false;
                currentChildForm.FormBorderStyle = FormBorderStyle.None;
                currentChildForm.Dock = DockStyle.Fill;
                VietnameseTextNormalizer.NormalizeControlTree(currentChildForm);

                pnHost.Controls.Clear();
                pnHost.Controls.Add(currentChildForm);
                currentChildForm.Show();
                VietnameseTextNormalizer.NormalizeControlTree(currentChildForm);
            }
            catch (Exception ex)
            {
                pnHost.Controls.Clear();
                pnHost.Controls.Add(TaoBangThongBao(definition.Text, ex.Message));
            }
        }

        private Control TaoBangThongBao(string title, string message)
        {
            Guna2Panel panel = new Guna2Panel
            {
                BorderColor = Color.FromArgb(225, 229, 235),
                BorderRadius = 18,
                BorderThickness = 1,
                Dock = DockStyle.Fill,
                FillColor = Color.White,
                Padding = new Padding(28)
            };

            Label lblTitle = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Color.FromArgb(17, 24, 39),
                Location = new Point(28, 28),
                Text = title
            };

            Label lblMessage = new Label
            {
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(107, 114, 128),
                Location = new Point(31, 82),
                Size = new Size(820, 120),
                Text = $"Không thể tải nội dung của màn hình này.{Environment.NewLine}{message}"
            };

            panel.Controls.Add(lblMessage);
            panel.Controls.Add(lblTitle);
            return panel;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            accountAvatarImage?.Dispose();
            accountAvatarImage = null;
            base.OnFormClosed(e);
        }

        private Form TaoFormTheoModule(string key)
        {
            return key switch
            {
                "home" => new frmDashboardModule(HienThiModule),
                "phong" => new frmPhongModule(isAdmin),
                "loaiphong" => new frmLoaiPhongPage(TaoFormLoaiPhong),
                "tang" => new frmTangPage(TaoFormTang),
                "khachhang" => new frmKhachHangPage(TaoFormKhachHang),
                "loaikhach" => new frmLoaiKhachPage(TaoFormLoaiKhach),
                "datphong" => new frmDatPhongPage(TaoFormDatPhong),
                "nhanphong" => new frmNhanPhongPage(TaoFormNhanPhong),
                "traphong" => new frmTraPhongPage(TaoFormTraPhong),
                "dichvu" => new frmDichVuPage(TaoFormDichVu),
                "sudungdichvu" => new frmSuDungDichVuPage(TaoFormSuDungDichVu),
                "hoadon" => new frmHoaDonPage(TaoFormHoaDon),
                "thanhtoan" => new frmThanhToanPage(TaoFormThanhToan),
                "nhanvien" => new frmNhanVienPage(TaoFormNhanVien),
                "chucvu" => new frmChucVuPage(TaoFormChucVu),
                "taikhoan" => new frmTaiKhoanPage(TaoFormTaiKhoan),
                "vaitro" => new frmVaiTroPage(TaoFormVaiTro),
                _ => new frmDashboardModule(HienThiModule)
            };
        }

        private sealed class MenuDefinition
        {
            public MenuDefinition(string key, string text, string description, bool adminOnly)
            {
                Key = key;
                Text = text;
                Description = description;
                AdminOnly = adminOnly;
            }

            public string Key { get; }
            public string Text { get; }
            public string Description { get; }
            public bool AdminOnly { get; }
        }
    }
}




