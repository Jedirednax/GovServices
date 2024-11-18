using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows.Forms;
using GovServices.Models;

namespace GovServices
{
    public partial class EventsAnnouncements : Form
    {
        //public static Queue<UserSearch> userSearches = new Queue<UserSearch>();
        public EventsAnnouncements()
        {
            InitializeComponent();
            chbStartDate.Checked = false;
            chbEndDate.Checked = false;
            dtpEndDate.Enabled = false;
            dtpStartDate.Enabled = false;
            dgvEvents.DataSource = StorageHelper.Instance.Events.Values.ToList();

            //dgvEvents.DataSource = StorageHelper.Instance.Events.ToList();

            cmbCategory.DataSource = StorageHelper.Instance.Categories.ToList();

            lsbRec.DataSource = StorageHelper.Instance.Recomended();
            lsbRec.SelectedIndex = -1;
        }

        private void btnSerach_Click(object sender, System.EventArgs e)
        {
            UserSearch search = new UserSearch();

            if(cmbCategory.SelectedIndex >= 1)
            {
                search.category = cmbCategory.Text;
                search.categoryUsed = true;
            }
            if(chbStartDate.Checked)
            {
                search.StartDate = Convert.ToDateTime(dtpStartDate.Value);
                Debug.WriteLine(dtpStartDate.Value);

                search.StartDateUsed = true;
                Debug.WriteLine(search.StartDate);
            }
            if(chbEndDate.Checked)
            {
                search.EndDate = Convert.ToDateTime(dtpEndDate.Value);
                Debug.WriteLine(dtpEndDate.Value);
                search.EndDateUsed = true;
                Debug.WriteLine(search.EndDate);
            }

            lsbSearches.Items.Add(search);
            StorageHelper.Instance.AddSearch(search);
            ICollection<KeyValuePair<int, LocalEvents>> res = StorageHelper.Instance.SearchEvents(search,cmbCategory.Text);

            if(res != null && res.Count > 0)
            {
                try
                {
                    List<LocalEvents> newRes = new List<LocalEvents>();
                    foreach(KeyValuePair<int, LocalEvents> i in res)
                    {
                        newRes.Add(i.Value);
                    }
                    dgvEvents.DataSource = newRes;
                }
                catch { }
                string resString = "";
                foreach(KeyValuePair<int, LocalEvents> item in res)
                {

                    resString += item.Value.ToString();
                }
                MessageBox.Show(resString);
            }
            else
            {
                MessageBox.Show("No events found matching the criteria.");
            }

            this.Refresh();
        }

        private void chbStartDate_CheckedChanged(object sender, System.EventArgs e)
        {
            if(chbStartDate.Checked)
            {
                dtpStartDate.Enabled = true;
            }
            else
            {
                dtpStartDate.Enabled = false;
            }
        }

        private void chbEndDate_CheckedChanged(object sender, System.EventArgs e)
        {
            if(chbEndDate.Checked)
            {
                dtpEndDate.Enabled = true;
            }
            else
            {
                dtpEndDate.Enabled = false;
            }
        }

        private void btnToday_Click(object sender, EventArgs e)
        {
            string response = "";
            while(StorageHelper.Instance.TodaysEvents.Count > 0)
            {
                response += StorageHelper.Instance.TodaysEvents.Dequeue().ToString() + "\n";
            }
            MessageBox.Show(response);
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            chbStartDate.Checked = false;
            chbEndDate.Checked = false;
            dtpEndDate.Enabled = false;
            dtpStartDate.Enabled = false;
            cmbCategory.SelectedIndex = 0;
            dgvEvents.DataSource = StorageHelper.Instance.Events.Values.ToList();

        }

        private void lsbSearches_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lsbRec_SelectedIndexChanged(object sender, EventArgs e)
        {
            UserSearch y = (UserSearch)lsbRec.SelectedItem;
            if(y != null)
            {

                chbStartDate.Checked = y.StartDateUsed;
                chbEndDate.Checked = y.EndDateUsed;

                dtpStartDate.Enabled = true;
                if(y.StartDate.CompareTo(dtpStartDate.MinDate)>0)
                {
                    dtpStartDate.Value = y.StartDate;
                }
                else
                {
                    dtpStartDate.Value =dtpStartDate.MinDate;
                }

                dtpEndDate.Enabled = true;
                if(y.EndDate.CompareTo(dtpEndDate.MaxDate)<0)
                {

                    dtpEndDate.Value = y.EndDate;
                }
                else
                {
                    dtpEndDate.Value =dtpEndDate.MaxDate;
                }
                cmbCategory.FindString(y.category);
            }
        }
    }
}
