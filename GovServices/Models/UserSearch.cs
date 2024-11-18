using System;
using System.Diagnostics;

namespace GovServices
{
    public class UserSearch
    {
        public UserSearch() { }

        public bool categoryUsed { get; set; } = true;
        public string category { get; set; }

        public bool EndDateUsed { get; set; }
        public DateTime EndDate { get; set; } = DateTime.MaxValue;

        public bool StartDateUsed { get; set; }
        public DateTime StartDate { get; set; } = DateTime.MinValue;

        public UserSearch(bool categoryUsed, string category, bool endDateUsed, DateTime endDate, bool startDateUsed, DateTime startDate)
        {
            this.categoryUsed=categoryUsed;
            this.category=category;
            EndDateUsed=endDateUsed;
            EndDate=endDate;
            StartDateUsed=startDateUsed;
            StartDate=startDate;
        }
        public UserSearch(string[] strings)
        {
            try
            {

                this.categoryUsed = Convert.ToBoolean(strings[0]);
                this.category     = strings[1];
                EndDateUsed       = Convert.ToBoolean(strings[2]);
                EndDate           = Convert.ToDateTime(strings[3]);
                StartDateUsed     = Convert.ToBoolean(strings[4]);
                StartDate         = Convert.ToDateTime(strings[5]);
            }
            catch
            {
                Debug.WriteLine("UserSearcy");
            }
        }

        public override string ToString()
        {
            return

                   $"{categoryUsed}," +
                   $"{category?.ToString()}, " +
                    $"{EndDateUsed}, " +
                   $"{EndDate.ToString()}, " +
                   $"{StartDateUsed}, " +
                   $"{StartDate.ToString()}";
        }
    }
}
