using Microsoft.EntityFrameworkCore;
using BTKAkademiAi.WebApi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace BTKAkademiAi.WebApi.Data
{
    public class BlogAiContext : IdentityDbContext<AppUser>
    {
        public BlogAiContext(DbContextOptions<BlogAiContext> options) : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Article> Articles { get; set; }
        public DbSet<TradingVideo> TradingVideos { get; set; }
        public DbSet<About> Abouts { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Contant> Contants { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<Contact> Contacts { get; set; }
        public DbSet<SliderCarousel> SlidersCarousel { get; set; }
        public DbSet<VisitorMessage> VisitorMessages { get; set; }


    }
}