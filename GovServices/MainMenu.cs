using System;
using System.Windows.Forms;
using GovServices.Models;
namespace GovServices
{
    public partial class MainMenu : Form
    {
        public MainMenu()
        {
            StorageHelper.DirCreator();
            InitializeComponent();
            lblNumber.Text = StorageHelper.Reports.Count.ToString();
            StorageHelper.GetCat();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            IsssueReport ReportForm = new IsssueReport();
            ReportForm.ShowDialog();
            lblNumber.Text = StorageHelper.Reports.Count.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            EventsAnnouncements EventForms = new EventsAnnouncements();
            EventForms.ShowDialog();
            //MessageBox.Show("This feature is currently unavlible please check back at a later time");
        }

        private void btnService_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This feature is currently unavlible please check back at a later time");
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            string reports = "";
            foreach(Report item in StorageHelper.Reports)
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
