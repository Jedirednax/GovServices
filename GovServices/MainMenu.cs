using System;
using System.Windows.Forms;

namespace GovServices
{
    public partial class MainMenu : Form
    {
        public MainMenu()
        {
            InitializeComponent();
            lblNumber.Text = Report.UserReports.Count.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            IsssueReport ReportForm = new IsssueReport();
            ReportForm.ShowDialog();
            lblNumber.Text = Report.UserReports.Count.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This feature is currently unavlible please check back at a later time");
        }

        private void btnService_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This feature is currently unavlible please check back at a later time");
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            string reports = "";
            foreach(Report item in Report.UserReports)
            {
                reports += item.ToString();
            }
            MessageBox.Show(reports);
        }

        private void lblReportNumber_Click(object sender, EventArgs e)
        {

        }
    }
}
