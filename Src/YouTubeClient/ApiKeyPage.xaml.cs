using System;
using System.Diagnostics;
using System.IO.IsolatedStorage;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Navigation;
using IsolatedStorageSettings = YouTubeClient.LegacyIsolatedStorageSettings;

namespace YouTubeClient
{
    public sealed partial class ApiKeyPage : Page
    {
        public ApiKeyPage()
        {
            this.InitializeComponent();
            this.LoadSavedApiKey();
        }

        private void LoadSavedApiKey()
        {
            if (!IsolatedStorageSettings.ApplicationSettings.Contains("YouTubeApiKey"))
                return;
            this.ApiKeyTextBox.Text = IsolatedStorageSettings.ApplicationSettings["YouTubeApiKey"] as string;
        }

        private void SaveApiKeyButton_Click(object sender, RoutedEventArgs e)
        {
            string str = this.ApiKeyTextBox.Text.Trim();
            if (string.IsNullOrEmpty(str))
            {
                MessageBox.Show("Please enter a valid API key");
            }
            else
            {
                if (!IsolatedStorageSettings.ApplicationSettings.Contains("YouTubeApiKey"))
                    IsolatedStorageSettings.ApplicationSettings.Add("YouTubeApiKey", (object)str);
                else
                    IsolatedStorageSettings.ApplicationSettings["YouTubeApiKey"] = (object)str;
                IsolatedStorageSettings.ApplicationSettings.Save();
                MessageBox.Show("API Key saved successfully!");
                this.Frame.Navigate(typeof(MainPage), "refresh=true");
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (this.Frame != null && this.Frame.CanGoBack)
                this.Frame.GoBack();
            else if (this.Frame != null)
                this.Frame.Navigate(typeof(MainPage));
        }

        private void SettingsButton_Click(object sender, RoutedEventArgs e)
        {
            this.Frame.Navigate(typeof(Settings));
        }
    }
}
