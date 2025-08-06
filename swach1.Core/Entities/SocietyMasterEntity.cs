using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace swach1.Core.Entities
{
    public class SocietyMasterEntity
    {
        [Key]
        public Guid SocietyId { get; set; }
        public string? SocietyName { get; set; } 
        public string? Address1 { get; set; }        
        public int PinCode { get; set; }
        public string? PersonName { get; set; }
        public string? MobileNo { get; set; }
        public string? LandlineNo { get; set; }
        public string? EmailId { get; set; }
        public int NoofFlats { get; set; }
        public string? TypeofFlat {  get; set; }
        public int StatusCode { get; set; } // 0 - Active, 1 - Deleted,

    }
}
