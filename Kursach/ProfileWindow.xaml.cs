using Kursach.Models;
using System;
using System.Linq;
using System.Windows;

namespace Kursach
{
    public partial class ProfileWindow : Window
    {
        private readonly User _user;

        public ProfileWindow(User user)
        {
            InitializeComponent();
            _user = user ?? throw new ArgumentNullException(nameof(user));
            UsernameTextBox.Text = _user.Username;
            this.DataContext = _user;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string newUsername = UsernameTextBox.Text.Trim();
            string newPassword = PasswordBox.Password;

            if (string.IsNullOrWhiteSpace(newUsername))
            {
                MessageBox.Show("Имя пользователя не может быть пустым.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (var db = new AppDbContext())
            {
                // Проверяем, не занято ли новое имя пользователя другим пользователем
                if (newUsername != _user.Username)
                {
                    var existingUser = db.Users.FirstOrDefault(u => u.Username == newUsername);
                    if (existingUser != null)
                    {
                        MessageBox.Show("Это имя пользователя уже занято.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                }

                // Загружаем пользователя из базы данных
                var userToUpdate = db.Users.FirstOrDefault(u => u.Id == _user.Id);
                if (userToUpdate != null)
                {
                    userToUpdate.Username = newUsername;
                    
                    // Обновляем пароль только если он был введен
                    if (!string.IsNullOrWhiteSpace(newPassword))
                    {
                        userToUpdate.Password = newPassword;
                    }

                    db.SaveChanges();
                    _user.Username = newUsername;
                    if (!string.IsNullOrWhiteSpace(newPassword))
                    {
                        _user.Password = newPassword;
                    }

                    MessageBox.Show("Данные профиля обновлены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.DialogResult = true;
                    this.Close();
                }
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}

