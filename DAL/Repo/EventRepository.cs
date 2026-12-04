using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using Logic.Models;
using Logic.Interfaces;

namespace DAL.Repo
{
    public class EventRepository : IEventRepository
    {
        private readonly string _connectionString;

        public EventRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        private const string SelectEventsSql = @"
        SELECT e.id, e.[date], e.startTime, e.location, e.notes, e.CoachID,
               p.EventID AS PracticeEventID, p.endTime,
               c.EventID AS CompetitionEventID, c.opponent, c.arrivalTime
        FROM Event e
            LEFT JOIN Practice p ON p.EventID = e.id
            LEFT JOIN Competition c ON c.EventID = e.id";

        public void CreateEvent(Event newEvent)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var transaction = conn.BeginTransaction();

            var cmd = new SqlCommand(
                @"INSERT INTO Event ([date], startTime, location, notes, CoachID)
              OUTPUT INSERTED.id
              VALUES (@date, @startTime, @location, @notes, @CoachID)",
                conn, transaction);

            cmd.Parameters.AddWithValue("@date", newEvent.date);
            cmd.Parameters.AddWithValue("@startTime", newEvent.startTime);
            cmd.Parameters.AddWithValue("@location", newEvent.location);
            cmd.Parameters.AddWithValue("@notes", (object?)newEvent.notes ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@CoachID", newEvent.CoachID);

            int eventId = (int)cmd.ExecuteScalar();

            switch (newEvent)
            {
                case Practice practice:
                    InsertPractice(conn, transaction, eventId, practice);
                    break;
                case Competition competition:
                    InsertCompetition(conn, transaction, eventId, competition);
                    break;

                default:
                    throw new InvalidOperationException(
                        "Unknown event type: " + newEvent.GetType().Name);
            }

            transaction.Commit();
        }

        public List<Event> GetAllEvents()
        {
            var events = new List<Event>();

            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            var cmd = new SqlCommand(SelectEventsSql, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                Event? mapped = MapEvent(reader);
                if (mapped != null)
                {
                    events.Add(mapped);
                }
            }

            return events;
        }

        public Event? GetEventById(int eventId)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            var cmd = new SqlCommand(SelectEventsSql + " WHERE e.id = @id", conn);
            cmd.Parameters.AddWithValue("@id", eventId);

            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return MapEvent(reader);
            }

            return null;
        }

        // Reads one row and builds the right subclass
        private static Event? MapEvent(SqlDataReader reader)
        {
            int id = (int)reader["id"];
            DateTime date = (DateTime)reader["date"];
            TimeSpan startTime = (TimeSpan)reader["startTime"];
            string location = (string)reader["location"];
            string? notes = reader["notes"] == DBNull.Value ? null : (string)reader["notes"];
            int coachId = (int)reader["CoachID"];

            if (reader["PracticeEventID"] != DBNull.Value)
            {
                return new Practice(id, date, startTime,
                    (TimeSpan)reader["endTime"], location, notes, coachId);
            }

            if (reader["CompetitionEventID"] != DBNull.Value)
            {
                return new Competition(id, date, startTime,
                    (TimeSpan)reader["arrivalTime"], (string)reader["opponent"],
                    location, notes, coachId);
            }

            return null;
        }

        private static void InsertPractice(SqlConnection conn, SqlTransaction transaction,
                                           int eventId, Practice practice)
        {
            var cmd = new SqlCommand(
                @"INSERT INTO Practice (EventID, endTime) VALUES (@EventID, @endTime)",
                conn, transaction);
            cmd.Parameters.AddWithValue("@EventID", eventId);
            cmd.Parameters.AddWithValue("@endTime", practice.endTime);
            cmd.ExecuteNonQuery();
        }

        private static void InsertCompetition(SqlConnection conn, SqlTransaction transaction,
                                              int eventId, Competition competition)
        {
            var cmd = new SqlCommand(
                @"INSERT INTO Competition (EventID, opponent, arrivalTime)
              VALUES (@EventID, @opponent, @arrivalTime)",
                conn, transaction);
            cmd.Parameters.AddWithValue("@EventID", eventId);
            cmd.Parameters.AddWithValue("@opponent", competition.opponent);
            cmd.Parameters.AddWithValue("@arrivalTime", competition.arrivalTime);
            cmd.ExecuteNonQuery();
        }
    }
}
