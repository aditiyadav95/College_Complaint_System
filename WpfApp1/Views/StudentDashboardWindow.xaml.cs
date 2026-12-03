using System.Windows;
using System.Windows.Controls;
using CollegeComplaintSystem.Models;
using CollegeComplaintSystem.Services;

namespace CollegeComplaintSystem.Views
{
    public partial class StudentDashboardWindow : Window
    {
        private readonly Student _student;
        private readonly ComplaintService _service = new ComplaintService();

        public StudentDashboardWindow(Student student)
        {
            InitializeComponent();
            _student = student;
            WelcomeText.Text = $"Welcome, {_student.StudentName} ({_student.StudentID} - {_student.Department})";
            LoadHistory();
        }

        private void LoadHistory()
        {
            HistoryGrid.ItemsSource = _service.GetComplaintsByStudent(_student.StudentID);
        }

        private void SubmitComplaint_Click(object sender, RoutedEventArgs e)
        {
            string category = ((ComboBoxItem)CategoryCombo.SelectedItem).Content.ToString()!;
            string title = TitleTextBox.Text.Trim();
            string desc = DescTextBox.Text.Trim();

            if (string.IsNullOrEmpty(title) || string.IsNullOrEmpty(desc))
            {
                MessageBox.Show("Please enter both Complaint Title and Description.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string generatedId = _service.RegisterComplaint(_student.StudentID, category, title, desc);
            MessageBox.Show($"Complaint Registered Successfully!\nYour Unique Complaint ID is: {generatedId}", "Success", MessageBoxButton.OK, MessageBoxImage.Information);

            ResetForm_Click(sender, e);
            LoadHistory();
        }

        private void ResetForm_Click(object sender, RoutedEventArgs e)
        {
            CategoryCombo.SelectedIndex = 0;
            TitleTextBox.Clear();
            DescTextBox.Clear();
        }

        private void TrackSearch_Click(object sender, RoutedEventArgs e)
        {
            string cid = TrackIdTextBox.Text.Trim();
            if (string.IsNullOrEmpty(cid)) return;

            var complaint = _service.GetComplaintById(cid, _student.StudentID);
            if (complaint == null)
            {
                TrackResultCard.Visibility = Visibility.Collapsed;
                MessageBox.Show("No complaint found with that ID under your account.", "Not Found", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            TrackResultCard.Visibility = Visibility.Visible;
            TrackTitleText.Text = $"{complaint.ComplaintID} — {complaint.ComplaintTitle}";
            TrackStatusText.Text = $"Current Status: {complaint.ComplaintStatus}";
            TrackRemarksText.Text = $"Admin Remarks: {complaint.AdminRemarks}";
        }

        private void RefreshHistory_Click(object sender, RoutedEventArgs e) => LoadHistory();

        private void ConfirmClosure_Click(object sender, RoutedEventArgs e)
        {
            if (HistoryGrid.SelectedItem is not Complaint selected)
            {
                MessageBox.Show("Please select a complaint from the list first.", "Select Complaint");
                return;
            }

            if (selected.ComplaintStatus != "Resolved")
            {
                MessageBox.Show("Only complaints marked as 'Resolved' by the Administrator can be confirmed and closed.", "Action Not Allowed", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_service.ConfirmComplaintClosure(selected.ComplaintID, _student.StudentID))
            {
                MessageBox.Show($"Complaint {selected.ComplaintID} has been verified and marked as Closed.", "Closed", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadHistory();
            }
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            new MainWindow().Show();
            this.Close();
        }
    }
}