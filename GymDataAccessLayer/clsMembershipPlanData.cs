using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymDataAccessLayer
{
    public class clsMembershipPlanData
    {
        public static bool GetMembershipPlanInfoByMembershipPlanID(int MembershipPlanID, ref string Name,
           ref int DurationInMonths, ref decimal Price, ref string Description, ref bool IsActive,
           ref bool RequiresTrainer)
        {
            bool isFound = false;

            string query = "SELECT * FROM MembershipPlans WHERE MembershipPlanID = @MembershipPlanID";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@MembershipPlanID", MembershipPlanID);

                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isFound = true;
                            Name = (string)reader["Name"];
                            DurationInMonths = (int)reader["DurationInMonths"];
                            Price = (decimal)reader["Price"];
                            Description = (string)reader["Description"];
                            IsActive = (bool)reader["IsActive"];
                            RequiresTrainer = (bool)reader["RequiresTrainer"];
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                clsEventLog.LogException(ex);
                isFound = false;
            }

            return isFound;
        }

        public static bool GetMembershipPlanInfoByPlanName(ref int MembershipPlanID, string Name,
           ref int DurationInMonths, ref decimal Price, ref string Description, ref bool IsActive,
           ref bool RequiresTrainer)
        {
            bool isFound = false;

            string query = "SELECT * FROM MembershipPlans WHERE Name = @Name";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Name", Name);

                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isFound = true;
                            MembershipPlanID = (int)reader["MembershipPlanID"];
                            DurationInMonths = (int)reader["DurationInMonths"];
                            Price = (decimal)reader["Price"];
                            Description = (string)reader["Description"];
                            IsActive = (bool)reader["IsActive"];
                            RequiresTrainer = (bool)reader["RequiresTrainer"];
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                clsEventLog.LogException(ex);
                isFound = false;
            }

            return isFound;
        }

        public static DataTable GetAllActiveMembershipPlans()
        {
            DataTable dt = new DataTable();

            string query = "SELECT * FROM MembershipPlans where IsActive = 1 ORDER BY MembershipPlanID asc";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            dt.Load(reader);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                clsEventLog.LogException(ex);
            }

            return dt;
        }

        public static int AddNewMembershipPlan(string Name, int DurationInMonths, decimal Price,
            string Description, bool IsActive, bool RequiresTrainer)
        {
            int MembershipID = -1;

            string query = @"INSERT INTO MembershipPlans
                         (Name, DurationInMonths, Price, Description, IsActive, RequiresTrainer)
                  VALUES (@Name, @DurationInMonths, @Price, @Description, @IsActive, @RequiresTrainer);
                         SELECT SCOPE_IDENTITY();";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Name", Name);
                    command.Parameters.AddWithValue("@DurationInMonths", DurationInMonths);
                    command.Parameters.AddWithValue("@Price", Price);
                    command.Parameters.AddWithValue("@Description", Description);
                    command.Parameters.AddWithValue("@IsActive", IsActive);
                    command.Parameters.AddWithValue("@RequiresTrainer", RequiresTrainer);
                    connection.Open();

                    object result = command.ExecuteScalar();

                    if (result != null && int.TryParse(result.ToString(), out int insertedID))
                    {
                        MembershipID = insertedID;
                    }
                }
            }
            catch (Exception ex)
            {
                clsEventLog.LogException(ex);
            }

            return MembershipID;
        }

        public static bool UpdateMembership(int MembershipPlanID, string Name, int DurationInMonths,
            decimal Price, string Description, bool IsActive, bool RequiresTrainer)
        {
            int rowsAffected = 0;

            string query = @"UPDATE MembershipPlans 
                         SET Name = @Name,
                             DurationInMonths = @DurationInMonths,
                             Price = @Price,
                             Description = @Description,
                             IsActive = @IsActive, 
                             RequiresTrainer = @RequiresTrainer
                         WHERE MembershipPlanID = @MembershipPlanID";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@MembershipPlanID", MembershipPlanID);
                    command.Parameters.AddWithValue("@Name", Name);
                    command.Parameters.AddWithValue("@DurationInMonths", DurationInMonths);
                    command.Parameters.AddWithValue("@Price", Price);
                    command.Parameters.AddWithValue("@Description", Description);
                    command.Parameters.AddWithValue("@IsActive", IsActive);
                    command.Parameters.AddWithValue("@RequiresTrainer", RequiresTrainer);

                    connection.Open();
                    rowsAffected = command.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                clsEventLog.LogException(ex);
                return false;
            }

            return (rowsAffected > 0);
        }
    }
}
