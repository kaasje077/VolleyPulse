using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using Domain.DTO_s;
using Domain.Interfaces;

namespace DAL.Repo
{
    public class EventRepository : IEventRepository
    {
        private readonly string _connectionString;

        public EventRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public void CreatePractice(Practice practice)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            var cmd = new SqlCommand(
                @"INSERT INTO Event ([date], startTime, location, notes, CoachID)
                OUTPUT INSERTED.id
                VALUES (@date, @startTime, @location, @notes, @CoachID)",
                conn);

            cmd.Parameters.AddWithValue("@date", practice.date);
            cmd.Parameters.AddWithValue("@startTime", practice.startTime);
            cmd.Parameters.AddWithValue("@location", practice.location);
            cmd.Parameters.AddWithValue("@notes", (object?)practice.notes ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@CoachID", practice.CoachID);

            int eventId = (int)cmd.ExecuteScalar();

            var practiceCmd = new SqlCommand(
                @"INSERT INTO Practice (EventID, endTime)
                VALUES (@EventID, @endTime)",
                conn);

            practiceCmd.Parameters.AddWithValue("@EventID", eventId);
            practiceCmd.Parameters.AddWithValue("@endTime", practice.endTime);

            practiceCmd.ExecuteNonQuery();
        }


        public List<Practice> GetAllPractices()
        {
            var practices = new List<Practice>();

            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            var cmd = new SqlCommand(
                @"SELECT e.*, p.endTime
                FROM Event e
                INNER JOIN Practice p
                ON e.id = p.EventID",
                conn);

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                practices.Add(new Practice(
                    (int)reader["id"],
                    (DateTime)reader["date"],
                    (TimeSpan)reader["startTime"],
                    (TimeSpan)reader["endTime"],
                    (string)reader["location"],
                    reader["notes"] == DBNull.Value
                        ? null
                        : (string)reader["notes"],
                    (int)reader["CoachID"]));
            }

            return practices;
        }
        

        public Practice GetPracticeById(int eventId)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            var cmd = new SqlCommand(
                @"SELECT e.*, p.endTime
          FROM Event e
          INNER JOIN Practice p
              ON e.id = p.EventID
          WHERE e.id = @id",
                conn);

            cmd.Parameters.AddWithValue("@id", eventId);

            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return new Practice(
                    (int)reader["id"],
                    (DateTime)reader["date"],
                    (TimeSpan)reader["startTime"],
                    (TimeSpan)reader["endTime"],
                    (string)reader["location"],
                    reader["notes"] == DBNull.Value
                        ? null
                        : (string)reader["notes"],
                    (int)reader["CoachID"]);
            }

            return null;
        }
    }
}
