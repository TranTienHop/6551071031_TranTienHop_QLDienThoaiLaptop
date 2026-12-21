using _6551071031_TranTienHop_QLDienThoaiLaptop.Forms;

namespace _6551071031_TranTienHop_QLDienThoaiLaptop
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new FrmLogin());
        }
    }
}
