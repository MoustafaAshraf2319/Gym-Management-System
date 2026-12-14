using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymDataAccessLayer
{
    public class clsMembershipsData
    {
        public static bool GetMembershipInfoByMembershipID(int MembershipID, ref DateTime StartDate,
            ref DateTime ExpirationDate, ref decimal BasePrice, ref decimal Discount, ref decimal TotalPrice,
            ref bool IsCancelled, ref DateTime CancellationDate, ref int MembershipPlanID, ref int MemberID,
            ref int CreatedByUserID)
        {
            bool isFound = false;

            string query = "SELECT * FROM Memberships WHERE MembershipID = @MembershipID";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@MembershipID", MembershipID);

                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isFound = true;
                            StartDate = (DateTime)reader["StartDate"];
                            ExpirationDate = (DateTime)reader["EndDate"];
                            BasePrice = (decimal)reader["BasePrice"];
                            Discount = (decimal)reader["Discount"];
                            TotalPrice = (decimal)reader["TotalPrice"];
                            IsCancelled = (bool)reader["IsCancelled"];
                            CancellationDate = reader["CancellationDate"] != DBNull.Value ? (DateTime)reader["CancellationDate"]
                            : DateTime.MinValue;
                            MembershipPlanID = (int)reader["MembershipPlanID"];
                            MemberID = (int)reader["MemberID"];
                            CreatedByUserID = (int)reader["CreatedByUserID"];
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

        public static bool GetMembershipInfoByMemberID(int MemberID, ref int MembershipID,
            ref DateTime StartDate, ref DateTime ExpirationDate, ref decimal BasePrice, ref decimal Discount,
            ref decimal TotalPrice, ref bool IsCancelled, ref DateTime CancellationDate,
            ref int MembershipPlanID, ref int CreatedByUserID)
        {
            bool isFound = false;

            string query = @"SELECT TOP 1 * FROM Memberships WHERE MemberID = @MemberID
                            ORDER BY StartDate DESC";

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
                            MembershipID = (int)reader["MembershipID"];
                            StartDate = (DateTime)reader["StartDate"];
                            ExpirationDate = (DateTime)reader["EndDate"];
                            BasePrice = (decimal)reader["BasePrice"];
                            Discount = (decimal)reader["Discount"];
                            TotalPrice = (decimal)reader["TotalPrice"];
                            IsCancelled = (bool)reader["IsCancelled"];
                            CancellationDate = reader["CancellationDate"] != DBNull.Value
                                ? (DateTime)reader["CancellationDate"] : DateTime.MinValue;
                            MembershipPlanID = (int)reader["MembershipPlanID"];
                            CreatedByUserID = (int)reader["CreatedByUserID"];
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

        public static DataTable GetAllMemberships()
        {
            DataTable dt = new DataTable();

            string query = "SELECT * FROM Memberships_View ORDER BY MembershipID DESC";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.HasRows)
                            dt.Load(reader);
                    }
                }
            }
            catch (Exception ex)
            {
                clsEventLog.LogException(ex);
            }

            return dt;
        }

        public static int AddNewMembership(DateTime StartDate, DateTime ExpirationDate, decimal BasePrice,
            decimal Discount, decimal TotalPrice, bool IsCancelled, DateTime CancellationDate,
            int MembershipPlanID, int MemberID, int CreatedByUserID)
        {
            int MembershipID = -1;

            string query = @"INSERT INTO Memberships 
                         (StartDate, EndDate, BasePrice, Discount, TotalPrice, IsCancelled, CancellationDate, MembershipPlanID, MemberID, CreatedByUserID)
                         VALUES 
                         (@StartDate, @EndDate, @BasePrice, @Discount, @TotalPrice, @IsCancelled, @CancellationDate, @MembershipPlanID, @MemberID, @CreatedByUserID);
                         SELECT SCOPE_IDENTITY();";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@StartDate", StartDate);
                    command.Parameters.AddWithValue("@EndDate", ExpirationDate);
                    command.Parameters.AddWithValue("@BasePrice", BasePrice);
                    command.Parameters.AddWithValue("@Discount", Discount);
                    command.Parameters.AddWithValue("@TotalPrice", TotalPrice);
                    command.Parameters.AddWithValue("@IsCancelled", IsCancelled);
                    command.Parameters.AddWithValue("@CancellationDate",
                        (!IsCancelled || CancellationDate == DateTime.MinValue) ? DBNull.Value : (object)CancellationDate);
                    command.Parameters.AddWithValue("@MembershipPlanID", MembershipPlanID);
                    command.Parameters.AddWithValue("@MemberID", MemberID);
                    command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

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

        public static bool UpdateMembership(int MembershipID, DateTime StartDate, DateTime ExpirationDate,
            decimal BasePrice, decimal Discount, decimal TotalPrice, bool IsCancelled,
            DateTime CancellationDate, int MembershipPlanID)
        {
            int rowsAffected = 0;

            string query = @"UPDATE Memberships 
                         SET StartDate = @StartDate,
                             EndDate = @EndDate,
                             BasePrice = @BasePrice,
                             Discount = @Discount,
                             TotalPrice = @TotalPrice,
                             IsCancelled = @IsCancelled,
                             CancellationDate = @CancellationDate,
                             MembershipPlanID = @MembershipPlanID,
                         WHERE MembershipID = @MembershipID";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@MembershipID", MembershipID);
                    command.Parameters.AddWithValue("@StartDate", StartDate);
                    command.Parameters.AddWithValue("@EndDate", ExpirationDate);
                    command.Parameters.AddWithValue("@BasePrice", BasePrice);
                    command.Parameters.AddWithValue("@Discount", Discount);
                    command.Parameters.AddWithValue("@TotalPrice", TotalPrice);
                    command.Parameters.AddWithValue("@IsCancelled", IsCancelled);
                    command.Parameters.AddWithValue("@CancellationDate",
                        (!IsCancelled || CancellationDate == DateTime.MinValue) ? DBNull.Value : (object)CancellationDate);
                    command.Parameters.AddWithValue("@MembershipPlanID", MembershipPlanID);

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

        public static bool DeleteMembership(int MembershipID)
        {
            int rowsAffected = 0;
            string query = "Delete from Memberships where MembershipID = @MembershipID";
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query,connection))
                {
                    command.Parameters.AddWithValue("@MembershipID", MembershipID);
                    connection.Open();
                    rowsAffected = command.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                clsEventLog.LogException(ex);
                return false;
            }

            return rowsAffected > 0;
        }

        public static int GetTotalActiveMembershipsCount()
        {
            int count = 0;

            string query = @"SELECT COUNT(*) FROM Memberships 
                         WHERE IsCancelled = 0 AND EndDate >= CAST(GETDATE() AS DATE);";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();

                    object result = command.ExecuteScalar();

                    if (result != null && int.TryParse(result.ToString(), out int total))
                    {
                        count = total;
                    }
                }
            }
            catch (Exception ex)
            {
                clsEventLog.LogException(ex);
            }

            return count;
        }

        public static int GetTotalExpiredMembershipsCount()
        {
            int count = 0;

            string query = @"SELECT COUNT(*) FROM Memberships 
                         WHERE EndDate < CAST(GETDATE() AS DATE);";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();

                    object result = command.ExecuteScalar();

                    if (result != null && int.TryParse(result.ToString(), out int total))
                    {
                        count = total;
                    }
                }
            }
            catch (Exception ex)
            {
                clsEventLog.LogException(ex);
            }

            return count;
        }

        public static int GetExpiringSoonMembersCount(int daysThreshold = 7)
        {
            int count = 0;

            string query = @"SELECT COUNT(DISTINCT m.MemberID) FROM Memberships m WHERE m.IsCancelled = 0
                            AND CAST(m.EndDate AS DATE) >= CAST(GETDATE() AS DATE)
                            AND CAST(m.EndDate AS DATE) <= DATEADD(day, @DaysThreshold,
                            CAST(GETDATE() AS DATE));";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@DaysThreshold", SqlDbType.Int).Value = daysThreshold;

                    connection.Open();
                    object result = command.ExecuteScalar();

                    if (result != null && int.TryParse(result.ToString(), out int parsedCount))
                    {
                        count = parsedCount;
                    }
                }
            }
            catch (Exception ex)
            {
                clsEventLog.LogException(ex);
            }

            return count;
        }

        public static int GetActiveMembershipIDByMemberID(int memberID)
        {
            int activeMembershipID = -1;

            string query = @"SELECT TOP 1 MembershipID FROM Memberships
                     WHERE MemberID = @MemberID AND EndDate >= CAST(GETDATE() AS date) and IsCancelled = 0
                     ORDER BY EndDate DESC;";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@MemberID", SqlDbType.Int).Value = memberID;

                    connection.Open();
                    object result = command.ExecuteScalar();

                    if (result != null && int.TryParse(result.ToString(), out int membershipID))
                    {
                        activeMembershipID = membershipID;
                    }
                }
            }
            catch (Exception ex)
            {
                activeMembershipID = -1;
                clsEventLog.LogException(ex);
            }

            return activeMembershipID;
        }

        public static bool IsActiveMembershipExistsForPersonID(int PersonID)
        {
            bool isFound = false;

            string query = @"SELECT Found = 1 FROM Memberships m inner join Members mb on m.MemberID 
                            = mb.MemberID inner join People p on mb.PersonID = p.PersonID 
                            WHERE p.PersonID = @PersonID and m.EndDate >= GETDATE() and m.IsCancelled = 0";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PersonID", PersonID);

                    connection.Open();

                    object result = command.ExecuteScalar();
                    isFound = (result != null);
                }
            }
            catch (Exception ex)
            {
                clsEventLog.LogException(ex);
                isFound = false;
            }
            return isFound;
        }

    }
}
