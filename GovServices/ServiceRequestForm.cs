using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows.Forms;
using GovServices.Models;

namespace GovServices
{
    public partial class ServiceRequestForm : Form
    {
        public ServiceRequestForm()
        {
            //StorageHelper.Instance.populate();
            InitializeComponent();
            //dataGridView1.DataSource = StorageHelper.Instance.Requests.InOrderTraversal();
            Graph<ServiceRequest> grap = StorageHelper.Instance.Requests.ToGraph();
            dataGridView1.DataSource = grap.DisplayGraph();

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
            int t = e.RowIndex;
            DataGridViewRow g = dataGridView1.Rows[e.RowIndex];
            object y = g.DataBoundItem;

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            string y = txtServiceID.Text;
            ServiceRequest p = new ServiceRequest();
            try
            {

                p.ServiceID = Guid.Parse(y);
                Debug.WriteLine(p);
                TreeNode.TreeNode<ServiceRequest> l = StorageHelper.Instance.Requests.Find(p);
                if(l != null)
                {
                    MessageBox.Show(l.Data.ToString());
                }
            }
            catch { MessageBox.Show("Make sure you are entering  valid GUID from the list."); }
        }

        private void txtServiceID_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblServiceId_Click(object sender, EventArgs e)
        {

        }
    }
}
