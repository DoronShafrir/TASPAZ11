using System.Data.OleDb;
using TASHPAV11.Mapping;

namespace TASHPAV11.App_Code
{
    public static class ConvertPaswwords
    {
        public static int UpdatePasswordHashes(string connectionString)
        {
            using var connection = new OleDbConnection(connectionString);
            connection.Open();

            List<(int Id, string Password)> persons = new();

            string sql = @"SELECT Id, [Password]
                   FROM Person
                   WHERE (HashedPassword IS NULL
                   OR HashedPassword = '')
                   AND [Password] IS NOT NULL
                   AND [Password] <> ''";

            using (OleDbCommand cmd = new OleDbCommand(sql, connection))
            {
                using OleDbDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    persons.Add((
                        Convert.ToInt32(reader["Id"]),
                        reader["Password"].ToString()!
                    ));
                }
            }

            int updated = 0;

            foreach (var person in persons)
            {
                string hash = PasswordSecurity.HashPassword(person.Password);

                string updateSql = @"UPDATE Person
                             SET HashedPassword = ?
                             WHERE Id = ?
                             AND (HashedPassword IS NULL
                             OR HashedPassword = '')";

                using (OleDbCommand cmd = new OleDbCommand(updateSql, connection))
                {
                    cmd.Parameters.AddWithValue("?", hash);
                    cmd.Parameters.AddWithValue("?", person.Id);

                    updated += cmd.ExecuteNonQuery();
                }
            }

            return updated;
        }
    }
}
