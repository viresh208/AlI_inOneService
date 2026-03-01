using StudyConfigurationWizard.Infrastructure.MicroPlatform.Extensions;
using System.ComponentModel;

namespace StudyConfigurationWizard.Infrastructure.MicroPlatform.IRT.Services.Common.Model
{
    public enum ApiResultCode
    {
        [Description("Operation successful.")]
        Success,
        [Description("Invalid request.")]
        InvalidRequest,
        [Description("This already associated with another entity.")]
        ForeignKeyViolationError,
        [Description("An error occurred while processing the request please contact Admin")]
        Error,
        [Prefix("Invalid input parameter value(s) in the request")]
        InvalidInputParameterValues = 401,
        [Description("A valid 'FirstName' is required and cannot be null or empty.")]
        InvalidFirstName = 104,
        [Description("'Active' (True/False) is required to indicate the User status.")]
        UserStatusIsMissing = 133,
        [Description("A valid 'Identifier' is required and cannot be null or empty. ")]
        InvalidIdentifier =116,
        [Description("'Active' (True/False) is required to indicate the IMR status.")]
        IMRStatusIsMissing = 138,
        [Description("'Active' (True/False) is required to indicate the PRM status.")]
        PRMStatusIsMissing = 139,
        [Description("'Active' (True/False) is required to indicate the PDrugSafetyMessageEnabled status.")]
        DrugSafetyMessageEnabledStatusIsMissing = 140,
        [Description("'Active' (True/False) is required to indicate the AssignToArm status.")]
        AssignToArmStatusIsMissing = 141,
        [Description("'Active' (True/False) is required to indicate the AssignToCohort status.")]
        AssignToCohortStatusIsMissing = 142,
        [Description("'Active' (True/False) is required to indicate the AssignToPhase status.")]
        AssignToPhaseStatusIsMissing = 143,
        [Description("'Active' (True/False) is required to indicate the Is2PartStudy status.")]
        Is2PartStudyStatusIsMissing = 144,		
		[Description("'Active' (True/False) is required to indicate the ConfigCountry status.")]
		HasSitesStatusIsMissing = 402,
        [Description("'Active' (True/False) is required to indicate the ConfigStudyInfoRandomization status.")]
        RandomizationStastusIsMissing = 150,
        [Description("'Active' (True/False) is required to indicate the ConfigStudyInfoEnrollment status.")]
        EnrollmentStastusIsMissing = 151,
        [Description("'Active' (True/False) is required to indicate the ConfigStudyInfoDispensation status.")]
        DispensationStastusIsMissing = 152,
        [Description("'Active' (True/False) is required to indicate the ConfigPredictiveResupply status.")]
        PredictiveSupplyEnabledIsMissing = 411,
        [Description("'Active' (True/False) is required to indicate the Managed status.")]
        ManagedStatusIsMissing = 153,
        [Description("A valid 'CACountryUid' is required and cannot be null or empty.")]
		CACountryUidStatusIsMissing=403,
		[Description("A valid 'RegionUid' is required and cannot be null or empty.")]
		RegionUidStatusIsMissing=406,
        [Description("A valid 'ConfigStudyInfo' is required and cannot be null or empty.")]
        ConfigStudyInfoStastusIsMissing = 410,
		[Description("A valid 'ScheduleUid' is required and cannot be null or empty.")]
		ScheduleUidStatusIsMissing,
		[Description("A valid 'CohortUid' is required and cannot be null or empty.")]
		CohortUidStatusIsMissing,
		[Description("A valid 'DosageUid' is required and cannot be null or empty.")]
		DosageUidStatusIsMissing,
		[Description("A valid 'KitTypeUid' is required and cannot be null or empty.")]
		KitTypeUidStatusIsMissing,
		[Description("A valid 'VisitUid' is required and cannot be null or empty.")]
		VisitUidStatusIsMissing,
		[Description("A valid 'TreatmentUid' is required and cannot be null or empty.")]
		TreatmentUidStatusIsMissing,
		[Description("A valid 'ConfigKitType' is required and cannot be null or empty.")]
		ConfigKitTypeIsMissing,
		[Description("A valid 'PrimaryDepot' is required and cannot be null or empty.")]
		PrimaryDepotStatusIsMissing,
		[Description("A valid 'DepotUid' is required and cannot be null or empty.")]
		BackUpDepotUidStatusIsMissing,
		[Description("A valid 'DepotSupplyTypeUid' is required and cannot be null or empty.")]
		DestructionDepotUidStatusIsMissing,
		[Description("A valid 'CountryUid' is required and cannot be null or empty.")]
		CountryUidStatusIsMissing,
        [Description("'Active' (True/False) is required to indicate the IsSendShipmentRequestMessage status.")]
        IsSendShipmentRequestMessage=501,
        [Description("'Active' (True/False) is required to indicate the MultipleLotSelectionEnabled status.")]
        MultipleLotSelectionEnabled = 502,
        [Description("'Active' (True/False) is required to indicate the DepotToDepotShipmentsEnabled status.")]
        DepotToDepotShipmentsEnabled=503,
        [Description("'Active' (True/False) is required to indicate the DepotToDepotShipmentsEnabled status.")]
        LotSelectionEnabled =504,
        [Description("'Active' (True/False) is required to indicate the ShipmentDispatchEnabled status.")]
        ShipmentDispatchEnabled =505,
        [Description("'Active' (True/False) is required to indicate the IsDispensation status.")]
        PartialEnabledStatusIsMissing = 517,
        [Description("'Active' (True/False) is required to indicate the Bundled status.")]
        BundledStatusIsMissing = 518,
        [Description("A valid 'BranchLegendVisitTypeUid' is required and cannot be null or empty.")]
		BranchLegendVisitTypeUidStatusIsMissing=508,
		[Description("A valid 'LimitUid' is required and cannot be null or empty.")]
		LimitUidStatusIsMissing=509,
        [Description("A valid 'ShipmentUid' is required and cannot be null or empty.")]
        ShipmentUidStatusMissing,
        [Description("A valid 'ShipmentStatusUid' is required and cannot be null or empty.")]
        ShipmentStatusUidStatusMissing,
        None,
        InvaildEmailWithCustomMessage,
    }
}
