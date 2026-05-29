using System.Text.Json.Serialization;

namespace DotNET_service.Models;

public sealed class StudentDetail
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool SystemAccess { get; set; }
    public string? Phone { get; set; }
    public string? Gender { get; set; }
    public DateTime? Dob { get; set; }

    [JsonPropertyName("class")]
    public string? ClassName { get; set; }

    public string? Section { get; set; }
    public int? Roll { get; set; }
    public string? FatherName { get; set; }
    public string? FatherPhone { get; set; }
    public string? MotherName { get; set; }
    public string? MotherPhone { get; set; }
    public string? GuardianName { get; set; }
    public string? GuardianPhone { get; set; }
    public string? RelationOfGuardian { get; set; }
    public string? CurrentAddress { get; set; }
    public string? PermanentAddress { get; set; }
    public DateTime? AdmissionDate { get; set; }
    public string? ReporterName { get; set; }
}
