using StudyConfigurationWizard.Infrastructure.MicroPlatform.IRT.Services.Common.Model;

namespace StudyConfigurationWizard.Data.DTO.Response
{
    public class AllInOneServicesResponse : ApiResult
    {
        public AllInOneServicesResponse() { }

        public AllInOneServicesResponse(ApiResultCode resultCode)
                : base(resultCode) { }

        public AllInOneServicesResponse(Guid _uid) : base(ApiResultCode.Success)
        {
            Uid = _uid;
        }
        public AllInOneServicesResponse(dynamic _data, Guid? _uid = null) : base(ApiResultCode.Success)
        {
            Data = _data;
            Uid = _uid;
        }


        public Guid? Uid { get; set; }

        public dynamic Data { get; set; }

        // Pagination properties
        public int? TotalCount { get; set; } // Total number of records
        public int? PageNumber { get; set; } // Current page number
        public int? PageSize { get; set; } // Number of records per page
    }
}
