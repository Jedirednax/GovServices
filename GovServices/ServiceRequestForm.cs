using System.Collections.Generic;
using System.Windows.Forms;
using GovServices.Models;

namespace GovServices
{
    public partial class ServiceRequestForm : Form
    {
        public ServiceRequestForm()
        {
            InitializeComponent();
        }

        public void ResultPopulate(List<ServiceRequest> test)
        {
            List<int> list = new List<int>();
            Dictionary<int,string> keyValuePairs = new Dictionary<int,string>();
            this.dataGridView1.DataSource = test;

        }

        private void button1_Click(object sender, System.EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            var t = e.RowIndex;
            var g = dataGridView1.Rows[e.RowIndex];
            var y = g.DataBoundItem;

        }
    }
}
