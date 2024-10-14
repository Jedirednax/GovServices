using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace GovServices.Models
{
    public class LocalEvents : IComparable<LocalEvents>
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public Category Category { get; set; }
        public int priotity { get; set; }
        public DateTime Date { get; set; }

        //public var test = new DotNetty.Common.Utilities.PriorityQueue();
        //public Queue<Announcment> announcments = new Queue<Announcment>();
        public LocalEvents() { }
        public LocalEvents(int iD, string name, string description, Category category, DateTime date)
        {
            ID=iD;
            Name=name;
            Description=description;
            Category=category;
            Date=date;
        }
        public LocalEvents(string[] values)
        {
            Debug.WriteLine(values[0]);
            ID          = Convert.ToInt32(values[0]);
            Name        = values[1];
            Description = values[2];
            Category    = new Category(values[3]);
            Date        = Convert.ToDateTime(values[4]);

        }

        public void Add()
        {

        }

        public static List<LocalEvents> SerachCategory()
        {

            return new List<LocalEvents>();
        }

        public override string ToString()
        {
            return $"{ID},\"{Name}\",\"{Description}\",\"{Category}\",\"{Date}\"";
        }

        public int CompareTo(LocalEvents other)
        {
            return priotity.CompareTo(other.priotity);
        }
    }
}
