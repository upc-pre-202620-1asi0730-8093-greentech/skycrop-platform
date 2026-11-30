using System.ComponentModel.DataAnnotations;
using GreenTech.SkyCrop.Platform.Diagnoses.Resources;

namespace GreenTech.SkyCrop.Platform.Diagnoses.Interfaces.Rest.Resources;

public sealed class UpdateDiagnosisResource
{
    [Required(
        ErrorMessageResourceType = typeof(DiagnosesMessages),
        ErrorMessageResourceName = nameof(DiagnosesMessages.RequiredField))]
    [StringLength(2000,
        ErrorMessageResourceType = typeof(DiagnosesMessages),
        ErrorMessageResourceName = nameof(DiagnosesMessages.MaximumTextLength))]
    public string? Observations { get; init; }
}