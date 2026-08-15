using QuanLyGiay.GUI;

namespace QuanLyGiay
{
    internal static class Program
    {
        public static string ChucVuDangNhap = "";
        public static string TenDangNhap = "";
        public static int MaNV = 0;

        public static int MaVaiTroDangNhap = 0;

        [STAThread]
        static void Main()
        {
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            ApplicationConfiguration.Initialize();
            Application.Run(new FormDangNhap());
        }
    }
}