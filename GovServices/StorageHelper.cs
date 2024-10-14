using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using CsvHelper;
using DotNetty.Common.Utilities;
using GovServices.Models;

namespace GovServices
{
    public class StorageHelper
    {
        static StorageHelper() { }
        public static List<Report> Reports = new List<Report>();
        //public static Dic Events = new Hashtable();
        //public Queue<LocalEvents> LocalEvents = new Queue<LocalEvents>();
        //public PriorityQueue<LocalEvents> LocalEventsPQ = new PriorityQueue<LocalEvents>();
        public static SortedDictionary<DateTime,PriorityQueue<LocalEvents>> Events = new SortedDictionary<DateTime,PriorityQueue<LocalEvents>>();

        public static HashSet<Category> categories = new HashSet<Category> ();
        //public List<Report> Reports { get; set; }

        //public static List<ServiceRequest> ServiceRequests = new List<ServiceRequest> ();

        private static string UserData = System.Windows.Forms.Application.LocalUserAppDataPath;

        //public static string RecoredsPath = Path.Combine(UserData,"Recoreds");
        public static string Files = Path.Combine(UserData,"Files");

        public static string Recoreds = Path.Combine(UserData, "Recoreds");

        private static string[] requiredFiles = {"Reports.csv","Events.csv","Announcments.csv","Service.csv" };
        public static void DirCreator()
        {
            if(!Directory.Exists(Files))
            {
                Directory.CreateDirectory(Files);
                File.Create(Path.Combine(Files, "Categories.csv"));
                File.Create(Path.Combine(Files, "Dates.csv"));
            }

            if(!Directory.Exists(Recoreds))
            {

                Directory.CreateDirectory(Recoreds);
                foreach(string file in requiredFiles)
                {
                    File.Create(Path.Combine(Recoreds, file));
                }
            }
        }

        public static ICollection<T> CSVReader<T>(string file)
        {
            ICollection<T> collection = null;

            using(StreamReader reader = new StreamReader(file))
            using(CsvReader csv = new CsvReader(reader, CultureInfo.InvariantCulture))
            {
                IEnumerable<T> records = csv.GetRecords<T>();
            }

            return collection;
        }

        public static void GetLocalEvents()
        {
            //ICollection<LocalEvents> collection = new Collection<LocalEvents>();
            string path = Path.Combine(Recoreds, "Events.csv");
            using(StreamReader reader = new StreamReader(path))
            {
                while(!reader.EndOfStream)
                {
                    string record = reader.ReadLine();
                    Debug.WriteLine(record);
                    LocalEvents obdate = new LocalEvents(record.Split(','));
                    try
                    {
                        PriorityQueue<LocalEvents> newQ = new PriorityQueue<LocalEvents>();
                        newQ.Enqueue(obdate);
                        Events.Add(obdate.Date, newQ);
                    }
                    catch
                    {
                        Events[obdate.Date].Enqueue(obdate);
                    }
                }
            }
        }

        public static void AddLocalEvents(LocalEvents item)
        {
            string path = Path.Combine(Recoreds, "Events.csv");
            using(StreamWriter writer = File.AppendText(path))
            {
                writer.WriteLine(item.ToString());
            }
        }

        public static void GetCat()
        {
            string path = Path.Combine(Files, "Categoris.csv");
            string[] t = File.ReadAllLines(path);

            foreach(string item in t)
            {
                categories.Add(new Category(item));
            }
        }

        public static void AddCategory()
        {
            string path = Path.Combine(Files, "Categoris.csv");
            File.WriteAllLines(path, (IEnumerable<string>)categories);
        }
    }
}