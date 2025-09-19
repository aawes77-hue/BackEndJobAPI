using BackEndJobAPI.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace BackEndJobAPI.Data
{
    public class JobContext : DbContext
    {
        public JobContext(DbContextOptions<JobContext> options) : base(options) { }

        public DbSet<Job> Jobs { get; set; }

        public DbSet<User> Users { get; set; }
    }
}
