using DarwinBoxToSapHrData.Model;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.DirectoryServices;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DarwinBoxToSapHrData
{
    public class DB
    {
        private SqlConnection conn = null;
        private string connStr;
        string LDAPPath = ConfigurationManager.AppSettings["LDAPPath"];
        public static string LDAPUser = ConfigurationManager.AppSettings["LDAPUser"].ToString();
        public static string LDAPPassword = ConfigurationManager.AppSettings["LDAPPassword"].ToString();

        public DB()
        {
            // var selectedDb = ConfigurationManager.ConnectionStrings["DBUAT"].ToString();
            connStr = ConfigurationManager.ConnectionStrings["DBConSAPHr"].ToString();
        }

        public void SaveEmployeeCodeList(EmployeeData employee)
        {
            int savedCount = 0;

            using (conn = new SqlConnection(connStr))
            {
                conn.Open();
                var proc = "[dbo].[USP_InsUpd_Darwin_EmployeeBasicDetails]";
                using (var cmd = new SqlCommand(proc, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@EmpCode", employee.EmployeeId));
                    cmd.Parameters.Add(new SqlParameter("@EmpName", employee.FullName));
                    cmd.Parameters.Add(new SqlParameter("@DomainId", employee.EmployeeId));
                    cmd.Parameters.Add(new SqlParameter("@EmailId", employee.CompanyEmailId));
                    cmd.Parameters.Add(new SqlParameter("@MobileNo", employee.PersonalMobileNo));
                    cmd.Parameters.Add(new SqlParameter("@EmpGrade", employee.Grade));
                    cmd.Parameters.Add(new SqlParameter("@Gender", employee.Gender));
                    cmd.Parameters.Add(new SqlParameter("@DateOfBirth",
                     DateTime.ParseExact(employee.DateOfBirth, "dd-MM-yyyy", CultureInfo.InvariantCulture).ToString("yyyy-MM-dd")));
                    // cmd.Parameters.Add(new SqlParameter("@CompanyCode", employee.GroupCompany));
                    // cmd.Parameters.Add(new SqlParameter("@CostCenterCode", employee.GroupCompany));
                    cmd.Parameters.Add(new SqlParameter("@CompanyName", employee.GroupCompany));
                    cmd.Parameters.Add(new SqlParameter("@DeptName", employee.Department));
                    cmd.Parameters.Add(new SqlParameter("@Designation", employee.Designation));
                    cmd.Parameters.Add(new SqlParameter("@EmpLocation", employee.OfficeLocation));
                    cmd.Parameters.Add(new SqlParameter("@CountryName", employee.CurrentCountry));
                    cmd.Parameters.Add(new SqlParameter("@JoinDate",
                     DateTime.ParseExact(employee.DateOfJoining, "dd-MM-yyyy", CultureInfo.InvariantCulture).ToString("yyyy-MM-dd")));
                    try
                    {
                        savedCount = cmd.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Employee ID: {employee.EmployeeId}, Full Name: {employee.FullName}, Email: {employee.CompanyEmailId}");
                        //throw;
                    }
                }
            }

        }

        public void SaveEmployeeBasicByJson(string employeeData)
        {
            long savedCount = 0;

            using (conn = new SqlConnection(connStr))
            {
                conn.Open();
                var proc = "[dbo].[USP_InsUpd_Darwin_EmployeeBasicDetailsViaJSON]";
                using (var cmd = new SqlCommand(proc, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@json", employeeData));
                    cmd.CommandTimeout = 300; // Increase timeout as needed in second
                    try
                    {
                        object result = cmd.ExecuteScalar();
                        long result1 = Convert.ToInt64(result);
                        if (result1 != null && result1 is long)
                        {
                            savedCount = result1;
                        }
                        else
                        {
                            // Handle the case where the result is null or not a long
                            savedCount = 0; // or throw an exception or log a message
                        }
                    }
                    catch (Exception ex)
                    {
                        // Console.WriteLine($"Employee ID: {employee.EmployeeId}, Full Name: {employee.FullName}, Email: {employee.CompanyEmailId}");
                        //throw;
                        Console.WriteLine(ex.Message);
                    }
                }
            }
        }

        public List<long> GetEmployeesWithNullDomainId()
        {

            List<long> list = new List<long>();

            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                var proc = "[USP_Get_Darwin_EmployeesWithNullDomainId]";
                using (var cmd = new SqlCommand(proc, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandTimeout = 300; // Increase timeout as needed in seconds

                    try
                    {
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                long empId;
                                if (long.TryParse(reader["EmpCode"].ToString(), out empId))
                                {
                                    list.Add(empId);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Function Name: GetEmployeesWithNullDomainId, Exception: {ex.Message}");
                        Console.WriteLine(ex.StackTrace);
                    }
                }
            }

            return list;
        }

        public EmployeeInfo GetAdSearchList(long empCode)
        {
            //string _path = LDAPPath;
            //EmployeeInfo employeeInfo = new EmployeeInfo();

            //DirectoryEntry entry = new DirectoryEntry(_path, LDAPUser, LDAPPassword);
            //try
            //{
            //    Object obj = entry.NativeObject;
            //    DirectorySearcher search = new DirectorySearcher(entry);

            //    // Construct the filter
            //    string likeSearchText = "*" + empCode + "*";
            //    search.Filter = $"(|(employeeID={likeSearchText}))";

            //    // Load additional properties
            //    search.PropertiesToLoad.Add("employeeID");
            //    search.PropertiesToLoad.Add("SAMAccountName");

            //    SearchResult result = search.FindOne();

            //    if (result != null)
            //    {
            //        employeeInfo.DomainId = result.Properties["SAMAccountName"].Count > 0 ? result.Properties["SAMAccountName"][0].ToString() : null;
            //        employeeInfo.EmpCode = result.Properties["employeeID"].Count > 0 ? result.Properties["employeeID"][0].ToString() : null;
            //    }

            //    return employeeInfo;
            //}
            //catch (Exception ex)
            //{
            //    throw new Exception("Error accessing LDAP: " + ex.Message, ex);
            //}

           
                string _path = LDAPPath;
                EmployeeInfo employeeInfo = new EmployeeInfo();

                using (DirectoryEntry entry = new DirectoryEntry(_path, LDAPUser, LDAPPassword))
                {
                    try
                    {
                        Object obj = entry.NativeObject;
                        using (DirectorySearcher search = new DirectorySearcher(entry))
                        {
                            // Construct the filter
                            string likeSearchText = empCode.ToString();
                            search.Filter = $"(employeeID={likeSearchText})";

                            // Load only the necessary properties
                            search.PropertiesToLoad.Add("employeeID");
                            search.PropertiesToLoad.Add("SAMAccountName");

                            // Set the search scope to Subtree
                            search.SearchScope = SearchScope.Subtree;

                            // Execute the search
                            SearchResult result = search.FindOne();

                            if (result != null)
                            {
                                employeeInfo.DomainId = result.Properties["SAMAccountName"].Count > 0 ? result.Properties["SAMAccountName"][0].ToString() : null;
                                employeeInfo.EmpCode = result.Properties["employeeID"].Count > 0 ? result.Properties["employeeID"][0].ToString() : null;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new Exception("Error accessing LDAP: " + ex.Message, ex);
                    }
                }

                return employeeInfo;
           
        }

        public void UpdateEmployeeDomainIdByJson(string jsonDomainData)
        {
            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                var proc = "[USP_Darwin_UpdateDomainIdFromJson]";
                using (var cmd = new SqlCommand(proc, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@json", jsonDomainData));
                    cmd.CommandTimeout = 300; // Increase timeout as needed in seconds

                    try
                    {
                        int affectedRows = cmd.ExecuteNonQuery();
                        if (affectedRows > 0)
                        {
                            Console.WriteLine($"Successfully updated {affectedRows} records.");
                        }
                        else
                        {
                            Console.WriteLine("No records were updated.");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error updating employee data: {ex.Message}");
                        Console.WriteLine(ex.StackTrace);
                    }
                }
            }
        }

        public void CopyDataDarwin_EmployeeBasicStageToDarwin_EmployeeBasic()
        {
            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                var proc = "[Darwin_TransferEmployeeData]";
                using (var cmd = new SqlCommand(proc, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;                  
                    cmd.CommandTimeout = 300; // Increase timeout as needed in seconds

                    try
                    {
                        int affectedRows = cmd.ExecuteNonQuery();
                        if (affectedRows > 0)
                        {
                            Console.WriteLine($"Successfully updated {affectedRows} records.");
                        }
                        else
                        {
                            Console.WriteLine("No records were updated.");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error updating employee data: {ex.Message}");
                        Console.WriteLine(ex.StackTrace);
                    }
                }
            }
        }
        public void CopyDataDarwin_InternationalEmployeeBasicToDarwin_InternationalEmployeeBasic()
        {
            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                var proc = "[Darwin_TransferInternationalEmployeeData]";
                using (var cmd = new SqlCommand(proc, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;                  
                    cmd.CommandTimeout = 300; // Increase timeout as needed in seconds

                    try
                    {
                        int affectedRows = cmd.ExecuteNonQuery();
                        if (affectedRows > 0)
                        {
                            Console.WriteLine($"Successfully updated {affectedRows} records.");
                        }
                        else
                        {
                            Console.WriteLine("No records were updated.");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error updating employee data: {ex.Message}");
                        Console.WriteLine(ex.StackTrace);
                    }
                }
            }
        }  
        
        public void TransferEmployeeCode()
        {
            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                var proc = "[Darwin_TransferEmployeeCode]";
                using (var cmd = new SqlCommand(proc, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;                  
                    cmd.CommandTimeout = 300; // Increase timeout as needed in seconds

                    try
                    {
                        int affectedRows = cmd.ExecuteNonQuery();
                        if (affectedRows > 0)
                        {
                            Console.WriteLine($"Successfully updated {affectedRows} records.");
                        }
                        else
                        {
                            Console.WriteLine("No records were updated.");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error updating employee data: {ex.Message}");
                        Console.WriteLine(ex.StackTrace);
                    }
                }
            }
        }
        public void TransferEmployeeReportingLine()
        {
            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                var proc = "[Darwin_TransferReportingLine]";
                using (var cmd = new SqlCommand(proc, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;                  
                    cmd.CommandTimeout = 300; // Increase timeout as needed in seconds

                    try
                    {
                        int affectedRows = cmd.ExecuteNonQuery();
                        if (affectedRows > 0)
                        {
                            Console.WriteLine($"Successfully updated {affectedRows} records.");
                        }
                        else
                        {
                            Console.WriteLine("No records were updated.");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error updating employee data: {ex.Message}");
                        Console.WriteLine(ex.StackTrace);
                    }
                }
            }
        }
        public void GenerateReportingLine()
        {
            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                var proc = "[USP_Darwin_GetReportingLine]";
                using (var cmd = new SqlCommand(proc, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandTimeout = 300; // Increase timeout as needed in seconds

                    try
                    {
                        int affectedRows = cmd.ExecuteNonQuery();
                        if (affectedRows > 0)
                        {
                            Console.WriteLine($"Successfully updated {affectedRows} records.");
                        }
                        else
                        {
                            Console.WriteLine("No records were updated.");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error updating employee data: {ex.Message}");
                        Console.WriteLine(ex.StackTrace);
                    }
                }
            }
        }

    }
}
