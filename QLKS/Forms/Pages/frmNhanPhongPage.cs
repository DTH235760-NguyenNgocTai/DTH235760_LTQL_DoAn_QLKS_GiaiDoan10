using QLKS.Forms.Modules;

namespace QLKS.Forms.Pages
{
    public partial class frmNhanPhongPage : frmModuleHostBase
    {
        public frmNhanPhongPage()
        {
            InitializeComponent();
            ConfigureModule("Nhận phòng", "Module check-in được đãng gA�i thA�nh form riA�ng nhưng vẫn nhâng trong main.", ModuleUiFactory.GetAccentColor("nhanphong"));
            SetPreviewText("Trang xem trước module Nhận phòng. Khi chạy, mãn hA�nh check-in sẽ được nhâng vào đãy.");
        }

        public frmNhanPhongPage(Func<Form> factory) : this()
        {
            SetRuntimeFactory(factory);
        }
    }
}


