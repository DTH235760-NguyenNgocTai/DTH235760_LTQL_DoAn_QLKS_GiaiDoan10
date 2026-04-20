namespace QLKS.UserControls
{
    partial class ucPhong
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lbSoPhong = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lbLoaiPhong = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lbSoNguoi = new Guna.UI2.WinForms.Guna2HtmlLabel();
            SuspendLayout();
            // 
            // lbSoPhong
            // 
            lbSoPhong.BackColor = Color.Transparent;
            lbSoPhong.Font = new Font("Times New Roman", 16F, FontStyle.Bold);
            lbSoPhong.Location = new Point(63, 10);
            lbSoPhong.Name = "lbSoPhong";
            lbSoPhong.Size = new Size(45, 33);
            lbSoPhong.TabIndex = 0;
            lbSoPhong.Text = "000";
            // 
            // lbLoaiPhong
            // 
            lbLoaiPhong.BackColor = Color.Transparent;
            lbLoaiPhong.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            lbLoaiPhong.Location = new Point(67, 58);
            lbLoaiPhong.Name = "lbLoaiPhong";
            lbLoaiPhong.Size = new Size(36, 25);
            lbLoaiPhong.TabIndex = 1;
            lbLoaiPhong.Text = "VIP";
            // 
            // lbSoNguoi
            // 
            lbSoNguoi.BackColor = Color.Transparent;
            lbSoNguoi.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            lbSoNguoi.Location = new Point(74, 98);
            lbSoNguoi.Name = "lbSoNguoi";
            lbSoNguoi.Size = new Size(23, 25);
            lbSoNguoi.TabIndex = 2;
            lbSoNguoi.Text = "01";
            // 
            // ucPhong
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Green;
            Controls.Add(lbSoNguoi);
            Controls.Add(lbLoaiPhong);
            Controls.Add(lbSoPhong);
            Name = "ucPhong";
            Size = new Size(170, 150);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Guna.UI2.WinForms.Guna2HtmlLabel lbSoPhong;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbLoaiPhong;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbSoNguoi;
    }
}
