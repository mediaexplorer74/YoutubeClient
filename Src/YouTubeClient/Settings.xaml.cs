// Decompiled with JetBrains decompiler
// Type: YouTubeClient.Settings
// Assembly: YouTubeClient, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9D919979-61B2-4D6D-A750-EE7CAA0C65A5
// Assembly location: C:\Users\Admin\Desktop\RE\ytpatched_b3\YouTubeClient.dll

using System;
using System.Diagnostics;
using System.IO.IsolatedStorage;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Navigation;
using IsolatedStorageSettings = YouTubeClient.LegacyIsolatedStorageSettings;

namespace YouTubeClient
{
    public sealed partial class Settings : Page
    {

        public Settings()
        {
            this.InitializeComponent();
            this.LoadSettings();
        }

        private void LoadSettings()
        {
            IsolatedStorageSettings applicationSettings = IsolatedStorageSettings.ApplicationSettings;
            if (applicationSettings.Contains("Theme"))
            {
                if (applicationSettings["Theme"] as string == "Dark")
                    ((ToggleButton)this.DarkThemeRadio).IsChecked = new bool?(true);
                else
                    ((ToggleButton)this.LightThemeRadio).IsChecked = new bool?(true);
            }
            else
                ((ToggleButton)this.LightThemeRadio).IsChecked = new bool?(true);
            ((ToggleButton)this.AutoPlayCheckBox).IsChecked = new bool?(applicationSettings.Contains("AutoPlay") && (bool)applicationSettings["AutoPlay"]);
            ((ToggleButton)this.HDQualityCheckBox).IsChecked = new bool?(!applicationSettings.Contains("PreferHD") || (bool)applicationSettings["PreferHD"]);
            ((ToggleButton)this.BackgroundPlaybackCheckBox).IsChecked = new bool?(applicationSettings.Contains("BackgroundPlayback") && (bool)applicationSettings["BackgroundPlayback"]);
            if (applicationSettings.Contains("VideoQuality"))
            {
                string str = applicationSettings["VideoQuality"] as string;
                foreach (var item in this.VideoQualityComboBox.Items)
                {
                    if (item is ComboBoxItem comboBoxItem && ((ContentControl)comboBoxItem).Content.ToString() == str)
                    {
                        ((Selector)this.VideoQualityComboBox).SelectedItem = (object)comboBoxItem;
                        break;
                    }
                }
            }
            else
                ((Selector)this.VideoQualityComboBox).SelectedIndex = 0;
            ((ToggleButton)this.StartOnHomeCheckBox).IsChecked = new bool?(!applicationSettings.Contains("StartOnHome") || (bool)applicationSettings["StartOnHome"]);
            ((ToggleButton)this.SaveSearchHistoryCheckBox).IsChecked = new bool?(!applicationSettings.Contains("SaveSearchHistory") || (bool)applicationSettings["SaveSearchHistory"]);
            ((ToggleButton)this.NotificationsCheckBox).IsChecked = new bool?(!applicationSettings.Contains("Notifications") || (bool)applicationSettings["Notifications"]);
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (this.Frame != null && this.Frame.CanGoBack)
                this.Frame.GoBack();
        }

        private void SavePersonalizationButton_Click(object sender, RoutedEventArgs e)
        {
            IsolatedStorageSettings applicationSettings = IsolatedStorageSettings.ApplicationSettings;
            IsolatedStorageSettings isolatedStorageSettings1 = applicationSettings;
            bool? isChecked = ((ToggleButton)this.DarkThemeRadio).IsChecked;
            string str = isChecked == true ? "Dark" : "Light";
            isolatedStorageSettings1["Theme"] = (object)str;
            IsolatedStorageSettings isolatedStorageSettings2 = applicationSettings;
            isChecked = ((ToggleButton)this.AutoPlayCheckBox).IsChecked;
            // ISSUE: variable of a boxed type
            bool local1 = isChecked ?? false;
            isolatedStorageSettings2["AutoPlay"] = (object)local1;
            IsolatedStorageSettings isolatedStorageSettings3 = applicationSettings;
            isChecked = ((ToggleButton)this.HDQualityCheckBox).IsChecked;
            // ISSUE: variable of a boxed type
            bool local2 = isChecked ?? true;
            isolatedStorageSettings3["PreferHD"] = (object)local2;
            IsolatedStorageSettings isolatedStorageSettings4 = applicationSettings;
            isChecked = ((ToggleButton)this.BackgroundPlaybackCheckBox).IsChecked;
            // ISSUE: variable of a boxed type
            bool local3 = isChecked ?? false;
            isolatedStorageSettings4["BackgroundPlayback"] = (object)local3;
            if (((Selector)this.VideoQualityComboBox).SelectedItem != null)
                applicationSettings["VideoQuality"] = (object)((ContentControl)((Selector)this.VideoQualityComboBox).SelectedItem).Content.ToString();
            IsolatedStorageSettings isolatedStorageSettings5 = applicationSettings;
            isChecked = ((ToggleButton)this.StartOnHomeCheckBox).IsChecked;
            // ISSUE: variable of a boxed type
            bool local4 = isChecked ?? true;
            isolatedStorageSettings5["StartOnHome"] = (object)local4;
            IsolatedStorageSettings isolatedStorageSettings6 = applicationSettings;
            isChecked = ((ToggleButton)this.SaveSearchHistoryCheckBox).IsChecked;
            // ISSUE: variable of a boxed type
            bool local5 = isChecked ?? true;
            isolatedStorageSettings6["SaveSearchHistory"] = (object)local5;
            IsolatedStorageSettings isolatedStorageSettings7 = applicationSettings;
            isChecked = ((ToggleButton)this.NotificationsCheckBox).IsChecked;
            // ISSUE: variable of a boxed type
            bool local6 = isChecked ?? true;
            isolatedStorageSettings7["Notifications"] = (object)local6;
            applicationSettings.Save();
            MessageBox.Show("Settings saved successfully!");
        }

        private void editapikeys_Click(object sender, RoutedEventArgs e)
        {
            this.Frame?.Navigate(typeof(ApiKeyPage));
        }
    }
}
