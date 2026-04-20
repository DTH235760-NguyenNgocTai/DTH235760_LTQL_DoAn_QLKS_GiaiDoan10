using QLKS.Forms.Modules;
using QLKS.Helpes;

namespace QLKS.Forms.Pages
{
    public partial class frmModuleHostBase : Form
    {
        private Func<Form>? runtimeFactory;
        private Form? currentChildForm;

        public frmModuleHostBase()
        {
            InitializeComponent();
            VietnameseTextNormalizer.NormalizeControlTree(this);

            if (!DesignTimeHelper.IsInDesignMode(this))
            {
                FormBorderStyle = FormBorderStyle.None;
                pnHeader.Visible = false;
                pnRoot.Padding = Padding.Empty;
            }

            BackColor = Color.FromArgb(246, 247, 249);
        }

        protected void ConfigureModule(string title, string description, Color accentColor)
        {
            lblTitle.Text = VietnameseTextNormalizer.NormalizeText(title);
            lblDescription.Text = VietnameseTextNormalizer.NormalizeText(description);
            pnAccent.FillColor = accentColor;
            Text = VietnameseTextNormalizer.NormalizeText(title);
        }

        protected void SetRuntimeFactory(Func<Form> factory)
        {
            runtimeFactory = factory;
        }

        protected void SetPreviewText(string text)
        {
            lblPreview.Text = VietnameseTextNormalizer.NormalizeText(text);
        }

        private void frmModuleHostBase_Load(object? sender, EventArgs e)
        {
            if (DesignTimeHelper.IsInDesignMode(this) || runtimeFactory == null)
            {
                return;
            }

            try
            {
                currentChildForm?.Dispose();
                currentChildForm = runtimeFactory();
                currentChildForm.TopLevel = false;
                currentChildForm.FormBorderStyle = FormBorderStyle.None;
                currentChildForm.Dock = DockStyle.Fill;
                VietnameseTextNormalizer.NormalizeControlTree(currentChildForm);

                pnPreview.Visible = false;
                pnHost.Controls.Clear();
                pnHost.Controls.Add(currentChildForm);
                currentChildForm.Show();
                VietnameseTextNormalizer.NormalizeControlTree(currentChildForm);
            }
            catch (Exception ex)
            {
                pnPreview.Visible = true;
                SetPreviewText($"Không thể tải module này.{Environment.NewLine}{ex.Message}");
            }
        }
    }
}


