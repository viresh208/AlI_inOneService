using AutoMapper;
using FluentValidation;
using NewApplication.Models.DTO_S.Request;
using NewApplication.Models.DTO_S.Request.Validators.Categories;
using NewApplication.Models.DTO_S.Request.Validators.Providers;
using NewApplication.Models.DTO_S.Response;
using NewApplication.Models.Entities;
using NewApplication.Repository.Interface;
using NewApplication.Service.Interface;
using StudyConfigurationWizard.Data.DTO.Response;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.IRT.Services;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.IRT.Services.Common;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.IRT.Services.Common.Model;
using StudyConfigurationWizard.Infrastructure.Utilities;
using System.ComponentModel.DataAnnotations.Schema;

namespace NewApplication.Service
{
    public class CategoriesService : ICategoriesService,IUService
    {
        private readonly ICategoriesRepository _categoriesRepository;
        private readonly IMapper _mapper;
        public CategoriesService(ICategoriesRepository categoriesRepository, IMapper mapper)
        {
            _categoriesRepository = categoriesRepository;
            _mapper = mapper;
        }

        public async Task<IApiResult> AddCategoriesAsync(AddCategoriesRequest addCategoriesRequest,CancellationToken cancellationToken)
        {
            IApiResult result;
            result = await ValidateProvidersRequestAsync(addCategoriesRequest, cancellationToken);
            var mappedResult = _mapper.Map<Categories>(addCategoriesRequest);
            await _categoriesRepository.AddCategoriesAsync(mappedResult, cancellationToken);
            return result = new AllInOneServicesResponse(mappedResult.Uid);
        }

        private async Task<IApiResult> ValidateProvidersRequestAsync(AddCategoriesRequest addCategoriesRequest, CancellationToken cancellationToken)
        {
            addCategoriesRequest.Name = SiteHelper.RemoveInvalidCharsFromName(addCategoriesRequest.Name).Trim();
            addCategoriesRequest.IconUrl = SiteHelper.RemoveInvalidCharsFromName(addCategoriesRequest.IconUrl).Trim();

            var input = new AddCategoriesRequestValidator();
            var result = input.Validate(addCategoriesRequest);
            if (!result.IsValid)
            {
                return result.ConvertToApiResult();//It converts validation errors into API response format

            }
            return result.ConvertToApiResult();
        }

        public async Task<IApiResult> GetAllCategoriesAsync(CancellationToken cancellationToken)
        {
            var response = await _categoriesRepository.GetAllRepositoriesAsync(cancellationToken);
            var mappingResponse = _mapper.Map<List<CategoriesResponse>>(response);
            var result = new AllInOneServicesResponse(mappingResponse);
            return result;
        }

        public async Task<IApiResult> GetCategoriesByUidAsync(Guid requestedUid,CancellationToken cancellationToken)
        {
            var requestedResponse = await _categoriesRepository.GetCategoriesByUidRepositoryAsync(requestedUid,cancellationToken);
            var mappedResponse = _mapper.Map<CategoriesResponse>(requestedResponse);
            var result = new AllInOneServicesResponse(mappedResponse,mappedResponse.Uid);
            return result;
        }

        public async Task<IApiResult> DeleteCategoriesByUidAsync(Guid requestedUid,CancellationToken cancellationToken)
        {
            var response = await _categoriesRepository.DeleteCategoriesRepositoryAsync(requestedUid,cancellationToken);
            var mappedResponse = _mapper.Map<CategoriesResponse>(response);
            var result = new AllInOneServicesResponse(mappedResponse.Uid);
            return result;
        }

        public async Task<IApiResult> EditCategoriesByUidAsync(EditCategoriesRequest editCategoriesRequest,CancellationToken cancellationToken)
        {
            IApiResult result;
            result = await ValidateCategoriesRequestAsync(editCategoriesRequest,cancellationToken);
            return result = await EditCategoriesByRequestedUid(editCategoriesRequest,cancellationToken);

        }

        private async Task<IApiResult> EditCategoriesByRequestedUid(EditCategoriesRequest editCategoriesRequest,CancellationToken cancellationToken)
        {
            var response = await _categoriesRepository.GetCategoriesByUidAsync(editCategoriesRequest.Uid,cancellationToken);
            if (response != null)
            {
                var mappedResult = _mapper.Map<Categories>(editCategoriesRequest);
                mappedResult.Id = response.Id;
                await _categoriesRepository.AddCategoriesAsync(mappedResult, cancellationToken,true);
                
            }
            var result = new AllInOneServicesResponse(editCategoriesRequest.Uid);
            return result;
        }

        private async Task<IApiResult> ValidateCategoriesRequestAsync(EditCategoriesRequest editCategoriesRequest, CancellationToken cancellationToken)
        {
            editCategoriesRequest.Name = SiteHelper.RemoveInvalidCharsFromName(editCategoriesRequest.Name).Trim();
            editCategoriesRequest.IconUrl = SiteHelper.RemoveInvalidCharsFromName(editCategoriesRequest.IconUrl).Trim();

            var input = new EditCategoriesRequestValidator();
            var result = input.Validate(editCategoriesRequest);
            if (!result.IsValid)
            {
                return result.ConvertToApiResult();//It converts validation errors into API response format

            }
            return result.ConvertToApiResult();
        }
    }
}
