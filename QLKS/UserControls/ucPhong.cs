using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using QLKS.Data.Entities.Nhom_Phong;
using QLKS.Enums;

namespace QLKS.UserControls
{
    public partial class ucPhong : UserControl
    {
        private string soPhong = "000";
        private string loaiPhong = "Loại phòng";
        private int soNguoi = 0;
        private TrangThaiPhong trangThai = TrangThaiPhong.Trong;
        private bool dangDuocChon;

        public ucPhong()
        {
            InitializeComponent();
            DoubleBuffered = true;
            Cursor = Cursors.Hand;
            Load += ucPhong_Load;
            Paint += ucPhong_Paint;
            CapNhatThongTinHienThi();
            CapNhatMauSacTheoTrangThai();
        }

        [Category("Phong")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string SoPhong
        {
            get => soPhong;
            set
            {
                soPhong = string.IsNullOrWhiteSpace(value) ? "---" : value.Trim();
                CapNhatThongTinHienThi();
            }
        }

        [Category("Phong")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string LoaiPhong
        {
            get => loaiPhong;
            set
            {
                loaiPhong = string.IsNullOrWhiteSpace(value) ? "Loại phòng" : value.Trim();
                CapNhatThongTinHienThi();
            }
        }

        [Category("Phong")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SoNguoi
        {
            get => soNguoi;
            set
            {
                soNguoi = value < 0 ? 0 : value;
                CapNhatThongTinHienThi();
            }
        }

        [Category("Phong")]
        [DefaultValue(TrangThaiPhong.Trong)]
        public TrangThaiPhong TrangThai
        {
            get => trangThai;
            set
            {
                trangThai = value;
                CapNhatMauSacTheoTrangThai();
            }
        }

        [Browsable(false)]
        public Phong? DuLieuPhong { get; private set; }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool DangDuocChon
        {
            get => dangDuocChon;
            set
            {
                dangDuocChon = value;
                Invalidate();
            }
        }

        public void GanDuLieu(Phong phong)
        {
            ArgumentNullException.ThrowIfNull(phong);

            DuLieuPhong = phong;
            SoPhong = phong.SoPhong;
            LoaiPhong = phong.LoaiPhong?.TenLoaiPhong ?? "Loại phòng";
            SoNguoi = phong.LoaiPhong?.SoNguoiToiDa ?? 0;
            TrangThai = phong.TrangThai;
        }

        public void GanDuLieu(string soPhong, string loaiPhong, int soNguoi, TrangThaiPhong trangThaiPhong)
        {
            SoPhong = soPhong;
            LoaiPhong = loaiPhong;
            SoNguoi = soNguoi;
            TrangThai = trangThaiPhong;
        }

        private void ucPhong_Load(object? sender, EventArgs e)
        {
            CapNhatThongTinHienThi();
            CapNhatMauSacTheoTrangThai();
        }

        public void DatChon(bool selected)
        {
            DangDuocChon = selected;
        }

        private void CapNhatThongTinHienThi()
        {
            lbSoPhong.Text = soPhong;
            lbLoaiPhong.Text = loaiPhong;
            lbSoNguoi.Text = $"{soNguoi} người";
        }

        private void CapNhatMauSacTheoTrangThai()
        {
            Color mauNen = LayMauNenTheoTrangThai(trangThai);
            Color mauChu = LayMauChuTheoTrangThai(trangThai);

            BackColor = mauNen;
            lbSoPhong.ForeColor = mauChu;
            lbLoaiPhong.ForeColor = mauChu;
            lbSoNguoi.ForeColor = mauChu;
            Invalidate();
        }

        private void ucPhong_Paint(object? sender, PaintEventArgs e)
        {
            Rectangle rect = new Rectangle(1, 1, Width - 3, Height - 3);
            using Pen pen = new Pen(dangDuocChon ? Color.FromArgb(15, 23, 42) : Color.FromArgb(255, 255, 255, 160), dangDuocChon ? 3F : 1.5F);
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            e.Graphics.DrawRectangle(pen, rect);
        }

        private Color LayMauNenTheoTrangThai(TrangThaiPhong trangThaiPhong)
        {
            switch (trangThaiPhong)
            {
                case TrangThaiPhong.DangDat:
                    return Color.FromArgb(255, 244, 204);
                case TrangThaiPhong.DangO:
                    return Color.FromArgb(255, 228, 225);
                case TrangThaiPhong.DangDon:
                    return Color.FromArgb(221, 242, 253);
                case TrangThaiPhong.BaoTri:
                    return Color.FromArgb(230, 230, 230);
                default:
                    return Color.FromArgb(220, 252, 231);
            }
        }

        private Color LayMauChuTheoTrangThai(TrangThaiPhong trangThaiPhong)
        {
            switch (trangThaiPhong)
            {
                case TrangThaiPhong.DangDat:
                    return Color.FromArgb(146, 64, 14);
                case TrangThaiPhong.DangO:
                    return Color.FromArgb(153, 27, 27);
                case TrangThaiPhong.DangDon:
                    return Color.FromArgb(30, 64, 175);
                case TrangThaiPhong.BaoTri:
                    return Color.FromArgb(75, 85, 99);
                default:
                    return Color.FromArgb(22, 101, 52);
            }
        }
    }
}



