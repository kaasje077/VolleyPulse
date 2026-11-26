using Domain.DTO_s;
using Domain.Enums;
using Domain.Interfaces;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Repo
{
    public class MemberRepository : IMemberRepository
    {
        private readonly string _connectionString;

        public MemberRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public Member AuthenticateMember(string email, string password)
        {
            using SqlConnection conn = new SqlConnection(_connectionString);

            string sql = @"
        SELECT id, name, email, passwordHash, Role
        FROM Member
        WHERE email = @email
        AND passwordHash = @password";

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@email", email);
            cmd.Parameters.AddWithValue("@password", password);

            conn.Open();

            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return new Member
                {
                    id = Convert.ToInt32(reader["id"]),
                    name = reader["name"].ToString(),
                    email = reader["email"].ToString(),
                    passwordHash = reader["passwordHash"].ToString(),
                    Role = (Role)Convert.ToInt32(reader["Role"])
                };
            }

            return null;
        }

        public Player? GetPlayerByMemberId(int memberId)
        {
            using SqlConnection conn = new SqlConnection(_connectionString);
            string sql = @"
            SELECT m.id, m.name, m.email, m.Role,
               p.id AS PlayerID, p.position, p.number
            FROM Player p
            INNER JOIN Member m ON m.id = p.MemberID
            WHERE p.MemberID = @MemberId";

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MemberId", memberId);

            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return new Player
                {
                    id = Convert.ToInt32(reader["id"]),
                    name = reader["name"].ToString()!,
                    email = reader["email"].ToString()!,
                    Role = (Role)Convert.ToInt32(reader["Role"]),
                    PlayerID = Convert.ToInt32(reader["PlayerID"]),
                    Position = Enum.Parse<Position>(reader["position"].ToString()!, true),
                    number = Convert.ToInt32(reader["number"])
                };
            }

            return null;
        }

        public Coach? GetCoachByMemberId(int memberId)
        {
            using SqlConnection conn = new SqlConnection(_connectionString);
            string sql = @"
            SELECT m.id, m.name, m.email, m.Role,
               c.id AS CoachID, c.contactNumber
            FROM Coach c
            INNER JOIN Member m ON m.id = c.MemberID
            WHERE c.MemberID = @MemberId";

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MemberId", memberId);

            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return new Coach
                {
                    id = Convert.ToInt32(reader["id"]),
                    name = reader["name"].ToString()!,
                    email = reader["email"].ToString()!,
                    Role = (Role)Convert.ToInt32(reader["Role"]),
                    CoachID = Convert.ToInt32(reader["CoachID"]),
                    contactNumber = reader["contactNumber"] as string
                };
            }

            return null;
        }

    }
}
