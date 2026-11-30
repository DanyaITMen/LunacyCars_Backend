using AutoMapper;
using LunacyCars.BLL.DTOs;
using LunacyCars.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LunacyCars.BLL.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Кажемо AutoMapper: "Навчись перетворювати Car на CarDto і навпаки"
            CreateMap<CarPriceEntry, PriceEntryDto>();
            CreateMap<Car, CarDto>()
    .ForMember(dest => dest.OwnerIsPremium, opt => opt.MapFrom(src => src.User.IsPremium))
    .ForMember(dest => dest.OwnerName, opt => opt.MapFrom(src => src.User.Name))
    .ForMember(dest => dest.OwnerIsDealership, opt => opt.MapFrom(src => src.User.IsDealership))
    .ForMember(dest => dest.OwnerEmail, opt => opt.MapFrom(src => src.User.Email))
    .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt));        

            // Пізніше тут додамо CreateMap<User, UserDto>() тощо
            CreateMap<CarCreateDto, Car>();

            CreateMap<LunacyCars.Core.Entities.Image, ImageDto>().ReverseMap();

            // ДОДАНО ДЛЯ ЗАМОВЛЕНЬ
            CreateMap<LunacyCars.Core.Entities.Order, OrderDto>().ReverseMap();
            CreateMap<OrderCreateDto, LunacyCars.Core.Entities.Order>();

            CreateMap<CarUpdateDto, LunacyCars.Core.Entities.Car>();

            CreateMap<LunacyCars.Core.Entities.User, UserProfileDto>();
        }
    }
}
