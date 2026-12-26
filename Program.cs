using System;
using System.Configuration;
using System.IO;
using System.Windows.Forms;

namespace KhabarBari
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.ThreadException += (sender, e) => MessageBox.Show(e.Exception.Message, "Khabar Bari", MessageBoxButtons.OK, MessageBoxIcon.Information);
            try
            {
                // Keep the existing Khabar Bari database when upgrading.
                string file = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "KhabarBari", "KhabarBari.db");
                using (var db = new Database(file, ConfigurationManager.AppSettings["SqlServer"]))
                {
                    App.Store = new Store(db);
                    App.Store.Initialize();
                    App.Context = new ApplicationContext(new LoginForm());
                    Application.Run(App.Context);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Khabar Bari startup", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
