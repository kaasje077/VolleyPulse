using Logic.Enums;
using Logic.Interfaces;
using Logic.Models;
using Microsoft.Data.SqlClient;

namespace DAL.Repo
{
    public class AttendanceRepository : IAttendanceRepository
    {
        private readonly string _connectionString;

        public AttendanceRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        private const string SelectAttendanceSql = @"
            SELECT a.id AS AttendanceID, a.timeStamp, a.status, a.EventID,
                   p.id AS PlayerID, p.number, p.position,
                   m.id AS MemberID, m.name, m.email, m.doB
            FROM Attendance a
            INNER JOIN Player p ON p.id = a.PlayerID
            INNER JOIN Member m ON m.id = p.MemberID";

        public void MarkAttendance(Attendance attendance)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            var cmd = new SqlCommand(
                @"INSERT INTO Attendance (timeStamp, status, PlayerID, EventID)
                  VALUES (@timeStamp, @status, @PlayerID, @EventID)",
                conn);

            cmd.Parameters.AddWithValue("@timeStamp", attendance.timeStamp);
            cmd.Parameters.AddWithValue("@status", attendance.Status);
            cmd.Parameters.AddWithValue("@PlayerID", attendance.Player.PlayerID);
            cmd.Parameters.AddWithValue("@EventID", attendance.EventID);

            cmd.ExecuteNonQuery();
        }

        public Attendance? GetAttendanceByPlayerAndEvent(int playerId, int eventId)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            var cmd = new SqlCommand(
                SelectAttendanceSql + " WHERE a.PlayerID = @PlayerID AND a.EventID = @EventID",
                conn);
            cmd.Parameters.AddWithValue("@PlayerID", playerId);
            cmd.Parameters.AddWithValue("@EventID", eventId);

            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return MapAttendance(reader);
            }

            return null;
        }

        public List<Attendance> GetAttendancesByEvent(int eventId)
        {
            var attendances = new List<Attendance>();

            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            var cmd = new SqlCommand(
                SelectAttendanceSql + " WHERE a.EventID = @EventID ORDER BY m.name",
                conn);
            cmd.Parameters.AddWithValue("@EventID", eventId);

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                attendances.Add(MapAttendance(reader));
            }

            return attendances;
        }

        private static Attendance MapAttendance(SqlDataReader reader)
        {
            var player = new Player(
                Convert.ToInt32(reader["MemberID"]),
                reader["name"].ToString()!,
                reader["email"].ToString()!,
                DateOnly.FromDateTime(Convert.ToDateTime(reader["doB"])),
                Convert.ToInt32(reader["PlayerID"]),
                Enum.Parse<Position>(reader["position"].ToString()!, true),
                Convert.ToInt32(reader["number"]));

            return new Attendance(
                Convert.ToInt32(reader["AttendanceID"]),
                Convert.ToDateTime(reader["timeStamp"]),
                (Status)Convert.ToInt32(reader["status"]),
                player,
                Convert.ToInt32(reader["EventID"]));
        }
    }
}