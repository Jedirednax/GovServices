using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;

namespace GovServices.Models
{
    public class Report
    {
        // TODO Remove
        // TODO Add set file store
        //public static List<Report> UserReports = new List<Report>();

        // Convert to Dict ID is KEy
        public Guid ReportID { get; set; }
        public string Location { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }

        // TODO add Document
        public Dictionary<Guid, string> Url { get; set; } = new Dictionary<Guid, string>();
        //public File

        public Report()
        {

        }

        public Report(string location, string category, string description)
        {
            //ReportID = Guid.NewGuid();
            Location=location;
            Category=category;
            Description=description;
        }

        public Report(Guid reportId, string location, string category, string description)
        {
            ReportID = reportId;
            Location=location;
            Category=category;
            Description=description;
        }

        public Report(string[] array)
        {
            Debug.WriteLine(array[0]);
            Debug.WriteLine(array[1]);
            Debug.WriteLine(array[2]);
            Debug.WriteLine(array[3]);
            Debug.WriteLine(array[4]);
            try
            {
                ReportID = Guid.Parse(array[0]);
            }
            catch
            {
                Guid rep;
                Guid.TryParse(array[0], out rep);
                ReportID = rep;
            }
            Location    = array[1];
            Category    = array[2];
            Description = array[3];
            if(array.Length >= 3)
            {
                foreach(string item in array[4].Split(';'))
                {
                    string[] splItem = item.Split(':');
                    //Url.Add(Guid.Parse(splItem[0]), splItem[1]);
                }
            }
        }

        public void AddReport()
        {
            //"00000000-0000-0000-0000-000000000000"
            Debug.WriteLine(ReportID);
            if(ReportID == Guid.Empty)
            {
                ReportID = Guid.NewGuid();
            }
            Debug.WriteLine(ReportID);
            StorageHelper.Instance.Reports.Add(ReportID, this);
            StorageHelper.Instance.AddReport(this);
        }

        public static Report GetReport(Guid ID)
        {
            return StorageHelper.Instance.Reports[ID];
            //return UserReports.Find(x => x.ReportID == ID);
        }

        public void Addfiles(List<string> urls)
        {
            if(ReportID != Guid.Empty)
            {
                ReportID = Guid.NewGuid();
            }
            foreach(string item in urls)
            {
                Guid docUnq = Guid.NewGuid();
                Url.Add(docUnq, Path.GetFileName(item));
                //Url.Add(docUnq, StorageHelper.Instance.AddDocument(ReportID, docUnq, item));
            }
        }

        public override string ToString()
        {
            string Urls = "";
            if(Url != null)
            {
                foreach(KeyValuePair<Guid, string> report in Url)
                {
                    Urls += $"{report.Key}:{report.Value};";
                }
            }
            return
                $"{ReportID}," +
                $"{Location}," +
                $"{Category}," +
                $"{Description}," +
                $"{Urls}";
        }
    }
}
