using QLKS.Forms.Modules;

namespace QLKS.Forms.Pages
{
    public partial class frmLoaiKhachPage : frmModuleHostBase
    {
        public frmLoaiKhachPage()
        {
            InitializeComponent();
            ConfigureModule("Lo\u1EA1i kh\u00E1ch", "M\u00E0n h\u00ECnh ph\u00E2n lo\u1EA1i kh\u00E1ch h\u00E0ng v\u1EDBi preview ri\u00EAng trong Designer.", ModuleUiFactory.GetAccentColor("loaikhach"));
            SetPreviewText("Trang xem tr\u01B0\u1EDBc module Lo\u1EA1i kh\u00E1ch. Khi ch\u1EA1y, n\u1ED9i dung lo\u1EA1i kh\u00E1ch h\u00E0ng s\u1EBD \u0111\u01B0\u1EE3c t\u1EA3i v\u00E0o \u0111\u00E2y.");
        }

        public frmLoaiKhachPage(Func<Form> factory) : this()
        {
            SetRuntimeFactory(factory);
        }
    }
}


