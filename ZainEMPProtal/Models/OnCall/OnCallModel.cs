namespace ZainEMPProtal.Models.OnCall
{
    /// <summary>
    /// OnCall team member information
    /// </summary>
    public class OnCallTeamMember
    {
        public string MSISDN { get; set; } = string.Empty;
        public string CurrentOnCallNumber { get; set; } = string.Empty;
        public DateTime? RequestDate { get; set; }
        public string OrderType { get; set; } = string.Empty;
        public string ServiceSyntax { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }

    /// <summary>
    /// Request to update on-call number
    /// </summary>
    public class UpdateOnCallNumberRequest
    {
        public string MSISDN { get; set; } = string.Empty;
        public string NewOnCallNumber { get; set; } = string.Empty;
        public string UpdatedBy { get; set; } = string.Empty;
    }

    /// <summary>
    /// Response for on-call operations
    /// </summary>
    public class OnCallResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string MessageAr { get; set; } = string.Empty;
        public object? Data { get; set; }
    }

    /// <summary>
    /// Service Order information for Oracle procedure
    /// </summary>
    public class ServiceOrderInfo
    {
        public string ID { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string USER_ID { get; set; } = string.Empty;
        public string Source_ID { get; set; } = "PPD";
        public string Service_Order { get; set; } = string.Empty;
        public int OrderType { get; set; }
    }

    /// <summary>
    /// History of on-call number changes
    /// </summary>
    public class OnCallHistory
    {
        public string ID { get; set; } = string.Empty;
        public string MSISDN { get; set; } = string.Empty;
        public string OldOnCallNumber { get; set; } = string.Empty;
        public string NewOnCallNumber { get; set; } = string.Empty;
        public DateTime ChangeDate { get; set; }
        public string ChangedBy { get; set; } = string.Empty;
        public string OrderType { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }

    /// <summary>
    /// Get on-call number request
    /// </summary>
    public class GetOnCallNumberRequest
    {
        public string MSISDN { get; set; } = string.Empty;
    }

    /// <summary>
    /// On-call number response
    /// </summary>
    public class OnCallNumberResponse
    {
        public string MSISDN { get; set; } = string.Empty;
        public string OnCallNumber { get; set; } = string.Empty;
        public DateTime? LastUpdated { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
