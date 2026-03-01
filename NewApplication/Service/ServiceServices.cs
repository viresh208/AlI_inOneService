using AutoMapper;
using FluentValidation;
using NewApplication.Models.DTO_S.Request;
using NewApplication.Models.DTO_S.Request.Validators.Services;
using NewApplication.Models.DTO_S.Response;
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
    public class ServiceServices:IServiceServices,IUService
    {
        private readonly IServiceRepository _serviceRepository;
        private readonly IMapper _mapper;
        public ServiceServices(IServiceRepository serviceRepository, IMapper mapper) 
        {
            _serviceRepository = serviceRepository;
            _mapper = mapper;
        }

        public async Task<IApiResult> AddServicesAsync(AddServiceRequest addServiceRequest,CancellationToken cancellationToken)
        {
            IApiResult result;
            result = await ValidateServicesValidatorAsync(addServiceRequest,cancellationToken);
            var mappedResult = _mapper.Map<Servicee>(addServiceRequest);
             await _serviceRepository.AddServiceRepoAsync(mappedResult,cancellationToken);
            return result = new AllInOneServicesResponse(mappedResult.Uid);
        }

        public async Task<IApiResult> EditServiceAsync(EditServiceRequest editServiceRequest,CancellationToken cancellationToken)
        {
            IApiResult result;
            result = await ValidateEditServicesValidatorAsync(editServiceRequest, cancellationToken);
            return result = await EditServiceRepoAsync(editServiceRequest,cancellationToken);
        }

        private async Task<IApiResult> EditServiceRepoAsync(EditServiceRequest editServiceRequest, CancellationToken cancellationToken)
        {
            var response = await _serviceRepository.GetServiceByUid(editServiceRequest.Uid,cancellationToken);
            if (response != null)
            {
                var mappedResult = _mapper.Map<Servicee>(editServiceRequest);
                mappedResult.Id = response.Id;
                await _serviceRepository.AddServiceRepoAsync(mappedResult,cancellationToken,true);
            }
            var result = new AllInOneServicesResponse(editServiceRequest.Uid);
            return result;
        }


        private async Task<IApiResult> ValidateEditServicesValidatorAsync(EditServiceRequest editServiceRequest, CancellationToken cancellationToken)
        {
            editServiceRequest.Name = SiteHelper.RemoveInvalidCharsFromName(editServiceRequest.Name).Trim();
            editServiceRequest.Description = SiteHelper.RemoveInvalidCharsFromName(editServiceRequest.Description).Trim();

            var input = new EditServiceValidatorAsync();
            var result = input.Validate(editServiceRequest);
            if (result.IsValid)
            {
                return result.ConvertToApiResult();
            }
            return result.ConvertToApiResult();
        }
        private async Task<IApiResult> ValidateServicesValidatorAsync(AddServiceRequest addServiceRequest,CancellationToken cancellationToken)
        {
           
            addServiceRequest.Name = SiteHelper.RemoveInvalidCharsFromName(addServiceRequest.Name).Trim();
            addServiceRequest.Description = SiteHelper.RemoveInvalidCharsFromName(addServiceRequest.Description).Trim();

            var input = new AddServiceValidatorAsync();
            var result = input.Validate(addServiceRequest);
            if (result.IsValid)
            {
                return result.ConvertToApiResult();
            }
            return result.ConvertToApiResult();
        }

        public async Task<IApiResult> GetAllServicesAsync(CancellationToken cancellationToken)
        {
            var response = await _serviceRepository.GetAllRepositoryAsync(cancellationToken);
            var mappedResult = _mapper.Map<List<ServiceDetailsResponse>>(response);
            var result = new AllInOneServicesResponse(mappedResult);
            return result;
        }

        public async Task<IApiResult> GetServicesByUidAsync(Guid requestedUid,CancellationToken cancellationToken)
        {
            var response = await _serviceRepository.GetServicesByUid(requestedUid,cancellationToken);
            var mappedResult = _mapper.Map<ServiceDetailsResponse>(response);
            var result = new AllInOneServicesResponse(mappedResult,mappedResult.Uid);
            return result;
        }

        public async Task<IApiResult> GetCategoriesByCategoryUid(Guid categoryUid,CancellationToken cancellationToken)
        {
            var response = await _serviceRepository.GetCategoriesByUid(categoryUid,cancellationToken);
            var mappedResult = _mapper.Map<List<ServiceDetailsResponse>>(response);
            var result = new AllInOneServicesResponse(mappedResult);
            return result;
        }

        public async Task<IApiResult> DeleteServicesByUidAsync(Guid deleteUid,CancellationToken cancellationToken)
        {
            var response = await _serviceRepository.DeleteServiceByUid(deleteUid, cancellationToken);
            return new AllInOneServicesResponse(response.Uid);
        }
    }
}
