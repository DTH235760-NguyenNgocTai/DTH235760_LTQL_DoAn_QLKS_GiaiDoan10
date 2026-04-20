using QLKS.Forms.Modules;

namespace QLKS.Forms.Pages
{
    public partial class frmDichVuPage : frmModuleHostBase
    {
        public frmDichVuPage()
        {
            InitializeComponent();
            ConfigureModule("Dịch vụ", "Danh mục dịch vụ đã có form bọc riêng để xem trong Designer.", ModuleUiFactory.GetAccentColor("dichvu"));
            SetPreviewText("Trang xem trước module Dịch vụ. Khu vực này sẽ nhận form dịch vụ thật khi chương trình chạy.");
        }

        public frmDichVuPage(Func<Form> factory) : this()
        {
            SetRuntimeFactory(factory);
        }
    }
}


