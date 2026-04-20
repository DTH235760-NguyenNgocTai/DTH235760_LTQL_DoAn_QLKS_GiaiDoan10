using QLKS.Forms.Modules;

namespace QLKS.Forms.Pages
{
    public partial class frmLoaiPhongPage : frmModuleHostBase
    {
        public frmLoaiPhongPage()
        {
            InitializeComponent();
            ConfigureModule("Loại phòng", "Danh mục loại phòng để bạn mở Designer và xem trước bố cục module.", ModuleUiFactory.GetAccentColor("loaiphong"));
            SetPreviewText("Trang xem trước module Loại phòng. Khi chạy chương trA�nh, nội dung quản lý loại phòng sẽ được nhâng vào khu vực nA�y.");
        }

        public frmLoaiPhongPage(Func<Form> factory) : this()
        {
            SetRuntimeFactory(factory);
        }
    }
}


