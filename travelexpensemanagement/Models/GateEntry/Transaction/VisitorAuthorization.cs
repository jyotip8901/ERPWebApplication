namespace travelexpensemanagement.Models.GateEntry
{
    public class VisitorAuthorization
    {      
            public string? V_TYPE { get; set; }
            public int? V_NO { get; set; }
            public DateTime? V_DATE { get; set; }
            public string? VisitorName { get; set; }
            public string? Purpose { get; set; }
            public int? EmployeeID { get; set; }
            public string? EmployeeName { get; set; }
            public string? ContactNumber { get; set; }
            public string? Email { get; set; }
            public string? Organization { get; set; }
            public string? MaterialName { get; set; }
            public string? AreaOfVisit { get; set; }
            public string? IDProofType { get; set; }
            public string? IDProofNumber { get; set; }
            public DateTime? ExpectedVisitDate { get; set; }
            public DateTime? ExpectedExitDate { get; set; }
            public string? AuthorizationStatus { get; set; }
            public DateTime? AuthorizationTime { get; set; }
            public string? AuthorizedBy { get; set; }
            public string? Remarks { get; set; }
           public string? SaveOrUpdate { get; set; }



    }

}
