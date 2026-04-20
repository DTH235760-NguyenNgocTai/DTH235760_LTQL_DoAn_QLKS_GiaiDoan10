namespace QLKS
{
    using QLKS.Forms;
    using QLKS.Helpes;

    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            SessionDangNhap.XoaThongTin();

            while (true)
            {
                using frmDangNhap frmLogin = new frmDangNhap();
                if (frmLogin.ShowDialog() != DialogResult.OK || !SessionDangNhap.DaDangNhap)
                {
                    break;
                }

                Application.Run(new frmMain());

                if (!SessionDangNhap.YeuCauDangNhapLai)
                {
                    break;
                }
            }
        }
    }
}
