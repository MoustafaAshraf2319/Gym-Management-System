using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymDataAccessLayer
{
    public class clsPaymentData
    {
        public static bool GetPaymentInfoByID(int PaymentID, ref DateTime PaymentDate,
            ref decimal Amount, ref string Method, ref int MembershipID, ref int CreatedByUserID)
        {
            bool isFound = false;

            string query = "SELECT * FROM Payments WHERE PaymentID = @PaymentID;";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@PaymentID", SqlDbType.Int).Value = PaymentID;

                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isFound = true;

                            PaymentDate = Convert.ToDateTime(reader["PaymentDate"]);
                            Amount = Convert.ToDecimal(reader["Amount"]);
                            Method = reader["PaymentMethod"].ToString();
                            MembershipID = Convert.ToInt32(reader["MembershipID"]);
                            CreatedByUserID = Convert.ToInt32(reader["CreatedByUserID"]);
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
        public static bool GetPaymentInfoByMembershipID(int MembershipID, ref int PaymentID,
            ref DateTime PaymentDate, ref decimal Amount, ref string Method, ref int CreatedByUserID)
        {
            bool isFound = false;

            string query = "SELECT * FROM Payments WHERE MembershipID = @MembershipID;";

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

                            PaymentID = Convert.ToInt32(reader["PaymentID"]);
                            PaymentDate = Convert.ToDateTime(reader["PaymentDate"]);
                            Amount = Convert.ToDecimal(reader["Amount"]);
                            Method = reader["PaymentMethod"].ToString();
                            CreatedByUserID = Convert.ToInt32(reader["CreatedByUserID"]);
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

        public static int AddNewPayment(DateTime PaymentDate, decimal Amount, string Method,
            int MembershipID, int CreatedByUserID)
        {
            int PaymentID = -1;

            string query = @"INSERT INTO Payments (PaymentDate, Amount, PaymentMethod, MembershipID, CreatedByUserID)
                VALUES (@PaymentDate, @Amount, @Method, @MembershipID, @CreatedByUserID);
                SELECT SCOPE_IDENTITY();";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PaymentDate", PaymentDate);
                    command.Parameters.AddWithValue("@Amount", Amount);
                    command.Parameters.AddWithValue("@Method", Method);
                    command.Parameters.AddWithValue("@MembershipID", MembershipID);
                    command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

                    connection.Open();
                    object result = command.ExecuteScalar();

                    if (result != null && int.TryParse(result.ToString(), out int insertedID))
                    {
                        PaymentID = insertedID;
                    }
                }
            }
            catch (Exception ex)
            {
                clsEventLog.LogException(ex);
            }

            return PaymentID;
        }

        public static bool UpdatePayment(int PaymentID, DateTime PaymentDate,
            decimal Amount, string Method, int MembershipID, int CreatedByUserID)
        {
            int rowsAffected = 0;

            string query = @"UPDATE Payments
                SET PaymentDate = @PaymentDate,
                    Amount = @Amount,
                    Method = @Method,
                    MembershipID = @MembershipID,
                    CreatedByUserID = @CreatedByUserID
                WHERE PaymentID = @PaymentID;";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PaymentID", PaymentID);
                    command.Parameters.AddWithValue("@PaymentDate", PaymentDate);
                    command.Parameters.AddWithValue("@Amount", Amount);
                    command.Parameters.AddWithValue("@Method", Method);
                    command.Parameters.AddWithValue("@MembershipID", MembershipID);
                    command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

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

        public static bool DeletePayment(int PaymentID)
        {
            int rowsAffected = 0;

            string query = "DELETE FROM Payments WHERE PaymentID = @PaymentID;";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@PaymentID", SqlDbType.Int).Value = PaymentID;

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

        public static DataTable GetAllPayments()
        {
            DataTable dt = new DataTable();

            string query = "SELECT * FROM Payments ORDER BY PaymentDate DESC;";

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

        public static bool IsPaymentExistsByMembershipID(int MembershipID)
        {
            bool isFound = false;

            string query = @"SELECT Found = 1 FROM Payments WHERE MembershipID = @MembershipID";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@MembershipID", MembershipID);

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
