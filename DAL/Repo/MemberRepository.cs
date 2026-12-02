using Logic.Models;
using Logic.Enums;
using Logic.Interfaces;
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
                SELECT id, name, email,doB, Role
                FROM Member
                WHERE email = @email
                AND passwordHash = @password";

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@email", email);
            cmd.Parameters.AddWithValue("@password", password);

            conn.Open();

            using SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return new Member(
                    Convert.ToInt32(reader["id"]),
                    reader["name"].ToString()!,
                    reader["email"].ToString()!,
                    DateOnly.FromDateTime(Convert.ToDateTime(reader["doB"])),
                    (Role)Convert.ToInt32(reader["Role"]));
            }

            return null;
        }

        public Player? GetPlayerByMemberId(int memberId)
        {
            using SqlConnection conn = new SqlConnection(_connectionString);
            string sql = @"
            SELECT m.id, m.name, m.email, m.doB, m.Role,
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
                return new Player(
                    Convert.ToInt32(reader["id"]),
                    reader["name"].ToString()!,
                    reader["email"].ToString()!,
                    DateOnly.FromDateTime(Convert.ToDateTime(reader["doB"])),
                    Convert.ToInt32(reader["PlayerID"]),
                    Enum.Parse<Position>(reader["position"].ToString()!, true),
                    Convert.ToInt32(reader["number"])
                    );
            }

            return null;
        }

        public Coach? GetCoachByMemberId(int memberId)
        {
            using SqlConnection conn = new SqlConnection(_connectionString);
            string sql = @"
            SELECT m.id, m.name, m.email, m.doB, m.Role,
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
                return new Coach(
                    Convert.ToInt32(reader["id"]),
                    reader["name"].ToString()!,
                    reader["email"].ToString()!,
                    DateOnly.FromDateTime(Convert.ToDateTime(reader["doB"])),
                    Convert.ToInt32(reader["CoachID"]),
                    reader["contactNumber"] as string
                    );
            }

            return null;
        }

    }
}
