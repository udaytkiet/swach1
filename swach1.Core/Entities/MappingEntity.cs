using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace swach1.Core.Entities
{
    public class MappingEntity
    {

        [Key]
        public Guid MappingId { get; set; }
        public string? SocietyId { get; set; }
        public string? ProductId { get; set; }
        public int StartDate { get; set; }
        public int EndDate { get; set; }
        public int MonthlyCostperflat { get; set; }
        public int MonthlyCostpersociety { get; set; }
        public int StatusCode { get; set; } // 0 - Active, 1 - Deleted,
    }
}
