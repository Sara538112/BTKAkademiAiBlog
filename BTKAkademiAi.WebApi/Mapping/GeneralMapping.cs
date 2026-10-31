using AutoMapper;
using BTKAkademiAi.WebApi.Dtos;
using BTKAkademiAi.WebApi.Models;
using BTKAkademiAi.WebApi.Dtos.RegisterDtos;

namespace BTKAkademiAi.WebApi.Mapping
{
    public class GeneralMapping : Profile
    {
        public GeneralMapping()
        {
            CreateMap<Article, ResultArticleDto>()
                .ForMember(dest => dest.ArticleId, opt => opt.MapFrom(src => src.ArticleId))
                .ForMember(dest => dest.CategoryName,
                           opt => opt.MapFrom(src => src.Category.categoryName))
                .ForMember(dest => dest.AppUserName , opt => opt.MapFrom(src => src.AppUser.Name))
                .ForMember(dest => dest.AppUserSurname , opt => opt.MapFrom(src => src.AppUser.Surname))
                .ForMember(dest => dest.AppUserImageUrl , opt => opt.MapFrom(src => src.AppUser.ImageUrl));
            CreateMap<Article, CreateArticleDto>().ReverseMap();
            CreateMap<Article, UpdateArticleDto>().ReverseMap();
            CreateMap<Article, GetArticleDto>().ReverseMap();

        }
    }
}