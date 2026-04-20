using QLKS.Forms.Modules;

namespace QLKS.Forms.Pages
{
    public partial class frmKhachHangPage : frmModuleHostBase
    {
        public frmKhachHangPage()
        {
            InitializeComponent();
            ConfigureModule("Khách hàng", "Màn hình quản lý khách hàng với khu vực xem trước riêng.", ModuleUiFactory.GetAccentColor("khachhang"));
            SetPreviewText("Trang xem trước module Khách hàng. Nội dung CRUD khách hàng sẽ được nhúng vào đây khi chạy.");
        }

        public frmKhachHangPage(Func<Form> factory) : this()
        {
            SetRuntimeFactory(factory);
        }
    }
}


