using System;
using System.Collections.Generic;
using System.Text;

namespace CalendarManagement.Domain.Entities
{
    public class ActivityInformationField
    {
        public int Id { get; set; }
        public int ActivityId { get; set; }
        public string Section { get; set; } = string.Empty;
        public string FieldKey { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
        public bool ManuallyCompleted { get; set; }
        public Activity Activity { get; set; } = null!;
    }
}
