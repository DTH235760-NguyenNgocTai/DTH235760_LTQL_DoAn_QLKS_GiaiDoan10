using Guna.UI2.WinForms;
using QLKS.Data.Entities.Nhom_Phong;
using QLKS.Enums;
using QLKS.Helpes;
using QLKS.Services.Nhom_Phong;
using QLKS.UserControls;

namespace QLKS.Forms.Modules
{
    public class frmPhongModule : Form
    {
        private readonly bool isAdmin;
        private readonly List<Phong> danhSachPhong = new List<Phong>();

        private FlowLayoutPanel flpPhong = null!;
        private FlowLayoutPanel flpThongKe = null!;
        private Label lbTrangThai = null!;
        private Guna2TextBox txtTimKiem = null!;
        private ComboBox cboLoaiPhong = null!;
        private ComboBox cboTang = null!;
        private ComboBox cboTrangThai = null!;
        private Guna2Button btnSua = null!;
        private Guna2Button btnXoa = null!;
        private Guna2Button btnXacNhanDon = null!;

        private Phong? phongDangChon;

        public frmPhongModule()
            : this(true)
        {
        }

        public frmPhongModule(bool isAdmin = true)
        {
            this.isAdmin = isAdmin;

            FormBorderStyle = FormBorderStyle.None;
            TopLevel = false;
            BackColor = Color.FromArgb(241, 245, 249);
            Padding = new Padding(24);

            KhoiTaoGiaoDien();
            VietnameseTextNormalizer.NormalizeControlTree(this);
            Load += frmPhongModule_Load;
        }

        private void frmPhongModule_Load(object? sender, EventArgs e)
        {
            if (DesignTimeHelper.IsInDesignMode(this))
            {
                TaiBoLocMau();
                TaiDuLieuPhongMau();
                return;
            }

            TaiBoLoc();
            TaiDuLieuPhong();
        }

        private void KhoiTaoGiaoDien()
        {
            TableLayoutPanel root = new TableLayoutPanel
            {
                BackColor = Color.Transparent,
                ColumnCount = 1,
                Dock = DockStyle.Fill,
                RowCount = 1
            };
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            TableLayoutPanel body = new TableLayoutPanel
            {
                BackColor = Color.Transparent,
                ColumnCount = 2,
                Dock = DockStyle.Fill,
                RowCount = 1
            };
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));

            body.Controls.Add(TaoCardDanhSach(), 0, 0);
            body.Controls.Add(TaoCardTongQuan(), 1, 0);

            root.Controls.Add(body, 0, 0);
            Controls.Add(root);
        }

        private Control TaoCardDanhSach()
        {
            Guna2Panel card = ModuleUiFactory.CreateCardPanel();
            card.Dock = DockStyle.Fill;

            Panel topBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 112
            };

            Label lblTitle = new Label
            {
                Dock = DockStyle.Top,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                Height = 32,
                Text = "Danh s\u00E1ch ph\u00F2ng"
            };

            FlowLayoutPanel flpActions = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 72,
                AutoScroll = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true
            };

            txtTimKiem = new Guna2TextBox
            {
                BorderColor = Color.FromArgb(203, 213, 225),
                BorderRadius = 14,
                Font = new Font("Segoe UI", 9.5F),
                PlaceholderText = "T\u00ECm s\u1ED1 ph\u00F2ng, lo\u1EA1i ph\u00F2ng...",
                Size = new Size(190, 40),
                Margin = new Padding(0, 0, 12, 8)
            };
            txtTimKiem.TextChanged += (_, _) => TaiDuLieuPhong();

            cboLoaiPhong = TaoComboBox(150);
            cboLoaiPhong.SelectedIndexChanged += (_, _) => TaiDuLieuPhong();

            cboTang = TaoComboBox(110);
            cboTang.SelectedIndexChanged += (_, _) => TaiDuLieuPhong();

            cboTrangThai = TaoComboBox(150);
            cboTrangThai.SelectedIndexChanged += (_, _) => TaiDuLieuPhong();

            flpActions.Controls.Add(txtTimKiem);
            flpActions.Controls.Add(cboLoaiPhong);
            flpActions.Controls.Add(cboTang);
            flpActions.Controls.Add(cboTrangThai);

            if (isAdmin)
            {
                flpActions.Controls.Add(TaoButton("Thêm", ModuleUiFactory.GetAccentColor("phong"), (_, _) => LuuPhong(null)));
                btnSua = TaoButton("Sửa", Color.FromArgb(59, 130, 246), (_, _) => SuaPhongDangChon());
                btnXoa = TaoButton("Xóa", Color.FromArgb(239, 68, 68), (_, _) => XoaPhongDangChon());
                flpActions.Controls.Add(btnSua);
                flpActions.Controls.Add(btnXoa);
            }

            btnXacNhanDon = TaoButton("Đã dọn", Color.FromArgb(14, 165, 233), (_, _) => XacNhanDaDonPhong(), 108);
            flpActions.Controls.Add(btnXacNhanDon);
            flpActions.Controls.Add(TaoButton("L\u00E0m m\u1EDBi", Color.FromArgb(30, 41, 59), (_, _) => TaiDuLieuPhong(), 112));

            lbTrangThai = new Label
            {
                Dock = DockStyle.Top,
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(100, 116, 139),
                Height = 28
            };

            flpPhong = ModuleUiFactory.CreateFlowPanel();
            flpPhong.Padding = new Padding(0, 12, 0, 0);

            topBar.Controls.Add(flpActions);
            topBar.Controls.Add(lblTitle);

            card.Controls.Add(flpPhong);
            card.Controls.Add(lbTrangThai);
            card.Controls.Add(topBar);
            return card;
        }

        private Control TaoCardTongQuan()
        {
            Guna2Panel card = ModuleUiFactory.CreateCardPanel();
            card.Dock = DockStyle.Fill;

            Label lblTitle = new Label
            {
                Dock = DockStyle.Top,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                Height = 40,
                Text = "Tổng quan phòng"
            };

            flpThongKe = ModuleUiFactory.CreateFlowPanel(true);

            card.Controls.Add(flpThongKe);
            card.Controls.Add(lblTitle);
            return card;
        }

        private void TaiBoLoc()
        {
            List<ComboOption<int?>> loaiPhongOptions = new List<ComboOption<int?>>
            {
                new ComboOption<int?>(null, "Tất cả loại")
            };
            loaiPhongOptions.AddRange(
                new LoaiPhongService().LayDanhSachChoComboBox()
                    .Select(x => new ComboOption<int?>(x.LoaiPhongId, x.TenLoaiPhong)));

            cboLoaiPhong.DataSource = loaiPhongOptions;
            cboLoaiPhong.DisplayMember = nameof(ComboOption<int?>.Text);
            cboLoaiPhong.ValueMember = nameof(ComboOption<int?>.Value);

            List<ComboOption<int?>> tangOptions = new List<ComboOption<int?>>
            {
                new ComboOption<int?>(null, "Tất cả tầng")
            };
            tangOptions.AddRange(
                new TangService().LayDanhSachChoComboBox()
                    .Select(x => new ComboOption<int?>(x.TangId, $"Tầng {x.SoTang}")));

            cboTang.DataSource = tangOptions;
            cboTang.DisplayMember = nameof(ComboOption<int?>.Text);
            cboTang.ValueMember = nameof(ComboOption<int?>.Value);

            List<ComboOption<TrangThaiPhong?>> trangThaiOptions = new List<ComboOption<TrangThaiPhong?>>
            {
                new ComboOption<TrangThaiPhong?>(null, "Tất cả trạng thái")
            };
            trangThaiOptions.AddRange(
                Enum.GetValues<TrangThaiPhong>()
                    .Select(x => new ComboOption<TrangThaiPhong?>(x, ModuleUiFactory.GetEnumText(x))));

            cboTrangThai.DataSource = trangThaiOptions;
            cboTrangThai.DisplayMember = nameof(ComboOption<TrangThaiPhong?>.Text);
            cboTrangThai.ValueMember = nameof(ComboOption<TrangThaiPhong?>.Value);
        }

        private void TaiBoLocMau()
        {
            cboLoaiPhong.DataSource = new List<ComboOption<int?>>
            {
                new(null, "Tất cả loại"),
                new(1, "Standard"),
                new(2, "VIP")
            };
            cboLoaiPhong.DisplayMember = nameof(ComboOption<int?>.Text);
            cboLoaiPhong.ValueMember = nameof(ComboOption<int?>.Value);

            cboTang.DataSource = new List<ComboOption<int?>>
            {
                new(null, "Tất cả tầng"),
                new(1, "Tầng 1"),
                new(2, "Tầng 2")
            };
            cboTang.DisplayMember = nameof(ComboOption<int?>.Text);
            cboTang.ValueMember = nameof(ComboOption<int?>.Value);

            cboTrangThai.DataSource = new List<ComboOption<TrangThaiPhong?>>
            {
                new(null, "Tất cả trạng thái"),
                new(TrangThaiPhong.Trong, ModuleUiFactory.GetEnumText(TrangThaiPhong.Trong)),
                new(TrangThaiPhong.DangDat, ModuleUiFactory.GetEnumText(TrangThaiPhong.DangDat)),
                new(TrangThaiPhong.DangO, ModuleUiFactory.GetEnumText(TrangThaiPhong.DangO)),
                new(TrangThaiPhong.DangDon, ModuleUiFactory.GetEnumText(TrangThaiPhong.DangDon))
            };
            cboTrangThai.DisplayMember = nameof(ComboOption<TrangThaiPhong?>.Text);
            cboTrangThai.ValueMember = nameof(ComboOption<TrangThaiPhong?>.Value);
        }

        private void TaiDuLieuPhong()
        {
            flpPhong.Controls.Clear();
            flpThongKe.Controls.Clear();

            try
            {
                PhongService service = new PhongService();
                string keyword = txtTimKiem?.Text.Trim() ?? string.Empty;
                int? loaiPhongId = cboLoaiPhong.SelectedItem is ComboOption<int?> loaiPhong ? loaiPhong.Value : null;
                int? tangId = cboTang.SelectedItem is ComboOption<int?> tang ? tang.Value : null;
                TrangThaiPhong? trangThai = cboTrangThai.SelectedItem is ComboOption<TrangThaiPhong?> trangThaiOption ? trangThaiOption.Value : null;

                danhSachPhong.Clear();
                danhSachPhong.AddRange(service.TimKiemPhong(keyword, loaiPhongId, tangId, trangThai));

                if (phongDangChon != null)
                {
                    phongDangChon = danhSachPhong.FirstOrDefault(x => x.PhongId == phongDangChon.PhongId);
                }

                foreach (Phong phong in danhSachPhong)
                {
                    ucPhong item = new ucPhong
                    {
                        Margin = new Padding(0, 0, 16, 16)
                    };
                    item.GanDuLieu(phong);
                    item.DatChon(phongDangChon?.PhongId == phong.PhongId);
                    DangKySuKienChon(item, phong);
                    flpPhong.Controls.Add(item);
                }

                CapNhatThongKe();
                CapNhatTrangThaiChon();
            }
            catch (Exception ex)
            {
                lbTrangThai.Text = $"Không thể tải phòng: {ex.Message}";
                flpPhong.Controls.Add(TaoPhongMau("001", "VIP", 2, TrangThaiPhong.Trong));
                flpPhong.Controls.Add(TaoPhongMau("002", "VIP", 2, TrangThaiPhong.DangDat));
                flpPhong.Controls.Add(TaoPhongMau("003", "VIP", 2, TrangThaiPhong.DangO));
                flpThongKe.Controls.Add(ModuleUiFactory.CreateStatCard(new ModuleStatItem("Kết nối CSDL", "Lỗi", "Đang hiển thị dữ liệu mẫu"), ModuleUiFactory.GetAccentColor("phong")));
            }
        }

        private void DangKySuKienChon(ucPhong item, Phong phong)
        {
            item.Click += (_, _) => ChonPhong(phong);

            foreach (Control control in item.Controls)
            {
                control.Click += (_, _) => ChonPhong(phong);
            }
        }

        private void ChonPhong(Phong phong)
        {
            phongDangChon = phong;

            foreach (ucPhong item in flpPhong.Controls.OfType<ucPhong>())
            {
                item.DatChon(item.DuLieuPhong?.PhongId == phong.PhongId);
            }

            CapNhatTrangThaiChon();
        }

        private void CapNhatThongKe()
        {
            flpThongKe.Controls.Clear();
            flpThongKe.Controls.Add(ModuleUiFactory.CreateStatCard(new ModuleStatItem("Tổng số phòng", danhSachPhong.Count.ToString(), "Tất cả phòng theo bộ lọc"), ModuleUiFactory.GetAccentColor("phong")));
            flpThongKe.Controls.Add(ModuleUiFactory.CreateStatCard(new ModuleStatItem("Ph\u00F2ng tr\u1ED1ng", danhSachPhong.Count(x => x.TrangThai == TrangThaiPhong.Trong).ToString(), "S\u1EB5n s\u00E0ng nh\u1EADn kh\u00E1ch"), Color.FromArgb(16, 185, 129)));
            flpThongKe.Controls.Add(ModuleUiFactory.CreateStatCard(new ModuleStatItem("Đang ở", danhSachPhong.Count(x => x.TrangThai == TrangThaiPhong.DangO).ToString(), "Khách đang lưu trú"), Color.FromArgb(239, 68, 68)));
            flpThongKe.Controls.Add(ModuleUiFactory.CreateStatCard(new ModuleStatItem("Đang đặt", danhSachPhong.Count(x => x.TrangThai == TrangThaiPhong.DangDat).ToString(), "Chờ check-in"), Color.FromArgb(245, 158, 11)));
            flpThongKe.Controls.Add(ModuleUiFactory.CreateStatCard(new ModuleStatItem("\u0110ang d\u1ECDn", danhSachPhong.Count(x => x.TrangThai == TrangThaiPhong.DangDon).ToString(), "Ch\u1EDD x\u00E1c nh\u1EADn d\u1ECDn xong"), Color.FromArgb(14, 165, 233)));
            flpThongKe.Controls.Add(ModuleUiFactory.CreateStatCard(new ModuleStatItem("B\u1EA3o tr\u00EC", danhSachPhong.Count(x => x.TrangThai == TrangThaiPhong.BaoTri).ToString(), "T\u1EA1m ng\u01B0ng khai th\u00E1c"), Color.FromArgb(100, 116, 139)));
        }

        private void CapNhatTrangThaiChon()
        {
            if (phongDangChon == null)
            {
                lbTrangThai.Text = $"\u0110ang hi\u1EC3n th\u1ECB {danhSachPhong.Count} ph\u00F2ng. Ch\u1ECDn 1 ph\u00F2ng \u0111\u1EC3 thao t\u00E1c.";
                if (btnSua != null) btnSua.Enabled = false;
                if (btnXoa != null) btnXoa.Enabled = false;
                btnXacNhanDon.Enabled = false;
                return;
            }

            lbTrangThai.Text = $"Đang chọn phòng {phongDangChon.SoPhong} - {phongDangChon.LoaiPhong.TenLoaiPhong} - {ModuleUiFactory.GetEnumText(phongDangChon.TrangThai)}.";
            if (btnSua != null) btnSua.Enabled = isAdmin;
            if (btnXoa != null) btnXoa.Enabled = isAdmin;
            btnXacNhanDon.Enabled = phongDangChon.TrangThai == TrangThaiPhong.DangDon;
        }

        private void SuaPhongDangChon()
        {
            if (phongDangChon == null)
            {
                MessageBox.Show("Vui l\u00F2ng ch\u1ECDn ph\u00F2ng c\u1EA7n s\u1EEDa.", "Th\u00F4ng b\u00E1o", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            LuuPhong(phongDangChon);
        }

        private void XoaPhongDangChon()
        {
            if (phongDangChon == null)
            {
                MessageBox.Show("Vui l\u00F2ng ch\u1ECDn ph\u00F2ng c\u1EA7n x\u00F3a.", "Th\u00F4ng b\u00E1o", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show($"X\u00F3a ph\u00F2ng {phongDangChon.SoPhong}?", "X\u00E1c nh\u1EADn", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            bool thanhCong = new PhongService().XoaPhong(phongDangChon.PhongId);
            if (!thanhCong)
            {
                MessageBox.Show("Kh\u00F4ng th\u1EC3 x\u00F3a ph\u00F2ng. Ph\u00F2ng c\u00F3 th\u1EC3 \u0111ang \u0111\u1EB7t, \u0111ang \u1EDF ho\u1EB7c vi ph\u1EA1m r\u00E0ng bu\u1ED9c nghi\u1EC7p v\u1EE5.", "Kh\u00F4ng th\u00E0nh c\u00F4ng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            phongDangChon = null;
            TaiDuLieuPhong();
            MessageBox.Show("Đã xóa phòng.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void XacNhanDaDonPhong()
        {
            if (phongDangChon == null)
            {
                MessageBox.Show("Vui l\u00F2ng ch\u1ECDn ph\u00F2ng c\u1EA7n x\u00E1c nh\u1EADn \u0111\u00E3 d\u1ECDn.", "Th\u00F4ng b\u00E1o", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            bool thanhCong = new PhongService().XacNhanDaDonPhong(phongDangChon.PhongId);
            if (!thanhCong)
            {
                MessageBox.Show("Kh\u00F4ng th\u1EC3 x\u00E1c nh\u1EADn \u0111\u00E3 d\u1ECDn ph\u00F2ng. Ph\u00F2ng ph\u1EA3i \u0111ang \u1EDF tr\u1EA1ng th\u00E1i \u0110ang d\u1ECDn.", "Kh\u00F4ng th\u00E0nh c\u00F4ng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            TaiDuLieuPhong();
            MessageBox.Show("\u0110\u00E3 x\u00E1c nh\u1EADn ph\u00F2ng d\u1ECDn xong.", "Th\u00E0nh c\u00F4ng", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void LuuPhong(Phong? existing)
        {
            List<ModuleEditorOption> loaiPhongOptions = new LoaiPhongService().LayDanhSachChoComboBox()
                .Select(x => new ModuleEditorOption(x.LoaiPhongId, x.TenLoaiPhong))
                .ToList();

            List<ModuleEditorOption> tangOptions = new TangService().LayDanhSachChoComboBox()
                .Select(x => new ModuleEditorOption(x.TangId, $"Tầng {x.SoTang}"))
                .ToList();

            List<ModuleEditorField> fields = new List<ModuleEditorField>
            {
                new("SoPhong", "Số phòng", ModuleEditorFieldType.Text) { Required = true, Value = existing?.SoPhong },
                new("LoaiPhongId", "Loại phòng", ModuleEditorFieldType.Option) { Required = true, Value = existing?.LoaiPhongId ?? loaiPhongOptions.FirstOrDefault()?.Value, Options = loaiPhongOptions },
                new("TangId", "Tầng", ModuleEditorFieldType.Option) { Required = true, Value = existing?.TangId ?? tangOptions.FirstOrDefault()?.Value, Options = tangOptions },
                new("TrangThai", "Trạng thái", ModuleEditorFieldType.Option)
                {
                    Required = true,
                    Value = existing?.TrangThai ?? TrangThaiPhong.Trong,
                    Options = Enum.GetValues<TrangThaiPhong>()
                        .Select(x => new ModuleEditorOption(x, ModuleUiFactory.GetEnumText(x)))
                        .ToList()
                },
                new("HinhAnh", "\u0110\u01B0\u1EDDng d\u1EABn h\u00ECnh", ModuleEditorFieldType.Text) { Value = existing?.HinhAnh }
            };

            using frmModuleEditor dialog = new frmModuleEditor(
                existing == null ? "Thêm phòng" : "Sửa phòng",
                "Cập nhật thông tin phòng, loại phòng, tầng và trạng thái hiện tại.",
                ModuleUiFactory.GetAccentColor("phong"),
                fields);

            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            Phong entity = new Phong
            {
                PhongId = existing?.PhongId ?? 0,
                SoPhong = dialog.Values["SoPhong"]?.ToString()?.Trim() ?? string.Empty,
                LoaiPhongId = Convert.ToInt32(dialog.Values["LoaiPhongId"]),
                TangId = Convert.ToInt32(dialog.Values["TangId"]),
                TrangThai = dialog.Values["TrangThai"] is TrangThaiPhong trangThai ? trangThai : TrangThaiPhong.Trong,
                HinhAnh = string.IsNullOrWhiteSpace(dialog.Values["HinhAnh"]?.ToString()) ? null : dialog.Values["HinhAnh"]?.ToString()?.Trim()
            };

            PhongService service = new PhongService();
            bool thanhCong = existing == null ? service.ThemPhong(entity) : service.SuaPhong(entity);

            if (!thanhCong)
            {
                MessageBox.Show("Kh\u00F4ng th\u1EC3 l\u01B0u ph\u00F2ng. Ki\u1EC3m tra tr\u00F9ng s\u1ED1 ph\u00F2ng, lo\u1EA1i ph\u00F2ng, t\u1EA7ng v\u00E0 c\u00E1c r\u00E0ng bu\u1ED9c nghi\u1EC7p v\u1EE5.", "Kh\u00F4ng th\u00E0nh c\u00F4ng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            TaiDuLieuPhong();
            MessageBox.Show(existing == null ? "Đã thêm phòng." : "Đã cập nhật phòng.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private static ComboBox TaoComboBox(int width)
        {
            return new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5F),
                Size = new Size(width, 40),
                Margin = new Padding(0, 0, 12, 8)
            };
        }

        private static Guna2Button TaoButton(string text, Color color, EventHandler onClick, int width = 102)
        {
            Guna2Button button = new Guna2Button
            {
                BorderRadius = 12,
                FillColor = color,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.White,
                Size = new Size(width, 40),
                Margin = new Padding(0, 0, 12, 8),
                Text = text
            };
            button.Click += onClick;
            return button;
        }

        private static ucPhong TaoPhongMau(string soPhong, string loaiPhong, int soNguoi, TrangThaiPhong trangThai)
        {
            ucPhong item = new ucPhong
            {
                Margin = new Padding(0, 0, 16, 16)
            };
            item.GanDuLieu(soPhong, loaiPhong, soNguoi, trangThai);
            return item;
        }

        private void TaiDuLieuPhongMau()
        {
            flpPhong.Controls.Clear();
            flpThongKe.Controls.Clear();

            flpPhong.Controls.Add(TaoPhongMau("001", "VIP", 2, TrangThaiPhong.Trong));
            flpPhong.Controls.Add(TaoPhongMau("002", "VIP", 2, TrangThaiPhong.DangDat));
            flpPhong.Controls.Add(TaoPhongMau("003", "VIP", 2, TrangThaiPhong.DangO));

            flpThongKe.Controls.Add(ModuleUiFactory.CreateStatCard(new ModuleStatItem("Tổng số phòng", "3", "Tất cả phòng theo bộ lọc"), ModuleUiFactory.GetAccentColor("phong")));
            flpThongKe.Controls.Add(ModuleUiFactory.CreateStatCard(new ModuleStatItem("Ph\u00F2ng tr\u1ED1ng", "1", "S\u1EB5n s\u00E0ng nh\u1EADn kh\u00E1ch"), Color.FromArgb(16, 185, 129)));
            flpThongKe.Controls.Add(ModuleUiFactory.CreateStatCard(new ModuleStatItem("Đang ở", "1", "Khách đang lưu trú"), Color.FromArgb(239, 68, 68)));
            flpThongKe.Controls.Add(ModuleUiFactory.CreateStatCard(new ModuleStatItem("Đang đặt", "1", "Chờ check-in"), Color.FromArgb(245, 158, 11)));
            flpThongKe.Controls.Add(ModuleUiFactory.CreateStatCard(new ModuleStatItem("\u0110ang d\u1ECDn", "0", "Ch\u1EDD x\u00E1c nh\u1EADn"), Color.FromArgb(14, 165, 233)));

            lbTrangThai.Text = "\u0110ang xem giao di\u1EC7n m\u1EABu c\u1EE7a m\u00E0n h\u00ECnh ph\u00F2ng trong Designer.";
            if (btnSua != null) btnSua.Enabled = false;
            if (btnXoa != null) btnXoa.Enabled = false;
            btnXacNhanDon.Enabled = false;
        }

        private sealed class ComboOption<T>
        {
            public ComboOption(T value, string text)
            {
                Value = value;
                Text = text;
            }

            public T Value { get; }
            public string Text { get; }
        }
    }
}




