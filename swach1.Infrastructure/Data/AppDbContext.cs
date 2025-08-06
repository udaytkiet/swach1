using Microsoft.EntityFrameworkCore;
using swach1.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace swach1.Infrastructure.Data
{
    public class AppDbContext(DbContextOptions <AppDbContext> options) :DbContext(options)
    {
        public DbSet<ProductMasterEntity> ProductMaster { get; set; }
        public DbSet<SocietyMasterEntity> SocietyMaster { get; set; }
        public DbSet<MappingEntity> Mapping { get; set; }
    }
}
