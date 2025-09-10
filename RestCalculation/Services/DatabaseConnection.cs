using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace RestCalculation.Services
{
    public class DatabaseConnection
    {

        private readonly string connectionString;

        public DatabaseConnection(IConfiguration configuration)
        {
           connectionString = configuration.GetConnectionString("ConnectionData");
        }

        public void InsertCalculation(CalculationRecord record)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "INSERT INTO HistoryWeb (first_num, second_num, operation, result) VALUES (@first_num, @second_num, @operation, @result)";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@first_num", record.first_num);
                    command.Parameters.AddWithValue("@second_num", record.second_num);
                    command.Parameters.AddWithValue("@operation", record.operation);
                    command.Parameters.AddWithValue("@result", record.result);
                    command.ExecuteNonQuery();
                }
            }
        }

        public List<CalculationRecord> GetCalculationHistory()
        {
            List<CalculationRecord> history = new List<CalculationRecord>();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT first_num, second_num, operation, result FROM HistoryWeb";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            CalculationRecord record = new CalculationRecord
                            {
                                first_num = reader.GetInt32(0),
                                second_num = reader.GetInt32(1),
                                operation = reader.GetString(2),
                                result = reader.GetInt32(3)
                            };
                            history.Add(record);
                        }
                    }
                }
            }
            return history;
        }
    }

    public class CalculationRecord
    {
        public int first_num { get; set; }

        public int second_num { get; set; }
        public string operation { get; set; }

        public int result { get; set; }
    }
}
