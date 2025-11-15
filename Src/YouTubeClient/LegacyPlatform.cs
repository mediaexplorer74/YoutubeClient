using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Windows.Storage;
using Windows.UI.Popups;
using Windows.UI.Xaml.Controls;

namespace YouTubeClient
{
    public enum MessageBoxButton
    {
        OK = 0,
        OKCancel = 1,
        YesNo = 2
    }

    /// <summary>
    /// Обёртка над старым IsolatedStorageSettings для совместимости с существующим кодом.
    /// Внутри использует ApplicationData.Current.LocalSettings.
    /// </summary>
    public sealed class LegacyIsolatedStorageSettings
    {
        public static LegacyIsolatedStorageSettings ApplicationSettings { get; } = new LegacyIsolatedStorageSettings();

        private ApplicationDataContainer Local => ApplicationData.Current.LocalSettings;

        public bool Contains(string key) => this.Local.Values.ContainsKey(key);

        public object this[string key]
        {
            get => this.Local.Values.ContainsKey(key) ? this.Local.Values[key] : null;
            set => this.Local.Values[key] = value;
        }

        public void Add(string key, object value) => this.Local.Values[key] = value;

        public void Save()
        {
            // В UWP LocalSettings сохраняется автоматически, так что ничего делать не нужно.
        }
    }

    /// <summary>
    /// Helper для показа сообщений вместо старого MessageBox.Show.
    /// </summary>
    public static class UiMessage
    {
        public static async Task ShowAsync(string message, string title = null)
        {
            // Для простоты используем ContentDialog; можно заменить на MessageDialog при желании.
            var dialog = new ContentDialog
            {
                Title = string.IsNullOrEmpty(title) ? "" : title,
                Content = message,
                CloseButtonText = "OK"
            };

            await dialog.ShowAsync();
        }
    }

    /// <summary>
    /// Совместимый "MessageBox" поверх UiMessage, чтобы не переписывать весь код сразу.
    /// </summary>
    public static class MessageBox
    {
        public static async void Show(string message)
        {
            //await UiMessage.ShowAsync(message);
        }

        public static async void Show(string message, string caption)
        {
            //await UiMessage.ShowAsync(message, caption);
        }

        public static async void Show(string message, string caption, MessageBoxButton button)
        {
            // Кнопка здесь не влияет на поведение, сохраняем только текст и заголовок.
            //await UiMessage.ShowAsync(message, caption);
        }
    }
}
