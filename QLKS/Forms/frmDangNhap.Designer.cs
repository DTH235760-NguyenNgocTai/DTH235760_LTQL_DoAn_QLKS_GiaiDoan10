namespace QLKS.Forms
{
    partial class frmDangNhap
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            pnNen = new Guna.UI2.WinForms.Guna2Panel();
            pnTheDangNhap = new Guna.UI2.WinForms.Guna2Panel();
            chkHienMatKhau = new CheckBox();
            lblThongBao = new Label();
            btnDangNhap = new Guna.UI2.WinForms.Guna2Button();
            txtMatKhau = new Guna.UI2.WinForms.Guna2TextBox();
            lblMatKhau = new Label();
            txtTenDangNhap = new Guna.UI2.WinForms.Guna2TextBox();
            lblTenDangNhap = new Label();
            lblTieuDe = new Label();
            pnNen.SuspendLayout();
            pnTheDangNhap.SuspendLayout();
            SuspendLayout();
            // 
            // pnNen
            // 
            pnNen.BackColor = Color.Transparent;
            pnNen.Controls.Add(pnTheDangNhap);
            pnNen.CustomizableEdges = customizableEdges9;
            pnNen.Dock = DockStyle.Fill;
            pnNen.FillColor = Color.FromArgb(243, 244, 246);
            pnNen.Location = new Point(0, 0);
            pnNen.Name = "pnNen";
            pnNen.Padding = new Padding(30);
            pnNen.ShadowDecoration.CustomizableEdges = customizableEdges10;
            pnNen.Size = new Size(980, 600);
            pnNen.TabIndex = 0;
            // 
            // pnTheDangNhap
            // 
            pnTheDangNhap.Anchor = AnchorStyles.None;
            pnTheDangNhap.BackColor = Color.Transparent;
            pnTheDangNhap.BorderColor = Color.FromArgb(229, 231, 235);
            pnTheDangNhap.BorderRadius = 24;
            pnTheDangNhap.BorderThickness = 1;
            pnTheDangNhap.Controls.Add(chkHienMatKhau);
            pnTheDangNhap.Controls.Add(lblThongBao);
            pnTheDangNhap.Controls.Add(btnDangNhap);
            pnTheDangNhap.Controls.Add(txtMatKhau);
            pnTheDangNhap.Controls.Add(lblMatKhau);
            pnTheDangNhap.Controls.Add(txtTenDangNhap);
            pnTheDangNhap.Controls.Add(lblTenDangNhap);
            pnTheDangNhap.Controls.Add(lblTieuDe);
            pnTheDangNhap.CustomizableEdges = customizableEdges7;
            pnTheDangNhap.FillColor = Color.White;
            pnTheDangNhap.Location = new Point(302, 70);
            pnTheDangNhap.Name = "pnTheDangNhap";
            pnTheDangNhap.Padding = new Padding(34, 34, 34, 28);
            pnTheDangNhap.ShadowDecoration.CustomizableEdges = customizableEdges8;
            pnTheDangNhap.Size = new Size(376, 454);
            pnTheDangNhap.TabIndex = 1;
            // 
            // chkHienMatKhau
            // 
            chkHienMatKhau.AutoSize = true;
            chkHienMatKhau.Font = new Font("Segoe UI", 9.5F);
            chkHienMatKhau.ForeColor = Color.FromArgb(75, 85, 99);
            chkHienMatKhau.Location = new Point(41, 290);
            chkHienMatKhau.Name = "chkHienMatKhau";
            chkHienMatKhau.Size = new Size(133, 25);
            chkHienMatKhau.TabIndex = 4;
            chkHienMatKhau.Text = "Hiện mật khẩu";
            chkHienMatKhau.UseVisualStyleBackColor = true;
            chkHienMatKhau.CheckedChanged += chkHienMatKhau_CheckedChanged;
            // 
            // lblThongBao
            // 
            lblThongBao.Font = new Font("Segoe UI", 9F);
            lblThongBao.ForeColor = Color.FromArgb(220, 38, 38);
            lblThongBao.Location = new Point(38, 326);
            lblThongBao.Name = "lblThongBao";
            lblThongBao.Size = new Size(300, 48);
            lblThongBao.TabIndex = 8;
            lblThongBao.Text = " ";
            // 
            // btnDangNhap
            // 
            btnDangNhap.BorderRadius = 16;
            btnDangNhap.CustomizableEdges = customizableEdges1;
            btnDangNhap.FillColor = Color.FromArgb(17, 24, 39);
            btnDangNhap.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDangNhap.ForeColor = Color.White;
            btnDangNhap.Location = new Point(41, 377);
            btnDangNhap.Name = "btnDangNhap";
            btnDangNhap.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnDangNhap.Size = new Size(294, 48);
            btnDangNhap.TabIndex = 5;
            btnDangNhap.Text = "Đăng nhập";
            btnDangNhap.Click += btnDangNhap_Click;
            // 
            // txtMatKhau
            // 
            txtMatKhau.BorderColor = Color.FromArgb(209, 213, 219);
            txtMatKhau.BorderRadius = 14;
            txtMatKhau.CustomizableEdges = customizableEdges3;
            txtMatKhau.DefaultText = "";
            txtMatKhau.Font = new Font("Segoe UI", 10F);
            txtMatKhau.Location = new Point(41, 232);
            txtMatKhau.Margin = new Padding(3, 4, 3, 4);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.PlaceholderText = "Nhập mật khẩu";
            txtMatKhau.SelectedText = "";
            txtMatKhau.ShadowDecoration.CustomizableEdges = customizableEdges4;
            txtMatKhau.Size = new Size(294, 46);
            txtMatKhau.TabIndex = 3;
            txtMatKhau.UseSystemPasswordChar = true;
            // 
            // lblMatKhau
            // 
            lblMatKhau.AutoSize = true;
            lblMatKhau.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblMatKhau.ForeColor = Color.FromArgb(31, 41, 55);
            lblMatKhau.Location = new Point(37, 204);
            lblMatKhau.Name = "lblMatKhau";
            lblMatKhau.Size = new Size(82, 21);
            lblMatKhau.TabIndex = 5;
            lblMatKhau.Text = "Mật khẩu";
            // 
            // txtTenDangNhap
            // 
            txtTenDangNhap.BorderColor = Color.FromArgb(209, 213, 219);
            txtTenDangNhap.BorderRadius = 14;
            txtTenDangNhap.CustomizableEdges = customizableEdges5;
            txtTenDangNhap.DefaultText = "";
            txtTenDangNhap.Font = new Font("Segoe UI", 10F);
            txtTenDangNhap.Location = new Point(41, 145);
            txtTenDangNhap.Margin = new Padding(3, 4, 3, 4);
            txtTenDangNhap.Name = "txtTenDangNhap";
            txtTenDangNhap.PlaceholderText = "Nhập tên đăng nhập";
            txtTenDangNhap.SelectedText = "";
            txtTenDangNhap.ShadowDecoration.CustomizableEdges = customizableEdges6;
            txtTenDangNhap.Size = new Size(294, 46);
            txtTenDangNhap.TabIndex = 2;
            // 
            // lblTenDangNhap
            // 
            lblTenDangNhap.AutoSize = true;
            lblTenDangNhap.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTenDangNhap.ForeColor = Color.FromArgb(31, 41, 55);
            lblTenDangNhap.Location = new Point(37, 117);
            lblTenDangNhap.Name = "lblTenDangNhap";
            lblTenDangNhap.Size = new Size(123, 21);
            lblTenDangNhap.TabIndex = 3;
            lblTenDangNhap.Text = "Tên đăng nhập";
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.FromArgb(17, 24, 39);
            lblTieuDe.Location = new Point(102, 22);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(172, 41);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "Đăng nhập";
            // 
            // frmDangNhap
            // 
            AcceptButton = btnDangNhap;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(980, 600);
            Controls.Add(pnNen);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmDangNhap";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng nhập hệ thống";
            pnNen.ResumeLayout(false);
            pnTheDangNhap.ResumeLayout(false);
            pnTheDangNhap.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel pnNen;
        private Guna.UI2.WinForms.Guna2Panel pnTheDangNhap;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblTenDangNhap;
        private Guna.UI2.WinForms.Guna2TextBox txtTenDangNhap;
        private Guna.UI2.WinForms.Guna2TextBox txtMatKhau;
        private System.Windows.Forms.Label lblMatKhau;
        private Guna.UI2.WinForms.Guna2Button btnDangNhap;
        private System.Windows.Forms.Label lblThongBao;
        private System.Windows.Forms.CheckBox chkHienMatKhau;
    }
}



