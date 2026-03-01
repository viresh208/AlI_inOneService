using AutoMapper;
using Azure;
using Microsoft.AspNetCore.Mvc;
using NewApplication.Models.DTO_S.Request;
using NewApplication.Models.DTO_S.Request.Validators.Providers;
using NewApplication.Models.DTO_S.Request.Validators.Users;
using NewApplication.Models.DTO_S.Response;
using NewApplication.Models.Entities;
using NewApplication.Models.enums;
using NewApplication.Repository.Interface;
using NewApplication.Service.Interface;
using StudyConfigurationWizard.Data.DTO.Response;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.IRT.Services;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.IRT.Services.Common;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.IRT.Services.Common.Model;
using StudyConfigurationWizard.Infrastructure.Utilities;
using System.Drawing.Printing;
using System.Net;
using System.Threading.RateLimiting;

namespace NewApplication.Service
{
    public class ProvidersService: IProvidersService,IUService
    {
        private readonly IProviderRepository _providerRepository;
        private readonly IMapper _mapper;
        private readonly ICreateBookingRepository _createBookingRepository;
        private readonly IServiceRepository _serviceRepository;
        private readonly IUserRegistrationRepository _userRegistrationRepository;
        private readonly IAddressesRepository _addressesRepository;

        public ProvidersService(IProviderRepository providerRepository, IMapper mapper, 
            ICreateBookingRepository createBookingRepository,
            IServiceRepository serviceRepository,
            IUserRegistrationRepository userRegistrationRepository, IAddressesRepository addressesRepository) 
        {
         _providerRepository = providerRepository;  
         _mapper = mapper;
         _createBookingRepository = createBookingRepository;
         _serviceRepository = serviceRepository;
         _userRegistrationRepository = userRegistrationRepository;
         _addressesRepository = addressesRepository;
        }

        public async Task<IApiResult> AddProvidersAsync(AddProvidersRequest addProvidersRequest,Guid userId, CancellationToken cancellationToken)
        {
            IApiResult result;
            result = await ValidateProvidersRequestAsync(addProvidersRequest,cancellationToken);
            var mappedresponse = _mapper.Map<Provider>(addProvidersRequest);
            mappedresponse.UserID = userId;
            await _providerRepository.AddProviderRepository(mappedresponse, cancellationToken);
            result = new AllInOneServicesResponse(mappedresponse.Uid);
            return result;
        }

        public async Task<IApiResult> GetAllProviderDetailsByStatusPending(CancellationToken cancellationToken)
        {
            var provoderResponse = await _providerRepository.GetAllProviderDetails(cancellationToken);
            var mappingResult = _mapper.Map<List<ProviderResponse>>(provoderResponse);
            var result = new AllInOneServicesResponse(mappingResult);
            return result;
        }

        public async Task<IApiResult> AdminApproveAsync(Guid requestedUid,CancellationToken cancellationToken)
        {
            var response = await _providerRepository.AdminApproveRepositoryAsync(requestedUid,cancellationToken);
            var mappedResult = _mapper.Map<ProviderResponse>(response);
           var result = new AllInOneServicesResponse(mappedResult,mappedResult.Uid);
            return result;
        }

        public async Task<IApiResult> AdminBlockAsync(Guid requestedUid,CancellationToken cancellationToken)
        {
            var response = await _providerRepository.AdminBlockRepositoryAsync(requestedUid, cancellationToken);
            var mappedResult = _mapper.Map<ProviderResponse>(response);
            var result = new AllInOneServicesResponse(mappedResult, mappedResult.Uid);
            return result;
        }

        public async Task<IApiResult> UpdateIsAvialableAsync(Guid Uid,bool isAvailable,CancellationToken cancellationToken)
        {
            var response = await _providerRepository.UpdateIsAvialableRepositoryAsync(Uid,isAvailable,cancellationToken);
            var mappedResult = _mapper.Map<ProviderResponse>(response);
            var result = new AllInOneServicesResponse(mappedResult, mappedResult.Uid);
            return result;
        }

        public async Task<IApiResult> GetProviderJobsByOnlineMode(Guid providerUid,CancellationToken cancellationToken)
        {
            var provider = await _providerRepository.GetOnlineProvidersByUid(providerUid,cancellationToken);
            if (!provider.isAvailable || provider.Status != "Approved" || provider.ServiceId == null)
                return new AllInOneServicesResponse(new List<object>()); // empty list
            var bookings = await _createBookingRepository.GetAllBookingHistoryStatusCreated(cancellationToken);
           
            var filteredBookings = bookings
                 .Where(b =>
                     b.Status == BookingStatus.CREATED &&
                     b.ProviderId == null &&
                     b.ServiceId == provider.ServiceId)
                 .ToList();
            if (!filteredBookings.Any())
            {
                return new AllInOneServicesResponse(new List<ProviderAvailableJobDto>());
            }

            var result = new List<ProviderAvailableJobDto>();
            foreach (var job in filteredBookings)
            {
                var servicesResponse = await _serviceRepository.GetServicesDetailsByServUid(job.ServiceId,cancellationToken);
                var usersResponse = await _userRegistrationRepository.GetUserDetailsByRequestedUserUid(job.UserId,cancellationToken);
                var addressesResponse = await _addressesRepository.GetAddressDetailsByAddressUid(job.AddressId,cancellationToken);

                result.Add(new ProviderAvailableJobDto
                {
                    BookingUid = job.Uid,
                    ServiceName = servicesResponse.Name,
                   
                    CustomerName = usersResponse.Name,
                    CustomerPhone = usersResponse.Phone,

                    AddressLine1 = addressesResponse.AddressLine1,
                    City = addressesResponse.City,
                    State = addressesResponse.State,
                    Pincode = addressesResponse.Pincode,

                    ScheduledDate = job.ScheduledDate,
                    TimeSlot = job.TimeSlot,

                    Amount = job.TotalAmount,
                    StatusText = "New Job"
                });
            }
            return new AllInOneServicesResponse(result);

        }

        public async Task<IApiResult> AcceptJobAsync(Guid bookingUid,
        Guid providerUid,
        CancellationToken cancellationToken)
        {
            var providerId = await _providerRepository.GetProviderDetailsResponseByuserUid(providerUid, cancellationToken);
            var provider = await _providerRepository
        .GetByUidAsync(providerId.Uid, cancellationToken);

            if (provider == null)
                return ApiResult.Fail("Provider not found");

            if (!provider.isAvailable || provider.Status != "Approved")
                return ApiResult.Fail("Provider is not available");

            if (provider.ServiceId == null)
                return ApiResult.Fail("Provider not mapped to service");

            //Booking validation
            var booking = await _createBookingRepository
                .GetBookingByUidAsync(bookingUid, cancellationToken);

            if (booking == null)
                return ApiResult.Fail("Booking not found");

            if (booking.Status != BookingStatus.CREATED)
                return ApiResult.Fail("Job already taken");

            if (booking.ProviderId != null)
                return ApiResult.Fail("Job already assigned");

            // Service match check
            if (booking.ServiceId != provider.ServiceId)
                return ApiResult.Fail("Service mismatch");

            // ACCEPT JOB
            booking.ProviderId = providerId.Uid;
            booking.Status = BookingStatus.ASSIGNED;

            await _createBookingRepository.SaveChangesAsync(cancellationToken);

            return new AllInOneServicesResponse(new
            {
                booking.Uid,
                Message = "Job accepted successfully"
            });
        }


        private async Task<IApiResult> ValidateProvidersRequestAsync(AddProvidersRequest addProvidersRequest, CancellationToken cancellationToken)
        {
            //addProvidersRequest.Name = SiteHelper.RemoveInvalidCharsFromName(addProvidersRequest.Name).Trim();
            //addProvidersRequest.Email = SiteHelper.RemoveInvalidCharsFromName(addProvidersRequest.Email).Trim();
            //addProvidersRequest.Phone = SiteHelper.RemoveInvalidCharsFromName(addProvidersRequest.Phone).Trim();
            //addProvidersRequest.ServiceType = SiteHelper.RemoveInvalidCharsFromName(addProvidersRequest.ServiceType).Trim();

            var inputValidator = new AddProvidersRequestValidator();
            var result = inputValidator.Validate(addProvidersRequest);
            if (!result.IsValid)
            {
                return result.ConvertToApiResult();
            }
            return result.ConvertToApiResult();
        }
    }
}
