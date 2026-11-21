using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymDataAccessLayer
{
   public class clsMemberData
   {
        public static bool GetMemberInfoByMemberID(int MemberID, ref int PersonID)
        {
            bool isFound = false;

            string query = "SELECT * FROM Members WHERE MemberID = @MemberID";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@MemberID", MemberID);

                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isFound = true;
                            PersonID = (int)reader["PersonID"];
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

        public static bool GetMemberInfoByPersonID(int PersonID, ref int MemberID)
        {
            bool isFound = false;

            string query = "SELECT * FROM Members WHERE PersonID = @PersonID";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PersonID", PersonID);

                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isFound = true;
                            MemberID = (int)reader["MemberID"];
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

        public static DataTable GetAllMembers()
        {
            DataTable dt = new DataTable();

            string query = "SELECT * FROM Members_View ORDER BY FullName";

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

        public static int AddNewMember(int PersonID)
        {
            int MemberID = -1;

            string query = @"INSERT INTO Members (PersonID) VALUES (@PersonID);                             
                             SELECT SCOPE_IDENTITY();";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PersonID", PersonID);

                    connection.Open();

                    object result = command.ExecuteScalar();

                    if (result != null && int.TryParse(result.ToString(), out int insertedID))
                    {
                        MemberID = insertedID;
                    }
                }
            }
            catch (Exception ex)
            {
                clsEventLog.LogException(ex);
            }

            return MemberID;
        }

        public static bool UpdateMember(int MemberID, int PersonID)
        {
            int rowsAffected = 0;

            string query = @"UPDATE Members 
                             SET PersonID = @PersonID,
                             WHERE MemberID = @MemberID";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@MemberID", MemberID);
                    command.Parameters.AddWithValue("@PersonID", PersonID);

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

        public static int GetTotalMembersCount()
        {
            int count = 0;

            string query = @"select Count(*) from Members;";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {

                    connection.Open();

                    object result = command.ExecuteScalar();

                    if (result != null && int.TryParse(result.ToString(), out int Count))
                    {
                        count = Count;
                    }
                }
            }
            catch (Exception ex)
            {
                clsEventLog.LogException(ex);
            }

            return count;
        }
    }
}
