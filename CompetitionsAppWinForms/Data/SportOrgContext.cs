using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace CompetitionsAppWinForms.Data
{
    public class SportOrgContext : DbContext
    {
        public DbSet<Team> Teams { get; set; }
        public DbSet<Participant> Participants { get; set; }
        public DbSet<Referee> Referees { get; set; }
        public DbSet<Stage> Stages { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=sportorg.db");
        }
    }
}
