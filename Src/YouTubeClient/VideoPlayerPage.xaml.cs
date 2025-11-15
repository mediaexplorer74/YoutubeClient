using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.IO.IsolatedStorage;
using System.Net;
using System.Text;
using MiniJSON;
using IsolatedStorageSettings = YouTubeClient.LegacyIsolatedStorageSettings;
using Windows.UI;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Navigation;

namespace YouTubeClient
{
    public sealed partial class VideoPlayerPage : Page
    {
        private YouTubeVideo currentVideo;
        private bool isFavorite = false;
        private bool isFullscreen = false;
        private StringBuilder debugLog;
        private DispatcherTimer progressTimer;
        private bool isSeeking = false;

        public VideoPlayerPage()
        {
            this.InitializeComponent();
            this.debugLog = new StringBuilder();
            this.InitializeProgressTimer();
            this.ProgressSlider.ValueChanged += this.Slider_ValueChanged;
            this.ProgressSlider.ManipulationStarted += this.Slider_ManipulationStarted;
            this.ProgressSlider.ManipulationCompleted += this.Slider_ManipulationCompleted;
        }

        private void InitializeProgressTimer()
        {
            this.progressTimer = new DispatcherTimer();
            this.progressTimer.Interval = TimeSpan.FromMilliseconds(500.0);
            this.progressTimer.Tick += this.ProgressTimer_Tick;
        }

        private void ProgressTimer_Tick(object sender, object e) => this.UpdateProgress();

        private void UpdateProgress()
        {
            if (!this.VideoPlayer.NaturalDuration.HasTimeSpan || this.isSeeking || this.VideoPlayer.CurrentState != MediaElementState.Playing)
                return;
            try
            {
                TimeSpan position = this.VideoPlayer.Position;
                TimeSpan timeSpan = this.VideoPlayer.NaturalDuration.TimeSpan;
                if (timeSpan.TotalSeconds > 0.0)
                {
                    ((RangeBase)this.ProgressSlider).Value = position.TotalSeconds / timeSpan.TotalSeconds * 100.0;
                    string str1 = this.FormatTimeSpan(position);
                    string str2 = this.FormatTimeSpan(timeSpan);
                    this.CurrentTimeText.Text = str1;
                    this.TotalTimeText.Text = str2;
                    this.NormalCurrentTimeText.Text = str1;
                    this.NormalTotalTimeText.Text = str2;
                }
            }
            catch (Exception ex)
            {
            }
        }

        private string FormatTimeSpan(TimeSpan timeSpan)
        {
            return timeSpan.TotalHours >= 1.0 ? string.Format("{0}:{1:00}:{2:00}", (object)(int)timeSpan.TotalHours, (object)timeSpan.Minutes, (object)timeSpan.Seconds) : string.Format("{0}:{1:00}", (object)timeSpan.Minutes, (object)timeSpan.Seconds);
        }

        private void Slider_ValueChanged(object sender, RangeBaseValueChangedEventArgs e)
        {
            if (!this.isSeeking || !this.VideoPlayer.NaturalDuration.HasTimeSpan)
                return;
            TimeSpan timeSpan = this.VideoPlayer.NaturalDuration.TimeSpan;
            double num = e.NewValue / 100.0 * timeSpan.TotalSeconds;
            this.VideoPlayer.Position = TimeSpan.FromSeconds(num);
            string str = this.FormatTimeSpan(TimeSpan.FromSeconds(num));
            this.CurrentTimeText.Text = str;
            this.NormalCurrentTimeText.Text = str;
        }

        private void Slider_ManipulationStarted(object sender, ManipulationStartedRoutedEventArgs e)
        {
            this.isSeeking = true;
            this.AddDebugLog("Seeking started");
        }

        private void Slider_ManipulationCompleted(object sender, ManipulationCompletedRoutedEventArgs e)
        {
            this.isSeeking = false;
            this.AddDebugLog("Seeking completed");
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            if (e.Parameter is YouTubeVideo video)
            {
                this.currentVideo = video;
            }
            else
            {
                return;
            }

            this.VideoTitle.Text = this.currentVideo.Title ?? "Unknown Title";
            this.VideoAuthor.Text = "By: " + (this.currentVideo.Author ?? "Unknown Author");
            this.VideoViews.Text = "Views: " + (this.currentVideo.ViewCount ?? "Unknown");
            this.VideoDescription.Text = this.currentVideo.Description ?? "No description available";
            this.LoadVideo();
        }

        private void LoadVideo()
        {
            this.debugLog.Clear();
            this.AddDebugLog("Starting video load process...");
            this.AddDebugLog("Video ID: " + this.currentVideo.VideoId);
            string url = "http://yt.modyleprojects.ru//direct_url?video_id=" + this.currentVideo.VideoId;
            this.AddDebugLog("Loading 7Tube BETA..");
            this.TestDirectPlayback(url);
        }

        private void AddDebugLog(string message)
        {
            this.debugLog.AppendLine(message);
            this.LoadingText.Text = this.debugLog.ToString();
            Debug.WriteLine("DEBUG: " + message);
        }

        private void TestDirectPlayback(string url)
        {
            try
            {
                this.AddDebugLog("Testing direct URL playback...");
                this.TryAlternativeMethod();
                this.VideoPlayer.Source = new Uri(url, UriKind.Absolute);
                this.VideoPlayer.MediaOpened += this.VideoPlayer_MediaOpened;
                this.VideoPlayer.MediaFailed += this.VideoPlayer_MediaFailed;
                this.VideoPlayer.BufferingProgressChanged += this.VideoPlayer_BufferingProgressChanged;
                this.VideoPlayer.CurrentStateChanged += this.VideoPlayer_CurrentStateChanged;
                this.AddDebugLog("Video source set, waiting for events...");
            }
            catch (Exception ex)
            {
                this.AddDebugLog("Error setting video source: " + ex.Message);
                this.TryAlternativeMethod();
            }
        }

        private void GetDirectVideoUrl()
        {
            try
            {
                this.AddDebugLog("Attempting to get direct video URL from API...");
                string url = "http://yt.modyleprojects.ru//direct_url?video_id=" + this.currentVideo.VideoId;
                HttpWebRequest request = WebRequest.Create(url) as HttpWebRequest;
                if (request == null)
                {
                    this.AddDebugLog("Failed to create request");
                }
                else
                {
                    request.Method = "GET";
                    request.BeginGetResponse((AsyncCallback)(result =>
                    {
                        try
                        {
                            HttpWebResponse response = request.EndGetResponse(result) as HttpWebResponse;
                            if (response == null)
                            {
                                this.AddDebugLog("Null response");
                            }
                            else
                            {
                                this.AddDebugLog("Response status: " + (object)response.StatusCode);
                                this.AddDebugLog("Content type: " + response.ContentType);
                                if (response.ContentType.Contains("video") || response.ContentType.Contains("mp4"))
                                {
                                    this.AddDebugLog("This is a video stream, trying to play directly...");
                                    this.PlayVideoStream(response.ResponseUri.ToString());
                                }
                                else
                                {
                                    using (Stream responseStream = response.GetResponseStream())
                                    {
                                        using (StreamReader streamReader = new StreamReader(responseStream))
                                        {
                                            string end = streamReader.ReadToEnd();
                                            this.AddDebugLog("Response text length: " + (object)end.Length);
                                            if (end.Length < 500)
                                            {
                                                this.ExtractAndPlayUrl(end);
                                            }
                                            else
                                            {
                                                this.AddDebugLog("Large response, likely video data - trying direct play");
                                                this.PlayVideoStream(url);
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            this.AddDebugLog("Error in GetDirectVideoUrl: " + ex.Message);
                        }
                    }), (object)null);
                }
            }
            catch (Exception ex)
            {
                this.AddDebugLog("Error getting direct URL: " + ex.Message);
            }
        }

        private void VideoPlayer_MediaOpened(object sender, RoutedEventArgs e)
        {
            this.AddDebugLog("✅ Media opened successfully!");
            this.progressTimer.Start();
            if (this.VideoPlayer.NaturalDuration.HasTimeSpan)
            {
                string str = this.FormatTimeSpan(this.VideoPlayer.NaturalDuration.TimeSpan);
                this.TotalTimeText.Text = str;
                this.NormalTotalTimeText.Text = str;
                this.AddDebugLog("Video duration: " + str);
            }
            this.AddDebugLog("Starting playback...");
            ((UIElement)this.DebugScrollViewer).Visibility = (Visibility)1;
        }

        private void VideoPlayer_MediaFailed(object sender, ExceptionRoutedEventArgs e)
        {
            this.AddDebugLog("❌ Media failed: " + e.ErrorMessage);
            this.progressTimer.Stop();
            this.TryAlternativeMethod();
        }

        private void VideoPlayer_BufferingProgressChanged(object sender, RoutedEventArgs e)
        {
            if (this.VideoPlayer.BufferingProgress % 0.25 != 0.0)
                return;
            this.AddDebugLog("Buffering progress: " + (this.VideoPlayer.BufferingProgress * 100.0).ToString("0") + "%");
        }

        private void VideoPlayer_CurrentStateChanged(object sender, RoutedEventArgs e)
        {
            this.AddDebugLog("Player state: " + (object)this.VideoPlayer.CurrentState);
        }

        private void TryAlternativeMethod()
        {
            this.AddDebugLog("Trying alternative playback method...");
            this.GetDirectVideoUrl();
        }

        private void PlayVideoStream(string videoUrl)
        {
            try
            {
                this.AddDebugLog("Playing video stream from: " + videoUrl);
                this.VideoPlayer.MediaOpened -= this.VideoPlayer_MediaOpened;
                this.VideoPlayer.MediaFailed -= this.VideoPlayer_MediaFailed;
                this.VideoPlayer.BufferingProgressChanged -= this.VideoPlayer_BufferingProgressChanged;
                this.VideoPlayer.CurrentStateChanged -= this.VideoPlayer_CurrentStateChanged;
                this.VideoPlayer.MediaOpened += this.VideoPlayer_MediaOpened;
                this.VideoPlayer.MediaFailed += this.VideoPlayer_MediaFailed;
                this.VideoPlayer.BufferingProgressChanged += this.VideoPlayer_BufferingProgressChanged;
                this.VideoPlayer.CurrentStateChanged += this.VideoPlayer_CurrentStateChanged;
                this.VideoPlayer.Source = new Uri(videoUrl, UriKind.Absolute);
                this.AddDebugLog("Video source set to stream URL");
            }
            catch (Exception ex)
            {
                this.AddDebugLog("Error playing video stream: " + ex.Message);
            }
        }

        private void ExtractAndPlayUrl(string responseText)
        {
            try
            {
                this.AddDebugLog("Extracting URL from response...");
                try
                {
                    object obj = Json.Deserialize(responseText);
                    if (obj != null)
                    {
                        if (obj is Dictionary<string, object> dict)
                        {
                            string stringValue = this.GetStringValue(dict, "url");
                            if (string.IsNullOrEmpty(stringValue))
                                stringValue = this.GetStringValue(dict, "video_url");
                            if (string.IsNullOrEmpty(stringValue))
                                stringValue = this.GetStringValue(dict, "direct_url");
                            if (string.IsNullOrEmpty(stringValue))
                                stringValue = this.GetStringValue(dict, "source");
                            if (!string.IsNullOrEmpty(stringValue))
                            {
                                this.AddDebugLog("Found URL in JSON: " + stringValue);
                                this.PlayVideoStream(stringValue);
                                return;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    this.AddDebugLog("JSON parsing failed: " + ex.Message);
                }
                if (responseText.Contains("http"))
                {
                    int startIndex = responseText.IndexOf("http");
                    int num = responseText.IndexOf("\"", startIndex);
                    if (num == -1)
                        num = responseText.IndexOf("}", startIndex);
                    if (num == -1)
                        num = responseText.IndexOf(",", startIndex);
                    if (num == -1)
                        num = responseText.IndexOf("\n", startIndex);
                    if (num == -1)
                        num = responseText.Length;
                    if (startIndex >= 0 && num > startIndex)
                    {
                        string videoUrl = responseText.Substring(startIndex, num - startIndex).Trim();
                        this.AddDebugLog("Extracted URL from text: " + videoUrl);
                        this.PlayVideoStream(videoUrl);
                        return;
                    }
                }
                this.AddDebugLog("No playable URL found in response");
                MessageBox.Show("Could not find playable video URL");
            }
            catch (Exception ex)
            {
                this.AddDebugLog("Error extracting URL: " + ex.Message);
            }
        }

        private string GetStringValue(Dictionary<string, object> dict, string key)
        {
            try
            {
                if (dict != null && dict.ContainsKey(key))
                {
                    object obj = dict[key];
                    if (obj != null)
                        return obj.ToString();
                }
            }
            catch (Exception ex)
            {
                this.AddDebugLog("Error getting value for " + key + ": " + ex.Message);
            }
            return (string)null;
        }

        private void FullscreenButton_Click(object sender, RoutedEventArgs e)
        {
            this.ToggleFullscreen();
        }

        private void ToggleFullscreen()
        {
            if (this.isFullscreen)
                this.ExitFullscreen();
            else
                this.EnterFullscreen();
        }

        private void EnterFullscreen()
        {
            this.isFullscreen = true;
            ((UIElement)this.HeaderPanel).Visibility = (Visibility)1;
            ((UIElement)this.ControlsPanel).Visibility = (Visibility)1;
            ((FrameworkElement)this.VideoPlayer).HorizontalAlignment = (HorizontalAlignment)3;
            ((FrameworkElement)this.VideoPlayer).VerticalAlignment = (VerticalAlignment)3;
            ((ContentControl)this.FullscreenButton).Content = (object)"⛶ Exit";
            ((UIElement)this.ProgressOverlay).Visibility = (Visibility)0;
            DispatcherTimer hideProgressTimer = new DispatcherTimer();
            hideProgressTimer.Interval = TimeSpan.FromSeconds(3.0);
            hideProgressTimer.Tick += (sender, args) =>
            {
                ((UIElement)this.ProgressOverlay).Visibility = (Visibility)1;
                hideProgressTimer.Stop();
            };
            hideProgressTimer.Start();
            this.AddDebugLog("Entered fullscreen mode");
        }

        private void ExitFullscreen()
        {
            this.isFullscreen = false;
            ((UIElement)this.HeaderPanel).Visibility = (Visibility)0;
            ((UIElement)this.ControlsPanel).Visibility = (Visibility)0;
            ((FrameworkElement)this.VideoPlayer).HorizontalAlignment = (HorizontalAlignment)1;
            ((FrameworkElement)this.VideoPlayer).VerticalAlignment = (VerticalAlignment)1;
            ((ContentControl)this.FullscreenButton).Content = (object)"⛶ Fullscreen";
            ((UIElement)this.ProgressOverlay).Visibility = (Visibility)1;
            this.AddDebugLog("Exited fullscreen mode");
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (this.isFullscreen)
            {
                this.ExitFullscreen();
            }
            else
            {
                this.VideoPlayer.Stop();
                this.VideoPlayer.Source = (Uri)null;
                if (this.Frame != null && this.Frame.CanGoBack)
                    this.Frame.GoBack();
            }
        }

        private void PlayButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                this.VideoPlayer.Play();
                this.AddDebugLog("Manual play triggered");
                if (this.progressTimer.IsEnabled)
                    return;
                this.progressTimer.Start();
            }
            catch (Exception ex)
            {
                this.AddDebugLog("Error playing: " + ex.Message);
            }
        }

        private void PauseButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                this.VideoPlayer.Pause();
                this.AddDebugLog("Manual pause triggered");
            }
            catch (Exception ex)
            {
                this.AddDebugLog("Error pausing: " + ex.Message);
            }
        }

        private void CheckIfFavorite()
        {
            try
            {
                List<YouTubeVideo> youTubeVideoList = this.LoadFavorites();
                this.isFavorite = false;
                foreach (YouTubeVideo youTubeVideo in youTubeVideoList)
                {
                    if (youTubeVideo.VideoId == this.currentVideo.VideoId)
                    {
                        this.isFavorite = true;
                        break;
                    }
                }
                this.UpdateFavoriteButton();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error checking favorites: " + ex.Message);
            }
        }

        private void UpdateFavoriteButton()
        {
            if (this.isFavorite)
            {
                ((ContentControl)this.FavoriteButton).Content = (object)"♥";
                ((Control)this.FavoriteButton).Foreground = (Brush)new SolidColorBrush(Colors.Red);
            }
            else
            {
                ((ContentControl)this.FavoriteButton).Content = (object)"♡";
                ((Control)this.FavoriteButton).Foreground = (Brush)new SolidColorBrush(Colors.White);
            }
        }

        private void FavoriteButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                List<YouTubeVideo> favorites = this.LoadFavorites();
                if (this.isFavorite)
                {
                    List<YouTubeVideo> youTubeVideoList = new List<YouTubeVideo>();
                    foreach (YouTubeVideo youTubeVideo in favorites)
                    {
                        if (youTubeVideo.VideoId != this.currentVideo.VideoId)
                            youTubeVideoList.Add(youTubeVideo);
                    }
                    favorites = youTubeVideoList;
                    this.isFavorite = false;
                    MessageBox.Show("Removed from favorites");
                }
                else if (!this.IsVideoInFavorites(favorites, this.currentVideo))
                {
                    favorites.Add(this.currentVideo);
                    this.isFavorite = true;
                    MessageBox.Show("Added to favorites!");
                }
                else
                {
                    MessageBox.Show("Already in favorites!");
                    this.isFavorite = true;
                }
                this.SaveFavorites(favorites);
                this.UpdateFavoriteButton();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating favorites: " + ex.Message);
            }
        }

        private List<YouTubeVideo> LoadFavorites()
        {
            try
            {
                IsolatedStorageSettings applicationSettings = IsolatedStorageSettings.ApplicationSettings;
                if (applicationSettings.Contains("Favorites"))
                {
                    if (applicationSettings["Favorites"] is List<YouTubeVideo> youTubeVideoList)
                        return youTubeVideoList;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error loading favorites: " + ex.Message);
            }
            return new List<YouTubeVideo>();
        }

        private void SaveFavorites(List<YouTubeVideo> favorites)
        {
            try
            {
                IsolatedStorageSettings applicationSettings = IsolatedStorageSettings.ApplicationSettings;
                if (applicationSettings.Contains("Favorites"))
                    applicationSettings["Favorites"] = (object)favorites;
                else
                    applicationSettings.Add("Favorites", (object)favorites);
                applicationSettings.Save();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error saving favorites: " + ex.Message);
            }
        }

        private bool IsVideoInFavorites(List<YouTubeVideo> favorites, YouTubeVideo video)
        {
            foreach (YouTubeVideo favorite in favorites)
            {
                if (favorite.VideoId == video.VideoId)
                    return true;
            }
            return false;
        }

        private void RetryButton_Click(object sender, RoutedEventArgs e)
        {
            ((UIElement)this.DebugScrollViewer).Visibility = (Visibility)0;
            this.LoadVideo();
        }

        private void ShowDebugButton_Click(object sender, RoutedEventArgs e)
        {
            if (((UIElement)this.DebugScrollViewer).Visibility == 0)
                ((UIElement)this.DebugScrollViewer).Visibility = (Visibility)1;
            else
                ((UIElement)this.DebugScrollViewer).Visibility = (Visibility)0;
        }

        protected override void OnNavigatedFrom(NavigationEventArgs e)
        {
            if (this.progressTimer != null)
                this.progressTimer.Stop();
            this.VideoPlayer.Stop();
            this.VideoPlayer.Source = (Uri)null;
            base.OnNavigatedFrom(e);
        }
    }
}
