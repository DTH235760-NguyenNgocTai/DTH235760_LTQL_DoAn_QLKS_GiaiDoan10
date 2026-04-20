using QLKS.Forms.Modules;

namespace QLKS.Forms.Pages
{
    public partial class frmHoaDonPage : frmModuleHostBase
    {
        public frmHoaDonPage()
        {
            InitializeComponent();
            ConfigureModule("Hóa đơn", "Mãn hA�nh hóa đơn đã tA�ch thA�nh form riA�ng nhưng vẫn nhâng trong main.", ModuleUiFactory.GetAccentColor("hoadon"));
            SetPreviewText("Trang xem trước module Hóa đơn. Nội dung quản lý hóa đơn sẽ xuất hiện tại đãy khi chạy.");
        }

        public frmHoaDonPage(Func<Form> factory) : this()
        {
            SetRuntimeFactory(factory);
        }
    }
}


