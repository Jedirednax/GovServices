using System.Diagnostics;
using System.Windows.Forms;

namespace GovServices
{
    public partial class EventsAnnouncements : Form
    {
        public EventsAnnouncements()
        {
            InitializeComponent();
            StorageHelper.GetLocalEvents();

            foreach(object item in StorageHelper.Events)
            {
                Debug.WriteLine(item, "form");
                lsbEvents.Items.Add(item);
            }
        }

        private void btnNewEvent_Click(object sender, System.EventArgs e)
        {
            CreateEvent createEvent = new CreateEvent();
            createEvent.ShowDialog();
        }
    }
}
