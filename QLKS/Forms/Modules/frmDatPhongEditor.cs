using Guna.UI2.WinForms;
using QLKS.Data.Entities.Nhom_DatNhanTraPhong;
using QLKS.Data.Entities.Nhom_KhachHang;
using QLKS.Data.Entities.Nhom_Phong;
using QLKS.Helpes;
using QLKS.Services.Nhom_Dat_Nhan_TraPhong;
using QLKS.Services.Nhom_Khachhang;

namespace QLKS.Forms.Modules
{
    internal sealed class frmDatPhongEditor : Form
    {
        private readonly DatPhongService datPhongService = new DatPhongService();
        private readonly KhachHangService khachHangService = new KhachHangService();

        private ComboBox cboKhachHang = null!;
        private DateTimePicker dtpNhan = null!;
        private DateTimePicker dtpTra = null!;
        private NumericUpDown nudTienCoc = null!;
        private CheckBox chkDatTruoc = null!;
        private CheckedListBox clbPhong = null!;
        private Label lbTrangThai = null!;

        private readonly List<Phong> phongTrong = new List<Phong>();

        public frmDatPhongEditor()
        {
            Text = "Tạo đặt phòng";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(720, 760);

            KhoiTaoGiaoDien();
            VietnameseTextNormalizer.NormalizeControlTree(this);
            Load += frmDatPhongEditor_Load;
        }

        private void frmDatPhongEditor_Load(object? sender, EventArgs e)
        {
            if (DesignTimeHelper.IsInDesignMode(this))
            {
                TaiKhachHangMau();
                TaiPhongTrongMau();
                return;
            }

            TaiKhachHang();
            TaiPhongTrong();
        }

        private void KhoiTaoGiaoDien()
        {
            Guna2Panel root = new Guna2Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(24)
            };

            Guna2Panel header = ModuleUiFactory.CreateCardPanel(24);
            header.Dock = DockStyle.Top;
            header.Height = 112;
            header.Padding = new Padding(20);

            Label lbTitle = new Label
            {
                Dock = DockStyle.Top,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                Height = 36,
                Text = "Tạo phiếu đặt phòng"
            };

            Label lbDesc = new Label
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(71, 85, 105),
                Text = "Ch\u1ECDn kh\u00E1ch h\u00E0ng, khung th\u1EDDi gian v\u00E0 danh s\u00E1ch ph\u00F2ng c\u00F2n tr\u1ED1ng \u0111\u1EC3 t\u1EA1o phi\u1EBFu \u0111\u1EB7t ph\u00F2ng."
            };

            header.Controls.Add(lbDesc);
            header.Controls.Add(lbTitle);

            Guna2Panel card = ModuleUiFactory.CreateCardPanel();
            card.Dock = DockStyle.Fill;

            TableLayoutPanel form = new TableLayoutPanel
            {
                ColumnCount = 2,
                Dock = DockStyle.Fill,
                RowCount = 5
            };
            form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            form.RowStyles.Add(new RowStyle(SizeType.Absolute, 82F));
            form.RowStyles.Add(new RowStyle(SizeType.Absolute, 82F));
            form.RowStyles.Add(new RowStyle(SizeType.Absolute, 82F));
            form.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            form.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            cboKhachHang = TaoComboBox();
            dtpNhan = TaoDateTimePicker(DateTime.Now.AddHours(1));
            dtpTra = TaoDateTimePicker(DateTime.Now.AddDays(1));
            nudTienCoc = TaoNumeric(0, 500_000_000, 1_000, 0);
            chkDatTruoc = new CheckBox
            {
                AutoSize = false,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10F),
                Text = "L\u00E0 \u0111\u1EB7t tr\u01B0\u1EDBc",
                Checked = true
            };

            form.Controls.Add(TaoFieldPanel("Kh\u00E1ch h\u00E0ng", cboKhachHang), 0, 0);
            form.SetColumnSpan(form.Controls[form.Controls.Count - 1], 2);
            form.Controls.Add(TaoFieldPanel("Thời gian nhận dự kiến", dtpNhan), 0, 1);
            form.Controls.Add(TaoFieldPanel("Thời gian trả dự kiến", dtpTra), 1, 1);
            form.Controls.Add(TaoFieldPanel("Tiền cọc", nudTienCoc), 0, 2);
            form.Controls.Add(TaoFieldPanel("H\u00ECnh th\u1EE9c", chkDatTruoc), 1, 2);

            Panel actionBar = new Panel
            {
                Dock = DockStyle.Fill
            };

            Guna2Button btnTaiPhong = new Guna2Button
            {
                BorderRadius = 12,
                FillColor = ModuleUiFactory.GetAccentColor("datphong"),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(0, 2),
                Size = new Size(180, 38),
                Text = "Tải phòng trống"
            };
            btnTaiPhong.Click += (_, _) => TaiPhongTrong();

            lbTrangThai = new Label
            {
                AutoSize = false,
                Font = new Font("Segoe UI", 9.2F),
                ForeColor = Color.FromArgb(100, 116, 139),
                Location = new Point(194, 10),
                Size = new Size(450, 22)
            };

            actionBar.Controls.Add(btnTaiPhong);
            actionBar.Controls.Add(lbTrangThai);

            form.Controls.Add(actionBar, 0, 3);
            form.SetColumnSpan(actionBar, 2);

            clbPhong = new CheckedListBox
            {
                BorderStyle = BorderStyle.FixedSingle,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10F),
                FormattingEnabled = true
            };

            form.Controls.Add(TaoFieldPanel("Ph\u00F2ng c\u00F3 th\u1EC3 \u0111\u1EB7t", clbPhong), 0, 4);
            form.SetColumnSpan(form.Controls[form.Controls.Count - 1], 2);

            card.Controls.Add(form);

            Panel footer = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 72
            };

            Guna2Button btnHuy = new Guna2Button
            {
                BorderRadius = 14,
                FillColor = Color.FromArgb(226, 232, 240),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                Location = new Point(452, 16),
                Size = new Size(104, 42),
                Text = "Hủy"
            };
            btnHuy.Click += (_, _) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };

            Guna2Button btnLuu = new Guna2Button
            {
                BorderRadius = 14,
                FillColor = ModuleUiFactory.GetAccentColor("datphong"),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(568, 16),
                Size = new Size(104, 42),
                Text = "Tạo phiếu"
            };
            btnLuu.Click += btnLuu_Click;

            footer.Controls.Add(btnHuy);
            footer.Controls.Add(btnLuu);

            root.Controls.Add(card);
            root.Controls.Add(footer);
            root.Controls.Add(header);
            Controls.Add(root);
        }

        private void TaiKhachHang()
        {
            List<KhachHang> danhSach = khachHangService.LayDanhSachChoComboBox();
            cboKhachHang.DataSource = danhSach;
            cboKhachHang.DisplayMember = nameof(KhachHang.HoTen);
            cboKhachHang.ValueMember = nameof(KhachHang.KhachHangId);
        }

        private void TaiKhachHangMau()
        {
            cboKhachHang.DataSource = new List<KhachHang>
            {
                new() { KhachHangId = 1, HoTen = "Nguyễn Văn A" },
                new() { KhachHangId = 2, HoTen = "Trần Thị B" },
                new() { KhachHangId = 3, HoTen = "L\u00EA Minh C" }
            };
            cboKhachHang.DisplayMember = nameof(KhachHang.HoTen);
            cboKhachHang.ValueMember = nameof(KhachHang.KhachHangId);
        }

        private void TaiPhongTrong()
        {
            if (dtpNhan.Value >= dtpTra.Value)
            {
                lbTrangThai.Text = "Thời gian trả phải lớn hơn thời gian nhận.";
                clbPhong.Items.Clear();
                return;
            }

            phongTrong.Clear();
            phongTrong.AddRange(datPhongService.LayPhongCoTheDat(dtpNhan.Value, dtpTra.Value));

            clbPhong.Items.Clear();
            foreach (Phong phong in phongTrong)
            {
                clbPhong.Items.Add(new PhongDatOption(phong), false);
            }

            lbTrangThai.Text = $"T\u00ECm th\u1EA5y {phongTrong.Count} ph\u00F2ng c\u00F3 th\u1EC3 \u0111\u1EB7t trong kho\u1EA3ng th\u1EDDi gian n\u00E0y.";
            chkDatTruoc.Checked = dtpNhan.Value > DateTime.Now;
        }

        private void btnLuu_Click(object? sender, EventArgs e)
        {
            if (cboKhachHang.SelectedItem is not KhachHang khachHang)
            {
                MessageBox.Show("Vui l\u00F2ng ch\u1ECDn kh\u00E1ch h\u00E0ng.", "Th\u00F4ng b\u00E1o", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (dtpNhan.Value >= dtpTra.Value)
            {
                MessageBox.Show("Th\u1EDDi gian tr\u1EA3 ph\u1EA3i l\u1EDBn h\u01A1n th\u1EDDi gian nh\u1EADn.", "Th\u00F4ng b\u00E1o", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            List<ChiTietDatPhong> danhSachChiTiet = clbPhong.CheckedItems
                .OfType<PhongDatOption>()
                .Select(x => new ChiTietDatPhong
                {
                    PhongId = x.Phong.PhongId,
                    ThoiGianNhanDuKien = dtpNhan.Value,
                    ThoiGianTraDuKien = dtpTra.Value,
                    DonGia = x.Phong.LoaiPhong.GiaCoBan
                })
                .ToList();

            if (danhSachChiTiet.Count == 0)
            {
                MessageBox.Show("Vui l\u00F2ng ch\u1ECDn \u00EDt nh\u1EA5t 1 ph\u00F2ng.", "Th\u00F4ng b\u00E1o", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DatPhong datPhong = new DatPhong
            {
                KhachHangId = khachHang.KhachHangId,
                NgayDat = DateTime.Now,
                TienCoc = nudTienCoc.Value,
                LaDatTruoc = chkDatTruoc.Checked
            };

            bool thanhCong = datPhongService.ThemDatPhong(datPhong, danhSachChiTiet);
            if (!thanhCong)
            {
                MessageBox.Show("Kh\u00F4ng t\u1EA1o \u0111\u01B0\u1EE3c phi\u1EBFu \u0111\u1EB7t ph\u00F2ng. C\u00F3 th\u1EC3 d\u1EEF li\u1EC7u \u0111ang b\u1ECB tr\u00F9ng l\u1ECBch ho\u1EB7c kh\u00F4ng h\u1EE3p l\u1EC7.", "L\u1ED7i", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void TaiPhongTrongMau()
        {
            phongTrong.Clear();
            phongTrong.AddRange(new[]
            {
                new Phong
                {
                    PhongId = 1,
                    SoPhong = "101",
                    LoaiPhong = new LoaiPhong { TenLoaiPhong = "Standard", GiaCoBan = 450000 },
                    Tang = new Tang { SoTang = 1 }
                },
                new Phong
                {
                    PhongId = 2,
                    SoPhong = "205",
                    LoaiPhong = new LoaiPhong { TenLoaiPhong = "Deluxe", GiaCoBan = 750000 },
                    Tang = new Tang { SoTang = 2 }
                },
                new Phong
                {
                    PhongId = 3,
                    SoPhong = "301",
                    LoaiPhong = new LoaiPhong { TenLoaiPhong = "Family", GiaCoBan = 990000 },
                    Tang = new Tang { SoTang = 3 }
                }
            });

            clbPhong.Items.Clear();
            foreach (Phong phong in phongTrong)
            {
                clbPhong.Items.Add(new PhongDatOption(phong), false);
            }

            lbTrangThai.Text = "\u0110ang hi\u1EC3n th\u1ECB danh s\u00E1ch ph\u00F2ng m\u1EABu trong Designer.";
            chkDatTruoc.Checked = true;
        }

        private static ComboBox TaoComboBox()
        {
            return new ComboBox
            {
                Dock = DockStyle.Fill,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10F)
            };
        }

        private static DateTimePicker TaoDateTimePicker(DateTime value)
        {
            return new DateTimePicker
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10F),
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd/MM/yyyy HH:mm",
                Value = value
            };
        }

        private static NumericUpDown TaoNumeric(decimal min, decimal max, decimal increment, int decimalPlaces)
        {
            return new NumericUpDown
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10F),
                Minimum = min,
                Maximum = max,
                Increment = increment,
                DecimalPlaces = decimalPlaces,
                TextAlign = HorizontalAlignment.Right
            };
        }

        private static Control TaoFieldPanel(string label, Control input)
        {
            Panel panel = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 12, 12)
            };

            Label lb = new Label
            {
                Dock = DockStyle.Top,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Height = 26,
                Text = label
            };

            input.Height = input is CheckedListBox ? 300 : 42;
            input.Top = 30;

            panel.Controls.Add(input);
            panel.Controls.Add(lb);
            return panel;
        }

        private sealed class PhongDatOption
        {
            public PhongDatOption(Phong phong)
            {
                Phong = phong;
            }

            public Phong Phong { get; }

            public override string ToString()
            {
                return $"{Phong.SoPhong} - {Phong.LoaiPhong.TenLoaiPhong} - Tầng {Phong.Tang.SoTang} - {Phong.LoaiPhong.GiaCoBan:N0} VND";
            }
        }
    }
}




