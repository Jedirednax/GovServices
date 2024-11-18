using System;

namespace GovServices.Models
{
    /*
    public enum Category
    {
        None,1
        Roads And Transprt,1
        Water And Sanitation,1
        Electricity And Power,1
        Police And Safty,1
        Medical,1
        Law,1
    }
    */
    public class Category : IComparable
    {
        public string Name { get; set; }
        public int Priority { get; set; }

        public Category() { }

        public Category(string name, int priority)
        {
            this.Name=name;
            this.Priority=priority;
        }

        public Category(string line)
        {
            try
            {
            string[] array = line.Split(';');
            this.Name        = array[0];

                this.Priority    = Convert.ToInt32(array[1]);
            }
            catch
            {
                Priority = 1;
            }
        }

        public void ItemSearched()
        {
            Priority = Priority++;
        }

        public override string ToString()
        {
            return $"{Name};{Priority}";
        }

        public int CompareTo(Category other)
        {
            return ToString().CompareTo(other.ToString());
        }

        public int CompareTo(object obj)
        {
            if(obj == null)
            {
                return 0;
            }

            if(obj.GetType() == typeof(Category))
            {
                return CompareTo(obj as Category);
            }
            else
            {
                return 0;
            }
        }
    }
}
