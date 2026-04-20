using QLKS.Forms.Modules;

namespace QLKS.Forms.Pages
{
    public partial class frmSuDungDichVuPage : frmModuleHostBase
    {
        public frmSuDungDichVuPage()
        {
            InitializeComponent();
            ConfigureModule("Sử dụng dịch vụ", "Module phát sinh dịch vụ với khung form riA�ng để xem trước.", ModuleUiFactory.GetAccentColor("sudungdichvu"));
            SetPreviewText("Trang xem trước module Sử dụng dịch vụ. Khi chạy, danh sA�ch phát sinh dịch vụ sẽ được nhâng vào đãy.");
        }

        public frmSuDungDichVuPage(Func<Form> factory) : this()
        {
            SetRuntimeFactory(factory);
        }
    }
}


