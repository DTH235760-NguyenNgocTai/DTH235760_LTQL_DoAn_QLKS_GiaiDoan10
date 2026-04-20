using QLKS.Forms.Modules;

namespace QLKS.Forms.Pages
{
    public partial class frmTangPage : frmModuleHostBase
    {
        public frmTangPage()
        {
            InitializeComponent();
            ConfigureModule("Tầng", "Danh mục tầng với khung xem trước để bạn chỉnh sửa giao diện không cần chạy.", ModuleUiFactory.GetAccentColor("tang"));
            SetPreviewText("Trang xem trước module Tầng. Khi chạy, mãn hA�nh quản lý tầng sẽ hiển thị tại đãy.");
        }

        public frmTangPage(Func<Form> factory) : this()
        {
            SetRuntimeFactory(factory);
        }
    }
}


