using System;
using System.Collections.Generic;
using System.Text;

namespace NexaPOS.Application.DTOs.CashBox
{
    public class UpdateCashBoxDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public Guid? BranchId { get; set; }
        public Guid CurrencyId { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
