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

        public override bool Equals(object obj)
        {
            if(obj is ServiceRequest otherRequest)
            {
                return this.ServiceID.Equals(otherRequest.ServiceID);
            }
            return false;
        }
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
            if(obj == null)
            {
                return 0;
            }

            if(obj is ServiceRequest otherRequest)
            {
                // Check Priority - ignore if Priority is 0
                if(this.Priority != 0 && otherRequest.Priority != 0)
                {
                    if(this.Priority != otherRequest.Priority)
                    {
                        return this.Priority.CompareTo(otherRequest.Priority);
                    }
                }

                // If Priority is 0, skip the Priority comparison and compare by ServiceID
                return this.ServiceID.CompareTo(otherRequest.ServiceID);
            }

            return 0;
        }
    }
}

