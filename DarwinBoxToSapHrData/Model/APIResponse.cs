using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace DarwinBoxToSapHrData.Model
{
    using Newtonsoft.Json;
    using System.Collections.Generic;

    //public class EmployeeData
    //{

    //    [JsonProperty("employee_id")]
    //    public string EmployeeId { get; set; }


    //    [JsonProperty("full_name")]
    //    public string FullName { get; set; }

    //    //[JsonProperty("first_name")]
    //    //public string FirstName { get; set; }

    //    //[JsonProperty("last_name")]
    //    //public string LastName { get; set; }

    //    [JsonProperty("company_email_id")]
    //    public string CompanyEmailId { get; set; }

    //    [JsonProperty("personal_mobile_no")]
    //    public string PersonalMobileNo { get; set; }

    //    [JsonProperty("office_mobile_no")]
    //    public string OfficeMobileNo { get; set; }

    //    [JsonProperty("grade")]
    //    public string Grade { get; set; }

    //    [JsonProperty("gender")]
    //    public string Gender { get; set; }

    //    [JsonProperty("date_of_birth")]
    //    public string DateOfBirth { get; set; }

    //    [JsonProperty("group_company_code")]
    //    public string GroupCompanyCode { get; set; }

    //    [JsonProperty("cost_center_id")]
    //    public string CostCenterId { get; set; }

    //    [JsonProperty("group_company")]
    //    public string GroupCompany { get; set; }

    //    [JsonProperty("department")]
    //    public string Department { get; set; }

    //    [JsonProperty("designation")]
    //    public string Designation { get; set; }

    //    [JsonProperty("base_office_location")]
    //    public string BaseofficeLocation { get; set; }

    //    [JsonProperty("office_country")]
    //    public string OfficeCountry{ get; set; }

    //    [JsonProperty("employee_added_date")]
    //    public string EmployeeAddedDate { get; set; }

    //    [JsonProperty("pf_contribution")]
    //    public string PFContribution { get; set; }

    //    [JsonProperty("pan_details_(verified)")]
    //    public string PanDetails { get; set; }

    //    [JsonProperty("date_of_joining")]
    //    public string DateOfJoining { get; set; }

    //    [JsonProperty("aadhaar_number")]
    //    public string AadhaarNumber { get; set; }

    //    [JsonProperty("passport_number")]
    //    public string Passport { get; set; }

    //    [JsonProperty("direct_manager_employee_id")]
    //    public string DirectManagerEmployeeId { get; set; }

    //    [JsonProperty("direct_manager_name")]
    //    public string DirectManagerName { get; set; }

    //    [JsonProperty("direct_manager_email")]
    //    public string DirectManagerEmail { get; set; }

    //    [JsonProperty("current_country")]
    //    public string CurrentCountry { get; set; }

    //    [JsonProperty("location_type")]
    //    public string LocationType { get; set; }

    //    [JsonProperty("office_location")]
    //    public string OfficeLocation { get; set; }

    //    [JsonProperty("job_level")]
    //    public string JobLevel { get; set; }

    //    [JsonProperty("business_unit")]
    //    public string BusinessUnit { get; set; }

    //    [JsonProperty("departments_hierarchy_with_codes")]
    //    public string DepartmentsHierarchyWithCodes { get; set; }

    //}

    public class EmployeeData
    {
        [JsonProperty("employee_id")]
        public string EmployeeId { get; set; }

        [JsonProperty("full_name")]
        public string FullName { get; set; }
        
        [JsonProperty("first_name")]
        public string FirstName { get; set; }
        
        [JsonProperty("last_name")]
        public string LastName { get; set; }

        [JsonProperty("company_email_id")]
        public string CompanyEmailId { get; set; }

        [JsonProperty("personal_mobile_no")]
        public string PersonalMobileNo { get; set; }

        [JsonProperty("office_mobile_no")]
        public string OfficeMobileNo { get; set; }

        [JsonProperty("grade")]
        public string Grade { get; set; }

        [JsonProperty("gender")]
        public string Gender { get; set; }

        [JsonProperty("date_of_birth")]
        public string DateOfBirth { get; set; }

        [JsonProperty("group_company_code")]
        public string GroupCompanyCode { get; set; }

        [JsonProperty("cost_center_id")]
        public string CostCenterId { get; set; }

        [JsonProperty("cost_center_name")]
        public string CostCenterName { get; set; }

        [JsonProperty("group_company")]
        public string GroupCompany { get; set; }

        [JsonProperty("department")]
        public string Department { get; set; }

        [JsonProperty("designation")]
        public string Designation { get; set; }

        [JsonProperty("designation_code")]
        public string DesignationCode { get; set; }
        

        [JsonProperty("top_department_code")]
        public string TopDepartmentCode { get; set; }

        [JsonProperty("base_office_location")]
        public string BaseOfficeLocation { get; set; }

        [JsonProperty("office_country")]
        public string OfficeCountry { get; set; }

        [JsonProperty("employee_added_date")]
        public string EmployeeAddedDate { get; set; }

        [JsonProperty("pf_contribution")]
        public string PFContribution { get; set; }

        [JsonProperty("pan_details_(verified)")]
        public string PanDetails { get; set; }

        [JsonProperty("date_of_joining")]
        public string DateOfJoining { get; set; }

        [JsonProperty("aadhaar_number")]
        public string AadhaarNumber { get; set; }

        [JsonProperty("passport_number")]
        public string Passport { get; set; }

        [JsonProperty("direct_manager_employee_id")]
        public string DirectManagerEmployeeId { get; set; }

        [JsonProperty("direct_manager_name")]
        public string DirectManagerName { get; set; }

        [JsonProperty("direct_manager_email")]
        public string DirectManagerEmail { get; set; }

        [JsonProperty("current_country")]
        public string CurrentCountry { get; set; } = "India";

        [JsonProperty("location_type")]
        public string LocationType { get; set; }

        [JsonProperty("office_area")]
        public string OfficeLocation { get; set; }

        [JsonProperty("job_level")]
        public string JobLevel { get; set; }

        [JsonProperty("business_unit")]
        public string BusinessUnit { get; set; }

        [JsonProperty("departments_hierarchy_with_codes")]
        public string DepartmentsHierarchyWithCodes { get; set; }

        // New fields
        [JsonProperty("domain")]
        public string Domain { get; set; }

        [JsonProperty("office_mobile_country_code")]
        public string OfficeMobileCountryCode { get; set; }

        [JsonProperty("direct_manager_position_id")]
        public string DirectManagerPositionId { get; set; }

        [JsonProperty("direct_manager_effective_from")]
        public string DirectManagerEffectiveFrom { get; set; }

        [JsonProperty("bank_pan")]
        public string BankPan { get; set; }
    }
    public class APIResponse
    {
        [JsonProperty("status")]
        public int Status { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("employee_data")]
        public List<EmployeeData> EmployeeData { get; set; }
    }
    public class EmployeeInfo
    {
        public string DomainId { get; set; }
        public string EmpCode { get; set; }
    }
}
