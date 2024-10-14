using System;
using System.Windows.Forms;
using GovServices.Models;

namespace GovServices
{
    public partial class CreateEvent : Form
    {
        public CreateEvent()
        {
            InitializeComponent();
            cmbCategory.DataSource = StorageHelper.categories;
        }

        private void CreateEvent_Load(object sender, EventArgs e)
        {

        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {

            LocalEvents newReport =new LocalEvents();
            newReport.ID = 1;
            newReport.Name    = txtName.Text;
            newReport.Description = txtDescription.Text;
            object cat = cmbCategory.SelectedItem;

            newReport.Category    = (Category)cat;
            newReport.Date = Convert.ToDateTime(dtpDate.Text);

            StorageHelper.AddLocalEvents(newReport);

        }
    }
}
