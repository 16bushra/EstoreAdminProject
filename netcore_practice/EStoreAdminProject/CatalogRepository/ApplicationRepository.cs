using CatalogModel.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CatalogRepository
{
    public class ApplicationRepository :IdentityDbContext<ApplicationModel>
    {
        public ApplicationRepository(DbContextOptions<ApplicationRepository> options)
            : base(options)
        {
            
        }
    }
}
