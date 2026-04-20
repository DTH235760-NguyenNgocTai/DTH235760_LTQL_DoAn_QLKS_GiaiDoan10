using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace QLKS.Helpes
{
    internal static class AvatarStorageHelper
    {
        private const int AvatarSize = 256;

        private static string AvatarDirectory =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "QLKS", "Avatars");

        public static bool HasAvatar(int nhanVienId)
        {
            return nhanVienId > 0 && File.Exists(GetAvatarPath(nhanVienId));
        }

        public static Image? LoadAvatar(int nhanVienId)
        {
            if (!HasAvatar(nhanVienId))
            {
                return null;
            }

            try
            {
                using Image source = Image.FromFile(GetAvatarPath(nhanVienId));
                return new Bitmap(source);
            }
            catch
            {
                return null;
            }
        }

        public static bool SaveAvatar(int nhanVienId, string sourcePath, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (nhanVienId <= 0)
            {
                errorMessage = "Không tìm thấy nhân viên để lưu ảnh đại diện.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(sourcePath) || !File.Exists(sourcePath))
            {
                errorMessage = "Không tìm thấy tệp ảnh đã chọn.";
                return false;
            }

            try
            {
                Directory.CreateDirectory(AvatarDirectory);

                using Image source = Image.FromFile(sourcePath);
                using Bitmap avatar = TaoAnhVuong(source, AvatarSize);

                string targetPath = GetAvatarPath(nhanVienId);
                if (File.Exists(targetPath))
                {
                    File.Delete(targetPath);
                }

                avatar.Save(targetPath, ImageFormat.Png);
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = $"Không thể lưu ảnh đại diện. {ex.Message}";
                return false;
            }
        }

        public static bool DeleteAvatar(int nhanVienId, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (nhanVienId <= 0)
            {
                errorMessage = "Không tìm thấy nhân viên để xóa ảnh đại diện.";
                return false;
            }

            try
            {
                string path = GetAvatarPath(nhanVienId);
                if (File.Exists(path))
                {
                    File.Delete(path);
                }

                return true;
            }
            catch (Exception ex)
            {
                errorMessage = $"Không thể xóa ảnh đại diện. {ex.Message}";
                return false;
            }
        }

        private static string GetAvatarPath(int nhanVienId)
        {
            return Path.Combine(AvatarDirectory, $"nhanvien_{nhanVienId}.png");
        }

        private static Bitmap TaoAnhVuong(Image source, int size)
        {
            Bitmap bitmap = new Bitmap(size, size, PixelFormat.Format32bppArgb);

            using Graphics graphics = Graphics.FromImage(bitmap);
            graphics.Clear(Color.Transparent);
            graphics.CompositingQuality = CompositingQuality.HighQuality;
            graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            graphics.SmoothingMode = SmoothingMode.HighQuality;
            graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

            float scale = Math.Min((float)size / source.Width, (float)size / source.Height);
            int drawWidth = Math.Max(1, (int)Math.Round(source.Width * scale));
            int drawHeight = Math.Max(1, (int)Math.Round(source.Height * scale));
            int drawX = (size - drawWidth) / 2;
            int drawY = (size - drawHeight) / 2;

            graphics.DrawImage(source, new Rectangle(drawX, drawY, drawWidth, drawHeight));
            return bitmap;
        }
    }
}
