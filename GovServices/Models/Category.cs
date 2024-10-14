using System;

namespace GovServices.Models
{
    /*
    public enum Category
    {
        None,
        RoadsAndTransprt,
        WaterAndSanitation,
        ElectricityAndPower,
        PoliceAndSafty,
        Medical,
        Law
    }
    */
    public class Category
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int Priority { get; set; }

        public Category() { }

        public Category(string name, string description, int priority)
        {
            this.Name=name;
            this.Description=description;
            this.Priority=priority;
        }
        public Category(string line)
        {
            string[] array = line.Split(';');
            this.Name        = array[0];
            this.Description = array[1];
            this.Priority    = Convert.ToInt32(array[2]);
        }

        public void ItemSearched()
        {
            Priority = Priority++;
        }

        public override string ToString()
        {
            return $"{Name};{Description};{Priority}";
        }
    }
}
