using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using GovServices.Models;
namespace GovServices
{
    public partial class IsssueReport : Form
    {
        public static List<string> Uris = new List<string>();

        public static bool locPop = false;
        public static bool catPop = false;
        public static bool descPop = false;
        public static bool filPop = false;
        public static int[] isPop = new int[4];
        public IsssueReport()
        {
            //newReport = new Report();
            InitializeComponent();
            cmbCategory.DataSource = StorageHelper.Instance.Categories.ToList();
        }

        private void txtLocation_TextChanged(object sender, System.EventArgs e)
        {
            if(txtLocation.Text.Length> 0)
            {
                locPop = true;
                isPop[0] =25;
            }
            else
            {
                locPop = false;
                isPop[0] =0;
            }
            prgTotalFIll.Value = isPop.Sum();
        }

        private void cmbCategory_SelectedIndexChanged(object sender, System.EventArgs e)
        {

            if(cmbCategory.SelectedIndex <= 0)
            {

                catPop = false;
                isPop[1] = 0;
            }
            else
            {
                catPop = true;
                isPop[1] = 25;
            }
            prgTotalFIll.Value = isPop.Sum();
        }

        private void txtDexcription_TextChanged(object sender, System.EventArgs e)
        {
            if(txtDexcription.Text.Length> 0)
            {
                descPop = true;
                isPop[2] =25;
            }
            else
            {
                descPop = false;
                isPop[2] =0;
            }
            prgTotalFIll.Value = isPop.Sum();
        }

        private void btnAddDocs_Click(object sender, System.EventArgs e)
        {
            ofdSupDoc.ShowDialog();

            foreach(string s in ofdSupDoc.FileNames)
            {
                if(!lsbUtrls.Items.Contains(s))
                {
                    lsbUtrls.Items.Add(s);
                }
                else
                {
                    MessageBox.Show($"The Item {s} is alredy in the list", "Item Exists", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }

            if(lsbUtrls.Items.Count > 0)
            {
                filPop = true;
                isPop[3] =25;
            }
            else
            {
                filPop = false;
                isPop[3] =0;
            }
            prgTotalFIll.Value = isPop.Sum();
            lsbUtrls.Refresh();
        }

        private void btnSubmit_Click(object sender, System.EventArgs e)
        {

            if(locPop && descPop && catPop)
            {
                Report newReport =new Report();
                newReport.ReportID = Guid.NewGuid();
                newReport.Location    = txtLocation.Text;
                newReport.Description = txtDexcription.Text;
                newReport.Category    = cmbCategory.Text;
                if(!filPop)
                {
                    if(MessageBox.Show("You have not added a Document Continue", "Empty Fields", MessageBoxButtons.OKCancel) == DialogResult.OK)
                    {

                        newReport.Addfiles(lsbUtrls.Items.OfType<string>().ToList());
                        newReport.AddReport();

                        MessageBox.Show(newReport.ToString());
                        emptyCon();

                    }
                    else
                    {

                        newReport.Addfiles(lsbUtrls.Items.OfType<string>().ToList());
                        newReport.AddReport();

                        MessageBox.Show(newReport.ToString());

                        emptyCon();
                    }
                }
                else
                {
                    newReport.Addfiles(lsbUtrls.Items.OfType<string>().ToList());
                    newReport.AddReport();
                    //newReport.Addfiles(lsbUtrls.Items.OfType<string>().ToList());

                    MessageBox.Show(newReport.ToString());
                    emptyCon();
                }
            }
            else
            {
                MessageBox.Show("A location, Category and Description must be entered", "Empty Fields", MessageBoxButtons.OK);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult confirm = MessageBox.Show("Content being discarded!", "Cancel Report", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            this.Controls.Clear();
            emptyCon();
        }
        private void emptyCon()
        {
            try
            {

                txtLocation.Clear();
                txtDexcription.Clear();
                cmbCategory.SelectedIndex = 0;
                lsbUtrls.Items.Clear();
                locPop = false;
                catPop = false;
                descPop = false;
                filPop = false;
                isPop[0] =0;
                isPop[1] =0;
                isPop[2] =0;
                isPop[3] =0;
                prgTotalFIll.Value=isPop.Sum();
                this.Close();
            }
            catch { }
        }
    }
}
