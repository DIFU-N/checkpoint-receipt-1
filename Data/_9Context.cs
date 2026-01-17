using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using _9.models;

namespace _9.Data
{
    public class _9Context : DbContext
    {
        public _9Context (DbContextOptions<_9Context> options)
            : base(options)
        {
        }

        public DbSet<_9.models.Receipt> Receipt { get; set; } = default!;
    }
}
