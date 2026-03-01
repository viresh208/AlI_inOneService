using AutoMapper;
using NewApplication.Models.DTO_S.Request;
using NewApplication.Models.DTO_S.Request.Validators.Addresses;
using NewApplication.Models.Entities;
using NewApplication.Repository.Interface;
using NewApplication.Service.Interface;
using StudyConfigurationWizard.Data.DTO.Response;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.IRT.Services;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.IRT.Services.Common;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.IRT.Services.Common.Model;
using StudyConfigurationWizard.Infrastructure.Utilities;

namespace NewApplication.Service
{
    public class AddressesService:IAddressesService,IUService
    {
        private readonly IMapper _mapper;
        private readonly IAddressesRepository _addressesRepository;
        public AddressesService(IMapper mapper, IAddressesRepository addressesRepository) 
        { 
            _mapper = mapper;
            _addressesRepository = addressesRepository;
        }

        public async Task<IApiResult> AddressesSericeAsync(AddressesRequest addressesRequest,CancellationToken cancellationToken)
        {
            IApiResult result;
            result = await ValidateAddressesAsync(addressesRequest,cancellationToken);
            var mappingResult = _mapper.Map<Addresses>(addressesRequest);
            await _addressesRepository.AddressesRepositoryAsync(mappingResult,cancellationToken);
            return result = new AllInOneServicesResponse(mappingResult.Uid);
        }

        private async Task<IApiResult> ValidateAddressesAsync(AddressesRequest addressesRequest, CancellationToken cancellationToken)
        {
            addressesRequest.Title = SiteHelper.RemoveInvalidCharsFromName(addressesRequest.Title).Trim();
            addressesRequest.AddressLine1 = SiteHelper.RemoveInvalidCharsFromName(addressesRequest.AddressLine1).Trim();
            addressesRequest.AddressLine2 = SiteHelper.RemoveInvalidCharsFromName(addressesRequest.AddressLine2).Trim();
            addressesRequest.City = SiteHelper.RemoveInvalidCharsFromName(addressesRequest.City).Trim();
            addressesRequest.State = SiteHelper.RemoveInvalidCharsFromName(addressesRequest.State).Trim();

            var input = new AddAddressRequestValidator();
            var result = input.Validate(addressesRequest);
            if (result.IsValid)
            {
                return result.ConvertToApiResult();
            }
            return result.ConvertToApiResult();
        }
    }
}
