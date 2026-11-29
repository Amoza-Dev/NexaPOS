using System;
using System.Collections.Generic;
using System.Text;

namespace NexaPOS.Application.DTOs.CashBox
{
    public class CreateCashBoxDto
    {
        public string Name { get; set; }
        public string? Description { get; set; }
        public Guid? BranchId { get; set; }
        public Guid CurrencyId { get; set; }
        public decimal OpeningBalance { get; set; } = 0;
        public DateTime OpeningBalanceDate { get; set; }
        public bool IsActive { get; set; } = true;
    }
}

