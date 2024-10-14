using System.Collections.Generic;
using System.Linq;

namespace GovServices
{
    public class Report
    {
        // TODO Remove
        // TODO Add set file store
        public static List<Report> UserReports = new List<Report>();

        // Convert to Dict ID is KEy
        public int ReportID { get; set; }
        public string Location { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }

        // TODO add Document
        public List<string> Url { get; set; }
        //public File

        public Report()
        {

        }
        public Report(string location, string category, string description, List<string> url)
        {
            Location=location;
            Category=category;
            Description=description;
            Url=url;
        }

        public void AddReport()
        {
            ReportID = UserReports.Count + 1;
            UserReports.Add(this);
        }

        public static Report GetReport(int ID)
        {
            return UserReports.Last();
            //return UserReports.Find(x => x.ReportID == ID);
        }

        public override string ToString()
        {
            string Urls = "";
            foreach(string report in Url)
            {
                Urls += report + "\n";
            }
            return
                $"Location:     {Location}\n" +
                $"Category:     {Category}\n" +
                $"Description:  {Description}\n" +
                $"FileName:     {Urls}\n";
        }
    }
}
