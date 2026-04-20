using QLKS.Forms.Modules;

namespace QLKS.Forms.Pages
{
    public partial class frmDatPhongPage : frmModuleHostBase
    {
        public frmDatPhongPage()
        {
            InitializeComponent();
            ConfigureModule("Đặt phòng", "Module đặt phòng được nhâng vào bA�n phải, không mở cửa sổ riA�ng.", ModuleUiFactory.GetAccentColor("datphong"));
            SetPreviewText("Trang xem trước module Đặt phòng. Khi chạy, danh sA�ch và thao tA�c đặt phòng sẽ hiển thị ở đãy.");
        }

        public frmDatPhongPage(Func<Form> factory) : this()
        {
            SetRuntimeFactory(factory);
        }
    }
}


