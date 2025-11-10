using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskMan.Models;

namespace TaskMan.DataAccess
{
    public class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> opts) : base(opts) { }

        public DbSet<TaskEntry> TaskEntries { get; set; }
        //public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //Like - Sample Data
            modelBuilder.Entity<TaskEntry>().HasData(
                  new TaskEntry
                  {
                      Id = 1,
                      TaskName = "Complete React Task Manager",
                      Description = "Finish frontend CRUD and connect to backend",
                      IsDone = false,
                      TaskDate = new DateTime(2025, 11, 09)
                  },
                  new TaskEntry
                  {
                      Id = 2,
                      TaskName = "Submit Internship Report",
                      Description = "Prepare documentation and final report",
                      IsDone = false,
                      TaskDate = new DateTime(2025, 11, 10)
                  },
                  new TaskEntry
                  {
                      Id = 3,
                      TaskName = "Team Review Meeting",
                      Description = "Discuss project progress and improvements",
                      IsDone = true,
                      TaskDate = new DateTime(2025, 11, 20)
                  }
              );

        }

    }

}