

using AutoMapper;
using Microsoft.AspNetCore.Identity.Data;
using NewApplication.Models.DTO_S.Request;
using NewApplication.Models.DTO_S.Response;
using NewApplication.Models.Entities;

namespace StudyConfigurationWizard.Infrastructure.Configs
{
    public class MappingProfileConfiguraion : Profile
    {
        public MappingProfileConfiguraion()
        {
		    CreateMap<UserRegistrationRequest, User>();
            CreateMap<User,LoginRequests>();
            CreateMap<User,UserResponse>();
			CreateMap<EditUserRegistrationRequest, User>();

            CreateMap<AddProvidersRequest,Provider>();
            CreateMap<Provider, ProviderResponse>();

            CreateMap<AddCategoriesRequest, Categories>();
            CreateMap<Categories, CategoriesResponse>();
            CreateMap<EditCategoriesRequest,Categories>();

            CreateMap<AddServiceRequest,Servicee>();
            CreateMap<EditServiceRequest,Servicee>();
            CreateMap<Servicee,ServiceDetailsResponse>();

            CreateMap<AddressesRequest,Addresses>();
            CreateMap<CreateBookingRequest,Booking>();
            CreateMap<CreateRatingRequest,Ratings>();
            //CreateMap<ConfigMenu, ConfigMenuResponse>();

            CreateMap<Provider, ProviderDetailsResponse>()
           .ForMember(dest => dest.Services, src => src.MapFrom(m => m.Servicees));
            CreateMap<Servicee,ServiceDetailsResponse>();


            CreateMap<Booking, BookingDetailsResponse>()
           .ForMember(dest => dest.userResponse, src => src.MapFrom(m => m.Users))
           .ForMember(dest => dest.providerResponse, src => src.MapFrom(m => m.Providers))
           .ForMember(dest => dest.serviceResponse, src => src.MapFrom(m => m.Servicees))
           .ForMember(dest => dest.addressResponse, src => src.MapFrom(m => m.Addressess));
            CreateMap<User, UserResponse>();
            CreateMap<Provider, ProviderDetailsResponse>();
            CreateMap<Servicee, ServiceDetailsResponse>();
            CreateMap<Addresses, AddressDetailsResponse>();

        }
    }
}
