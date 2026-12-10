using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace EmployersClient
{
    // מודל לדוגמה בלבד, תואם ל-EmployerDTO
    public class EmployerItem
    {
        public int Id { get; set; }
        public string EmployerName { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int NumberOfJobsAssociated { get; set; }
    }

    public partial class EmployersListWindow : Window
    {
        private readonly List<EmployerItem> _all = new()
        {
            new() { Id = 1, EmployerName = "דנה כהן",   CompanyName = "טכנולוגיות אלפא", Email = "dana@alpha.co.il",  NumberOfJobsAssociated = 4 },
            new() { Id = 2, EmployerName = "יוסי לוי",  CompanyName = "בטא תוכנה",       Email = "yossi@beta.co.il",  NumberOfJobsAssociated = 2 },
            new() { Id = 3, EmployerName = "מיכל אברהם", CompanyName = "גאמה פתרונות",    Email = "michal@gamma.co.il", NumberOfJobsAssociated = 7 },
            new() { Id = 4, EmployerName = "רן ברק",    CompanyName = "דלתא מערכות",     Email = "ran@delta.co.il",   NumberOfJobsAssociated = 0 },
            new() { Id = 5, EmployerName = "שירה גולן", CompanyName = "אומגה דיגיטל",    Email = "shira@omega.co.il", NumberOfJobsAssociated = 3 },
        };

        public EmployersListWindow()
        {
            InitializeComponent();
            Refresh(_all);
        }

        private void Refresh(IEnumerable<EmployerItem> items)
        {
            var list = items.ToList();
            dgEmployers.ItemsSource = list;
            lblCount.Text = $"{list.Count} מעסיקים ברשימה";
        }

        private void Search_TextChanged(object sender, TextChangedEventArgs e)
        {
            string q = txtSearch.Text.Trim();
            if (q.Length == 0) { Refresh(_all); return; }

            Refresh(_all.Where(x =>
                x.EmployerName.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                x.CompanyName.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                x.Email.Contains(q, StringComparison.OrdinalIgnoreCase)));
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            new AddEmployerWindow().Show();
        }

        private void Close_Click(object sender, RoutedEventArgs e) => Close();
    }
}