using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace GovServices.Models
{

    public class ServiceRequest : IComparable
    {
        public Guid ServiceID { get; set; }
        public string ServiceName { get; set; }
        public string ServiceDepartment { get; set; }
        public string RequestStatus { get; set; }
        public DateTime DateOfRequest { get; set; }

        public string LocationOfRequest { get; set; }
        public int Priority { get; set; }

        public Dictionary<Guid, string> Dependendinceies { get; set; }

        public override bool Equals(object obj) => base.Equals(obj);
        public override int GetHashCode() => base.GetHashCode();
        public override string ToString()
        {
            return
            $"Service ID: {ServiceID}\n"+
            $"Service Name: {ServiceName}\n"+
            $"Service Department: {ServiceDepartment}\n"+
            $"Request Status: {RequestStatus}\n"+
            $"Date of Request: {DateOfRequest: yyyy-MM-dd}\n"+
            $"Location of Request: {LocationOfRequest}\n"+
            $"Priority: {Priority}\n";

        }
        public int CompareTo(object obj)
        {
            Debug.WriteLine("Services Compare");
            if(obj == null)
            {
                return 0;
            }

            if(obj is ServiceRequest)
            {

                if(Priority != ((ServiceRequest)obj).Priority)
                {

                    Debug.WriteLine("Priority");
                    return Priority.CompareTo(((ServiceRequest)obj).Priority);
                }

                Debug.WriteLine("ServiceID");
                return ServiceID.CompareTo(((ServiceRequest)obj).ServiceID);
            }
            return 0;
        }
    }
}

