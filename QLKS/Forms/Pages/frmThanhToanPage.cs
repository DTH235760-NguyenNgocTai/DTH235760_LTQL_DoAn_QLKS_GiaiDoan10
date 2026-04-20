using QLKS.Forms.Modules;

namespace QLKS.Forms.Pages
{
    public partial class frmThanhToanPage : frmModuleHostBase
    {
        public frmThanhToanPage()
        {
            InitializeComponent();
            ConfigureModule("Thanh toán", "Mãn hA�nh thanh toán cA� form riA�ng để bạn xem bố cục trước khi chạy.", ModuleUiFactory.GetAccentColor("thanhtoan"));
            SetPreviewText("Trang xem trước module Thanh toán. Khi chạy, form thanh toán sẽ được tải vào đãy.");
        }

        public frmThanhToanPage(Func<Form> factory) : this()
        {
            SetRuntimeFactory(factory);
        }
    }
}


