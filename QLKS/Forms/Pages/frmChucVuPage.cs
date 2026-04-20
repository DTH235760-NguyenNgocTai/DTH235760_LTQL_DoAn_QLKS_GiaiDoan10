using QLKS.Forms.Modules;

namespace QLKS.Forms.Pages
{
    public partial class frmChucVuPage : frmModuleHostBase
    {
        public frmChucVuPage()
        {
            InitializeComponent();
            ConfigureModule("Chức vụ", "Mãn hA�nh chức vụ cA� form riA�ng để xem trước trong Designer.", ModuleUiFactory.GetAccentColor("chucvu"));
            SetPreviewText("Trang xem trước module Chức vụ. Form quản lý chức vụ sẽ được nhâng vào đãy khi chạy.");
        }

        public frmChucVuPage(Func<Form> factory) : this()
        {
            SetRuntimeFactory(factory);
        }
    }
}


