using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cinema_Hub.Localization
{
    internal class ChangeLanguage
    {
        public static void UpdateConfig(string key, string value)
        {
            Configuration config = ConfigurationManager
                .OpenExeConfiguration(ConfigurationUserLevel.None);

            config.AppSettings.Settings[key].Value = value;

            config.Save(ConfigurationSaveMode.Modified);

            ConfigurationManager.RefreshSection("appSettings");
        }
    }
}
