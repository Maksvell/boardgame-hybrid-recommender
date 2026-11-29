using AutoMapper;
using BusinessLogicLayer.DTOs.Genre;
using BusinessLogicLayer.DTOs.Mechanic;
using BusinessLogicLayer.DTOs.History;
using BusinessLogicLayer.DTOs.Order;
using BusinessLogicLayer.DTOs.Product;
using BusinessLogicLayer.DTOs.ProductPhoto;
using BusinessLogicLayer.DTOs.Review;
using BusinessLogicLayer.DTOs.ReviewPhoto;
using BusinessLogicLayer.DTOs.User;
using BusinessLogicLayer.DTOs.UserPhoto;
using DataAccessLayer.Entities;
using DataAccessLayer.Helpers;
using BusinessLogicLayer.DTOs.Role;
using BusinessLogicLayer.DTOs.GameInfo;
using BusinessLogicLayer.DTOs.Theme;
using BusinessLogicLayer.DTOs.ProductType;
using BusinessLogicLayer.DTOs.Category;
using BusinessLogicLayer.DTOs.GameFile;
using BusinessLogicLayer.DTOs.Email;
using FluentEmail.Core.Models;

namespace BusinessLogicLayer.Helpers;

public class AutoMapperProfiles : Profile 
{
    public AutoMapperProfiles()
    {
        #region

        CreateMap<SetRoleDto, Role>();

        CreateMap<Role, GetRoleDto>();

        #endregion

        #region *** User ***

        CreateMap<RegisterDto, User>();

        CreateMap<UpdateUserDto, User>();

        CreateMap<User, UserWithRolesDto>()
            .ForMember(dest => dest.Roles, opt => opt.MapFrom(
                src => src.UserRoles.Select(r => RolesEnumHelper.GetRoleFromString(r.Role.Name!)).ToList()))
            .ForMember(dest => dest.MainPhoto, opt => opt.MapFrom(
                src => src.Photos.SingleOrDefault(p => p.IsMain)));

        CreateMap<User, GetUserDto>()
            .ForMember(dest => dest.MainPhoto, opt => opt.MapFrom(
                src => src.Photos.SingleOrDefault(p => p.IsMain)));

        CreateMap<User, GetUserInfoDto>()
            .ForMember(dest => dest.Photos, opt => opt.MapFrom(src => src.Photos))
            .ForMember(dest => dest.Roles, opt => opt.MapFrom(
                src => src.UserRoles.Select(r => RolesEnumHelper.GetRoleFromString(r.Role.Name!)).ToList()));

        #endregion

        #region *** UserPhoto ***

        CreateMap<UserPhoto, GetUserPhotoDto>();

        CreateMap<SetUserPhotoDto, UserPhoto>();

        #endregion

        #region *** Product ***

        CreateMap<SetProductDto, Product>();

        CreateMap<UpdateProductDto, Product>()
            .ForMember(dest => dest.Price, opt => opt.Condition(src => src.Price.HasValue))
            .ForMember(dest => dest.Amount, opt => opt.Condition(src => src.Amount.HasValue))
            .ForMember(dest => dest.Name, opt => opt.Condition(src => src.Name != null))
            .ForMember(dest => dest.Description, opt => opt.Condition(src => src.Description != null))
            .ForMember(dest => dest.Publisher, opt => opt.Condition(src => src.Publisher != null))
            .ForMember(dest => dest.ProductTypeId, opt => opt.Condition(src => src.ProductTypeId.HasValue));


        CreateMap<Product, GetProductDto>()
            .ForMember(dest => dest.MainPhoto, opt => opt.MapFrom(
                src => src.ProductPhotos.SingleOrDefault(p => p.IsMain)))
            .ForMember(dest => dest.AmountOfPlayers, opt => opt.MapFrom(
                src => (src.GameInfo!.MinAmountOfPlayers != src.GameInfo!.MaxAmountOfPlayers) ?
                    $"{src.GameInfo!.MinAmountOfPlayers}-{src.GameInfo!.MaxAmountOfPlayers}" :
                    $"{src.GameInfo!.MinAmountOfPlayers}"))
            .ForMember(dest => dest.AgeLimit, opt => opt.MapFrom(
                src => $"{src.GameInfo!.AgeLimit}+"))
            .ForMember(dest => dest.AmountOfReviews, opt => opt.MapFrom(src => src.Reviews.Count()));

        CreateMap<Product, GetProductInfoDto>()
            .ForMember(dest => dest.Photos, opt => opt.MapFrom(src => src.ProductPhotos))
            .ForMember(dest => dest.ProductType, opt => opt.MapFrom(src => src.ProductType.Name))
            .ForMember(dest => dest.Themes, opt => opt.MapFrom(src => src.ThemeProducts.Select(tp => tp.Theme.Name)))
            .ForMember(dest => dest.GameInfo, opt => opt.MapFrom(src => src.GameInfo))
            .ForMember(dest => dest.AmountOfReviews, opt => opt.MapFrom(src => src.Reviews.Count()));

        CreateMap<ProductParamsDto, ProductParams>();

        #endregion

        #region *** ProductType ***

        CreateMap<SetProductTypeDto, ProductType>();

        CreateMap<ProductType, GetProductTypeDto>();

        #endregion

        #region *** GameInfo ***

        CreateMap<SetGameInfoDto, GameInfo>();

        CreateMap<UpdateGameInfoDto, SetGameInfoDto>();

        CreateMap<UpdateGameInfoDto, GameInfo>()
            .ForMember(dest => dest.MinAmountOfPlayers, opt => opt.Condition(src => src.MinAmountOfPlayers.HasValue))
            .ForMember(dest => dest.MaxAmountOfPlayers, opt => opt.Condition(src => src.MaxAmountOfPlayers.HasValue))
            .ForMember(dest => dest.TimeOfGame, opt => opt.Condition(src => src.TimeOfGame != null))
            .ForMember(dest => dest.AgeLimit, opt => opt.Condition(src => src.AgeLimit.HasValue))
            .ForMember(dest => dest.Author, opt => opt.Condition(src => src.Author != null))
            .ForMember(dest => dest.Composition, opt => opt.Condition(src => src.Composition != null))
            .ForMember(dest => dest.MinPlayTime, opt => opt.Condition(src => src.MinPlayTime.HasValue))
            .ForMember(dest => dest.MaxPlayTime, opt => opt.Condition(src => src.MaxPlayTime.HasValue))
            .ForMember(dest => dest.Weight, opt => opt.Condition(src => src.Weight.HasValue))
            .ForMember(dest => dest.YearPublished, opt => opt.Condition(src => src.YearPublished.HasValue));

        CreateMap<GameInfo, GetGameInfoDto>()
            .ForMember(dest => dest.Genres, opt => opt.MapFrom(
                src => src.GenreGames.Select(gg => gg.Genre.Name)))
            .ForMember(dest => dest.Categories, opt => opt.MapFrom(
                src => src.CategoryGames.Select(cg => cg.Category.Name)))
            .ForMember(dest => dest.Mechanics, opt => opt.MapFrom(
                src => src.MechanicGames.Select(mg => mg.Mechanic.Name)))
            .ForMember(dest => dest.AmountOfPlayers, opt => opt.MapFrom(
                src => (src.MinAmountOfPlayers != src.MaxAmountOfPlayers) ?
                    $"{src.MinAmountOfPlayers}-{src.MaxAmountOfPlayers}" :
                    $"{src.MinAmountOfPlayers}"))
            .ForMember(dest => dest.AgeLimit, opt => opt.MapFrom(
                src => $"{src.AgeLimit}+"))
            .ForMember(dest => dest.GameFiles, opt => opt.MapFrom(
                src => src.GameFiles));

        CreateMap<GameFiles, GetGameFilesDto>();

        #endregion

        #region *** ProductPhoto ***

        CreateMap<ProductPhoto, GetProductPhotoDto>();

        CreateMap<SetProductPhotoDto, ProductPhoto>();

        #endregion

        #region *** Genre ***

        CreateMap<SetGenreDto, Genre>();

        CreateMap<Genre, GetGenreDto>();

        CreateMap<GenreGameDto, GenreGame>();

        CreateMap<GenreGame, GenreGameDto>();

        #endregion

        #region *** Mechanic ***

        CreateMap<SetMechanicDto, Mechanic>();

        CreateMap<Mechanic, GetMechanicDto>();

        CreateMap<MechanicGameDto, MechanicGame>();

        CreateMap<MechanicGame, MechanicGameDto>();

        #endregion

        #region *** Category ***

        CreateMap<SetCategoryDto, Category>();

        CreateMap<Category, GetCategoryDto>();

        CreateMap<CategoryGameDto, CategoryGame>();

        CreateMap<CategoryGame, CategoryGameDto>();

        #endregion

        #region *** Theme ***

        CreateMap<SetThemeDto, Theme>();

        CreateMap<Theme, GetThemeDto>();

        CreateMap<ThemeProductDto, ThemeProduct>();

        CreateMap<ThemeProduct, ThemeProductDto>();

        #endregion

        #region *** History ***

        CreateMap<SetHistoryDto, History>();

        CreateMap<History, GetHistoryDto>();

        #endregion

        #region *** Order ***

        CreateMap<Order, GetOrderDto>()
            .ForMember(dest => dest.Status,
                opt => opt.MapFrom(src => OrderStatusHelper.GetStatusString(src.Status)))
            .ForMember(dest => dest.DeliveryType,
                opt => opt.MapFrom(src => DeliveryTypeHelper.GetDeliveryTypeString(src.DeliveryType)))
            .ForMember(dest => dest.PaymentType,
                opt => opt.MapFrom(src => PaymentTypeHelper.GetPaymentTypeString(src.PaymentType)))
            .ForMember(dest => dest.ElementsOfOrder, 
                opt => opt.MapFrom(src => src.ProductOrders));

        CreateMap<SetOrderDto, Order>();

        CreateMap<ProductOrder, GetProductOrderDto>()
            .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product.Name));

        CreateMap<SetProductOrderDto, ProductOrder>();

        CreateMap<GetProductOrderDto, CheckoutItemDto>()
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.ProductName))
            .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.ProductPrice))
            .ForMember(dest => dest.Quantity, opt => opt.MapFrom(src => src.Count));

        CreateMap<GetOrderDto, CheckoutSessionDto>()
            .ForMember(dest => dest.Currency, opt => opt.MapFrom(src => Constants.USD_CURRENCY))
            .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.ElementsOfOrder));

    #endregion

        #region *** Review ***

        CreateMap<SetReviewDto, Review>();

        CreateMap<UpdateReviewDto, Review>()
            .ForMember(dest => dest.Date, opt => opt.Ignore())
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

        CreateMap<Review, GetReviewDto>()
            .ForMember(dest => dest.Photos, opt => opt.MapFrom(src => src.ReviewPhotos))
            .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.User.UserName))
            .ForMember(dest => dest.UserPhoto, opt => opt.MapFrom(src => src.User.Photos.SingleOrDefault(p => p.IsMain)))
            .ForMember(dest => dest.CurrentUserReaction, opt => opt.MapFrom((src, dest, destMember, context) =>
                src.Reactions.FirstOrDefault(r => r.UserId == (int?)context.Items["UserId"])?.IsPositive ?? null));

        CreateMap<ReactionDto, Reaction>();

        #endregion

        #region *** ReviewPhoto ***

        CreateMap<ReviewPhoto, GetReviewPhotoDto>();

        CreateMap<SetReviewPhotoDto, ReviewPhoto>();

        #endregion

        #region *** PagedList ***

        CreateMap(typeof(PagedList<>), typeof(PagedList<>))
            .ConvertUsing(typeof(PagedListConverter<,>));

        #endregion

        #region *** Email ***

        CreateMap<EmailAttachmentFileDto, Attachment>();

        #endregion
    }
}