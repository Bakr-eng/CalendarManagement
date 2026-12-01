using System;
using System.Collections.Generic;
using System.Text;

namespace CalendarManagement.Application.DTOs
{
    public record ActivityPdfSectionDto(
    string Name,
    List<InformationFieldDto> Fields);
}
