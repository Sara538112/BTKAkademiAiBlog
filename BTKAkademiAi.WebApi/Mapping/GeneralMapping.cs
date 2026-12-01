using AutoMapper;
using BTKAkademiAi.WebApi.Dtos;
using BTKAkademiAi.WebApi.Models;
using BTKAkademiAi.WebApi.Dtos.RegisterDtos;
using BTKAkademiAi.WebApi.Dtos.TradingVideoDtos;
using BTKAkademiAi.WebApi.Dtos.CommentDtos;
using BTKAkademiAi.WebApi.Dtos.ContactDtos;
using BTKAkademiAi.WebApi.Dtos.SliderCarouselDtos;
using BTKAkademiAi.WebApi.Dtos.UserDtos;
using BTKAkademiAi.WebApi.Dtos.MessageDtos;


namespace BTKAkademiAi.WebApi.Mapping
{
    public class GeneralMapping : Profile
    {
        public GeneralMapping()
        {
            CreateMap<Article, ResultArticleDto>()
                .ForMember(dest => dest.CategoryName,
                    opt => opt.MapFrom(src => src.Category.categoryName))
                .ForMember(dest => dest.AppUserName,
                    opt => opt.MapFrom(src => src.AppUser.Name))
                .ForMember(dest => dest.AppUserSurname,
                    opt => opt.MapFrom(src => src.AppUser.Surname))
                .ForMember(dest => dest.AppUserImageUrl,
                    opt => opt.MapFrom(src => src.AppUser.ImageUrl));

            CreateMap<Article, CreateArticleDto>().ReverseMap();
            CreateMap<Article, UpdateArticleDto>().ReverseMap();
            CreateMap<Article, UpdateArticleDto>();
            CreateMap<UpdateArticleDto, Article>()
                .ForMember(dest => dest.AppUserId, opt => opt.Ignore())
                .ForMember(dest => dest.AppUser, opt => opt.Ignore())
                .ForMember(dest => dest.Category, opt => opt.Ignore())
                .ForMember(dest => dest.Comments, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedDate, opt => opt.Ignore());
            CreateMap<Article, GetArticleDto>().ReverseMap();          

            CreateMap<CreateTradingVideoDto, TradingVideo>();
            CreateMap<UpdateTradingVideoDto, TradingVideo>();

            CreateMap<TradingVideo, ResultTradingVideoDto>()
                .ForMember(dest => dest.CategoryName,
                    opt => opt.MapFrom(src =>
                        src.Category != null ? src.Category.categoryName : "Kategorisiz"))
                .ForMember(dest => dest.AppUserName,
                    opt => opt.MapFrom(src =>
                        src.AppUser != null ? src.AppUser.Name : ""))
                .ForMember(dest => dest.AppUserSurname,
                    opt => opt.MapFrom(src =>
                        src.AppUser != null ? src.AppUser.Surname : ""))
                .ForMember(dest => dest.AppUserImageUrl,
                    opt => opt.MapFrom(src =>
                        src.AppUser != null ? src.AppUser.ImageUrl : ""));

  

            CreateMap<Comment, CommentWithArticleAndAuthorDto>()
            .ForMember(dest => dest.Id , opt => opt.MapFrom(src=> src.Id))
            .ForMember(dest => dest.ArticleId , opt => opt.MapFrom(src=> src.Article.ArticleId))
            .ForMember(dest => dest.AppUserName , opt => opt.MapFrom(src=> src.AppUser.Name))
            .ForMember(dest => dest.AppUserSurname , opt => opt.MapFrom(src=> src.AppUser.Surname))
            .ForMember(dest => dest.AppUserImageUrl , opt => opt.MapFrom(src=> src.AppUser.ImageUrl))
            .ForMember(dest => dest.rating, opt => opt.MapFrom(src => src.rating));



            CreateMap<Comment, ResultCommentDto>().ReverseMap();
            CreateMap<Comment, CreateCommentDto>().ReverseMap();
            CreateMap<Comment, GetCommentByIdDto>().ReverseMap();
            CreateMap<Comment, UpdateCommentDto>().ReverseMap();

            CreateMap<Contact, ResultContactDto>().ReverseMap();
            CreateMap<Contact, CreateContactDto>().ReverseMap();
            CreateMap<Contact, UpdateContactDto>().ReverseMap();
            CreateMap<Contact, GetContactByIdDto>().ReverseMap();

            CreateMap<SliderCarousel, ResultSliderCarouselDto>().ReverseMap();
            CreateMap<SliderCarousel, CreateSliderCarouselDto>().ReverseMap();
            CreateMap<SliderCarousel, UpdateSliderCarouselDto>().ReverseMap();
            CreateMap<SliderCarousel, GetSliderCarouselDto>().ReverseMap();

            CreateMap<AppUser, ResultUserDto>();

            CreateMap<CreatetUserDto, AppUser>();
            CreateMap<UpdateUserDto, AppUser>();

            CreateMap<VisitorMessage, CreateMessageDto>().ReverseMap();

            CreateMap<AddVisitorCommentDto, Comment>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.AppUserId, o => o.Ignore())
            .ForMember(d => d.AppUser, o => o.Ignore())
            .ForMember(d => d.Article, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.MapFrom(_ => DateTime.Now))
            .ForMember(d => d.IsConfirmed, o => o.MapFrom(_ => false))
            .ForMember(d => d.CommentStatus, o => o.MapFrom(_ => "Pending"))
            .ForMember(d => d.rating, o => o.MapFrom(s => Math.Clamp(s.Rating, 1, 5)));

            CreateMap<Comment, ResultVisitorCommentDto>();
        }
    }
}