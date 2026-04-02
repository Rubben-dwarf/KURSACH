using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace КУРСАЧ
{
    public class DatabaseHelper
    {
        // Строка подключения 
        private string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=CuratorDB;Integrated Security=True";

        // Метод для получения всех кураторов
        public DataTable GetCurators()
        {
            DataTable table = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT Id, FullName FROM Curators ORDER BY FullName";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                table.Load(reader);
            }

            return table;
        }

        // Добавление куратора
        public void AddCurator(string fullName)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "INSERT INTO Curators (FullName) VALUES (@name)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@name", fullName);
                cmd.ExecuteNonQuery();
            }
        }

        // Удаление куратора
        public void DeleteCurator(int id)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM Curators WHERE Id = @id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }

        // Получение всех групп (с именами кураторов)
        public DataTable GetGroups()
        {
            DataTable table = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"
                    SELECT g.Id, g.Name, c.FullName as CuratorName
                    FROM Groups g
                    JOIN Curators c ON g.CuratorId = c.Id
                    ORDER BY g.Name";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                table.Load(reader);
            }

            return table;
        }

        // Добавление группы
        public void AddGroup(string name, int curatorId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "INSERT INTO Groups (Name, CuratorId) VALUES (@name, @curatorId)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@curatorId", curatorId);
                cmd.ExecuteNonQuery();
            }
        }

        // Удаление группы
        public void DeleteGroup(int id)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM Groups WHERE Id = @id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }

        // Получение всех студентов
        public DataTable GetStudents()
        {
            DataTable table = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"
                    SELECT s.Id, s.FullName, g.Name as GroupName, s.Attendance, s.AvgGrade
                    FROM Students s
                    JOIN Groups g ON s.GroupId = g.Id
                    ORDER BY s.FullName";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                table.Load(reader);
            }

            return table;
        }

        // Добавление студента
        public void AddStudent(string fullName, int groupId, int attendance, double avgGrade)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"
                    INSERT INTO Students (FullName, GroupId, Attendance, AvgGrade) 
                    VALUES (@name, @groupId, @attendance, @avgGrade)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@name", fullName);
                cmd.Parameters.AddWithValue("@groupId", groupId);
                cmd.Parameters.AddWithValue("@attendance", attendance);
                cmd.Parameters.AddWithValue("@avgGrade", avgGrade);
                cmd.ExecuteNonQuery();
            }
        }

        // Обновление студента
        public void UpdateStudent(int id, string fullName, int groupId, int attendance, double avgGrade)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"
                    UPDATE Students 
                    SET FullName = @name, GroupId = @groupId, Attendance = @attendance, AvgGrade = @avgGrade
                    WHERE Id = @id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@name", fullName);
                cmd.Parameters.AddWithValue("@groupId", groupId);
                cmd.Parameters.AddWithValue("@attendance", attendance);
                cmd.Parameters.AddWithValue("@avgGrade", avgGrade);
                cmd.ExecuteNonQuery();
            }
        }

        // Удаление студента
        public void DeleteStudent(int id)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM Students WHERE Id = @id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }

        public DataTable CalculateRating()
        {
            DataTable table = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"
                    SELECT 
                        c.FullName AS CuratorName,
                        g.Name AS GroupName,
                        AVG(CAST(s.Attendance AS FLOAT)) AS AvgAttendance,
                        AVG(s.AvgGrade) AS AvgGrade
                    FROM Curators c
                    JOIN Groups g ON c.Id = g.CuratorId
                    JOIN Students s ON g.Id = s.GroupId
                    GROUP BY c.FullName, g.Name";

                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                table.Columns.Add("CuratorName", typeof(string));
                table.Columns.Add("GroupName", typeof(string));
                table.Columns.Add("AvgAttendance", typeof(double));
                table.Columns.Add("AvgGrade", typeof(double));
                table.Columns.Add("Rating", typeof(double));

                while (reader.Read())
                {
                    DataRow row = table.NewRow();
                    row["CuratorName"] = reader["CuratorName"].ToString();
                    row["GroupName"] = reader["GroupName"].ToString();

                    double avgAttendance = Convert.ToDouble(reader["AvgAttendance"]);
                    double avgGrade = Convert.ToDouble(reader["AvgGrade"]);
                    double rating = avgAttendance * 0.5 + avgGrade * 10 * 0.5;

                    row["AvgAttendance"] = Math.Round(avgAttendance, 2);
                    row["AvgGrade"] = Math.Round(avgGrade, 2);
                    row["Rating"] = Math.Round(rating, 2);

                    table.Rows.Add(row);
                }
            }

            return table;
        }
    }
}
