using System;
using System.Linq;
using System.Windows.Forms;
using GovServices.Models;

namespace GovServices
{
    public partial class CreateEvent : Form
    {
        public CreateEvent()
        {
            InitializeComponent();
            cmbCategory.DataSource = StorageHelper.Instance.Categories.ToList();
        }

        public void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {

                LocalEvents newReport =new LocalEvents();
                Random random = new Random();
                newReport.ID = random.Next();
                newReport.Name    = txtName.Text;
                newReport.Description = txtDescription.Text;

                newReport.Category    = (Category)cmbCategory.SelectedItem;
                newReport.Date = Convert.ToDateTime(dtpDate.Text);

                StorageHelper.Instance.AddEvent(newReport);
                this.Close();
            }
            catch
            {
                this.DialogResult = DialogResult.Cancel;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
