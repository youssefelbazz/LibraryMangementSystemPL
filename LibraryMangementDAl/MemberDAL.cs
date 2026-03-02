using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Data;
using LibraryMangementModels; // Import the Models namespace

namespace LibraryMangementDAL
{
    /// <summary>
    /// Handles data operations for the Members table.
    /// Uses ADO.NET with simple English comments.
    /// </summary>
    public class MemberDAL
    {
        /// <summary>
        /// Get all members from the database.
        /// </summary>
        public List<Member> GetAllMembers()
        {
            var members = new List<Member>();

            using SqlConnection conn = DBHelper.GetConnection();
            conn.Open();

            using SqlCommand cmd = new SqlCommand(
                "SELECT MemberID, FullName, Phone FROM Members", conn);

            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                // Map data reader to Member model
                members.Add(new Member
                {
                    MemberID = reader.GetInt32(0),
                    FullName = reader.GetString(1),
                    Phone = reader.GetString(2)
                });
            }

            return members;
        }

        /// <summary>
        /// Add a new member to the database.
        /// </summary>
        public bool AddMember(string fullName, string phone)
        {
            using SqlConnection conn = DBHelper.GetConnection();
            conn.Open();

            using SqlCommand cmd = new SqlCommand(
                "INSERT INTO Members (FullName, Phone) VALUES (@FullName, @Phone)", conn);

            // Use explicit SqlParameter for better type safety
            cmd.Parameters.Add(new SqlParameter("@FullName", SqlDbType.NVarChar, 100) { Value = fullName });
            cmd.Parameters.Add(new SqlParameter("@Phone", SqlDbType.NVarChar, 20) { Value = phone });

            return cmd.ExecuteNonQuery() > 0;
        }
    }
}