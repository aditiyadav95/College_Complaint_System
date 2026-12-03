using System.Windows;
using System.Windows.Controls;
using CollegeComplaintSystem.Services;
using CollegeComplaintSystem.Views;

namespace CollegeComplaintSystem
{
    public partial class MainWindow : Window
    {
        private readonly ComplaintService _service = new ComplaintService();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            string role = ((ComboBoxItem)RoleComboBox.SelectedItem).Content.ToString()!;
            string userId = UserIdTextBox.Text.Trim();
            string pwd = PasswordInput.Password;

            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(pwd))
            {
                ErrorText.Text = "Please enter both ID/Username and Password.";
                return;
            }

            if (role == "Student")
            {
                var student = _service.AuthenticateStudent(userId, pwd);
                if (student != null)
                {
                    new StudentDashboardWindow(student).Show();
                    this.Close();
                }
                else ErrorText.Text = "Invalid Student ID or Password.";
            }
            else
            {
                var admin = _service.AuthenticateAdmin(userId, pwd);
                if (admin != null)
                {
                    new AdminDashboardWindow(admin).Show();
                    this.Close();
                }
                else ErrorText.Text = "Invalid Admin Username or Password.";
            }
        }

        private void Reset_Click(object sender, RoutedEventArgs e)
        {
            UserIdTextBox.Clear();
            PasswordInput.Clear();
            ErrorText.Text = string.Empty;
        }
    }
}