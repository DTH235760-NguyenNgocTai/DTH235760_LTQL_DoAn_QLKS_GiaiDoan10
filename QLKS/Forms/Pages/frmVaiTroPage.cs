using QLKS.Forms.Modules;

namespace QLKS.Forms.Pages
{
    public partial class frmVaiTroPage : frmModuleHostBase
    {
        public frmVaiTroPage()
        {
            InitializeComponent();
            ConfigureModule("Vai trò", "Mãn hA�nh vai trò được tA�ch riA�ng để dễ xem và mở Designer.", ModuleUiFactory.GetAccentColor("vaitro"));
            SetPreviewText("Trang xem trước module Vai trò. Form phA�n quyền sẽ được nhâng vào khu vực nA�y khi chạy.");
        }

        public frmVaiTroPage(Func<Form> factory) : this()
        {
            SetRuntimeFactory(factory);
        }
    }
}


