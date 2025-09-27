using AppStats.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
namespace AppStats.Api.Data 
{ 
    public class AppDbContext : IdentityDbContext<User, IdentityRole<Guid>, Guid> 
    { 
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) 
        { } 
        public DbSet<Models.Action> Actions { get; set; } 
        public DbSet<ActionStat> ActionStats { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<ActionStat>()
                .HasOne(a => a.User)
                .WithMany(u => u.ActionStats)
                .HasForeignKey(a => a.UserId);
        }
    } 
}