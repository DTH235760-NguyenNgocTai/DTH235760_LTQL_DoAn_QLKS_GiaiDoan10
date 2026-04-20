using Guna.UI2.WinForms;

using QLKS.Helpes;

namespace QLKS.Forms.Modules
{
    public class frmTableModule : Form
    {
        private readonly string badge;
        private readonly string title;
        private readonly string description;
        private readonly Color accent;
        private readonly IReadOnlyList<ModuleStatItem> stats;
        private readonly IReadOnlyList<ModuleFeatureItem> features;
        private readonly Func<object> dataLoader;

        private Guna2DataGridView gridDuLieu = null!;
        private Label lbTrangThai = null!;

        public frmTableModule()
            : this(
                "BẢNG DỮ LIỆU",
                "M\u00E0n h\u00ECnh b\u1EA3ng m\u1EABu",
                "Khung xem tr\u01B0\u1EDBc d\u00F9ng \u0111\u1EC3 ch\u1EC9nh giao di\u1EC7n b\u1EA3ng trong Designer tr\u01B0\u1EDBc khi ch\u1EA1y.",
                ModuleUiFactory.GetAccentColor("home"),
                new[]
                {
                    new ModuleStatItem("D\u00F2ng d\u1EEF li\u1EC7u", "3", "B\u1EA3n ghi m\u1EABu"),
                    new ModuleStatItem("\u0110ang ho\u1EA1t \u0111\u1ED9ng", "2", "M\u1EABu th\u1ED1ng k\u00EA")
                },
                new[]
                {
                    new ModuleFeatureItem("Designer", "M\u00E0n h\u00ECnh n\u00E0y d\u00F9ng \u0111\u1EC3 xem tr\u01B0\u1EDBc b\u1ED1 c\u1EE5c b\u1EA3ng d\u1EEF li\u1EC7u."),
                    new ModuleFeatureItem("T\u00F9y bi\u1EBFn", "B\u1EA1n c\u00F3 th\u1EC3 ch\u1EC9nh padding, m\u00E0u v\u00E0 kho\u1EA3ng c\u00E1ch tr\u1EF1c ti\u1EBFp trong Designer.")
                },
                () => new[]
                {
                    new { Ma = "HD001", KhachHang = "Nguyễn Văn A", TongTien = 1250000M, TrangThai = "Chờ thanh toán" },
                    new { Ma = "HD002", KhachHang = "Trần Thị B", TongTien = 980000M, TrangThai = "Đã thanh toán" },
                    new { Ma = "HD003", KhachHang = "L\u00EA Minh C", TongTien = 450000M, TrangThai = "Đã hủy" }
                })
        {
        }

        public frmTableModule(
            string badge,
            string title,
            string description,
            Color accent,
            IReadOnlyList<ModuleStatItem> stats,
            IReadOnlyList<ModuleFeatureItem> features,
            Func<object> dataLoader)
        {
            this.badge = badge;
            this.title = title;
            this.description = description;
            this.accent = accent;
            this.stats = stats;
            this.features = features;
            this.dataLoader = dataLoader;

            FormBorderStyle = FormBorderStyle.None;
            TopLevel = false;
            BackColor = Color.FromArgb(241, 245, 249);
            Padding = new Padding(24);

            KhoiTaoGiaoDien();
            VietnameseTextNormalizer.NormalizeControlTree(this);
            Load += frmTableModule_Load;
        }

        private void frmTableModule_Load(object? sender, EventArgs e)
        {
            TaiDuLieu();
        }

        private void KhoiTaoGiaoDien()
        {
            Controls.Add(TaoCardBangDuLieu());
        }

        private Control TaoCardBangDuLieu()
        {
            Guna2Panel card = ModuleUiFactory.CreateCardPanel();
            card.Dock = DockStyle.Fill;

            Panel topBar = new Panel();
            topBar.Dock = DockStyle.Top;
            topBar.Height = 48;

            Label lblTitle = new Label();
            lblTitle.Dock = DockStyle.Left;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblTitle.Text = "D\u1EEF li\u1EC7u nghi\u1EC7p v\u1EE5";
            lblTitle.Width = 260;

            Guna2Button btnLamMoi = new Guna2Button();
            btnLamMoi.Animated = true;
            btnLamMoi.BorderRadius = 12;
            btnLamMoi.FillColor = accent;
            btnLamMoi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLamMoi.ForeColor = Color.White;
            btnLamMoi.Size = new Size(120, 38);
            btnLamMoi.Text = "L\u00E0m m\u1EDBi";
            btnLamMoi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLamMoi.Location = new Point(700, 4);
            btnLamMoi.Click += btnLamMoi_Click;

            topBar.Controls.Add(btnLamMoi);
            topBar.Controls.Add(lblTitle);

            lbTrangThai = new Label();
            lbTrangThai.Dock = DockStyle.Top;
            lbTrangThai.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lbTrangThai.ForeColor = Color.FromArgb(100, 116, 139);
            lbTrangThai.Height = 28;
            lbTrangThai.Text = "Đang tải dữ liệu...";

            gridDuLieu = ModuleUiFactory.CreateGrid();

            card.Controls.Add(gridDuLieu);
            card.Controls.Add(lbTrangThai);
            card.Controls.Add(topBar);

            return card;
        }

        private Control TaoCardTinhNang()
        {
            Guna2Panel card = ModuleUiFactory.CreateCardPanel();
            card.Dock = DockStyle.Fill;

            Label lblTitle = new Label();
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblTitle.Height = 40;
            lblTitle.Text = "Ch\u1EE9c n\u0103ng";

            FlowLayoutPanel flpFeatures = ModuleUiFactory.CreateFlowPanel(true);
            foreach (ModuleFeatureItem feature in features)
            {
                flpFeatures.Controls.Add(ModuleUiFactory.CreateFeatureCard(feature, accent));
            }

            card.Controls.Add(flpFeatures);
            card.Controls.Add(lblTitle);
            return card;
        }

        private void btnLamMoi_Click(object? sender, EventArgs e)
        {
            TaiDuLieu();
        }

        private void TaiDuLieu()
        {
            try
            {
                object data = dataLoader();
                gridDuLieu.DataSource = data;
                ModuleUiFactory.ApplyGridMetadata(gridDuLieu);
                lbTrangThai.Text = "Đã tải dữ liệu thành công.";
            }
            catch (Exception ex)
            {
                gridDuLieu.DataSource = null;
                lbTrangThai.Text = $"Không thể tải dữ liệu: {ex.Message}";
            }
        }
    }
}



