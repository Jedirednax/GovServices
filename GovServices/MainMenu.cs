using System;
using System.Windows.Forms;
using GovServices.Models;
namespace GovServices
{
    public partial class MainMenu : Form
    {
        public MainMenu()
        {
            InitializeComponent();
            lblNumber.Text = StorageHelper.Instance.Reports.Count.ToString();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            IsssueReport ReportForm = new IsssueReport();
            ReportForm.ShowDialog();
            lblNumber.Text = StorageHelper.Instance.Reports.Count.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            EventsAnnouncements EventForms = new EventsAnnouncements();

            EventForms.ShowDialog();
        }

        private void btnService_Click(object sender, EventArgs e)
        {
            ServiceRequestForm ServiceRequestForm = new ServiceRequestForm();
            ServiceRequestForm.ShowDialog();
            //MessageBox.Show("This feature is currently unavlible please check back at a later time");
        }

        // TODO Add dedicted DisplayPage
        private void btnView_Click(object sender, EventArgs e)
        {
            string reports = "";
            foreach(System.Collections.Generic.KeyValuePair<Guid, Report> item in StorageHelper.Instance.Reports)
            {
                reports += item.ToString() + "\n";
            }
            MessageBox.Show(reports);
        }

        private void lblReportNumber_Click(object sender, EventArgs e)
        {

        }

        private void bntAdminPage_Click(object sender, EventArgs e)
        {
            AdminPage adminPage = new AdminPage();
            adminPage.ShowDialog();

        }

        private void btnNewCate_Click(object sender, EventArgs e)
        {

            //MessageBox.Show("This feature is currently unavlible please check back at a later time");
            AddCategoryForm category = new AddCategoryForm();
            category.ShowDialog();
        }
        private void btnNewEvent_Click(object sender, System.EventArgs e)
        {

        }

        private void btnNewEvent_Click_1(object sender, EventArgs e)
        {
            try
            {
                CreateEvent createEvent = new CreateEvent();
                createEvent.ShowDialog();
                //dgvEvents.DataSource = StorageHelper.Instance.Events.Values.ToList();
            }
            catch(Exception ex)
            {
                MessageBox.Show("An error occurred while creating a new event: " + ex.Message);
                this.Update();
            }
        }
    }
}
