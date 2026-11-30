using System;

namespace REDABI.Utility.Logging
{
    public class LogErrorItem
    {
        public DateTime Timestamp { get; set; } = DateTime.Now;
        public string Severity { get; set; } = "Error"; // Error, Warning, Fatal
        public string? Origen { get; set; }
        public string? Usuario { get; set; }
        public string? RequestPath { get; set; }
        public string? HttpMethod { get; set; }
        public string? IpAddress { get; set; }
        public string? Message { get; set; }
        public string? StackTrace { get; set; }
        public string? InnerException { get; set; }
        public string? CustomData { get; set; }
    }
}
