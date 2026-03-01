using AutoMapper;
using Microsoft.AspNetCore.Identity.Data;
using NewApplication.Models.DTO_S.Request;
using NewApplication.Models.Entities;
using NewApplication.Repository.Interface;
using NewApplication.Service.Interface;
using StudyConfigurationWizard.Data.DTO.Response;
using StudyConfigurationWizard.Infrastructure.DbContexts;
using StudyConfigurationWizard.Infrastructure.MicroPlatform.IRT.Services.Common.Model;
using StudyConfigurationWizard.Infrastructure.Utilities;

namespace NewApplication.Service
{
    public class LoginService:ILoginService,IUService
    {
        private readonly ILoginRepository _loginRepository;
        private readonly IMapper _mapper;
        public LoginService(ILoginRepository loginRepository, IMapper mapper) 
        { 
          _loginRepository = loginRepository;
            _mapper = mapper;
        }

        public async Task<IApiResult> Authentication(LoginRequests loginRequests,CancellationToken cancellationToken )
        {
            IApiResult result;
            var loginResponse = await _loginRepository.AuthenticationRequest(loginRequests,cancellationToken);
            var mappedResult = _mapper.Map<User>(loginResponse);
            mappedResult.Id = loginResponse.Id;
            return new AllInOneServicesResponse(mappedResult,mappedResult.Uid);
        }
    }
}
