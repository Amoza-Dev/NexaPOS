using NexaPOS.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace NexaPOS.Domain.Entities
{
    public class Currency: AuditableEntity
    {
        public string Code { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string Symbol { get; set; } = string.Empty;

        public int DecimalPlaces { get; set; }

        public bool IsBaseCurrency { get; set; } = false;   

        public bool IsActive { get; set; } = true;
    }
}
