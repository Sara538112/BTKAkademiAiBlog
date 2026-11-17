using Microsoft.AspNetCore.Identity;
namespace BTKAkademiAi.WebApi.Models
{
    public class AppUser : IdentityUser
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public string ImageUrl { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }

        public List<Article> Articles { get; set; }
        public List<TradingVideo> TradingVideos { get; set; }
        public List<Comment> Comments { get; set; }
    }
}