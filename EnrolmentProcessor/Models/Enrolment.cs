using Azure;
using Azure.Data.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnrolmentProcessor.Models
{
    internal class Enrolment : ITableEntity
    {
            public string EnrolmentId { get; set; }
            public string StudentId { get; set; }
            public string CourseId { get; set; }
            public DateTime EnrolmentDate { get; set; }
            public string PartitionKey { get; set; }
            public string RowKey { get; set; }
            public DateTimeOffset? Timestamp { get; set; }
            public ETag ETag { get; set; }
    }
}
