using System.Drawing.Drawing2D;
using System.Text.RegularExpressions;
using Guna.UI2.WinForms;

namespace QLKS.Forms.Modules
{
    public sealed record ModuleStatItem(string TieuDe, string GiaTri, string MoTa);
    public sealed record ModuleFeatureItem(string TieuDe, string MoTa);

    internal static class ModuleUiFactory
    {
        private static readonly Dictionary<string, string> FriendlyColumnHeaders = new(StringComparer.OrdinalIgnoreCase)
        {
            ["TenLoaiPhong"] = "Tên loại phòng",
            ["GiaCoBan"] = "Giá cơ bản",
            ["SoNguoiToiDa"] = "Số người tối đa",
            ["DienTich"] = "Diện tích (m2)",
            ["SoTang"] = "Số tầng",
            ["HoTen"] = "Họ tên",
            ["GioiTinh"] = "Giới tính",
            ["SoDienThoai"] = "Số điện thoại",
            ["CCCD"] = "CCCD",
            ["QuocTich"] = "Quốc tịch",
            ["LoaiKhach"] = "Loại khách",
            ["TenLoaiKhachHang"] = "Tên loại khách",
            ["TyLeUuDai"] = "Tỷ lệ ưu đãi (%)",
            ["MaDatPhong"] = "Mã đặt phòng",
            ["NgayDat"] = "Ng\u00E0y \u0111\u1EB7t",
            ["TienCoc"] = "Tiền cọc",
            ["TrangThai"] = "Trạng thái",
            ["SoPhong"] = "Số phòng",
            ["ThoiGianNhanDuKien"] = "Th\u1EDDi gian nh\u1EADn d\u1EF1 ki\u1EBFn",
            ["ThoiGianTraDuKien"] = "Th\u1EDDi gian tr\u1EA3 d\u1EF1 ki\u1EBFn",
            ["DonGia"] = "Đơn giá",
            ["MaDichVu"] = "Mã dịch vụ",
            ["TenDichVu"] = "Tên dịch vụ",
            ["DonViTinh"] = "Đơn vị tính",
            ["ConSuDung"] = "Còn sử dụng",
            ["Phong"] = "Phòng",
            ["DichVu"] = "Dịch vụ",
            ["SoLuong"] = "Số lượng",
            ["ThoiGianSuDung"] = "Thời gian sử dụng",
            ["DaLapHoaDon"] = "Đã lập hóa đơn",
            ["SoPhongDaTra"] = "S\u1ED1 ph\u00F2ng \u0111\u00E3 tr\u1EA3",
            ["MaHoaDon"] = "Mã hóa đơn",
            ["NgayLap"] = "Ngày lập",
            ["TongThanhToan"] = "Tổng thanh toán",
            ["DaThanhToan"] = "Đã thanh toán",
            ["ConLai"] = "Còn lại",
            ["SoTien"] = "Số tiền",
            ["PhuongThucThanhToan"] = "Phương thức thanh toán",
            ["ThoiGianThanhToan"] = "Thời gian thanh toán",
            ["MaGiaoDich"] = "Mã giao dịch",
            ["MaNhanVien"] = "Mã nhân viên",
            ["ChucVu"] = "Chức vụ",
            ["LuongCoBan"] = "Lương cơ bản",
            ["TrangThaiLamViec"] = "Trạng thái làm việc",
            ["TenDangNhap"] = "Tên đăng nhập",
            ["NhanVien"] = "Nhân viên",
            ["VaiTro"] = "Vai trò",
            ["LanDangNhapCuoi"] = "Lần đăng nhập cuối",
            ["GhiChu"] = "Ghi chú",
            ["TenChucVu"] = "Tên chức vụ",
            ["TenVaiTro"] = "Tên vai trò",
            ["MoTa"] = "Mô tả",
            ["KhachHang"] = "Khách hàng",
            ["MaNhanPhong"] = "Mã nhận phòng",
            ["ThoiGianNhanThucTe"] = "Thời gian nhận thực tế",
            ["Email"] = "Email"
        };

        private static readonly Dictionary<string, string> FriendlyEnumTexts = new(StringComparer.OrdinalIgnoreCase)
        {
            ["Trong"] = "Trống",
            ["DangDat"] = "Đang đặt",
            ["DangO"] = "Đang ở",
            ["DangDon"] = "Đang dọn",
            ["BaoTri"] = "Bảo trì",
            ["HoatDong"] = "Hoạt động",
            ["TamKhoa"] = "Tạm khóa",
            ["Nam"] = "Nam",
            ["Nu"] = "Nữ",
            ["Khac"] = "Khác",
            ["DaDat"] = "Đã đặt",
            ["DaNhan"] = "Đã nhận",
            ["DaTra"] = "Đã trả",
            ["DaHuy"] = "Đã hủy",
            ["ChuaThanhToan"] = "Chưa thanh toán",
            ["ThanhToanMotPhan"] = "Thanh toán một phần",
            ["ThanhToanThanhCong"] = "Thanh toán thành công",
            ["DangLam"] = "Đang làm",
            ["DaNghi"] = "Đã nghỉ",
            ["TienMat"] = "Tiền mặt",
            ["ChuyenKhoan"] = "Chuyển khoản"
        };

        public static Color GetAccentColor(string key)
        {
            return key switch
            {
                "phong" => Color.FromArgb(16, 185, 129),
                "loaiphong" => Color.FromArgb(6, 182, 212),
                "tang" => Color.FromArgb(99, 102, 241),
                "khachhang" => Color.FromArgb(249, 115, 22),
                "loaikhach" => Color.FromArgb(234, 88, 12),
                "datphong" => Color.FromArgb(245, 158, 11),
                "nhanphong" => Color.FromArgb(14, 165, 233),
                "traphong" => Color.FromArgb(239, 68, 68),
                "dichvu" => Color.FromArgb(168, 85, 247),
                "sudungdichvu" => Color.FromArgb(147, 51, 234),
                "hoadon" => Color.FromArgb(20, 184, 166),
                "thanhtoan" => Color.FromArgb(13, 148, 136),
                "nhanvien" => Color.FromArgb(236, 72, 153),
                "chucvu" => Color.FromArgb(219, 39, 119),
                "taikhoan" => Color.FromArgb(71, 85, 105),
                "vaitro" => Color.FromArgb(51, 65, 85),
                _ => Color.FromArgb(59, 130, 246)
            };
        }

        public static string GetIconText(string key)
        {
            return key switch
            {
                "phong" => "P",
                "loaiphong" => "LP",
                "tang" => "TG",
                "khachhang" => "KH",
                "loaikhach" => "LK",
                "datphong" => "DP",
                "nhanphong" => "NP",
                "traphong" => "TP",
                "dichvu" => "DV",
                "sudungdichvu" => "SD",
                "hoadon" => "HD",
                "thanhtoan" => "TT",
                "nhanvien" => "NV",
                "chucvu" => "CV",
                "taikhoan" => "TK",
                "vaitro" => "VT",
                _ => "TC"
            };
        }

        public static Guna2Panel CreateCardPanel(int borderRadius = 22)
        {
            return new Guna2Panel
            {
                BackColor = Color.Transparent,
                BorderColor = Color.FromArgb(226, 232, 240),
                BorderRadius = borderRadius,
                BorderThickness = 1,
                FillColor = Color.White,
                Padding = new Padding(20)
            };
        }

        public static FlowLayoutPanel CreateFlowPanel(bool topDown = false)
        {
            return new FlowLayoutPanel
            {
                AutoScroll = true,
                BackColor = Color.Transparent,
                Dock = DockStyle.Fill,
                FlowDirection = topDown ? FlowDirection.TopDown : FlowDirection.LeftToRight,
                Padding = new Padding(0, 4, 0, 0),
                WrapContents = !topDown
            };
        }

        public static Guna2Panel CreateBanner(string badge, string title, string description, Color accent)
        {
            Guna2Panel banner = CreateCardPanel(24);
            banner.Dock = DockStyle.Fill;
            banner.Padding = new Padding(26);

            Guna2Panel side = new Guna2Panel
            {
                BorderRadius = 18,
                Dock = DockStyle.Right,
                FillColor = Color.FromArgb(246, 248, 252),
                Padding = new Padding(18),
                Size = new Size(250, 0)
            };

            //Label sideTitle = new Label
            //{
            //    AutoSize = false,
            //    Dock = DockStyle.Top,
            //    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            //    ForeColor = Color.FromArgb(15, 23, 42),
            //    Height = 28,
            //    Text = "Sẵn sA�ng mở rộng"
            //};

            //Label sideText = new Label
            //{
            //    Dock = DockStyle.Fill,
            //    Font = new Font("Segoe UI", 9.5F),
            //    ForeColor = Color.FromArgb(71, 85, 105),
            //    Text = "Khung mãn hA�nh nA�y cA� thể nối tiếp với CRUD, tA�m kiếm và bA�o cA�o."
            //};

            //side.Controls.Add(sideText);
            //side.Controls.Add(sideTitle);

            Panel textPanel = new Panel { Dock = DockStyle.Fill };

            Guna2Panel badgePanel = new Guna2Panel
            {
                BorderRadius = 10,
                FillColor = accent,
                Location = new Point(0, 0),
                Size = new Size(128, 30)
            };

            Label badgeLabel = new Label
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = Color.White,
                Text = badge,
                TextAlign = ContentAlignment.MiddleCenter
            };
            badgePanel.Controls.Add(badgeLabel);

            Label lblTitle = new Label
            {
                AutoEllipsis = true,
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                Location = new Point(0, 42),
                Size = new Size(560, 50),
                Text = title
            };

            Label lblDescription = new Label
            {
                Font = new Font("Segoe UI", 10.5F),
                ForeColor = Color.FromArgb(71, 85, 105),
                Location = new Point(0, 96),
                Size = new Size(590, 52),
                Text = description
            };

            textPanel.Controls.Add(lblDescription);
            textPanel.Controls.Add(lblTitle);
            textPanel.Controls.Add(badgePanel);

            banner.Controls.Add(textPanel);
            banner.Controls.Add(side);
            return banner;
        }

        public static Guna2Panel CreateStatCard(ModuleStatItem item, Color accent)
        {
            Guna2Panel panel = CreateCardPanel(20);
            panel.Margin = new Padding(0, 0, 16, 16);
            panel.Size = new Size(252, 104);

            PictureBox icon = new PictureBox
            {
                Image = CreateIconBadge(GetShortCode(item.TieuDe), accent),
                Location = new Point(18, 18),
                Size = new Size(34, 34),
                SizeMode = PictureBoxSizeMode.CenterImage
            };

            Label lblValue = new Label
            {
                AutoSize = false,
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                Location = new Point(62, 14),
                Size = new Size(164, 34),
                Text = item.GiaTri
            };

            Label lblTitle = new Label
            {
                AutoSize = false,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(51, 65, 85),
                Location = new Point(62, 44),
                Size = new Size(164, 22),
                Text = item.TieuDe
            };

            Label lblDesc = new Label
            {
                AutoSize = false,
                Font = new Font("Segoe UI", 8.8F),
                ForeColor = Color.FromArgb(100, 116, 139),
                Location = new Point(18, 72),
                Size = new Size(210, 18),
                Text = item.MoTa
            };

            panel.Controls.Add(icon);
            panel.Controls.Add(lblValue);
            panel.Controls.Add(lblTitle);
            panel.Controls.Add(lblDesc);
            return panel;
        }

        public static Guna2Panel CreateFeatureCard(ModuleFeatureItem item, Color accent)
        {
            Guna2Panel panel = CreateCardPanel(20);
            panel.Margin = new Padding(0, 0, 16, 16);
            panel.Size = new Size(292, 136);

            PictureBox icon = new PictureBox
            {
                Image = CreateIconBadge(GetShortCode(item.TieuDe), accent),
                Location = new Point(18, 18),
                Size = new Size(38, 38),
                SizeMode = PictureBoxSizeMode.CenterImage
            };

            Label lblTitle = new Label
            {
                AutoSize = false,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                Location = new Point(68, 18),
                Size = new Size(196, 28),
                Text = item.TieuDe
            };

            Label lblDescription = new Label
            {
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(71, 85, 105),
                Location = new Point(18, 66),
                Size = new Size(250, 52),
                Text = item.MoTa
            };

            panel.Controls.Add(icon);
            panel.Controls.Add(lblTitle);
            panel.Controls.Add(lblDescription);
            return panel;
        }

        public static Guna2DataGridView CreateGrid()
        {
            Guna2DataGridView grid = new Guna2DataGridView
            {
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                ColumnHeadersHeight = 40,
                Dock = DockStyle.Fill,
                EnableHeadersVisualStyles = false,
                GridColor = Color.FromArgb(226, 232, 240),
                MultiSelect = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };

            grid.RowTemplate.Height = 36;
            grid.ThemeStyle.AlternatingRowsStyle.BackColor = Color.FromArgb(248, 250, 252);
            grid.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(15, 23, 42);
            grid.ThemeStyle.HeaderStyle.ForeColor = Color.White;
            grid.ThemeStyle.HeaderStyle.Height = 40;
            grid.ThemeStyle.RowsStyle.BackColor = Color.White;
            grid.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(15, 23, 42);
            grid.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            grid.ThemeStyle.RowsStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);

            grid.DataBindingComplete += (_, _) => ApplyGridMetadata(grid);
            grid.CellFormatting += Grid_CellFormatting;
            grid.DataError += Grid_DataError;
            return grid;
        }

        public static string GetEnumText<TEnum>(TEnum value) where TEnum : struct, Enum
        {
            return GetEnumText((Enum)(object)value);
        }

        public static string GetEnumText(Enum value)
        {
            string key = value.ToString();
            return FriendlyEnumTexts.TryGetValue(key, out string? text) ? text : SplitPascalCase(key);
        }

        public static void ApplyGridMetadata(DataGridView grid)
        {
            for (int i = 0; i < grid.Columns.Count; i++)
            {
                DataGridViewColumn column = grid.Columns[i];

                if (column is DataGridViewCheckBoxColumn)
                {
                    column = ReplaceCheckBoxColumn(grid, i);
                }

                if (column.Name.EndsWith("Id", StringComparison.OrdinalIgnoreCase))
                {
                    column.Visible = false;
                    continue;
                }

                column.HeaderText = GetColumnHeaderText(column.Name);

                if (IsMoneyColumn(column.Name) && IsNumericType(column.ValueType))
                {
                    column.DefaultCellStyle.Format = "N0";
                    column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                else if (column.Name.Contains("TyLe", StringComparison.OrdinalIgnoreCase) && IsNumericType(column.ValueType))
                {
                    column.DefaultCellStyle.Format = "N2";
                    column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                else if (IsNumericType(column.ValueType))
                {
                    column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
            }
        }

        public static string GetColumnHeaderText(string propertyName)
        {
            return FriendlyColumnHeaders.TryGetValue(propertyName, out string? text)
                ? text
                : SplitPascalCase(propertyName);
        }

        public static Bitmap CreateIconBadge(string text, Color accent)
        {
            Bitmap bitmap = new Bitmap(40, 40);

            using Graphics graphics = Graphics.FromImage(bitmap);
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.Clear(Color.Transparent);

            Rectangle rect = new Rectangle(1, 1, 38, 38);

            using GraphicsPath path = CreateRoundedPath(rect, 12);
            using SolidBrush brush = new SolidBrush(accent);
            using SolidBrush textBrush = new SolidBrush(Color.White);
            using Font font = new Font("Segoe UI", text.Length > 1 ? 10F : 12F, FontStyle.Bold, GraphicsUnit.Point);
            using StringFormat stringFormat = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            graphics.FillPath(brush, path);
            graphics.DrawString(text, font, textBrush, rect, stringFormat);
            return bitmap;
        }

        private static DataGridViewColumn ReplaceCheckBoxColumn(DataGridView grid, int index)
        {
            DataGridViewCheckBoxColumn sourceColumn = (DataGridViewCheckBoxColumn)grid.Columns[index];

            DataGridViewTextBoxColumn replacement = new DataGridViewTextBoxColumn
            {
                Name = sourceColumn.Name,
                DataPropertyName = sourceColumn.DataPropertyName,
                HeaderText = sourceColumn.HeaderText,
                ReadOnly = true,
                AutoSizeMode = sourceColumn.AutoSizeMode,
                FillWeight = sourceColumn.FillWeight,
                MinimumWidth = sourceColumn.MinimumWidth,
                Visible = sourceColumn.Visible,
                Frozen = sourceColumn.Frozen,
                SortMode = DataGridViewColumnSortMode.Automatic
            };

            int displayIndex = sourceColumn.DisplayIndex;
            grid.Columns.RemoveAt(index);
            grid.Columns.Insert(index, replacement);
            replacement.DisplayIndex = displayIndex;
            return replacement;
        }

        private static string GetShortCode(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return "QL";
            }

            string[] words = text.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (words.Length == 1)
            {
                return words[0].Length >= 2 ? words[0][..2].ToUpperInvariant() : words[0].ToUpperInvariant();
            }

            return $"{char.ToUpperInvariant(words[0][0])}{char.ToUpperInvariant(words[1][0])}";
        }

        private static void Grid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (sender is not DataGridView grid || e.RowIndex < 0 || e.ColumnIndex < 0 || e.Value == null)
            {
                return;
            }

            DataGridViewColumn column = grid.Columns[e.ColumnIndex];
            string columnName = column.Name;

            if (e.Value is Enum enumValue)
            {
                e.Value = GetEnumText(enumValue);
                e.FormattingApplied = true;
                return;
            }

            if (e.Value is bool booleanValue)
            {
                e.Value = booleanValue ? "C\u00F3" : "Kh\u00F4ng";
                e.FormattingApplied = true;
                return;
            }

            if (e.Value is DateTime dateTimeValue)
            {
                e.Value = IsDateOnlyColumn(columnName)
                    ? dateTimeValue.ToString("dd/MM/yyyy")
                    : dateTimeValue.ToString("dd/MM/yyyy");
                e.FormattingApplied = true;
            }
        }

        private static void Grid_DataError(object? sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
            e.Cancel = false;
        }

        private static bool IsMoneyColumn(string columnName)
        {
            return columnName.Contains("Gia", StringComparison.OrdinalIgnoreCase) ||
                   columnName.Contains("Tien", StringComparison.OrdinalIgnoreCase) ||
                   columnName.Contains("Luong", StringComparison.OrdinalIgnoreCase) ||
                   columnName.Contains("Tong", StringComparison.OrdinalIgnoreCase) ||
                   columnName.Contains("ThanhToan", StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsDateOnlyColumn(string columnName)
        {
            return columnName.StartsWith("Ngay", StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsNumericType(Type? valueType)
        {
            if (valueType == null)
            {
                return false;
            }

            Type actualType = Nullable.GetUnderlyingType(valueType) ?? valueType;
            return actualType == typeof(decimal) ||
                   actualType == typeof(double) ||
                   actualType == typeof(float) ||
                   actualType == typeof(int) ||
                   actualType == typeof(long) ||
                   actualType == typeof(short);
        }

        private static string SplitPascalCase(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return string.Empty;
            }

            return Regex.Replace(text, "([a-z0-9])([A-Z])", "$1 $2");
        }

        private static GraphicsPath CreateRoundedPath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int diameter = radius * 2;

            path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
            path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
            path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}


