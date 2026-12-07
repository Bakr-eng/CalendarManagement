using System;
using System.Collections.Generic;
using System.Text;

namespace CalendarManagement.Application.DTOs;

public record CreateCustomerSubmissionRequest(
    int ActivityId,
    string Section,
    string FieldKey,
    string Value);
