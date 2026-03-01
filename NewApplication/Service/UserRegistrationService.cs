using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using NewApplication.Models.DTO_S.Request;
using NewApplication.Models.DTO_S.Request.Validators.Users;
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
    public class UserRegistrationService: IUserRegistrationService,IUService
    {
        private readonly IMapper _mapper;
        private readonly IUserRegistrationRepository _userRegistrationRepository;
        public UserRegistrationService(IMapper mapper, IUserRegistrationRepository userRegistrationRepository)
        {
            _mapper = mapper;
            _userRegistrationRepository = userRegistrationRepository;
        }

        public async Task<IApiResult> AddUsers(UserRegistrationRequest userRegistrationRequest,CancellationToken cancellationToken)
        {
            IApiResult result;

            result = await ValidateUserRequestFeildsAsync(userRegistrationRequest,cancellationToken);

            if (!result.Success)
            {
                return result;
            }

            return result = await CreateUsersAsync(userRegistrationRequest,cancellationToken);
        }

        private async Task<IApiResult> CreateUsersAsync(UserRegistrationRequest userRegistrationRequest, CancellationToken cancellationToken)
        {
            IApiResult result = null;
            var user =  _mapper.Map<User>(userRegistrationRequest);
            //call here repository
            await _userRegistrationRepository.AddUserRegistrationAsync(user,cancellationToken);
            result = new AllInOneServicesResponse(user.Uid);
            return result;
        }

        private async Task<IApiResult> ValidateUserRequestFeildsAsync(UserRegistrationRequest userRegistrationRequest, CancellationToken cancellationToken)
        {
            userRegistrationRequest.Name = SiteHelper.RemoveInvalidCharsFromName(userRegistrationRequest.Name).Trim();
            userRegistrationRequest.Email = SiteHelper.RemoveInvalidCharsFromName(userRegistrationRequest.Email).Trim();
            userRegistrationRequest.Phone = SiteHelper.RemoveInvalidCharsFromName(userRegistrationRequest.Phone).Trim();
            userRegistrationRequest.PasswordHash = SiteHelper.RemoveInvalidCharsFromName(userRegistrationRequest.PasswordHash).Trim();
            //userRegistrationRequest.Role = SiteHelper.RemoveInvalidCharsFromName(userRegistrationRequest.Role).Trim();

            var inputValidator = new AddUserRequestValidator();
            var result = inputValidator.Validate(userRegistrationRequest);
            if (!result.IsValid)
            {
                return result.ConvertToApiResult();
            }
            return result.ConvertToApiResult();
        }

        public async Task<IApiResult> GetAllUsers(CancellationToken cancellationToken)
        {
            var result = await _userRegistrationRepository.GetAllUsersAsync(cancellationToken);
            var mappedResult = _mapper.Map<List<UserResponse>>(result);
            return new AllInOneServicesResponse(mappedResult);
        }

        public async Task<IApiResult> GetUserById(Guid Uid,CancellationToken cancellationToken)
        {
            var result = await _userRegistrationRepository.GetUserDetailsByRequestedUid(Uid,cancellationToken);
            var mappedRequest = _mapper.Map<UserResponse>(result);
            return new AllInOneServicesResponse(mappedRequest,mappedRequest.Uid);
        }

        public async Task<IApiResult> EditUserRequestedData(EditUserRegistrationRequest editUserRegistrationRequest,CancellationToken cancellationToken)
        {
            IApiResult result;
            result = await ValidateEditUserRequestFeildsAsync(editUserRegistrationRequest,cancellationToken);
            if (!result.Success)
            {
                return result;
            }
            return result = await EditUserRequestedDataRequest(editUserRegistrationRequest,cancellationToken);
        }

        private async Task<IApiResult> EditUserRequestedDataRequest(EditUserRegistrationRequest editUserRegistrationRequest,CancellationToken cancellationToken)
        {
            var result = await _userRegistrationRepository.EditUsersByUid(editUserRegistrationRequest.Uid,cancellationToken);
            if (result != null)
            {
                var mappedResult = _mapper.Map<User>(editUserRegistrationRequest);
                mappedResult.Id = result.Id;
                await _userRegistrationRepository.AddUserRegistrationAsync(mappedResult,cancellationToken,true);
            }
            return new AllInOneServicesResponse(editUserRegistrationRequest.Uid);
        }

        private async Task<IApiResult> ValidateEditUserRequestFeildsAsync(EditUserRegistrationRequest editUserRegistrationRequest, CancellationToken cancellationToken)
        {
            editUserRegistrationRequest.Name = SiteHelper.RemoveInvalidCharsFromName(editUserRegistrationRequest.Name).Trim();
            editUserRegistrationRequest.Email = SiteHelper.RemoveInvalidCharsFromName(editUserRegistrationRequest.Email).Trim();
            editUserRegistrationRequest.Phone = SiteHelper.RemoveInvalidCharsFromName(editUserRegistrationRequest.Phone).Trim();
            editUserRegistrationRequest.PasswordHash = SiteHelper.RemoveInvalidCharsFromName(editUserRegistrationRequest.PasswordHash).Trim();
            //editUserRegistrationRequest.Role = SiteHelper.RemoveInvalidCharsFromName(editUserRegistrationRequest.Role).Trim();

            var inputValidator = new EditUserRequestValidator();
            var result = inputValidator.Validate(editUserRegistrationRequest);
            if (!result.IsValid)
            {
                return result.ConvertToApiResult();
            }
            return result.ConvertToApiResult();
        }
    }   
}
