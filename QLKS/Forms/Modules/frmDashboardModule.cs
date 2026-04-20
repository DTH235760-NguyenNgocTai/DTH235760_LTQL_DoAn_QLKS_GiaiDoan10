using Guna.UI2.WinForms;
using QLKS.Helpes;
using QLKS.Services.Nhom_Dat_Nhan_TraPhong;
using QLKS.Services.Nhom_HoaDon_ThanhToan;
using QLKS.Services.Nhom_Khachhang;
using QLKS.Services.Nhom_Phong;
using QLKS.Services.Nhom_TaiKhoan;

namespace QLKS.Forms.Modules
{
    public class frmDashboardModule : Form
    {
        private readonly Action<string> navigateAction;
        private readonly FlowLayoutPanel flpThongKe;

        public frmDashboardModule()
            : this(_ => { })
        {
        }

        public frmDashboardModule(Action<string> navigateAction)
        {
            this.navigateAction = navigateAction;

            FormBorderStyle = FormBorderStyle.None;
            TopLevel = false;
            BackColor = Color.FromArgb(241, 245, 249);
            Padding = new Padding(24);

            flpThongKe = ModuleUiFactory.CreateFlowPanel();

            TableLayoutPanel root = new TableLayoutPanel
            {
                BackColor = Color.Transparent,
                ColumnCount = 1,
                Dock = DockStyle.Fill,
                RowCount = 2
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 174F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            root.Controls.Add(TaoCardThongKe(), 0, 0);
            root.Controls.Add(TaoCardTruyCapNhanh(), 0, 1);

            Controls.Add(root);
            VietnameseTextNormalizer.NormalizeControlTree(this);
            Load += frmDashboardModule_Load;
        }

        private void frmDashboardModule_Load(object? sender, EventArgs e)
        {
            if (DesignTimeHelper.IsInDesignMode(this))
            {
                TaiThongKeMau();
                return;
            }

            TaiThongKe();
        }

        private Control TaoCardThongKe()
        {
            Guna2Panel card = ModuleUiFactory.CreateCardPanel();
            card.Dock = DockStyle.Fill;

            Label lblTitle = new Label
            {
                Dock = DockStyle.Top,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                Height = 34,
                Text = "Tổng quan nhanh"
            };

            card.Controls.Add(flpThongKe);
            card.Controls.Add(lblTitle);
            return card;
        }

        private Control TaoCardTruyCapNhanh()
        {
            Guna2Panel card = ModuleUiFactory.CreateCardPanel();
            card.Dock = DockStyle.Fill;

            Label lblTitle = new Label
            {
                Dock = DockStyle.Top,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                Height = 34,
                Text = "Truy cập nhanh"
            };

            FlowLayoutPanel flpTruyCap = ModuleUiFactory.CreateFlowPanel();
            flpTruyCap.Controls.Add(TaoNutTruyCap("phong", "Phòng", "Tênh trạng phòng và loại phòng"));
            flpTruyCap.Controls.Add(TaoNutTruyCap("khachhang", "Khách hA�ng", "Tra cứu hồ sơ và liA�n lạc"));
            flpTruyCap.Controls.Add(TaoNutTruyCap("datphong", "Đặt phòng", "Lịch đặt, tiền cọc, phòng trống"));
            flpTruyCap.Controls.Add(TaoNutTruyCap("dichvu", "Dịch vụ", "Danh mục và sử dụng dịch vụ"));
            flpTruyCap.Controls.Add(TaoNutTruyCap("hoadon", "Hóa đơn", "Tổng hợp chi phA� lưu trú"));
            flpTruyCap.Controls.Add(TaoNutTruyCap("taikhoan", "Tài khoản", "Quản lý đăng nhập và vai trò"));

            card.Controls.Add(flpTruyCap);
            card.Controls.Add(lblTitle);
            return card;
        }

        private void TaiThongKe()
        {
            flpThongKe.Controls.Clear();

            try
            {
                int soPhong = new PhongService().LayDanhSach().Count;
                int soKhach = new KhachHangService().LayDanhSach().Count;
                int soDatPhong = new DatPhongService().LayDanhSach().Count;
                int soHoaDon = new HoaDonService().LayDanhSach().Count;
                int soTaiKhoan = new TaiKhoanService().LayDanhSach().Count;

                flpThongKe.Controls.Add(ModuleUiFactory.CreateStatCard(new ModuleStatItem("Phòng", soPhong.ToString(), "Tổng phòng đang quản lý"), ModuleUiFactory.GetAccentColor("phong")));
                flpThongKe.Controls.Add(ModuleUiFactory.CreateStatCard(new ModuleStatItem("Khách hA�ng", soKhach.ToString(), "Hồ sơ khách hA�ng trong hệ"), ModuleUiFactory.GetAccentColor("khachhang")));
                flpThongKe.Controls.Add(ModuleUiFactory.CreateStatCard(new ModuleStatItem("Đặt phòng", soDatPhong.ToString(), "Phiếu đặt phòng đã tạo"), ModuleUiFactory.GetAccentColor("datphong")));
                flpThongKe.Controls.Add(ModuleUiFactory.CreateStatCard(new ModuleStatItem("Hóa đơn", soHoaDon.ToString(), "Hóa đơn đã lập"), ModuleUiFactory.GetAccentColor("hoadon")));
                flpThongKe.Controls.Add(ModuleUiFactory.CreateStatCard(new ModuleStatItem("Tài khoản", soTaiKhoan.ToString(), "Tài khoản hệ thống"), ModuleUiFactory.GetAccentColor("taikhoan")));
            }
            catch (Exception ex)
            {
                flpThongKe.Controls.Add(ModuleUiFactory.CreateStatCard(new ModuleStatItem("Kết nối CSDL", "Lỗi", ex.Message), ModuleUiFactory.GetAccentColor("home")));
            }
        }

        private void TaiThongKeMau()
        {
            flpThongKe.Controls.Clear();
            flpThongKe.Controls.Add(ModuleUiFactory.CreateStatCard(new ModuleStatItem("Phòng", "24", "Tổng số phòng trong khách sạn"), ModuleUiFactory.GetAccentColor("phong")));
            flpThongKe.Controls.Add(ModuleUiFactory.CreateStatCard(new ModuleStatItem("Khách hA�ng", "186", "Hồ sơ khách đã lưu"), ModuleUiFactory.GetAccentColor("khachhang")));
            flpThongKe.Controls.Add(ModuleUiFactory.CreateStatCard(new ModuleStatItem("Đặt phòng", "12", "Phiếu đặt cần theo dA�i"), ModuleUiFactory.GetAccentColor("datphong")));
            flpThongKe.Controls.Add(ModuleUiFactory.CreateStatCard(new ModuleStatItem("Hóa đơn", "8", "Giao dịch chờ thanh toán"), ModuleUiFactory.GetAccentColor("hoadon")));
            flpThongKe.Controls.Add(ModuleUiFactory.CreateStatCard(new ModuleStatItem("Tài khoản", "5", "Tài khoản đang hoạt động"), ModuleUiFactory.GetAccentColor("taikhoan")));
        }

        private Guna2Button TaoNutTruyCap(string key, string text, string description)
        {
            Color accent = ModuleUiFactory.GetAccentColor(key);

            Guna2Button button = new Guna2Button
            {
                Animated = true,
                BorderColor = Color.FromArgb(226, 232, 240),
                BorderRadius = 18,
                BorderThickness = 1,
                FillColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                Image = ModuleUiFactory.CreateIconBadge(ModuleUiFactory.GetIconText(key), accent),
                ImageAlign = HorizontalAlignment.Left,
                ImageOffset = new Point(8, 0),
                ImageSize = new Size(28, 28),
                Margin = new Padding(0, 0, 16, 16),
                Size = new Size(260, 78),
                Tag = key,
                Text = $"{text}{Environment.NewLine}{description}",
                TextAlign = HorizontalAlignment.Left,
                TextOffset = new Point(14, 0)
            };
            button.HoverState.BorderColor = accent;
            button.HoverState.FillColor = Color.FromArgb(248, 250, 252);
            button.Click += TaoNutTruyCap_Click;

            return button;
        }

        private void TaoNutTruyCap_Click(object? sender, EventArgs e)
        {
            if (DesignTimeHelper.IsInDesignMode(this))
            {
                return;
            }

            if (sender is Guna2Button button && button.Tag is string key)
            {
                navigateAction(key);
            }
        }
    }
}



