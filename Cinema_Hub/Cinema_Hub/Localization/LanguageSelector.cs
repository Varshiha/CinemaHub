using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;

namespace Cinema_Hub.Localization
{
    public partial class LanguageSelector : UserControl
    {
        public LanguageSelector()
        {
            InitializeComponent();

            string language = ConfigurationManager.AppSettings["language"];

            switch (language)
            {
                case "en-CA":
                    languageComboBox.SelectedIndex = 0;
                    break;

                case "fr-CA":
                    languageComboBox.SelectedIndex = 1;
                    break;

                case "es-ES":
                    languageComboBox.SelectedIndex = 2;
                    break;

                default:
                    languageComboBox.SelectedIndex = 0;
                    break;
            }
        }

        private void languageComboBox_SelectionChangeCommitted(object sender, EventArgs e)
        {
            string language = "en-CA";
            switch (languageComboBox.SelectedIndex)
            {
                case 0:
                    language = "en-CA";
                    break;
                case 1:
                    language = "fr-CA";
                    break;
                case 2:
                    language = "es-ES";
                    break;
            }
            ChangeLanguage.UpdateConfig("language", language);
            Application.Restart();
        }
    }
}
