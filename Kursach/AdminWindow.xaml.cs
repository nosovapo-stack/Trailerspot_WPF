using Kursach.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;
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
    /// Interaction logic for AdminWindow.xaml
    /// </summary>
    public partial class AdminWindow : Window
    {
        byte[] PosterBlob;
        byte[] TrailerBlob;
        Film film1;
        ObservableCollection<Category> _categories { get; set; } = new ObservableCollection<Category>();
        ObservableCollection<Director> _directors { get; set; } = new ObservableCollection<Director>();
        public AdminWindow()
        {
            
            InitializeComponent();
            categoryComboBox.ItemsSource = _categories;
            directorComboBox.ItemsSource = _directors;
            LoadData();
            
        }
        void LoadData()
        {
            using (var db = new AppDbContext())
            {
                var categories = db.Categories.ToList();
                foreach (var category in categories) { _categories.Add(category); }
                var directors = db.Directors.ToList();
                foreach (var director in directors) { _directors.Add(director); }
                var conn = db.Database.GetDbConnection();
                MessageBox.Show(conn.DataSource);
                film1 = db.Films.ToList()[0];
                MessageBox.Show(film1.Title);
            }
        }
        private async Task<byte[]> ReadAllBytesAsync(string path)
        {
            using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, useAsync: true))
            {
                byte[] result = new byte[fs.Length];
                int offset = 0;
                while (offset < result.Length)
                {
                    int read = await fs.ReadAsync(result, offset, (int)Math.Min(4096, result.Length - offset));
                    if (read == 0) break;
                    offset += read;
                }
                MessageBox.Show(path, " загружен успешно");
                return result;
            }
        }
        private async void AddPosterButton_Click(object sender, RoutedEventArgs e)
        {


            var dlg = new OpenFileDialog();
            dlg.Title = "Выберите файл обложки";
            dlg.Filter = "\"Image files (*.jpg)|*.jpg|All files (*.*)|*.*\"'";
;
            dlg.Multiselect = false;
            bool? result = dlg.ShowDialog();
            if (result == true) 
            {
                string filePath = dlg.FileName;
                PosterBlob = await ReadAllBytesAsync(filePath);
            }
        }

        private async void AddTrailerButton_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog();
            dlg.Title = "Выберите файл трейлера";
            dlg.Filter = "\"Video files (*.mp4)|*.mp4|All files (*.*)|*.*\"'";
            dlg.Multiselect = false;
            bool? result = dlg.ShowDialog();
            if (result == true)
            {
                string filePath = dlg.FileName;
               TrailerBlob = await ReadAllBytesAsync(filePath);
            }
        }

        private  void  Button_Click(object sender, RoutedEventArgs e)
        {
            if ((!string.IsNullOrWhiteSpace(nameTextBox.Text)) && (!string.IsNullOrWhiteSpace(dateTextBox.Text)) && (categoryComboBox.SelectedIndex != -1) && (directorComboBox.SelectedIndex != -1) && (PosterBlob.Length> 10) && (PosterBlob.Length > 10)) 
            {
                Film film = new Film
                {
                    CategoryId = ((Category)categoryComboBox.SelectedItem).Id,
                    Title = nameTextBox.Text,
                    PosterBlob = PosterBlob,
                    TrailerBlob = TrailerBlob,
                    DirectorId = ((Director)directorComboBox.SelectedItem).Id,
                    ReleaseDate = dateTextBox.Text
                };
                film.Id = 0;
                using (var db = new AppDbContext())
                {
                    db.Films.Add(film);
                    db.SaveChanges();
                
                }

            }
            else
            {
                MessageBox.Show("Введите все данные ");
            }
        }

        private void AddCategoryButton_Click(object sender, RoutedEventArgs e)
        {
            string categoryName = newCategoryTextBox.Text.Trim();
            
            if (string.IsNullOrWhiteSpace(categoryName))
            {
                MessageBox.Show("Введите название категории.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (var db = new AppDbContext())
            {
                // Проверяем, не существует ли уже такая категория
                var existingCategory = db.Categories.FirstOrDefault(c => c.Name == categoryName);
                if (existingCategory != null)
                {
                    MessageBox.Show("Категория с таким названием уже существует.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var newCategory = new Category
                {
                    Name = categoryName
                };

                db.Categories.Add(newCategory);
                db.SaveChanges();

                _categories.Add(newCategory);
                newCategoryTextBox.Clear();
                MessageBox.Show("Категория успешно добавлена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void AddDirectorButton_Click(object sender, RoutedEventArgs e)
        {
            string directorName = newDirectorTextBox.Text.Trim();
            
            if (string.IsNullOrWhiteSpace(directorName))
            {
                MessageBox.Show("Введите имя режиссера.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (var db = new AppDbContext())
            {
                // Проверяем, не существует ли уже такой режиссер
                var existingDirector = db.Directors.FirstOrDefault(d => d.Name == directorName);
                if (existingDirector != null)
                {
                    MessageBox.Show("Режиссер с таким именем уже существует.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var newDirector = new Director
                {
                    Name = directorName
                };

                db.Directors.Add(newDirector);
                db.SaveChanges();

                _directors.Add(newDirector);
                newDirectorTextBox.Clear();
                MessageBox.Show("Режиссер успешно добавлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}
