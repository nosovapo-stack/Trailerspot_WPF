using Kursach.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace Kursach
{
    /// <summary>
    /// Interaction logic for FilmViewerWindow.xaml
    /// </summary>
    public partial class FilmViewerWindow : Window
    {
        public Film _film { get; set; }
        private string? _tempTrailerPath;
        private readonly DispatcherTimer _positionTimer;
        public byte[] PosterBlob { get; set; }
        private readonly User? _currentUser;

        public FilmViewerWindow(Film film, User? user = null)
        {
            InitializeComponent();
            
            _film = film ?? throw new ArgumentNullException(nameof(film));
            _currentUser = user;
            PosterBlob = _film.PosterBlob;
            TitleText.Text = _film.Title;
            ReleaseDateText.Text = _film.ReleaseDate ?? string.Empty;
            this.DataContext = this;
            
            // Загружаем среднюю оценку
            LoadAverageRating();


            if (_film.TrailerBlob != null && _film.TrailerBlob.Length > 0)
            {
                try
                {
                    _tempTrailerPath = SaveTrailerToTempFile(_film.TrailerBlob);
                    TrailerPlayer.Source = new Uri(_tempTrailerPath);
                    StatusText.Text = "Готов к воспроизведению";
                }
                catch (Exception ex)
                {
                    StatusText.Text = "Ошибка при подготовке трейлера";
                   
                }
            }
            else
            {
                StatusText.Text = "Трейлер отсутствует";
            }

            _positionTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(300) };
            _positionTimer.Tick += PositionTimer_Tick;
        }

        private BitmapImage? LoadImageFromBytes(byte[]? bytes)
        {
            if (bytes == null || bytes.Length == 0) return null;
            try
            {
                using var ms = new MemoryStream(bytes);
                var image = new BitmapImage();
                image.BeginInit();
                image.CacheOption = BitmapCacheOption.OnLoad;
                image.StreamSource = ms;
                image.EndInit();
                image.Freeze();
                return image;
            }
            catch
            {
                
                return null;
            }
        }

        private string SaveTrailerToTempFile(byte[] bytes)
        {
            // Попытка определить расширение по хедеру
            string ext = GetVideoExtensionByHeader(bytes) ?? ".mp4";
            string tempPath = System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"trailer_{Guid.NewGuid()}{ext}");
            File.WriteAllBytes(tempPath, bytes);
            return tempPath;
        }

        private static string? GetVideoExtensionByHeader(byte[] bytes)
        {
            if (bytes.Length >= 12)
            {
                // MP4 / ftyp
                var header = System.Text.Encoding.ASCII.GetString(bytes, 4, 4);
                if (header == "ftyp") return ".mp4";
            }
            if (bytes.Length >= 4)
            {
                // WebM: 1A 45 DF A3 (EBML)
                if (bytes[0] == 0x1A && bytes[1] == 0x45 && bytes[2] == 0xDF && bytes[3] == 0xA3) return ".webm";
                // AVI: "RIFF" ... "AVI "
                if (bytes[0] == 'R' && bytes[1] == 'I' && bytes[2] == 'F' && bytes[3] == 'F') return ".avi";
            }
            return null;
        }

        private void PlayButton_Click(object sender, RoutedEventArgs e)
        {
            if (TrailerPlayer.Source == null) return;
            try
            {
                TrailerPlayer.Play();
                _positionTimer.Start();
                StatusText.Text = "Воспроизведение";
            }
            catch
            {
                StatusText.Text = "Не удалось запустить воспроизведение";
            }
        }

        private void PauseButton_Click(object sender, RoutedEventArgs e)
        {
            TrailerPlayer.Pause();
            _positionTimer.Stop();
            StatusText.Text = "Пауза";
        }

        private void StopButton_Click(object sender, RoutedEventArgs e)
        {
            TrailerPlayer.Stop();
            _positionTimer.Stop();
            PositionSlider.Value = 0;
            StatusText.Text = "Остановлено";
        }

        private void TrailerPlayer_MediaOpened(object sender, RoutedEventArgs e)
        {
            if (TrailerPlayer.NaturalDuration.HasTimeSpan)
            {
                PositionSlider.Maximum = TrailerPlayer.NaturalDuration.TimeSpan.TotalSeconds;
                PositionSlider.SmallChange = 1;
            }
        }

        private void TrailerPlayer_MediaFailed(object sender, ExceptionRoutedEventArgs e)
        {
            StatusText.Text = "Ошибка воспроизведения: " + e.ErrorException?.Message;
        }

        private void PositionTimer_Tick(object? sender, EventArgs e)
        {
            if (TrailerPlayer.NaturalDuration.HasTimeSpan && TrailerPlayer.Position != TimeSpan.Zero)
            {
                PositionSlider.Value = TrailerPlayer.Position.TotalSeconds;
            }
        }

        private void PositionSlider_PreviewMouseUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (TrailerPlayer.NaturalDuration.HasTimeSpan)
            {
                var pos = TimeSpan.FromSeconds(PositionSlider.Value);
                TrailerPlayer.Position = pos;
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            try
            {
                _positionTimer.Stop();
                TrailerPlayer.Close();
            }
            catch { }

            if (!string.IsNullOrEmpty(_tempTrailerPath) && File.Exists(_tempTrailerPath))
            {
                try { File.Delete(_tempTrailerPath); } catch { /* ignore */ }
            }
        }

        private void LoadAverageRating()
        {
            using var db = new AppDbContext();
            var reviews = db.Reviews.Where(r => r.FilmId == _film.Id).ToList();
            if (reviews.Any())
            {
                double averageScore = reviews.Average(r => r.Score);
                AverageRatingText.Text = $"Средняя оценка: {averageScore:F1}/10";
            }
            else
            {
                AverageRatingText.Text = "Оценок пока нет";
            }
        }

        private void AddReviewButton_Click(object sender, RoutedEventArgs e)
        {
            if (_currentUser == null)
            {
                MessageBox.Show("Необходимо войти в систему для написания отзыва.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var reviewWindow = new ReviewWindow(_film, _currentUser);
            if (reviewWindow.ShowDialog() == true)
            {
                LoadAverageRating(); // Обновляем среднюю оценку после сохранения отзыва
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            CheckReviewWindow win = new CheckReviewWindow(_film.Id);
            win.Show();

        }
    }
}
