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
    }
}
