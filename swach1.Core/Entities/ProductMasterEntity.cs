using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace swach1.Core.Entities
{
    public class ProductMasterEntity
    {
        [Key]
        public Guid ProductId { get; set; }
        public string? ProductName { get; set; }
        public string? ShortName { get; set; }
        public int MonthlyCostperflat { get; set; }
        public int MonthlyCostpersociety { get; set; }
        public int StatusCode { get; set; } // 0 - Active, 1 - Deleted,
    }
}
