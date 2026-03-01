using StudyConfigurationWizard.Infrastructure.ApiResult;
using System.Net;

namespace StudyConfigurationWizard.Infrastructure.Exceptions
{
    public class AllInOneServicesException : IrtApiDomainException
    {
        public AllInOneServicesException(string message) : base(message) { }

        public AllInOneServicesException(string message, Exception innerException) : base(message, innerException) { }

        public AllInOneServicesException(HttpStatusCode responseStatusCode = HttpStatusCode.InternalServerError, ApiResultCode apiResultCode = ApiResultCode.Error) : base(responseStatusCode, apiResultCode) { }

        public AllInOneServicesException(string message, HttpStatusCode responseStatusCode, ApiResultCode apiResultCode)
            : base(message, responseStatusCode, apiResultCode) { }

        public AllInOneServicesException(string message, Exception innerException, HttpStatusCode responseStatusCode, ApiResultCode apiResultCode)
            : base(message, innerException, responseStatusCode, apiResultCode) { }
    }
}
