using System;
using System.Collections.Generic;
using TreeNode;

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

        public TreeNode<ServiceRequest> TestData()
        {
            // Create example service requests
            // Generate unique IDs for dependencies
            Guid incomeProofID = Guid.NewGuid();
            Guid medicalCertificateID = Guid.NewGuid();
            Guid backgroundVerificationID = Guid.NewGuid();
            Guid addressProofID = Guid.NewGuid();
            List<ServiceRequest> serviceRequests = new List<ServiceRequest>
        {
            new ServiceRequest
            {
                ServiceID = Guid.NewGuid(),
                ServiceName = "Tax Filing Assistance",
                ServiceDepartment = "Finance",
                RequestStatus = "Pending",
                DateOfRequest = DateTime.Now.AddDays(-5),
                LocationOfRequest = "New York",
                Priority = 1,
                Dependendinceies = new Dictionary<Guid, string>
                {
                    { incomeProofID, "Income Proof Submission" }
                }
            },
            new ServiceRequest
            {
                ServiceID = Guid.NewGuid(),
                ServiceName = "Driver's License Renewal",
                ServiceDepartment = "Transport",
                RequestStatus = "Completed",
                DateOfRequest = DateTime.Now.AddDays(-10),
                LocationOfRequest = "California",
                Priority = 2,
                Dependendinceies = new Dictionary<Guid, string>
                {
                    { medicalCertificateID, "Medical Certificate Approval" }
                }
            },
            new ServiceRequest
            {
                ServiceID = Guid.NewGuid(),
                ServiceName = "Passport Application",
                ServiceDepartment = "Immigration",
                RequestStatus = "In Progress",
                DateOfRequest = DateTime.Now.AddDays(-15),
                LocationOfRequest = "Texas",
                Priority = 3,
                Dependendinceies = new Dictionary<Guid, string>
                {
                    { backgroundVerificationID, "Background Verification" },
                    { addressProofID, "Address Proof Verification" }
                }
            },
            new ServiceRequest
            {
                ServiceID = Guid.NewGuid(),
                ServiceName = "Marriage Certificate Request",
                ServiceDepartment = "Civil Affairs",
                RequestStatus = "Rejected",
                DateOfRequest = DateTime.Now.AddDays(-2),
                LocationOfRequest = "Florida",
                Priority = 4,
                Dependendinceies = new Dictionary<Guid, string>()
            },
            new ServiceRequest
            {
                ServiceID = Guid.NewGuid(),
                ServiceName = "Business License Application",
                ServiceDepartment = "Commerce",
                RequestStatus = "Pending",
                DateOfRequest = DateTime.Now.AddDays(-8),
                LocationOfRequest = "Illinois",
                Priority = 2,
                Dependendinceies = new Dictionary<Guid, string>
                {
                    { incomeProofID, "Income Proof Submission" }
                }
            },
            new ServiceRequest
            {
                ServiceID = Guid.NewGuid(),
                ServiceName = "School Enrollment Verification",
                ServiceDepartment = "Education",
                RequestStatus = "Completed",
                DateOfRequest = DateTime.Now.AddDays(-20),
                LocationOfRequest = "Nevada",
                Priority = 1,
                Dependendinceies = new Dictionary<Guid, string>()
            },
            new ServiceRequest
            {
                ServiceID = Guid.NewGuid(),
                ServiceName = "Building Permit Approval",
                ServiceDepartment = "Urban Planning",
                RequestStatus = "In Progress",
                DateOfRequest = DateTime.Now.AddDays(-12),
                LocationOfRequest = "Ohio",
                Priority = 3,
                Dependendinceies = new Dictionary<Guid, string>()
            },
            new ServiceRequest
            {
                ServiceID = Guid.NewGuid(),
                ServiceName = "Healthcare Benefits Enrollment",
                ServiceDepartment = "Health",
                RequestStatus = "Pending",
                DateOfRequest = DateTime.Now.AddDays(-7),
                LocationOfRequest = "Texas",
                Priority = 1,
                Dependendinceies = new Dictionary<Guid, string>
                {
                    { medicalCertificateID, "Medical Certificate Approval" }
                }
            },
            new ServiceRequest
            {
                ServiceID = Guid.NewGuid(),
                ServiceName = "Police Clearance Certificate",
                ServiceDepartment = "Police",
                RequestStatus = "Completed",
                DateOfRequest = DateTime.Now.AddDays(-25),
                LocationOfRequest = "Georgia",
                Priority = 1,
                Dependendinceies = new Dictionary<Guid, string>
                {
                    { backgroundVerificationID, "Background Verification" }
                }
            },
            new ServiceRequest
            {
                ServiceID = Guid.NewGuid(),
                ServiceName = "Senior Citizen Benefits Application",
                ServiceDepartment = "Social Services",
                RequestStatus = "Rejected",
                DateOfRequest = DateTime.Now.AddDays(-3),
                LocationOfRequest = "Oregon",
                Priority = 4,
                Dependendinceies = new Dictionary<Guid, string>()
            }
        };
            TreeNode<ServiceRequest> node = new TreeNode<ServiceRequest>();
            foreach(ServiceRequest sr in serviceRequests)
            {
                node.Insert(sr);
            }
            return node;
        }

        public override bool Equals(object obj) => base.Equals(obj);
        public override int GetHashCode() => base.GetHashCode();
        public override string ToString() => base.ToString();
        public int CompareTo(object obj)
        {
            if(obj == null)
            {
                return 0;
            }
            if(obj is ServiceRequest)
            {

                if(Priority != ((ServiceRequest)obj).Priority)
                {

                    return Priority.CompareTo(((ServiceRequest)obj).Priority);
                }

                return ServiceID.CompareTo(((ServiceRequest)obj).ServiceID);
            }
            return 0;
        }
    }
}
