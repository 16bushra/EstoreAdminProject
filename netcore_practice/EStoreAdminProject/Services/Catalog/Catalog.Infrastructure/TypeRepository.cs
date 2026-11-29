using Catalog.Core.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Catalog.Infrastructure
{
    public class TypeRepository : DbContext
    {
        public TypeRepository(DbContextOptions<TypeRepository> options) : base(options)
        {

        }
        public DbSet<TypeModel> Types { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}
