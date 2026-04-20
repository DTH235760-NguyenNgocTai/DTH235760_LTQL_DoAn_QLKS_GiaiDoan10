namespace QLKS.Forms.Pages
{
    partial class frmModuleHostBase
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = new System.ComponentModel.Container();

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnRoot = new Guna.UI2.WinForms.Guna2Panel();
            this.pnHost = new Guna.UI2.WinForms.Guna2Panel();
            this.pnPreview = new Guna.UI2.WinForms.Guna2Panel();
            this.lblPreview = new System.Windows.Forms.Label();
            this.pnHeader = new Guna.UI2.WinForms.Guna2Panel();
            this.lblDescription = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnAccent = new Guna.UI2.WinForms.Guna2Panel();
            this.pnRoot.SuspendLayout();
            this.pnHost.SuspendLayout();
            this.pnPreview.SuspendLayout();
            this.pnHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnRoot
            // 
            this.pnRoot.Controls.Add(this.pnHost);
            this.pnRoot.Controls.Add(this.pnHeader);
            this.pnRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnRoot.FillColor = System.Drawing.Color.FromArgb(246, 247, 249);
            this.pnRoot.Location = new System.Drawing.Point(0, 0);
            this.pnRoot.Name = "pnRoot";
            this.pnRoot.Padding = new System.Windows.Forms.Padding(18);
            this.pnRoot.Size = new System.Drawing.Size(1120, 720);
            this.pnRoot.TabIndex = 0;
            // 
            // pnHost
            // 
            this.pnHost.Controls.Add(this.pnPreview);
            this.pnHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnHost.FillColor = System.Drawing.Color.Transparent;
            this.pnHost.Location = new System.Drawing.Point(18, 108);
            this.pnHost.Name = "pnHost";
            this.pnHost.Size = new System.Drawing.Size(1084, 594);
            this.pnHost.TabIndex = 1;
            // 
            // pnPreview
            // 
            this.pnPreview.BorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.pnPreview.BorderRadius = 18;
            this.pnPreview.BorderThickness = 1;
            this.pnPreview.Controls.Add(this.lblPreview);
            this.pnPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnPreview.FillColor = System.Drawing.Color.White;
            this.pnPreview.Location = new System.Drawing.Point(0, 0);
            this.pnPreview.Name = "pnPreview";
            this.pnPreview.Padding = new System.Windows.Forms.Padding(24);
            this.pnPreview.Size = new System.Drawing.Size(1084, 594);
            this.pnPreview.TabIndex = 0;
            // 
            // lblPreview
            // 
            this.lblPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPreview.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblPreview.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblPreview.Location = new System.Drawing.Point(24, 24);
            this.lblPreview.Name = "lblPreview";
            this.lblPreview.Size = new System.Drawing.Size(1036, 546);
            this.lblPreview.TabIndex = 0;
            this.lblPreview.Text = "Khu vực xem trước module. Khi chạy chương trA�nh, form nghiệp vụ tương ứng sẽ được" +
    " nhâng vào đãy.";
            this.lblPreview.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnHeader
            // 
            this.pnHeader.BorderColor = System.Drawing.Color.FromArgb(229, 231, 235);
            this.pnHeader.BorderRadius = 16;
            this.pnHeader.BorderThickness = 1;
            this.pnHeader.Controls.Add(this.lblDescription);
            this.pnHeader.Controls.Add(this.lblTitle);
            this.pnHeader.Controls.Add(this.pnAccent);
            this.pnHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnHeader.FillColor = System.Drawing.Color.White;
            this.pnHeader.Location = new System.Drawing.Point(18, 18);
            this.pnHeader.Name = "pnHeader";
            this.pnHeader.Padding = new System.Windows.Forms.Padding(18);
            this.pnHeader.Size = new System.Drawing.Size(1084, 90);
            this.pnHeader.TabIndex = 0;
            // 
            // lblDescription
            // 
            this.lblDescription.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblDescription.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblDescription.Location = new System.Drawing.Point(30, 52);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(1036, 25);
            this.lblDescription.TabIndex = 2;
            this.lblDescription.Text = "Mã tả module";
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            this.lblTitle.Location = new System.Drawing.Point(30, 18);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(1036, 34);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Tên module";
            // 
            // pnAccent
            // 
            this.pnAccent.BorderRadius = 3;
            this.pnAccent.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnAccent.FillColor = System.Drawing.Color.FromArgb(59, 130, 246);
            this.pnAccent.Location = new System.Drawing.Point(18, 18);
            this.pnAccent.Name = "pnAccent";
            this.pnAccent.Size = new System.Drawing.Size(12, 54);
            this.pnAccent.TabIndex = 0;
            // 
            // frmModuleHostBase
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1120, 720);
            this.Controls.Add(this.pnRoot);
            this.Name = "frmModuleHostBase";
            this.Text = "ModuleHost";
            this.Load += new System.EventHandler(this.frmModuleHostBase_Load);
            this.pnRoot.ResumeLayout(false);
            this.pnHost.ResumeLayout(false);
            this.pnPreview.ResumeLayout(false);
            this.pnHeader.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel pnRoot;
        private Guna.UI2.WinForms.Guna2Panel pnHeader;
        private Guna.UI2.WinForms.Guna2Panel pnAccent;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;
        private Guna.UI2.WinForms.Guna2Panel pnHost;
        private Guna.UI2.WinForms.Guna2Panel pnPreview;
        private System.Windows.Forms.Label lblPreview;
    }
}


