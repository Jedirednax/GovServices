using System.Windows.Forms;

namespace GovServices
{
    public partial class AddCategoryForm : Form
    {
        public AddCategoryForm()
        {
            InitializeComponent();
        }

        private void btnSubmit_Click(object sender, System.EventArgs e)
        {
            Models.Category tempCat = new Models.Category(txtNewCategoryName.Text, 1);
            //Debug.WriteLine(tempCat);
            StorageHelper.Instance.AddCategory(tempCat);
            // Debug.WriteLine(txtNewCategoryName.Text);
            txtNewCategoryName.Clear();
            this.Close();
        }

        private void btnCancel_Click(object sender, System.EventArgs e)
        {
            this.Close();
        }
    }
}
