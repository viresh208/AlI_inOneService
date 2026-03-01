using StudyConfigurationWizard.Infrastructure.ApiResult;
using System.Net;

namespace StudyConfigurationWizard.Infrastructure.Exceptions
{
    public class IrtApiDomainException : Exception
    {
        public HttpStatusCode ResponseStatusCode { get; protected set; }

        public ApiResultCode ApiResultCode { get; protected set; }

        public IrtApiDomainException(string message) : base(message)
        {

            ResponseStatusCode = HttpStatusCode.InternalServerError;
            ApiResultCode = ApiResultCode.Error;

        }

        public IrtApiDomainException(string message, Exception innerException) :
            base(message, innerException)
        {
            ResponseStatusCode = HttpStatusCode.InternalServerError;
            ApiResultCode = ApiResultCode.Error;

        }

        public IrtApiDomainException(HttpStatusCode responseStatusCode, ApiResultCode apiResultCode)
        {
            ResponseStatusCode = responseStatusCode;
            ApiResultCode = apiResultCode;
        }

        public IrtApiDomainException(string message, HttpStatusCode responseStatusCode, ApiResultCode apiResultCode)
            : base(message)
        {
            ResponseStatusCode = responseStatusCode;
            ApiResultCode = apiResultCode;
        }

        public IrtApiDomainException(string message, HttpStatusCode responseStatusCode)
           : base(message)
        {
            ResponseStatusCode = responseStatusCode;
        }

        public IrtApiDomainException(Exception innerException, HttpStatusCode responseStatusCode, ApiResultCode apiResultCode)
           : base(null, innerException)
        {
            ResponseStatusCode = responseStatusCode;
            ApiResultCode = apiResultCode;
        }

        public IrtApiDomainException(string message, Exception innerException, HttpStatusCode responseStatusCode, ApiResultCode apiResultCode)
           : base(message, innerException)
        {
            ResponseStatusCode = responseStatusCode;
            ApiResultCode = apiResultCode;
        }
    }
}
