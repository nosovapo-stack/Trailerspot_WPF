using Kursach.Migrations;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using Kursach.Models;
using Microsoft.EntityFrameworkCore;
namespace Kursach
{
    /// <summary>
    /// Interaction logic for CheckReviewWindow.xaml
    /// </summary>
    public partial class CheckReviewWindow : Window
    {
        private int _filmId { get; set; }
        public ObservableCollection<Review> reviews { get; set; } = new ObservableCollection<Review>();
        public CheckReviewWindow(int filmId)
        {
            InitializeComponent();
            LoadReviewsByFilm(filmId);
            this.DataContext = this;
        }
        void LoadReviewsByFilm(int filmId)
        {
            using (var db = new AppDbContext())
            {
                var reviewList = db.Reviews
                    .Where(f => f.FilmId == filmId)
                    .Include(f => f.User)
                    .ToList();
                foreach (var review in reviewList) { reviews.Add(review); }
            }
        }
    }
}