using Cinema_Hub;
using Cinema_Hub.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;
using System.Globalization;
using System.Threading;
using System.IO;

namespace Cinema_Hub
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            InitializeDatabase();

            string language = ConfigurationManager.AppSettings["language"];

            Thread.CurrentThread.CurrentCulture = new CultureInfo(language);
            Thread.CurrentThread.CurrentUICulture = new CultureInfo(language);

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LogInForm());
        }

        private static void InitializeDatabase()
        {
            string appFolder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "CinemaHub");

            string dataFolder = Path.Combine(appFolder, "Data");

            Directory.CreateDirectory(dataFolder);

            string sourceDatabase = Path.Combine(
                Application.StartupPath, "Data", "CinemaHub.mdf");

            string destinationDatabase = Path.Combine(
                dataFolder, "CinemaHub.mdf");

            if (!File.Exists(destinationDatabase))
            {
                File.Copy(sourceDatabase, destinationDatabase);

                string sourceLog = Path.Combine(
                    Application.StartupPath, "Data", "CinemaHub_log.ldf");

                string destinationLog = Path.Combine(
                    dataFolder, "CinemaHub_log.ldf");

                if (File.Exists(sourceLog))
                {
                    File.Copy(sourceLog, destinationLog);
                }
            }

            AppDomain.CurrentDomain.SetData("DataDirectory", appFolder);
        }
    }
}