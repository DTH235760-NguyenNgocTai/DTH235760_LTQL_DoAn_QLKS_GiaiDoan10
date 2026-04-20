using QLKS.Forms.Modules;

namespace QLKS.Forms.Pages
{
    public partial class frmNhanVienPage : frmModuleHostBase
    {
        public frmNhanVienPage()
        {
            InitializeComponent();
            ConfigureModule("Nh\u00E2n vi\u00EAn", "M\u00E0n h\u00ECnh nh\u00E2n vi\u00EAn \u0111\u01B0\u1EE3c t\u00E1ch th\u00E0nh form ri\u00EAng \u0111\u1EC3 d\u1EC5 m\u1EDF Designer.", ModuleUiFactory.GetAccentColor("nhanvien"));
            SetPreviewText("Trang xem tr\u01B0\u1EDBc module Nh\u00E2n vi\u00EAn. Khu v\u1EF1c n\u00E0y s\u1EBD hi\u1EC3n th\u1ECB m\u00E0n h\u00ECnh nh\u00E2n s\u1EF1 th\u1EADt khi ch\u1EA1y.");
        }

        public frmNhanVienPage(Func<Form> factory) : this()
        {
            SetRuntimeFactory(factory);
        }
    }
}


