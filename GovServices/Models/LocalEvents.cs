using System;
using System.Collections.Generic;

namespace GovServices.Models
{
    public class LocalEvents : IComparable<LocalEvents>, IEquatable<LocalEvents>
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
        public LocalEvents(int iD, string name, string description, string category, DateTime date)
        {
            ID=iD;
            Name=name;
            Description=description;
            Category= new Category(category);
            Date=date;
        }
        public LocalEvents(string[] values)
        {
            ID          = Convert.ToInt32(values[0]);
            Name        = values[1];
            Description = values[2];
            Category    = new Category(values[3]);
            Date        = Convert.ToDateTime(values[4]);
        }

        public override string ToString()
        {
            return $"{ID},{Name},{Description},{Category},{Date}";
        }

        public int CompareTo(LocalEvents other)
        {
            return ToString().CompareTo(other.ToString());
        }

        public override bool Equals(object obj) => Equals(obj as LocalEvents);
        public bool Equals(LocalEvents other)
        {
            return !(other is null)&&EqualityComparer<Category>.Default.Equals(Category, other.Category)&&Date==other.Date;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Category, Date);
        }

        public static bool operator ==(LocalEvents left, LocalEvents right)
        {
            return EqualityComparer<LocalEvents>.Default.Equals(left, right);
        }

        public static bool operator !=(LocalEvents left, LocalEvents right)
        {
            return !(left==right);
        }
    }
}
