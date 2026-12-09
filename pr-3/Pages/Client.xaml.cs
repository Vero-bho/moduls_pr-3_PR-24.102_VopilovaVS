using pr_3.Models;
using System;
using System.Collections.Generic;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace pr_3.Pages
{
    /// <summary>
    /// Логика взаимодействия для Client.xaml
    /// </summary>
    /// 
    public partial class Client : Page
    {

        private Users _currentUser;
        private string _roleName;
        private DispatcherTimer _timer;

        public Client(Users user, string role)
        {
            InitializeComponent();
            _currentUser = user;
            _roleName = role;

            SetupUserInfo();
            StartTimer();
        }

        private void SetupUserInfo()
        {
            if (_roleName == "Гость")
            {
                txtRole.Text = "Роль: Гость";
            }
            else if (_currentUser != null)
            {
                string roleName = _currentUser.Roles?.RoleName ?? "Пользователь";
                txtRole.Text = $"Роль: {roleName}";
            }

            UpdateGreeting();
        }

        private void StartTimer()
        {
            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += Timer_Tick;
            _timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            DateTime now = DateTime.Now;

            txtCurrentTime.Text = now.ToString("HH:mm:ss");

            TimeSpan endOfWork = new TimeSpan(19, 0, 0);
            TimeSpan timeLeft = endOfWork - now.TimeOfDay;

            if (now.TimeOfDay >= new TimeSpan(19, 0, 1))
            {
                _timer.Stop();
                MessageBox.Show("Рабочий день окончен. Сеанс завершен.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
                NavigationService.Navigate(new Autho());
            }
            else if (timeLeft.TotalSeconds > 0)
            {
                txtCountdown.Text = timeLeft.ToString(@"hh\:mm\:ss");
            }
            else
            {
                txtCountdown.Text = "00:00:00";
            }

            UpdateGreeting();
        }

        private void UpdateGreeting()
        {
            TimeSpan now = DateTime.Now.TimeOfDay;
            string greeting = "";

            if (now >= new TimeSpan(10, 0, 0) && now <= new TimeSpan(12, 0, 59))
                greeting = "Доброе утро";
            else if (now >= new TimeSpan(12, 1, 0) && now <= new TimeSpan(17, 0, 59))
                greeting = "Добрый день";
            else if (now >= new TimeSpan(17, 1, 0) && now <= new TimeSpan(19, 0, 0))
                greeting = "Добрый вечер";
            else
                greeting = "Здравствуйте";

            if (_currentUser != null)
            {
                string fio = string.Join(" ", new[] { _currentUser.LastName, _currentUser.FirstName, _currentUser.Patronymic }
                    .Where(s => !string.IsNullOrWhiteSpace(s)));

                txtGreeting.Text = $"{greeting}, {fio}!";
            }
            else
            {
                txtGreeting.Text = $"{greeting}, Гость!";
            }
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            _timer.Stop();
            NavigationService.Navigate(new Autho());
        }

        private void Page_Unloaded(object sender, RoutedEventArgs e)
        {
            _timer?.Stop();
        }
    }
}