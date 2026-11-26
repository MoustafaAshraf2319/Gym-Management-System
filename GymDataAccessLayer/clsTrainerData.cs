using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymDataAccessLayer
{
    public class clsTrainerData
    {
        public static bool GetTrainerInfoByID(int TrainerID, ref string Specialization,
        ref DateTime HireDate, ref decimal Salary, ref bool IsActive, ref int PersonID)
        {
            bool isFound = false;

            string query = "SELECT * FROM Trainers WHERE TrainerID = @TrainerID";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TrainerID", TrainerID);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isFound = true;

                            Specialization = reader["Specialization"] != DBNull.Value ? (string)reader["Specialization"] : "";
                            HireDate = (DateTime)reader["HireDate"];
                            Salary = (decimal)reader["Salary"];
                            IsActive = (bool)reader["IsActive"];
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

        public static bool GetTrainerInfoByPersonID(int PersonID, ref int TrainerID,
            ref string Specialization, ref DateTime HireDate, ref decimal Salary, ref bool IsActive )
        {
            bool isFound = false;

            string query = "SELECT * FROM Trainers WHERE PersonID = @PersonID";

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

                            TrainerID = (int)reader["TrainerID"];
                            Specialization = reader["Specialization"] != DBNull.Value ? (string)reader["Specialization"] : "";
                            HireDate = (DateTime)reader["HireDate"];
                            Salary = (decimal)reader["Salary"];
                            IsActive = (bool)reader["IsActive"];                            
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

        public static int AddNewTrainer(string Specialization, DateTime HireDate, decimal Salary,
            bool IsActive, int PersonID)
        {
            int TrainerID = -1;

            string query = @"INSERT INTO Trainers (Specialization, HireDate, Salary, IsActive, PersonID)
                     VALUES (@Specialization, @HireDate, @Salary, @IsActive, @PersonID);
                     SELECT SCOPE_IDENTITY();";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Specialization", string.IsNullOrEmpty(Specialization) ? DBNull.Value : (object)Specialization);
                    command.Parameters.AddWithValue("@HireDate", HireDate);
                    command.Parameters.AddWithValue("@Salary", Salary);
                    command.Parameters.AddWithValue("@IsActive", IsActive);
                    command.Parameters.AddWithValue("@PersonID", PersonID);

                    connection.Open();

                    object result = command.ExecuteScalar();

                    if (result != null && int.TryParse(result.ToString(), out int insertedID))
                    {
                        TrainerID = insertedID;
                    }
                }
            }
            catch (Exception ex)
            {
                clsEventLog.LogException(ex);
            }

            return TrainerID;
        }

        public static bool UpdateTrainer(int TrainerID, string Specialization, DateTime HireDate,
            decimal Salary, bool IsActive, int PersonID)
        {
            int rowsAffected = 0;

            string query = @"UPDATE Trainers
                     SET Specialization = @Specialization,
                         HireDate = @HireDate,
                         Salary = @Salary,
                         IsActive = @IsActive,
                         PersonID = @PersonID
                     WHERE TrainerID = @TrainerID";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TrainerID", TrainerID);
                    command.Parameters.AddWithValue("@Specialization", string.IsNullOrEmpty(Specialization) ? DBNull.Value : (object)Specialization);
                    command.Parameters.AddWithValue("@HireDate", HireDate);
                    command.Parameters.AddWithValue("@Salary", Salary);
                    command.Parameters.AddWithValue("@IsActive", IsActive);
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

        public static DataTable GetAllTrainers()
        {
            DataTable dt = new DataTable();

            string query = @"SELECT * from Trainers_View ORDER BY TrainerID asc";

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

        public static bool DeleteTrainer(int TrainerID)
        {
            int rowsAffected = 0;

            string query = @"DELETE FROM Trainers WHERE TrainerID = @TrainerID";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TrainerID", TrainerID);

                    connection.Open();
                    rowsAffected = command.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                clsEventLog.LogException(ex);
            }

            return (rowsAffected > 0);
        }

        public static bool IsTrainerExist(int TrainerID)
        {
            bool isFound = false;

            string query = "SELECT Found = 1 FROM Trainers WHERE TrainerID = @TrainerID";

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TrainerID", TrainerID);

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

        public static bool IsTrainerExistByPersonID(int PersonID)
        {
            bool isFound = false;

            string query = "SELECT Found = 1 FROM Trainers WHERE PersonID = @PersonID";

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
