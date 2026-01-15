using EF_Repository_Pattern.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;

namespace EF_Repository_Pattern.Database
{
    public class StudentDbContext:DbContext
    {
        public StudentDbContext():base("Mycon")
        {

        }
        public DbSet<Students> Students {  get; set; }
    }
}
