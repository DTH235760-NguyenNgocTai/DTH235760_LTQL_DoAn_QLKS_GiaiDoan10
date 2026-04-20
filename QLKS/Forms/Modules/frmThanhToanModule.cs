using Guna.UI2.WinForms;
using QLKS.Data.Entities.Nhom_HoaDon_ThanhToan;
using QLKS.Enums;
using QLKS.Helpes;
using QLKS.Services.Nhom_HoaDon_ThanhToan;

namespace QLKS.Forms.Modules
{
    public class frmThanhToanModule : Form
    {
        private readonly bool isAdmin;
        private readonly BindingSource hoaDonBindingSource = new();
        private readonly BindingSource lichSuBindingSource = new();
        private readonly List<ThanhToanHoaDonRow> tatCaHoaDons = new();
        private readonly List<ThanhToanLichSuRow> lichSuThanhToans = new();

        private Guna2DataGridView dgvHoaDon = null!;
        private Guna2DataGridView dgvLichSu = null!;
        private Guna2TextBox txtTimKiem = null!;
        private Guna2Button btnThuTien = null!;
        private Guna2Button btnSuaGiaoDich = null!;
        private Guna2Button btnXoaGiaoDich = null!;
        private Label lbTrangThaiHoaDon = null!;
        private Label lbTrangThaiLichSu = null!;
        private Label lbMaHoaDon = null!;
        private Label lbKhachHang = null!;
        private Label lbTongThanhToan = null!;
        private Label lbDaThanhToan = null!;
        private Label lbConLai = null!;
        private Label lbTrangThai = null!;

        private int? hoaDonDangChonId;
        private int? thanhToanDangChonId;
        private bool dangDongBoDuLieu;

        public frmThanhToanModule()
            : this(true)
        {
        }

        public frmThanhToanModule(bool isAdmin = true)
        {
            this.isAdmin = isAdmin;

            FormBorderStyle = FormBorderStyle.None;
            TopLevel = false;
            BackColor = Color.FromArgb(241, 245, 249);
            Padding = new Padding(24);

            KhoiTaoGiaoDien();
            VietnameseTextNormalizer.NormalizeControlTree(this);
            Load += frmThanhToanModule_Load;
        }

        private void frmThanhToanModule_Load(object? sender, EventArgs e)
        {
            if (DesignTimeHelper.IsInDesignMode(this))
            {
                TaiDuLieuMau();
                return;
            }

            TaiDuLieu();
        }

        private void KhoiTaoGiaoDien()
        {
            TableLayoutPanel root = new TableLayoutPanel
            {
                BackColor = Color.Transparent,
                ColumnCount = 2,
                Dock = DockStyle.Fill,
                RowCount = 1
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));

            TableLayoutPanel rightLayout = new TableLayoutPanel
            {
                BackColor = Color.Transparent,
                ColumnCount = 1,
                Dock = DockStyle.Fill,
                RowCount = 2
            };
            rightLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 230F));
            rightLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            root.Controls.Add(TaoCardHoaDon(), 0, 0);
            rightLayout.Controls.Add(TaoCardTongQuan(), 0, 0);
            rightLayout.Controls.Add(TaoCardLichSu(), 0, 1);
            root.Controls.Add(rightLayout, 1, 0);

            Controls.Add(root);
        }

        private Control TaoCardHoaDon()
        {
            Guna2Panel card = ModuleUiFactory.CreateCardPanel();
            card.Dock = DockStyle.Fill;

            Panel topBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 88
            };

            Label lblTitle = new Label
            {
                Dock = DockStyle.Top,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                Height = 34,
                Text = "Danh s\u00E1ch h\u00F3a \u0111\u01A1n thanh to\u00E1n"
            };

            Panel actionBar = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 54
            };

            txtTimKiem = new Guna2TextBox
            {
                BorderColor = Color.FromArgb(203, 213, 225),
                BorderRadius = 14,
                Font = new Font("Segoe UI", 9.5F),
                PlaceholderText = "T\u00ECm m\u00E3 h\u00F3a \u0111\u01A1n, kh\u00E1ch h\u00E0ng...",
                Location = new Point(0, 6),
                Size = new Size(260, 40)
            };
            txtTimKiem.TextChanged += (_, _) => ApDungLocHoaDon();

            btnThuTien = TaoButton("Thu tiền", ModuleUiFactory.GetAccentColor("thanhtoan"), (_, _) => ThuTienHoaDonDangChon(), 112);
            btnThuTien.Location = new Point(276, 6);

            Guna2Button btnLamMoi = TaoButton("L\u00E0m m\u1EDBi", Color.FromArgb(30, 41, 59), (_, _) => TaiDuLieu(hoaDonDangChonId, thanhToanDangChonId), 112);
            btnLamMoi.Location = new Point(398, 6);

            actionBar.Controls.Add(txtTimKiem);
            actionBar.Controls.Add(btnThuTien);
            actionBar.Controls.Add(btnLamMoi);

            lbTrangThaiHoaDon = new Label
            {
                Dock = DockStyle.Top,
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(100, 116, 139),
                Height = 28
            };

            dgvHoaDon = ModuleUiFactory.CreateGrid();
            dgvHoaDon.DataSource = hoaDonBindingSource;
            dgvHoaDon.SelectionChanged += dgvHoaDon_SelectionChanged;

            topBar.Controls.Add(actionBar);
            topBar.Controls.Add(lblTitle);

            card.Controls.Add(dgvHoaDon);
            card.Controls.Add(lbTrangThaiHoaDon);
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
                Height = 34,
                Text = "Th\u00F4ng tin h\u00F3a \u0111\u01A1n"
            };

            TableLayoutPanel infoTable = new TableLayoutPanel
            {
                ColumnCount = 1,
                Dock = DockStyle.Fill,
                Padding = new Padding(0, 8, 0, 0),
                RowCount = 6
            };

            for (int i = 0; i < 6; i++)
            {
                infoTable.RowStyles.Add(new RowStyle(SizeType.Percent, 16.66F));
            }

            lbMaHoaDon = TaoLabelThongTin("M\u00E3 h\u00F3a \u0111\u01A1n: Ch\u01B0a ch\u1ECDn");
            lbKhachHang = TaoLabelThongTin("Kh\u00E1ch h\u00E0ng: -");
            lbTongThanhToan = TaoLabelThongTin("Tổng thanh toán: 0");
            lbDaThanhToan = TaoLabelThongTin("\u0110\u00E3 thanh to\u00E1n: 0");
            lbConLai = TaoLabelThongTin("C\u00F2n l\u1EA1i: 0");
            lbTrangThai = TaoLabelThongTin("Trạng thái: -");

            infoTable.Controls.Add(lbMaHoaDon, 0, 0);
            infoTable.Controls.Add(lbKhachHang, 0, 1);
            infoTable.Controls.Add(lbTongThanhToan, 0, 2);
            infoTable.Controls.Add(lbDaThanhToan, 0, 3);
            infoTable.Controls.Add(lbConLai, 0, 4);
            infoTable.Controls.Add(lbTrangThai, 0, 5);

            card.Controls.Add(infoTable);
            card.Controls.Add(lblTitle);
            return card;
        }

        private Control TaoCardLichSu()
        {
            Guna2Panel card = ModuleUiFactory.CreateCardPanel();
            card.Dock = DockStyle.Fill;

            Panel topBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 88
            };

            Label lblTitle = new Label
            {
                Dock = DockStyle.Top,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                Height = 34,
                Text = "Lịch sử giao dịch"
            };

            Panel actionBar = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 54
            };

            btnSuaGiaoDich = TaoButton("Sửa GD", Color.FromArgb(59, 130, 246), (_, _) => SuaGiaoDichDangChon());
            btnSuaGiaoDich.Location = new Point(0, 6);

            btnXoaGiaoDich = TaoButton("Xóa GD", Color.FromArgb(239, 68, 68), (_, _) => XoaGiaoDichDangChon());
            btnXoaGiaoDich.Location = new Point(114, 6);
            btnXoaGiaoDich.Visible = isAdmin;

            actionBar.Controls.Add(btnSuaGiaoDich);
            actionBar.Controls.Add(btnXoaGiaoDich);

            lbTrangThaiLichSu = new Label
            {
                Dock = DockStyle.Top,
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(100, 116, 139),
                Height = 28
            };

            dgvLichSu = ModuleUiFactory.CreateGrid();
            dgvLichSu.DataSource = lichSuBindingSource;
            dgvLichSu.SelectionChanged += dgvLichSu_SelectionChanged;

            topBar.Controls.Add(actionBar);
            topBar.Controls.Add(lblTitle);

            card.Controls.Add(dgvLichSu);
            card.Controls.Add(lbTrangThaiLichSu);
            card.Controls.Add(topBar);
            return card;
        }

        private void TaiDuLieu(int? hoaDonIdUuTien = null, int? thanhToanIdUuTien = null)
        {
            try
            {
                List<ThanhToanHoaDonRow> danhSach = new HoaDonService().LayDanhSach()
                    .Where(x => x.TrangThai != TrangThaiHoaDon.DaHuy)
                    .Select(x =>
                    {
                        decimal daThanhToan = x.ThanhToans.Sum(tt => tt.SoTien);
                        decimal conLai = x.TongThanhToan - daThanhToan;
                        if (conLai < 0)
                        {
                            conLai = 0;
                        }

                        return new ThanhToanHoaDonRow(
                            x.HoaDonId,
                            x.MaHoaDon,
                            x.KhachHang.HoTen,
                            x.NgayLap,
                            x.TongThanhToan,
                            daThanhToan,
                            conLai,
                            x.TrangThai);
                    })
                    .OrderBy(x => x.ConLai == 0)
                    .ThenByDescending(x => x.NgayLap)
                    .ToList();

                tatCaHoaDons.Clear();
                tatCaHoaDons.AddRange(danhSach);

                ApDungLocHoaDon(hoaDonIdUuTien, thanhToanIdUuTien);
            }
            catch (Exception ex)
            {
                tatCaHoaDons.Clear();
                hoaDonBindingSource.DataSource = tatCaHoaDons;
                lichSuThanhToans.Clear();
                lichSuBindingSource.DataSource = lichSuThanhToans;

                lbTrangThaiHoaDon.Text = $"Kh\u00F4ng th\u1EC3 t\u1EA3i h\u00F3a \u0111\u01A1n: {ex.Message}";
                lbTrangThaiLichSu.Text = "Ch\u01B0a c\u00F3 l\u1ECBch s\u1EED giao d\u1ECBch.";
                CapNhatThongTinHoaDon(null);
                CapNhatTrangThaiNut();
            }
        }

        private void ApDungLocHoaDon(int? hoaDonIdUuTien = null, int? thanhToanIdUuTien = null)
        {
            string keyword = txtTimKiem?.Text.Trim() ?? string.Empty;
            IEnumerable<ThanhToanHoaDonRow> query = tatCaHoaDons;

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query = query.Where(x =>
                    x.MaHoaDon.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    x.KhachHang.Contains(keyword, StringComparison.OrdinalIgnoreCase));
            }

            List<ThanhToanHoaDonRow> filtered = query.ToList();
            dangDongBoDuLieu = true;
            hoaDonBindingSource.DataSource = filtered;
            lbTrangThaiHoaDon.Text = $"\u0110ang hi\u1EC3n th\u1ECB {filtered.Count}/{tatCaHoaDons.Count} h\u00F3a \u0111\u01A1n.";

            ThanhToanHoaDonRow? canChon = filtered.FirstOrDefault(x => x.HoaDonId == hoaDonIdUuTien)
                ?? filtered.FirstOrDefault(x => x.HoaDonId == hoaDonDangChonId)
                ?? filtered.FirstOrDefault(x => x.ConLai > 0)
                ?? filtered.FirstOrDefault();

            try
            {
                ChonDongTheoHoaDon(canChon?.HoaDonId, thanhToanIdUuTien);
            }
            finally
            {
                dangDongBoDuLieu = false;
            }
        }

        private void ChonDongTheoHoaDon(int? hoaDonId, int? thanhToanIdUuTien = null)
        {
            if (!hoaDonId.HasValue)
            {
                hoaDonDangChonId = null;
                lichSuThanhToans.Clear();
                lichSuBindingSource.DataSource = lichSuThanhToans;
                lbTrangThaiLichSu.Text = "Kh\u00F4ng c\u00F3 h\u00F3a \u0111\u01A1n \u0111\u1EC3 hi\u1EC3n th\u1ECB l\u1ECBch s\u1EED.";
                CapNhatThongTinHoaDon(null);
                CapNhatTrangThaiNut();
                return;
            }

            foreach (DataGridViewRow row in dgvHoaDon.Rows)
            {
                if (row.DataBoundItem is ThanhToanHoaDonRow item && item.HoaDonId == hoaDonId.Value)
                {
                    DataGridViewCell? firstVisibleCell = row.Cells.Cast<DataGridViewCell>().FirstOrDefault(cell => cell.Visible);
                    if (firstVisibleCell != null)
                    {
                        dgvHoaDon.CurrentCell = firstVisibleCell;
                    }

                    row.Selected = true;
                    hoaDonDangChonId = item.HoaDonId;
                    TaiLichSuThanhToan(thanhToanIdUuTien);
                    return;
                }
            }

            hoaDonDangChonId = null;
            TaiLichSuThanhToan();
        }

        private void TaiLichSuThanhToan(int? thanhToanIdUuTien = null)
        {
            lichSuThanhToans.Clear();

            if (!hoaDonDangChonId.HasValue)
            {
                lichSuBindingSource.DataSource = lichSuThanhToans;
                lbTrangThaiLichSu.Text = "Ch\u1ECDn h\u00F3a \u0111\u01A1n \u0111\u1EC3 xem l\u1ECBch s\u1EED giao d\u1ECBch.";
                CapNhatThongTinHoaDon(null);
                CapNhatTrangThaiNut();
                return;
            }

            try
            {
                ThanhToanService service = new ThanhToanService();
                lichSuThanhToans.AddRange(service.LayDanhSachTheoHoaDon(hoaDonDangChonId.Value)
                    .Select(x => new ThanhToanLichSuRow(
                        x.ThanhToanId,
                        x.SoTien,
                        x.PhuongThucThanhToan,
                        x.ThoiGianThanhToan,
                        x.MaGiaoDich,
                        x.GhiChu)));

                dangDongBoDuLieu = true;
                lichSuBindingSource.DataSource = null;
                lichSuBindingSource.DataSource = lichSuThanhToans;
                lbTrangThaiLichSu.Text = lichSuThanhToans.Count == 0
                    ? "H\u00F3a \u0111\u01A1n n\u00E0y ch\u01B0a c\u00F3 giao d\u1ECBch thanh to\u00E1n."
                    : $"\u0110ang hi\u1EC3n th\u1ECB {lichSuThanhToans.Count} giao d\u1ECBch.";

                ThanhToanHoaDonRow? hoaDon = LayHoaDonDangChon();
                CapNhatThongTinHoaDon(hoaDon);

                ThanhToanLichSuRow? canChon = lichSuThanhToans.FirstOrDefault(x => x.ThanhToanId == thanhToanIdUuTien)
                    ?? lichSuThanhToans.FirstOrDefault(x => x.ThanhToanId == thanhToanDangChonId)
                    ?? lichSuThanhToans.FirstOrDefault();

                try
                {
                    ChonDongTheoThanhToan(canChon?.ThanhToanId);
                }
                finally
                {
                    dangDongBoDuLieu = false;
                }
            }
            catch (Exception ex)
            {
                dangDongBoDuLieu = false;
                lichSuBindingSource.DataSource = lichSuThanhToans;
                lbTrangThaiLichSu.Text = $"Kh\u00F4ng th\u1EC3 t\u1EA3i l\u1ECBch s\u1EED: {ex.Message}";
                CapNhatTrangThaiNut();
            }
        }

        private void ChonDongTheoThanhToan(int? thanhToanId)
        {
            thanhToanDangChonId = thanhToanId;

            if (!thanhToanId.HasValue)
            {
                dgvLichSu.ClearSelection();
                CapNhatTrangThaiNut();
                return;
            }

            foreach (DataGridViewRow row in dgvLichSu.Rows)
            {
                if (row.DataBoundItem is ThanhToanLichSuRow item && item.ThanhToanId == thanhToanId.Value)
                {
                    DataGridViewCell? firstVisibleCell = row.Cells.Cast<DataGridViewCell>().FirstOrDefault(cell => cell.Visible);
                    if (firstVisibleCell != null)
                    {
                        dgvLichSu.CurrentCell = firstVisibleCell;
                    }

                    row.Selected = true;
                    thanhToanDangChonId = item.ThanhToanId;
                    CapNhatTrangThaiNut();
                    return;
                }
            }

            CapNhatTrangThaiNut();
        }

        private void dgvHoaDon_SelectionChanged(object? sender, EventArgs e)
        {
            if (dangDongBoDuLieu)
            {
                return;
            }

            ThanhToanHoaDonRow? hoaDon = LayHoaDonDangChon();
            hoaDonDangChonId = hoaDon?.HoaDonId;
            thanhToanDangChonId = null;
            TaiLichSuThanhToan();
        }

        private void dgvLichSu_SelectionChanged(object? sender, EventArgs e)
        {
            if (dangDongBoDuLieu)
            {
                return;
            }

            ThanhToanLichSuRow? giaoDich = LayGiaoDichDangChon();
            thanhToanDangChonId = giaoDich?.ThanhToanId;
            CapNhatTrangThaiNut();
        }

        private void ThuTienHoaDonDangChon()
        {
            ThanhToanHoaDonRow? hoaDon = LayHoaDonDangChon();
            if (hoaDon == null)
            {
                MessageBox.Show("Vui l\u00F2ng ch\u1ECDn h\u00F3a \u0111\u01A1n tr\u01B0\u1EDBc khi thu ti\u1EC1n.", "Th\u00F4ng b\u00E1o", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (hoaDon.ConLai <= 0)
            {
                MessageBox.Show("H\u00F3a \u0111\u01A1n n\u00E0y \u0111\u00E3 thanh to\u00E1n xong, kh\u00F4ng c\u00F2n s\u1ED1 ti\u1EC1n c\u1EA7n thu.", "Th\u00F4ng b\u00E1o", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            List<ModuleEditorField> fields = new List<ModuleEditorField>
            {
                new("ThongTinHoaDon", "Hóa đơn", ModuleEditorFieldType.Text)
                {
                    Value = $"{hoaDon.MaHoaDon} - {hoaDon.KhachHang}",
                    ReadOnly = true
                },
                new("ConLai", "S\u1ED1 ti\u1EC1n c\u00F2n l\u1EA1i", ModuleEditorFieldType.Decimal)
                {
                    Value = hoaDon.ConLai,
                    ReadOnly = true,
                    Maximum = Math.Max(hoaDon.ConLai, 1)
                },
                new("SoTien", "Số tiền thu", ModuleEditorFieldType.Decimal)
                {
                    Required = true,
                    Value = hoaDon.ConLai,
                    Minimum = 1,
                    Maximum = Math.Max(hoaDon.ConLai, 1),
                    Increment = 1_000
                },
                new("PhuongThuc", "Phương thức", ModuleEditorFieldType.Option)
                {
                    Required = true,
                    Value = PhuongThucThanhToan.TienMat,
                    Options = TaoEnumOptions<PhuongThucThanhToan>()
                },
                new("ThoiGian", "Thời gian thanh toán", ModuleEditorFieldType.DateTime)
                {
                    Required = true,
                    Value = DateTime.Now
                },
                new("MaGiaoDich", "Mã giao dịch", ModuleEditorFieldType.Text) { Value = string.Empty },
                new("GhiChu", "Ghi ch\u00FA", ModuleEditorFieldType.MultilineText) { Value = string.Empty }
            };

            using frmModuleEditor dialog = new frmModuleEditor(
                "Thu ti\u1EC1n h\u00F3a \u0111\u01A1n",
                "Nh\u1EADp th\u00F4ng tin giao d\u1ECBch thanh to\u00E1n cho h\u00F3a \u0111\u01A1n \u0111ang ch\u1ECDn.",
                ModuleUiFactory.GetAccentColor("thanhtoan"),
                fields);

            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            ThanhToan entity = new ThanhToan
            {
                HoaDonId = hoaDon.HoaDonId,
                SoTien = Convert.ToDecimal(dialog.Values["SoTien"]),
                PhuongThucThanhToan = (PhuongThucThanhToan)dialog.Values["PhuongThuc"]!,
                ThoiGianThanhToan = (DateTime)dialog.Values["ThoiGian"]!,
                MaGiaoDich = NullIfEmpty(dialog.Values["MaGiaoDich"]?.ToString()),
                GhiChu = NullIfEmpty(dialog.Values["GhiChu"]?.ToString())
            };

            bool thanhCong = new ThanhToanService().ThemThanhToan(entity);
            if (!thanhCong)
            {
                MessageBox.Show("Kh\u00F4ng th\u1EC3 ghi nh\u1EADn thanh to\u00E1n. Vui l\u00F2ng ki\u1EC3m tra s\u1ED1 ti\u1EC1n, tr\u1EA1ng th\u00E1i h\u00F3a \u0111\u01A1n ho\u1EB7c r\u00E0ng bu\u1ED9c nghi\u1EC7p v\u1EE5.", "Kh\u00F4ng th\u00E0nh c\u00F4ng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("\u0110\u00E3 ghi nh\u1EADn thanh to\u00E1n.", "Th\u00E0nh c\u00F4ng", MessageBoxButtons.OK, MessageBoxIcon.Information);
            TaiDuLieu(hoaDon.HoaDonId);
        }

        private void SuaGiaoDichDangChon()
        {
            ThanhToanHoaDonRow? hoaDon = LayHoaDonDangChon();
            ThanhToanLichSuRow? giaoDich = LayGiaoDichDangChon();

            if (hoaDon == null || giaoDich == null)
            {
                MessageBox.Show("Vui l\u00F2ng ch\u1ECDn giao d\u1ECBch c\u1EA7n s\u1EEDa.", "Th\u00F4ng b\u00E1o", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            List<ModuleEditorField> fields = new List<ModuleEditorField>
            {
                new("ThongTinHoaDon", "Hóa đơn", ModuleEditorFieldType.Text)
                {
                    Value = $"{hoaDon.MaHoaDon} - {hoaDon.KhachHang}",
                    ReadOnly = true
                },
                new("SoTien", "Số tiền", ModuleEditorFieldType.Decimal)
                {
                    Required = true,
                    Value = giaoDich.SoTien,
                    Minimum = 1,
                    Maximum = Math.Max(hoaDon.TongThanhToan, 1),
                    Increment = 1_000
                },
                new("PhuongThuc", "Phương thức", ModuleEditorFieldType.Option)
                {
                    Required = true,
                    Value = giaoDich.PhuongThucThanhToan,
                    Options = TaoEnumOptions<PhuongThucThanhToan>()
                },
                new("ThoiGian", "Thời gian thanh toán", ModuleEditorFieldType.DateTime)
                {
                    Required = true,
                    Value = giaoDich.ThoiGianThanhToan
                },
                new("MaGiaoDich", "Mã giao dịch", ModuleEditorFieldType.Text) { Value = giaoDich.MaGiaoDich ?? string.Empty },
                new("GhiChu", "Ghi ch\u00FA", ModuleEditorFieldType.MultilineText) { Value = giaoDich.GhiChu ?? string.Empty }
            };

            using frmModuleEditor dialog = new frmModuleEditor(
                "S\u1EEDa giao d\u1ECBch thanh to\u00E1n",
                "C\u1EADp nh\u1EADt l\u1EA1i th\u00F4ng tin giao d\u1ECBch c\u1EE7a h\u00F3a \u0111\u01A1n \u0111ang ch\u1ECDn.",
                ModuleUiFactory.GetAccentColor("thanhtoan"),
                fields);

            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            ThanhToan entity = new ThanhToan
            {
                ThanhToanId = giaoDich.ThanhToanId,
                HoaDonId = hoaDon.HoaDonId,
                SoTien = Convert.ToDecimal(dialog.Values["SoTien"]),
                PhuongThucThanhToan = (PhuongThucThanhToan)dialog.Values["PhuongThuc"]!,
                ThoiGianThanhToan = (DateTime)dialog.Values["ThoiGian"]!,
                MaGiaoDich = NullIfEmpty(dialog.Values["MaGiaoDich"]?.ToString()),
                GhiChu = NullIfEmpty(dialog.Values["GhiChu"]?.ToString())
            };

            bool thanhCong = new ThanhToanService().SuaThanhToan(entity);
            if (!thanhCong)
            {
                MessageBox.Show("Kh\u00F4ng th\u1EC3 c\u1EADp nh\u1EADt giao d\u1ECBch. Vui l\u00F2ng ki\u1EC3m tra s\u1ED1 ti\u1EC1n c\u00F2n l\u1EA1i v\u00E0 r\u00E0ng bu\u1ED9c nghi\u1EC7p v\u1EE5.", "Kh\u00F4ng th\u00E0nh c\u00F4ng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("\u0110\u00E3 c\u1EADp nh\u1EADt giao d\u1ECBch thanh to\u00E1n.", "Th\u00E0nh c\u00F4ng", MessageBoxButtons.OK, MessageBoxIcon.Information);
            TaiDuLieu(hoaDon.HoaDonId, giaoDich.ThanhToanId);
        }

        private void XoaGiaoDichDangChon()
        {
            if (!isAdmin)
            {
                return;
            }

            ThanhToanHoaDonRow? hoaDon = LayHoaDonDangChon();
            ThanhToanLichSuRow? giaoDich = LayGiaoDichDangChon();

            if (hoaDon == null || giaoDich == null)
            {
                MessageBox.Show("Vui l\u00F2ng ch\u1ECDn giao d\u1ECBch c\u1EA7n x\u00F3a.", "Th\u00F4ng b\u00E1o", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult result = MessageBox.Show(
                $"X\u00F3a giao d\u1ECBch thanh to\u00E1n c\u1EE7a h\u00F3a \u0111\u01A1n '{hoaDon.MaHoaDon}'?",
                "X\u00E1c nh\u1EADn",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
            {
                return;
            }

            bool thanhCong = new ThanhToanService().XoaThanhToan(giaoDich.ThanhToanId);
            if (!thanhCong)
            {
                MessageBox.Show("Kh\u00F4ng th\u1EC3 x\u00F3a giao d\u1ECBch thanh to\u00E1n.", "Kh\u00F4ng th\u00E0nh c\u00F4ng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("\u0110\u00E3 x\u00F3a giao d\u1ECBch thanh to\u00E1n.", "Th\u00E0nh c\u00F4ng", MessageBoxButtons.OK, MessageBoxIcon.Information);
            TaiDuLieu(hoaDon.HoaDonId);
        }

        private void TaiDuLieuMau()
        {
            tatCaHoaDons.Clear();
            tatCaHoaDons.Add(new ThanhToanHoaDonRow(1, "HD20260420001", "Nguyen Van A", DateTime.Today.AddHours(-2), 2_500_000, 0, 2_500_000, TrangThaiHoaDon.ChuaThanhToan));
            tatCaHoaDons.Add(new ThanhToanHoaDonRow(2, "HD20260419002", "Tran Thi B", DateTime.Today.AddDays(-1), 3_000_000, 1_000_000, 2_000_000, TrangThaiHoaDon.ThanhToanMotPhan));
            tatCaHoaDons.Add(new ThanhToanHoaDonRow(3, "HD20260418003", "Le Van C", DateTime.Today.AddDays(-2), 1_800_000, 1_800_000, 0, TrangThaiHoaDon.ThanhToanThanhCong));

            txtTimKiem.Text = string.Empty;
            hoaDonBindingSource.DataSource = tatCaHoaDons.ToList();
            lbTrangThaiHoaDon.Text = "\u0110ang xem giao di\u1EC7n m\u1EABu c\u1EE7a module thanh to\u00E1n.";

            hoaDonDangChonId = 1;
            CapNhatThongTinHoaDon(tatCaHoaDons.First());

            lichSuThanhToans.Clear();
            lichSuThanhToans.Add(new ThanhToanLichSuRow(1, 1_000_000, PhuongThucThanhToan.TienMat, DateTime.Today.AddHours(-1), null, "Kh\u00E1ch thanh to\u00E1n \u0111\u1EE3t 1"));
            lichSuBindingSource.DataSource = lichSuThanhToans.ToList();
            lbTrangThaiLichSu.Text = "L\u1ECBch s\u1EED giao d\u1ECBch m\u1EABu trong Designer.";

            CapNhatTrangThaiNut();
        }

        private void CapNhatThongTinHoaDon(ThanhToanHoaDonRow? hoaDon)
        {
            if (hoaDon == null)
            {
                lbMaHoaDon.Text = "M\u00E3 h\u00F3a \u0111\u01A1n: Ch\u01B0a ch\u1ECDn";
                lbKhachHang.Text = "Kh\u00E1ch h\u00E0ng: -";
                lbTongThanhToan.Text = "Tổng thanh toán: 0";
                lbDaThanhToan.Text = "\u0110\u00E3 thanh to\u00E1n: 0";
                lbConLai.Text = "C\u00F2n l\u1EA1i: 0";
                lbTrangThai.Text = "Trạng thái: -";
                return;
            }

            lbMaHoaDon.Text = $"M\u00E3 h\u00F3a \u0111\u01A1n: {hoaDon.MaHoaDon}";
            lbKhachHang.Text = $"Kh\u00E1ch h\u00E0ng: {hoaDon.KhachHang}";
            lbTongThanhToan.Text = $"T\u1ED5ng thanh to\u00E1n: {hoaDon.TongThanhToan:N0}";
            lbDaThanhToan.Text = $"\u0110\u00E3 thanh to\u00E1n: {hoaDon.DaThanhToan:N0}";
            lbConLai.Text = $"C\u00F2n l\u1EA1i: {hoaDon.ConLai:N0}";
            lbTrangThai.Text = $"Tr\u1EA1ng th\u00E1i: {ModuleUiFactory.GetEnumText(hoaDon.TrangThai)}";
        }

        private void CapNhatTrangThaiNut()
        {
            ThanhToanHoaDonRow? hoaDon = LayHoaDonDangChon();
            ThanhToanLichSuRow? giaoDich = LayGiaoDichDangChon();

            btnThuTien.Enabled = hoaDon != null && hoaDon.ConLai > 0;
            btnSuaGiaoDich.Enabled = giaoDich != null;
            btnXoaGiaoDich.Enabled = isAdmin && giaoDich != null;
        }

        private ThanhToanHoaDonRow? LayHoaDonDangChon()
        {
            return LayDongDangChon<ThanhToanHoaDonRow>(dgvHoaDon, hoaDonBindingSource);
        }

        private ThanhToanLichSuRow? LayGiaoDichDangChon()
        {
            return LayDongDangChon<ThanhToanLichSuRow>(dgvLichSu, lichSuBindingSource);
        }

        private static TRow? LayDongDangChon<TRow>(DataGridView grid, BindingSource bindingSource)
            where TRow : class
        {
            try
            {
                if (!grid.IsDisposed)
                {
                    if (grid.CurrentRow?.DataBoundItem is TRow currentRow)
                    {
                        return currentRow;
                    }

                    if (grid.SelectedRows.Count > 0 && grid.SelectedRows[0].DataBoundItem is TRow selectedRow)
                    {
                        return selectedRow;
                    }
                }
            }
            catch
            {
            }

            return bindingSource.Current as TRow;
        }

        private static IReadOnlyList<ModuleEditorOption> TaoEnumOptions<T>() where T : struct, Enum
        {
            return Enum.GetValues<T>()
                .Select(x => new ModuleEditorOption(x, ModuleUiFactory.GetEnumText(x)))
                .ToList();
        }

        private static string? NullIfEmpty(string? value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }

        private static Label TaoLabelThongTin(string text)
        {
            return new Label
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Text = text,
                TextAlign = ContentAlignment.MiddleLeft
            };
        }

        private static Guna2Button TaoButton(string text, Color fillColor, EventHandler clickHandler, int width = 102)
        {
            Guna2Button button = new Guna2Button
            {
                Animated = true,
                BorderRadius = 12,
                FillColor = fillColor,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.White,
                Size = new Size(width, 40),
                Text = text
            };
            button.Click += clickHandler;
            return button;
        }
    }
}




