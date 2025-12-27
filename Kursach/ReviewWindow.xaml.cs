using Kursach.Models;
using System;
using System.Linq;
using System.Windows;

namespace Kursach
{
    public partial class ReviewWindow : Window
    {
        private readonly Film _film;
        private readonly User _user;

        public ReviewWindow(Film film, User user)
        {
            InitializeComponent();
            _film = film ?? throw new ArgumentNullException(nameof(film));
            _user = user ?? throw new ArgumentNullException(nameof(user));
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ReviewTextBox.Text))
            {
                MessageBox.Show("Пожалуйста, введите текст отзыва.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int score = (int)ScoreSlider.Value;

            using (var db = new AppDbContext())
            {
                // Проверяем, не оставлял ли пользователь уже отзыв на этот фильм
                var existingReview = db.Reviews.FirstOrDefault(r => r.FilmId == _film.Id && r.UserId == _user.Id);
                
                if (existingReview != null)
                {
                    // Обновляем существующий отзыв
                    existingReview.Text = ReviewTextBox.Text;
                    existingReview.Score = score;
                    db.Reviews.Update(existingReview);
                }
                else
                {
                    // Создаем новый отзыв
                    var review = new Review
                    {
                        FilmId = _film.Id,
                        UserId = _user.Id,
                        Text = ReviewTextBox.Text,
                        Score = score
                    };
                    db.Reviews.Add(review);
                }

                db.SaveChanges();
            }

            MessageBox.Show("Отзыв сохранен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            this.DialogResult = true;
            this.Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}

