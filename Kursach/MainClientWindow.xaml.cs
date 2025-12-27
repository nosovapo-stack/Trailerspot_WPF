using Kursach.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
namespace Kursach
{
    /// <summary>
    /// Interaction logic for MainClientWindow.xaml
    /// </summary>
    public partial class MainClientWindow : Window
    {
        public ObservableCollection<Film> Films { get; } = new();
        private readonly User _currentUser;
        
        public MainClientWindow(User user)
        {
            _currentUser = user ?? throw new ArgumentNullException(nameof(user));
            LoadFilms();
            //File.WriteAllBytes("temp.jpg", Films[0].PosterBlob);
            InitializeComponent();
            
            MessageBox.Show(Convert.ToString(Films.Count()));
            this.DataContext = this;
        }
        private void LoadFilms()
        {
            using var db = new AppDbContext();
            var films = db.Films.Include(f => f.Category).Include(f => f.Director).Include(f => f.Reviews).ToList();
            Films.Clear();
            foreach (var f in films) Films.Add(f);
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is Film film)
            {
                var window = new FilmViewerWindow(film, _currentUser);
                window.Owner = this;
                window.Show();
            }
        }

        private void ProfileButton_Click(object sender, RoutedEventArgs e)
        {
            var profileWindow = new ProfileWindow(_currentUser);
            if (profileWindow.ShowDialog() == true)
            {
                // Профиль обновлен, можно обновить данные если нужно
            }
        }
    }
}
