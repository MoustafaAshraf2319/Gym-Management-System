using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymDataAccessLayer
{
    public class clsAttendanceData
    {
        public static bool GetAttendanceInfoByID(int attendanceID, ref int membershipID,
            ref TimeSpan checkInTime, ref DateTime checkInDate, ref int createdByUserID)
        {
            bool isFound = false;

            string query = @"SELECT AttendanceID, MembershipID, CheckInTime, CheckInDate, CreatedByUserID
                             FROM Attendance
                             WHERE AttendanceID = @AttendanceID;";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@AttendanceID", SqlDbType.Int).Value = attendanceID;

                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isFound = true;
                            membershipID = (int)reader["MembershipID"];
                            checkInTime = (TimeSpan)reader["CheckInTime"];
                            checkInDate = (DateTime)reader["CheckInDate"];
                            createdByUserID = (int)reader["CreatedByUserID"];
                        }
                    }
                }
            }
            catch (Exception)
            {
                isFound = false;
            }

            return isFound;
        }

        public static int AddNewAttendance(int membershipID, int createdByUserID)
        {
            int newAttendanceID = -1;

            string query = @"INSERT INTO Attendance (MembershipID, CreatedByUserID)
                             VALUES (@MembershipID, @CreatedByUserID);
                             SELECT SCOPE_IDENTITY();";
            try 
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@MembershipID", membershipID);
                    command.Parameters.AddWithValue("@CreatedByUserID", createdByUserID);

                    connection.Open();
                    object result = command.ExecuteScalar();

                    if (result != null && int.TryParse(result.ToString(), out int insertedID))
                    {
                        newAttendanceID = insertedID;
                    }
                }
            }
            catch (Exception)
            {
                newAttendanceID = -1; 
            }

            return newAttendanceID;
        }

        public static bool IsCheckedInToday(int membershipID)
        {
            bool isCheckedIn = false;

            string query = @"SELECT 1 FROM Attendance
                             WHERE MembershipID = @MembershipID
                               AND CheckInDate = CAST(GETDATE() AS DATE);";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@MembershipID", membershipID);

                    connection.Open();
                    object result = command.ExecuteScalar();
                    isCheckedIn = (result != null);
                }
            }
            catch (Exception)
            {
                isCheckedIn = false;
            }

            return isCheckedIn;
        }

        public static DataTable GetAllAttendance()
        {
            DataTable dt = new DataTable();

            string query = @"SELECT * FROM Attendance_View 
                             ORDER BY AttendanceID DESC;";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {                        
                        dt.Load(reader);
                    }
                }
            }
            catch (Exception)
            {
                // Keep empty DataTable on error
            }

            return dt;
        }

        public static bool DeleteAttendance(int attendanceID)
        {
            int rowsAffected = 0;

            string query = @"DELETE FROM Attendance
                             WHERE AttendanceID = @AttendanceID;";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@AttendanceID", SqlDbType.Int).Value = attendanceID;

                    connection.Open();
                    rowsAffected = command.ExecuteNonQuery();
                }
            }
            catch (Exception)
            {
                rowsAffected = 0;
            }

            return rowsAffected > 0;
        }

    }
}
