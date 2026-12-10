using System.Windows;
using System.Windows.Media;

namespace EmployersClient
{
    public partial class AddEmployerWindow : Window
    {
        public AddEmployerWindow()
        {
            InitializeComponent();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            // עיצוב בלבד: אין שליחה לשרת
            if (string.IsNullOrWhiteSpace(txtEmployerName.Text) ||
                string.IsNullOrWhiteSpace(txtCompanyName.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                lblMessage.Foreground = Brushes.Firebrick;
                lblMessage.Text = "יש למלא את כל השדות.";
                return;
            }

            lblMessage.Foreground = Brushes.SeaGreen;
            lblMessage.Text = "המעסיק נשמר בהצלחה (הדגמה).";
        }

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            txtEmployerName.Clear();
            txtCompanyName.Clear();
            txtEmail.Clear();
            lblMessage.Text = string.Empty;
        }

        private void ShowList_Click(object sender, RoutedEventArgs e)
        {
            new EmployersListWindow().Show();
        }
    }
}
