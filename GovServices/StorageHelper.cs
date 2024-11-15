using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.IO;
using DotNetty.Common.Utilities;
using GovServices.Models;

namespace GovServices
{
    public class StorageHelper : INotifyCollectionChanged
    {
        #region Singlton
        private static StorageHelper _instance;
        private static readonly object _lock = new object();
        private StorageHelper()
        {
            DirCreator();
            GetCategory();
            GetDateRange();
            GetReport();
            GetEvents();
            //GetDateRange();
        }

        public static StorageHelper Instance
        {
            get
            {
                lock(_lock)
                {
                    if(_instance == null)
                    {
                        _instance = new StorageHelper();
                    }
                }
                return _instance;
            }
        }
        #endregion
        #region StaticPath
        private static string UserData = System.Windows.Forms.Application.LocalUserAppDataPath;
        private static string Files           = Path.Combine(UserData,"Files");
        private static string Recoreds        = Path.Combine(UserData, "Recoreds");

        private static string repoFile = "Reports.csv";
        private static string evenFile = "Events.csv";
        private static string annoFile = "Announcments.csv";
        private static string servFile = "Service.csv";
        private static string cateFile = "Categories.csv";
        private static string dateFile = "Dates.csv";
        private static string searFile = "Searchse.csv";

        private static string[] requiredFiles = {
            repoFile,
            evenFile,
            annoFile,
            servFile
        };
        #endregion
        #region FullProperties

        private Dictionary<Guid, Report> reports          = new Dictionary<Guid, Report>();
        private SortedDictionary<int, LocalEvents> events = new SortedDictionary<int, LocalEvents>();
        private HashSet<Category>  categories             = new HashSet<Category>();
        private HashSet<DateTime> dates                   = new HashSet<DateTime>();
        private Queue<UserSearch>  searches               = new Queue<UserSearch> ();
        private Queue<LocalEvents> todaysEvents           = new Queue<LocalEvents>();

        public event NotifyCollectionChangedEventHandler CollectionChanged;

        public HashSet<DateTime> Dates
        {
            get
            {
                return dates;
            }
        }
        public Dictionary<Guid, Report> Reports
        {
            get
            {
                return reports;
            }
        }
        public SortedDictionary<int, LocalEvents> Events
        {
            get
            {
                return events;
            }
        }
        public HashSet<Category> Categories
        {
            get
            {
                return categories;
            }
        }
        public Queue<UserSearch> Searches

        {
            get
            {
                return searches;
            }
        }
        public Queue<LocalEvents> TodaysEvents
        {
            get
            {
                return todaysEvents;
            }
        }
        #endregion

        public void DirCreator()
        {
            try
            {

                FileStream fileCreator = null;
                if(!Directory.Exists(Files))
                {
                    DirectoryInfo dirCre = Directory.CreateDirectory(Files);
                    AddCategory(new Category("None", 1));
                    AddCategory(new Category("Medical", 1));
                    AddCategory(new Category("PoliceAndSafty", 1));
                    AddCategory(new Category("WaterAndSanitation", 1));
                    AddCategory(new Category("ElectricityAndPower", 1));
                    AddCategory(new Category("RoadsAndTransprt", 1));
                    AddCategory(new Category("Law", 1));
                    categories = new HashSet<Category>();

                    fileCreator = File.Create(Path.Combine(Files, dateFile));
                    fileCreator = File.Create(Path.Combine(Files, searFile));
                    fileCreator.Close();
                }

                if(!Directory.Exists(Recoreds))
                {
                    Directory.CreateDirectory(Recoreds);
                    foreach(string file in requiredFiles)
                    {
                        fileCreator =  File.Create(Path.Combine(Recoreds, file));
                        fileCreator.Close();
                    }
                }
            }
            catch(Exception ex)
            {
                Debug.WriteLine(ex);
            }
        }

        public void GetEvents()
        {
            string path = Path.Combine(Recoreds, evenFile);
            using(StreamReader reader = new StreamReader(path))
            {
                while(!reader.EndOfStream)
                {
                    string record = reader.ReadLine();
                    Debug.WriteLine(record);
                    LocalEvents recObj = new LocalEvents(record.Split(','));
                    Events.Add(recObj.ID, recObj);
                    categories.Add(recObj.Category);
                    if(recObj.Date.Date == DateTime.Today)
                    {

                        todaysEvents.Enqueue(recObj);
                    }
                    OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, recObj));

                }

                reader.Close();
            }
        }

        public void AddEvent(LocalEvents item)
        {
            string path = Path.Combine(Recoreds, evenFile);
            using(StreamWriter writer = File.AppendText(path))
            {
                writer.WriteLine(item.ToString());
                writer.Close();
            }

            events.Add(item.ID, item);
            OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, item));
        }

        public void GetReport()
        {
            string path = Path.Combine(Recoreds, repoFile);
            using(StreamReader reader = new StreamReader(path))
            {
                while(!reader.EndOfStream)
                {
                    string record = reader.ReadLine();
                    Report obdate = new Report(record.Split(','));
                    Reports.Add(obdate.ReportID, obdate);
                    OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, obdate));
                }
                reader.Close();
            }
        }

        public void AddReport(Report item)
        {
            string path = Path.Combine(Recoreds, repoFile);
            using(StreamWriter writer = File.AppendText(path))
            {
                writer.WriteLine(item.ToString());
                writer.Close();
            }
            OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, item));
        }

        private void SearchHistory()
        {

        }

        public void GetSearch()
        {
            string path = Path.Combine(Recoreds, searFile);
            using(StreamReader reader = new StreamReader(path))
            {
                while(!reader.EndOfStream)
                {
                    string record = reader.ReadLine();
                    UserSearch obdate = new UserSearch(record.Split(','));
                    Searches.Enqueue(obdate);
                    OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, obdate));
                }
                reader.Close();
            }
        }

        public void AddSearch(UserSearch item)
        {
            Queue<UserSearch> tempQueue = new Queue<UserSearch>();
            string path = Path.Combine(Recoreds, searFile);
            using(StreamReader reader = new StreamReader(path))
            {
                while(!reader.EndOfStream)
                {
                    string record = reader.ReadLine();
                    UserSearch obdate = new UserSearch(record.Split(','));
                    tempQueue.Enqueue(obdate);
                    //OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, obdate));
                }
                reader.Close();
            }

            if(tempQueue.Count >= 100)
            {
                while(tempQueue.Count >= 100)
                {
                    tempQueue.Dequeue();
                }
            }

            tempQueue.Enqueue(item);
            path = Path.Combine(Recoreds, searFile);
            using(StreamWriter writer = new StreamWriter(path))
            {
                while(tempQueue.Count > 0)
                {
                    writer.WriteLine(tempQueue.Dequeue());
                }
                writer.Close();
            }
            OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, item));
        }
        /*
                public List<UserSearch> Recomended()
                {
                    List<UserSearch> tempQueue = new List<UserSearch>();
                    string path = Path.Combine(Recoreds, searFile);
                    using(StreamReader reader = new StreamReader(path))
                    {
                        while(!reader.EndOfStream)
                        {
                            string record = reader.ReadLine();
                            UserSearch obdate = new UserSearch(record.Split(','));
                            tempQueue.Add(obdate);
                            //OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, obdate));
                        }
                        reader.Close();
                    }
                    List<UserSearch> recs = new List<UserSearch>();
                    foreach(var cat in categories)
                    {
                        var t = tempQueue.Where(x => x.category == cat.Name);
                        t.Count();
                        cat.Priority = t.Count();
                        var y = t.Aggregate();
                    }
                }
                private DateTime getStart(List<UserSearch> searches)
                {
                    List<DateTime> start = new List<DateTime>();
                    foreach(var search in searches)
                    {
                        start.Add( search.StartDate);
                    }
                    return  ;
                }
        */
        #region Constants
        public void GetCategory()
        {

            using(StreamReader reader = new StreamReader(Path.Combine(Files, cateFile)))
            {
                while(!reader.EndOfStream)
                {
                    string record = reader.ReadLine();
                    Category recObj = new Category(record);
                    categories.Add(recObj);
                }
                reader.Close();
            }
        }
        /*
        public void AddCategory()
        {
            string path = Path.Combine(Files, cateFile);
            using(StreamWriter t = new StreamWriter(path))
            {
                string buffer = "";
                foreach(string item in (IEnumerable<string>)Categories)
                {
                    buffer += item + "\n";
                }
                Debug.WriteLine(buffer);
                t.Write(buffer);
                t.Close();
            }
        }
        */
        public void AddCategory(Category newCat)
        {
            string path = Path.Combine(Files, cateFile);
            using(StreamWriter writer = File.AppendText(path))
            {
                writer.WriteLine(newCat.ToString());
                writer.Close();
            }
            categories.Add(newCat);
            //OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, newCat));
        }

        public void GetDateRange()
        {
            try
            {

                using(StreamReader reader = new StreamReader(Path.Combine(Files, dateFile)))
                {
                    while(!reader.EndOfStream)
                    {
                        string[] cell = reader.ReadLine().Split(new[] { ',' });
                        DateTime row = Convert.ToDateTime(cell[0]);
                        Dates.Add(row);
                    }
                    reader.Close();
                }
            }
            catch { }
        }

        public void AddDate()
        {
            string path = Path.Combine(Files, dateFile);
            using(StreamWriter t = new StreamWriter(path))
            {
                foreach(string item in (IEnumerable<string>)Categories)
                {
                    t.WriteLine(item);
                }
                t.Close();
            }
        }
        #endregion

        public string AddDocument(Guid reportId, Guid docUid, string docPath)
        {
            // TODO
            string path = Path.Combine(Files, "ReportDocs",reportId.ToString());
            Directory.CreateDirectory(path);
            string filename = docUid.ToString() + Path.GetExtension(docPath);

            path = Path.Combine(path, filename);
            File.Copy(docPath, path);
            return path;
        }
        public void OnCollectionChanged(NotifyCollectionChangedEventArgs e)
        {
            CollectionChanged?.Invoke(this, e);
        }

        public ICollection<KeyValuePair<int, LocalEvents>> SearchEvents(UserSearch user, string category)
        {
            SortedDictionary<int, LocalEvents> searchResults  = new SortedDictionary<int, LocalEvents>();
            Debug.WriteLine(user.StartDate);
            Debug.WriteLine(user.EndDate);
            foreach(KeyValuePair<int, LocalEvents> eve in Events)
            {
                Debug.WriteLine(eve.Value.Date);
                bool addEvent = true;

                // Filter by start date if the start date filter is used
                if(user.StartDateUsed && eve.Value.Date.Date  <= user.StartDate.Date)
                {
                    addEvent = false;
                }

                // Filter by end date if the end date filter is used
                if(user.EndDateUsed && eve.Value.Date.Date >= user.EndDate.Date)
                {
                    addEvent = false;
                }

                // Filter by category if the category filter is used
                if(user.categoryUsed && eve.Value.Category.ToString() != user.category)
                {
                    addEvent = false;
                }

                // Add the event to the search results if all conditions pass
                if(addEvent)
                {
                    searchResults.Add(eve.Key, eve.Value);
                }
            }

            // Return the search results
            return searchResults;
        }

        public SortedDictionary<T, PriorityQueue<LocalEvents>> SortedEvents<T>(ICollection<T> unique) where T : IComparable
        {
            SortedDictionary<T , PriorityQueue<LocalEvents>> sdic = new SortedDictionary<T, PriorityQueue<LocalEvents>>();
            foreach(T item in unique)
            {
                try
                {

                    sdic.Add(item, new PriorityQueue<LocalEvents>());
                }
                catch
                {
                    Debug.WriteLine(item);
                }
            }

            foreach(KeyValuePair<int, LocalEvents> item in events)
            {
                T key = (T)Convert.ChangeType(item.Value.Category,typeof(T));
                sdic[key].Enqueue(item.Value);
            }
            return sdic;
        }
    }
}