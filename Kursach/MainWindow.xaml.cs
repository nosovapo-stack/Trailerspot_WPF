using Kursach.Models;
using MaterialDesignThemes.Wpf;
using System;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using IOPath = System.IO.Path;
using IOFile = System.IO.File;
using System.Diagnostics;
namespace Kursach
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Thickness _margin = new Thickness(15);
        public MainWindow()
        {
            InitializeComponent();
            //Trace.WriteLine("CurrentDir: " + Environment.CurrentDirectory);
            //Trace.WriteLine("FullPath: " + IOPath.GetFullPath("db/kursachDB.db"));
            //Trace.WriteLine("Exists: " + IOFile.Exists(IOPath.GetFullPath("db/kursachDB.db")));
            AddMarginToChildren(_margin);
            
            
            InitializeThemeButton();
        }
        
        private void InitializeThemeButton()
        {
            var app = (App)Application.Current;
            var resources = app.Resources;
            
            foreach (var dict in resources.MergedDictionaries)
            {
                if (dict is MaterialDesignThemes.Wpf.BundledTheme bundledTheme)
                {
                    if (bundledTheme.BaseTheme == BaseTheme.Dark)
                    {
                        ThemeToggleButton.Content = "☀️ Светлая тема";
                    }
                    else
                    {
                        ThemeToggleButton.Content = "🌙 Темная тема";
                    }
                    break;
                }
            }
        }
        void AddMarginToChildren(Thickness margin) 
        {
            foreach(var child in LoginForm.Children)
            {
                if (child is FrameworkElement fe)
                {
                    fe.Margin = margin;
                }
            }
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            using (var db = new AppDbContext())
            {
                string login = loginBox.Text.Trim();
                string password = passwordBox.Password.Trim();
                if (!string.IsNullOrWhiteSpace(login) && !string.IsNullOrWhiteSpace(password)) 
                {
                    User currentUser = db.Users.FirstOrDefault(p => p.Username ==login);
                    if ((currentUser != null) && (currentUser.RoleId == 1))
                    {
                        MainClientWindow win = new MainClientWindow(currentUser);
                        win.Show();
                        this.Close();
                    }
                    else if ((currentUser != null) && (currentUser.RoleId == 2)) 
                    {
                        AdminWindow win = new AdminWindow();
                        win.Show();
                    }
                }
            }
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            var registerWindow = new RegisterWindow();
            registerWindow.Owner = this;
            registerWindow.ShowDialog();
        }

        private void ThemeToggleButton_Click(object sender, RoutedEventArgs e)
        {
            var app = (App)Application.Current;
            var resources = app.Resources;
            
            // Ищем BundledTheme в MergedDictionaries
            foreach (var dict in resources.MergedDictionaries)
            {
                if (dict is MaterialDesignThemes.Wpf.BundledTheme bundledTheme)
                {
                    if (bundledTheme.BaseTheme == BaseTheme.Dark)
                    {
                        bundledTheme.BaseTheme = BaseTheme.Light;
                        ThemeToggleButton.Content = "🌙 Темная тема";
                    }
                    else
                    {
                        bundledTheme.BaseTheme = BaseTheme.Dark;
                        ThemeToggleButton.Content = "☀️ Светлая тема";
                    }
                    break;
                }
            }
        }
    }
}