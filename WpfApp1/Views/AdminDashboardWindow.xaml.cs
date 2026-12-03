using System.Windows;
using System.Windows.Controls;
using CollegeComplaintSystem.Models;
using CollegeComplaintSystem.Services;

namespace CollegeComplaintSystem.Views
{
    public partial class AdminDashboardWindow : Window
    {
        private readonly Admin _admin;
        private readonly ComplaintService _service = new ComplaintService();
        private Complaint? _selectedComplaint;

        public AdminDashboardWindow(Admin admin)
        {
            InitializeComponent();
            _admin = admin;
            AdminHeaderText.Text = $"Admin Portal — {_admin.AdminName} ({_admin.Role})";
            LoadComplaints();
        }

        private void LoadComplaints(string search = "")
        {
            ComplaintsGrid.ItemsSource = _service.GetAllComplaints(search);
        }

        private void Search_Click(object sender, RoutedEventArgs e)
        {
            LoadComplaints(SearchTextBox.Text.Trim());
        }

        private void ComplaintsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ComplaintsGrid.SelectedItem is Complaint c)
            {
                _selectedComplaint = c;
                SelectedIdText.Text = $"{c.ComplaintID} (Student: {c.StudentID})";
                DetailDescBox.Text = c.ComplaintDescription;
                RemarksTextBox.Text = c.AdminRemarks == "No remarks yet." ? "" : c.AdminRemarks;

                foreach (ComboBoxItem item in StatusCombo.Items)
                {
                    if (item.Content.ToString() == c.ComplaintStatus)
                    {
                        StatusCombo.SelectedItem = item;
                        break;
                    }
                }
            }
        }

        private void UpdateComplaint_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedComplaint == null)
            {
                MessageBox.Show("Select a complaint from the table first.", "No Selection");
                return;
            }

            if (_selectedComplaint.ComplaintStatus == "Closed")
            {
                MessageBox.Show("This complaint is already verified and closed by the student.", "Already Closed");
                return;
            }

            string newStatus = ((ComboBoxItem)StatusCombo.SelectedItem).Content.ToString()!;
            string remarks = RemarksTextBox.Text.Trim();

            _service.UpdateComplaintStatus(_selectedComplaint.ComplaintID, _admin.AdminID, newStatus, remarks);
            MessageBox.Show("Complaint updated successfully!", "Updated", MessageBoxButton.OK, MessageBoxImage.Information);
            LoadComplaints(SearchTextBox.Text.Trim());
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            new MainWindow().Show();
            this.Close();
        }
    }
}