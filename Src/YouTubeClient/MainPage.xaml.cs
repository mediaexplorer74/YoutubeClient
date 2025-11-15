// Decompiled with JetBrains decompiler
// Type: YouTubeClient.MainPage
// Assembly: YouTubeClient, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9D919979-61B2-4D6D-A750-EE7CAA0C65A5
// Assembly location: C:\Users\Admin\Desktop\RE\ytpatched_b3\YouTubeClient.dll

using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.IO.IsolatedStorage;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using MiniJSON;
using Windows.System;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Navigation;
using IsolatedStorageSettings = YouTubeClient.LegacyIsolatedStorageSettings;

namespace YouTubeClient
{
    public sealed partial class MainPage : Page
    {
        private List<YouTubeVideo> searchResults = new List<YouTubeVideo>();
        private ObservableCollection<YouTubeVideo> trendingVideos = new ObservableCollection<YouTubeVideo>();
        private List<YouTubeVideo> favorites = new List<YouTubeVideo>();
        private string apiKey;

        public MainPage()
        {
            this.InitializeComponent();
            this.LoadApiKey();
            this.CheckApiKeyStatus();
            this.LoadFavoritesFromStorage();
            ((ItemsControl)this.TrendingList).ItemsSource = (IEnumerable)this.trendingVideos;
        }

        private void MainPanorama_Loaded(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(this.apiKey))
                return;
            this.LoadTopVideos();
        }

        private void CheckApiKeyStatus()
        {
            if (string.IsNullOrEmpty(this.apiKey))
                ((UIElement)this.ApiKeyWarning).Visibility = (Visibility)0;
            else
                ((UIElement)this.ApiKeyWarning).Visibility = (Visibility)1;
        }

        private void LoadApiKey()
        {
            try
            {
                if (!IsolatedStorageSettings.ApplicationSettings.Contains("YouTubeApiKey"))
                    return;
                this.apiKey = IsolatedStorageSettings.ApplicationSettings["YouTubeApiKey"] as string;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading API key: " + ex.Message);
            }
        }

        private void SettingsButton_Click(object sender, RoutedEventArgs e)
        {
            this.Frame?.Navigate(typeof(ApiKeyPage));
        }

        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(this.apiKey))
            {
                MessageBox.Show("Please set up your YouTube API key first in Settings");
            }
            else
            {
                string text = this.SearchBox.Text;
                if (!string.IsNullOrEmpty(text))
                {
                    ((UIElement)this.SearchProgress).Visibility = (Visibility)0;
                    ((Control)this.SearchButton).IsEnabled = false;
                    this.SearchVideos(text);
                }
                else
                    MessageBox.Show("Please enter a search term");
            }
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ((Control)this.SearchButton).IsEnabled = !string.IsNullOrEmpty(this.SearchBox.Text);
        }

        private void SearchBox_KeyDown(object sender, KeyRoutedEventArgs e)
        {
            if (e.Key == VirtualKey.Enter && !string.IsNullOrEmpty(this.SearchBox.Text))
                this.SearchButton_Click(sender, new RoutedEventArgs());
        }

        private void LoadTopVideos()
        {
            try
            {
                ((UIElement)this.TrendingProgress).Visibility = (Visibility)0;
                this.MakeApiRequest("http://yt.legacyprojects.ru/get_top_videos.php?apikey=" + Uri.EscapeDataString(this.apiKey), new Action<string>(this.TopVideosCallback));
            }
            catch (Exception ex)
            {
                ((UIElement)this.TrendingProgress).Visibility = (Visibility)1;
                MessageBox.Show("Error loading trending videos: " + ex.Message);
            }
        }

        private void TopVideosCallback(string response)
        {
            try
            {
                ((UIElement)this.TrendingProgress).Visibility = (Visibility)1;
                if (string.IsNullOrEmpty(response))
                {
                    MessageBox.Show("Empty response from trending videos");
                }
                else
                {
                    List<YouTubeVideo> youTubeVideoList = this.ParseVideosFromJson(response) ?? new List<YouTubeVideo>();
                    this.trendingVideos.Clear();
                    int num = 0;
                    foreach (YouTubeVideo youTubeVideo in youTubeVideoList)
                    {
                        if (num < 7)
                        {
                            this.trendingVideos.Add(youTubeVideo);
                            ++num;
                        }
                        else
                            break;
                    }
                    if (this.trendingVideos.Count == 0)
                        MessageBox.Show("No trending videos found");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error parsing trending videos: " + ex.Message);
            }
        }

        private void TrendingList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!(((Selector)this.TrendingList).SelectedItem is YouTubeVideo selectedItem))
                return;
            this.NavigateToVideoPlayer(selectedItem);
            ((Selector)this.TrendingList).SelectedItem = (object)null;
        }

        private void PlayVideo_Click(object sender, RoutedEventArgs e)
        {
            if (!(sender is Button button) || !(((FrameworkElement)button).Tag is YouTubeVideo tag))
                return;
            this.NavigateToVideoPlayer(tag);
        }

        private void AddToFavorites_Click(object sender, RoutedEventArgs e)
        {
            if (!(sender is Button button))
                return;
            if (((FrameworkElement)button).Tag is YouTubeVideo tag && !this.IsVideoInFavorites(tag))
            {
                this.favorites.Add(tag);
                this.SaveFavoritesToStorage();
                this.UpdateFavoritesList();
                MessageBox.Show("Added to favorites!");
            }
            else
                MessageBox.Show("Already in favorites!");
        }

        private void RemoveFromFavorites_Click(object sender, RoutedEventArgs e)
        {
            if (!(sender is Button button) || !(((FrameworkElement)button).Tag is YouTubeVideo tag))
                return;
            List<YouTubeVideo> youTubeVideoList = new List<YouTubeVideo>();
            foreach (YouTubeVideo favorite in this.favorites)
            {
                if (favorite.VideoId != tag.VideoId)
                    youTubeVideoList.Add(favorite);
            }
            this.favorites = youTubeVideoList;
            this.SaveFavoritesToStorage();
            this.UpdateFavoritesList();
        }

        private bool IsVideoInFavorites(YouTubeVideo video)
        {
            foreach (YouTubeVideo favorite in this.favorites)
            {
                if (favorite.VideoId == video.VideoId)
                    return true;
            }
            return false;
        }

        private void UpdateFavoritesList()
        {
            ((ItemsControl)this.FavoritesList).ItemsSource = (IEnumerable)null;
            ((ItemsControl)this.FavoritesList).ItemsSource = (IEnumerable)this.favorites;
            if (this.favorites.Count == 0)
                ((UIElement)this.NoFavoritesText).Visibility = (Visibility)0;
            else
                ((UIElement)this.NoFavoritesText).Visibility = (Visibility)1;
        }

        private void SaveFavoritesToStorage()
        {
            try
            {
                IsolatedStorageSettings applicationSettings = IsolatedStorageSettings.ApplicationSettings;
                if (applicationSettings.Contains("Favorites"))
                    applicationSettings["Favorites"] = (object)this.favorites;
                else
                    applicationSettings.Add("Favorites", (object)this.favorites);
                applicationSettings.Save();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error saving favorites: " + ex.Message);
            }
        }

        private void LoadFavoritesFromStorage()
        {
            try
            {
                IsolatedStorageSettings applicationSettings = IsolatedStorageSettings.ApplicationSettings;
                if (!applicationSettings.Contains("Favorites"))
                    return;
                this.favorites = !(applicationSettings["Favorites"] is List<YouTubeVideo> youTubeVideoList) ? new List<YouTubeVideo>() : youTubeVideoList;
                this.UpdateFavoritesList();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error loading favorites: " + ex.Message);
                this.favorites = new List<YouTubeVideo>();
            }
        }

        private void ClearFavoritesButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (this.favorites.Count > 0)
                {
                    MessageBox.Show("Clear all favorites?", "Confirm", (MessageBoxButton)1);
                    this.favorites.Clear();
                    this.SaveFavoritesToStorage();
                    this.UpdateFavoritesList();
                    MessageBox.Show("Favorites cleared!");
                }
                else
                    MessageBox.Show("No favorites to clear!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error clearing favorites: " + ex.Message);
            }
        }

        private void SearchVideos(string query)
        {
            try
            {
                this.MakeApiRequest("http://yt.legacyprojects.ru/get_search_videos.php?query=" + Uri.EscapeDataString(query) + "&apikey=" + Uri.EscapeDataString(this.apiKey), new Action<string>(this.SearchResultsCallback));
            }
            catch (Exception ex)
            {
                ((UIElement)this.SearchProgress).Visibility = (Visibility)1;
                ((Control)this.SearchButton).IsEnabled = true;
                MessageBox.Show("Error starting search: " + ex.Message);
            }
        }

        private async void MakeApiRequest(string url, Action<string> callback)
        {
            try
            {
                using (var client = new HttpClient())
                {
                    HttpResponseMessage response;
                    try
                    {
                        response = await client.GetAsync(url).ConfigureAwait(false);
                    }
                    catch (HttpRequestException ex)
                    {
                        MessageBox.Show("Web error: " + ex.Message);
                        this.ResetProgressBars();
                        return;
                    }

                    if (!response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Server error: " + response.StatusCode);
                        this.ResetProgressBars();
                        return;
                    }

                    string responseText = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

                    if (string.IsNullOrEmpty(responseText))
                    {
                        MessageBox.Show("Empty response from server");
                        this.ResetProgressBars();
                        return;
                    }

                    callback?.Invoke(responseText);
                    this.ResetProgressBars();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error making API request: " + ex.Message);
                this.ResetProgressBars();
            }
        }

        private void ResetProgressBars()
        {
            ((UIElement)this.SearchProgress).Visibility = (Visibility)1;
            ((UIElement)this.TrendingProgress).Visibility = (Visibility)1;
            ((Control)this.SearchButton).IsEnabled = true;
        }

        private void SearchResultsCallback(string response)
        {
            try
            {
                if (string.IsNullOrEmpty(response))
                {
                    MessageBox.Show("Empty response from search");
                }
                else
                {
                    List<YouTubeVideo> youTubeVideoList = this.ParseVideosFromJson(response) ?? new List<YouTubeVideo>();
                    this.searchResults = new List<YouTubeVideo>();
                    int num = 0;
                    foreach (YouTubeVideo youTubeVideo in youTubeVideoList)
                    {
                        if (num < 5)
                        {
                            this.searchResults.Add(youTubeVideo);
                            ++num;
                        }
                        else
                            break;
                    }
                  ((ItemsControl)this.SearchResults).ItemsSource = (IEnumerable)null;
                    ((ItemsControl)this.SearchResults).ItemsSource = (IEnumerable)this.searchResults;
                    if (this.searchResults.Count == 0)
                        MessageBox.Show("No videos found for your search");
                    else if (youTubeVideoList.Count <= 5)
                        ;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error parsing search results: " + ex.Message);
            }
        }

        private List<YouTubeVideo> ParseVideosFromJson(string json)
        {
            List<YouTubeVideo> videos = new List<YouTubeVideo>();
            try
            {
                if (string.IsNullOrEmpty(json))
                    return videos;
                object videoObj1 = Json.Deserialize(json);
                if (videoObj1 == null)
                    return videos;
                if (videoObj1 is Dictionary<string, object> dictionary)
                {
                    if (dictionary.ContainsKey("videos"))
                    {
                        if (dictionary["videos"] is List<object> objectList1)
                        {
                            foreach (object videoObj2 in objectList1)
                                this.ParseVideoObject(videoObj2, videos);
                        }
                    }
                    else if (dictionary.ContainsKey("items"))
                    {
                        if (dictionary["items"] is List<object> objectList2)
                        {
                            foreach (object videoObj3 in objectList2)
                                this.ParseVideoObject(videoObj3, videos);
                        }
                    }
                    else
                        this.ParseVideoObject(videoObj1, videos);
                }
                else if (videoObj1 is List<object> objectList3)
                {
                    foreach (object videoObj4 in objectList3)
                        this.ParseVideoObject(videoObj4, videos);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("JSON parsing error: " + ex.Message);
            }
            return videos;
        }

        private void ParseVideoObject(object videoObj, List<YouTubeVideo> videos)
        {
            try
            {
                if (!(videoObj is Dictionary<string, object> dict))
                    return;
                YouTubeVideo youTubeVideo = new YouTubeVideo();
                string stringValue1 = this.GetStringValue(dict, "videoId");
                if (string.IsNullOrEmpty(stringValue1))
                    stringValue1 = this.GetStringValue(dict, "id");
                if (string.IsNullOrEmpty(stringValue1))
                    stringValue1 = this.GetStringValue(dict, "video_id");
                youTubeVideo.VideoId = stringValue1 ?? this.GenerateVideoId();
                string stringValue2 = this.GetStringValue(dict, "title");
                if (string.IsNullOrEmpty(stringValue2))
                    stringValue2 = this.GetStringValue(dict, "name");
                if (string.IsNullOrEmpty(stringValue2))
                    stringValue2 = this.GetStringValue(dict, "snippet.title");
                youTubeVideo.Title = stringValue2 ?? "Unknown Title";
                string stringValue3 = this.GetStringValue(dict, "author");
                if (string.IsNullOrEmpty(stringValue3))
                    stringValue3 = this.GetStringValue(dict, "channelTitle");
                if (string.IsNullOrEmpty(stringValue3))
                    stringValue3 = this.GetStringValue(dict, "snippet.channelTitle");
                if (string.IsNullOrEmpty(stringValue3))
                    stringValue3 = this.GetStringValue(dict, "uploader");
                youTubeVideo.Author = stringValue3 ?? "Unknown Author";
                string stringValue4 = this.GetStringValue(dict, "viewCount");
                if (string.IsNullOrEmpty(stringValue4))
                    stringValue4 = this.GetStringValue(dict, "views");
                if (string.IsNullOrEmpty(stringValue4))
                    stringValue4 = this.GetStringValue(dict, "statistics.viewCount");
                if (string.IsNullOrEmpty(stringValue4))
                    stringValue4 = this.GetStringValue(dict, "view_count");
                youTubeVideo.ViewCount = this.FormatViewCount(stringValue4) ?? "Unknown views";
                string stringValue5 = this.GetStringValue(dict, "description");
                if (string.IsNullOrEmpty(stringValue5))
                    stringValue5 = this.GetStringValue(dict, "snippet.description");
                youTubeVideo.Description = stringValue5 ?? "";
                string stringValue6 = this.GetStringValue(dict, "duration");
                if (string.IsNullOrEmpty(stringValue6))
                    stringValue6 = this.GetStringValue(dict, "contentDetails.duration");
                youTubeVideo.Duration = this.FormatDuration(stringValue6) ?? "";
                string stringValue7 = this.GetStringValue(dict, "thumbnail");
                if (string.IsNullOrEmpty(stringValue7))
                    stringValue7 = this.GetStringValue(dict, "snippet.thumbnails.default.url");
                if (string.IsNullOrEmpty(stringValue7))
                    stringValue7 = this.GetStringValue(dict, "snippet.thumbnails.medium.url");
                if (string.IsNullOrEmpty(stringValue7))
                    stringValue7 = this.GetStringValue(dict, "snippet.thumbnails.high.url");
                youTubeVideo.ThumbnailUrl = stringValue7 ?? "";
                if (!string.IsNullOrEmpty(youTubeVideo.VideoId) && !string.IsNullOrEmpty(youTubeVideo.Title))
                    videos.Add(youTubeVideo);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Video parsing error: " + ex.Message);
            }
        }

        private string GetStringValue(Dictionary<string, object> dict, string key)
        {
            try
            {
                if (dict != null)
                {
                    if (key.Contains("."))
                    {
                        string[] strArray = key.Split('.');
                        object obj = (object)dict;
                        foreach (string key1 in strArray)
                        {
                            if (!(obj is Dictionary<string, object> dictionary) || !dictionary.ContainsKey(key1))
                                return (string)null;
                            obj = dictionary[key1];
                        }
                        if (obj != null)
                            return obj.ToString();
                    }
                    else if (dict.ContainsKey(key))
                    {
                        object obj = dict[key];
                        if (obj != null)
                            return obj.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error getting value for key " + key + ": " + ex.Message);
            }
            return (string)null;
        }

        private string FormatViewCount(string viewCount)
        {
            if (string.IsNullOrEmpty(viewCount) || viewCount == "Unknown")
                return "0 views";
            try
            {
                long result;
                if (long.TryParse(viewCount, out result))
                {
                    if (result >= 1000000L)
                        return ((double)result / 1000000.0).ToString("0.0") + "M views";
                    return result >= 1000L ? ((double)result / 1000.0).ToString("0.0") + "K views" : result.ToString() + " views";
                }
            }
            catch
            {
            }
            return viewCount + " views";
        }

        private string FormatDuration(string duration)
        {
            if (string.IsNullOrEmpty(duration))
                return "";
            try
            {
                if (duration.StartsWith("PT"))
                {
                    duration = duration.Substring(2);
                    string str1 = "0";
                    string str2 = "0";
                    string str3 = "0";
                    int length1 = duration.IndexOf('H');
                    if (length1 != -1)
                    {
                        str1 = duration.Substring(0, length1);
                        duration = duration.Substring(length1 + 1);
                    }
                    int length2 = duration.IndexOf('M');
                    if (length2 != -1)
                    {
                        str2 = duration.Substring(0, length2);
                        duration = duration.Substring(length2 + 1);
                    }
                    int length3 = duration.IndexOf('S');
                    if (length3 != -1)
                        str3 = duration.Substring(0, length3);
                    if (!(str1 != "0"))
                        return str2 + ":" + str3.PadLeft(2, '0');
                    return str1 + ":" + str2.PadLeft(2, '0') + ":" + str3.PadLeft(2, '0');
                }
            }
            catch
            {
            }
            return duration;
        }

        private string GenerateVideoId() => "vid_" + Guid.NewGuid().ToString().Substring(0, 8);

        private void SearchResults_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!(((Selector)this.SearchResults).SelectedItem is YouTubeVideo selectedItem))
                return;
            this.NavigateToVideoPlayer(selectedItem);
            ((Selector)this.SearchResults).SelectedItem = (object)null;
        }

        private void FavoritesList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!(((Selector)this.FavoritesList).SelectedItem is YouTubeVideo selectedItem))
                return;
            this.NavigateToVideoPlayer(selectedItem);
            ((Selector)this.FavoritesList).SelectedItem = (object)null;
        }

        private void NavigateToVideoPlayer(YouTubeVideo video)
        {
            try
            {
                this.Frame.Navigate(typeof(VideoPlayerPage), video);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error navigating to video player: " + ex.Message);
            }
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            this.LoadApiKey();
            this.CheckApiKeyStatus();

            if (e.Parameter is string param && param == "refresh=true" && !string.IsNullOrEmpty(this.apiKey))
            {
                this.LoadTopVideos();
            }
        }

        private void SettingsMenuItem_Click(object sender, EventArgs e)
        {
            this.Frame.Navigate(typeof(Settings));
        }
    }
}
