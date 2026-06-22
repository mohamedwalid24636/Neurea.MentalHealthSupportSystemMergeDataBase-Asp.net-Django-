using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Exceptions
{
    public class AvailabilitySlotNotFoundException(long id) : NotFoundException($"Availability slot with ID {id} not found")
    {
    }
}
