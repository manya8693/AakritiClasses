using AakritiClasses.Core.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AakritiClasses.Infrastructure.Context
{
    public class ApplicationDbContext : IdentityDbContext
    {

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Course> Courses { get; set; }
        public DbSet<VideoTutorial> VideoTutorials { get; set; }
        public DbSet<Admission> Admissions { get; set; }
        public DbSet<ContactMessage> ContactMessages { get; set; }
    }
}