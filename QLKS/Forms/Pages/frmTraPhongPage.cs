using QLKS.Forms.Modules;

namespace QLKS.Forms.Pages
{
    public partial class frmTraPhongPage : frmModuleHostBase
    {
        public frmTraPhongPage()
        {
            InitializeComponent();
            ConfigureModule("Trả phòng", "Module check-out cA� form riA�ng để bạn xem trước bố cục.", ModuleUiFactory.GetAccentColor("traphong"));
            SetPreviewText("Trang xem trước module Trả phòng. Nội dung check-out sẽ được hiển thị tại đãy khi chạy.");
        }

        public frmTraPhongPage(Func<Form> factory) : this()
        {
            SetRuntimeFactory(factory);
        }
    }
}


