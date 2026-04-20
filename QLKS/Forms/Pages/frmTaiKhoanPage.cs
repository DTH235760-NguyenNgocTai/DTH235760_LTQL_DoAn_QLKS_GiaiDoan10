using QLKS.Forms.Modules;

namespace QLKS.Forms.Pages
{
    public partial class frmTaiKhoanPage : frmModuleHostBase
    {
        public frmTaiKhoanPage()
        {
            InitializeComponent();
            ConfigureModule("Tài khoản", "Mãn hA�nh tài khoản đã cA� form riA�ng và vẫn nhâng trong khung bA�n phải.", ModuleUiFactory.GetAccentColor("taikhoan"));
            SetPreviewText("Trang xem trước module Tài khoản. Khi chạy, form quản lý tài khoản sẽ hiện ở đãy.");
        }

        public frmTaiKhoanPage(Func<Form> factory) : this()
        {
            SetRuntimeFactory(factory);
        }
    }
}


