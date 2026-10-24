using AutoMapper;
using BTKAkademiAi.WebApi.Dtos;
using BTKAkademiAi.WebApi.Models;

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
                .ReverseMap();

            CreateMap<Article, CreateArticleDto>().ReverseMap();
            CreateMap<Article, UpdateArticleDto>().ReverseMap();
            CreateMap<Article, GetArticleDto>().ReverseMap();

        }
    }
}