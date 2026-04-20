using QLKS.Helpes;
using QLKS.Services.Nhom_TaiKhoan;

namespace QLKS.Forms
{
    public partial class frmDangNhap : Form
    {
        public frmDangNhap()
        {
            InitializeComponent();
            VietnameseTextNormalizer.NormalizeControlTree(this);

            if (DesignTimeHelper.IsInDesignMode(this))
            {
                txtTenDangNhap.Text = "admin";
                txtMatKhau.Text = "123456";
                return;
            }

            txtTenDangNhap.Select();
        }

        private void chkHienMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            txtMatKhau.UseSystemPasswordChar = !chkHienMatKhau.Checked;
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            lblThongBao.Text = " ";

            string tenDangNhap = txtTenDangNhap.Text.Trim();
            string matKhau = txtMatKhau.Text.Trim();

            if (string.IsNullOrWhiteSpace(tenDangNhap))
            {
                lblThongBao.Text = "Vui lòng nhập tên đăng nhập.";
                txtTenDangNhap.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(matKhau))
            {
                lblThongBao.Text = "Vui lòng nhập mật khẩu.";
                txtMatKhau.Focus();
                return;
            }

            try
            {
                TaiKhoanService service = new TaiKhoanService();
                var taiKhoan = service.DangNhap(tenDangNhap, matKhau);

                if (taiKhoan == null)
                {
                    lblThongBao.Text = "Tên đăng nhập hoặc mật khẩu không đúng, hoặc tài khoản chưa hoạt động.";
                    txtMatKhau.SelectAll();
                    txtMatKhau.Focus();
                    return;
                }

                SessionDangNhap.GanThongTin(taiKhoan);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                lblThongBao.Text = $"Không thể kết nối dữ liệu đăng nhập: {ex.Message}";
            }
        }
    }
}


