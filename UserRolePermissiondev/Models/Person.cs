using Microsoft.EntityFrameworkCore;
using PolicyAPI.Models.PermissionModels;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace PolicyAPI.Models.MasterModels;

[Table("PERSONS", Schema = "MASTER_DATA_TEST")]
public partial class Person
{
    [Key]
    [Column("PERSON_ID")]
    [Precision(16)]
    public long PersonId { get; set; }

    [Column("FIRST_NAME")]
    [StringLength(200)]
    [Unicode(false)]
    public string FirstName { get; set; } = null!;

    [Column("LAST_NAME")]
    [StringLength(200)]
    [Unicode(false)]
    public string LastName { get; set; } = null!;

    [Column("MIDDLE_NAME")]
    [StringLength(200)]
    [Unicode(false)]
    public string? MiddleName { get; set; }

    [Column("STATUS")]
    [StringLength(50)]
    [Unicode(false)]
    public string Status { get; set; } = null!;

    [Column("STATUS_CHANGE_TIMESTAMP")]
    [Precision(6)]
    public DateTime StatusChangeTimestamp { get; set; }

    [Column("LEGACY_INFO")]
    [Unicode(false)]
    public string? LegacyInfo { get; set; }

    [Column("DOMAIN_ID")]
    [StringLength(40)]
    [Unicode(false)]
    public string? DomainId { get; set; }


    [InverseProperty("Person")]
    public virtual ICollection<UserRole> UserRoles { get; set; } = [];

    [NotMapped]
    public PersonLegacyInfo? PLegacyInfo
    {
        get => string.IsNullOrWhiteSpace(LegacyInfo) ? null : System.Text.Json.JsonSerializer.Deserialize<PersonLegacyInfo>(LegacyInfo);
        set => LegacyInfo = value == null ? null : System.Text.Json.JsonSerializer.Serialize(value);
    }

    public class PersonLegacyInfo
    {
        //[JsonPropertyName("erid")]
        //public string? Erid { get; set; }

        [JsonPropertyName("employeeId")]
        public string? EmployeeId { get; set; }

        //[JsonPropertyName("title")]
        //public string? Title { get; set; }

        //[JsonPropertyName("companyId")]
        //public string? CompanyId { get; set; }

        //[JsonPropertyName("locationId")]
        //public string? LocationId { get; set; }

        //[JsonPropertyName("empNo")]
        //public string? EmpNo { get; set; }

        //[JsonPropertyName("joiningDate")]
        //public string? JoiningDate { get; set; }

        //[JsonPropertyName("retirementDate")]
        //public string? RetirementDate { get; set; }

        //[JsonPropertyName("subDepartmentId")]
        //public string? SubDepartmentId { get; set; }

        [JsonPropertyName("subdivisionCode")]
        public string? SubdivisionCode { get; set; }

        //[JsonPropertyName("reportingZone")]
        //public string? ReportingZone { get; set; }

        //[JsonPropertyName("reportingArea")]
        //public string? ReportingArea { get; set; }

        //[JsonPropertyName("reportingTerritory")]
        //public string? ReportingTerritory { get; set; }

        //[JsonPropertyName("reportingRegion")]
        //public string? ReportingRegion { get; set; }

        [JsonPropertyName("domainId")]
        public string? DomainId { get; set; }

        //[JsonPropertyName("officialMobile")]
        //public string? OfficialMobile { get; set; }

        [JsonPropertyName("officialMailId")]
        public string? OfficialMailId { get; set; }

        //[JsonPropertyName("localAddressLine1")]
        //public string? LocalAddressLine1 { get; set; }

        //[JsonPropertyName("localAddressLine2")]
        //public string? LocalAddressLine2 { get; set; }

        //[JsonPropertyName("localArea")]
        //public string? LocalArea { get; set; }

        //[JsonPropertyName("localDistrict")]
        //public string? LocalDistrict { get; set; }

        //[JsonPropertyName("localPinCode")]
        //public string? LocalPinCode { get; set; }

        //[JsonPropertyName("departmentId")]
        //public string? DepartmentId { get; set; }

        [JsonPropertyName("departmentName")]
        public string? DepartmentName { get; set; }

        //[JsonPropertyName("codeIdentifier")]
        //public string? CodeIdentifier { get; set; }

        //[JsonPropertyName("isPsr")]
        //public string? IsPsr { get; set; }

        //[JsonPropertyName("isSbm")]
        //public string? IsSbm { get; set; }

        //[JsonPropertyName("isRbm")]
        //public string? IsRbm { get; set; }

        //[JsonPropertyName("isZbm")]
        //public string? IsZbm { get; set; }

        //[JsonPropertyName("isAbm")]
        //public string? IsAbm { get; set; }
    }

}
