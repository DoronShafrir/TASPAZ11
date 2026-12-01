using System.Data.OleDb;
using System.Security.Cryptography;
using TASHPAV11.App_Code;
using TASHPAV11.HModel;
using TASHPAV11.Model;

namespace TASHPAV11.Mapping
{
    public class TeacherDB
    {
        private readonly string connectionString = Imp_Data.ConString;
        // Method to select all teachers with ther courses
        public CourseWithTeacherList SelectAllTeachers()
        {
            CourseWithTeacherList teachers = new CourseWithTeacherList();


            const string sql = @"SELECT  Courses.CId,
            Person.Id,
            Person.Name,
            Person.FName,
            Teacher.Expertise,
            Courses.CourseName,
            Courses.CourseNumber,
            Teacher.TId
        FROM
             ((Courses
    INNER JOIN CourseTeacher
        ON Courses.CId = CourseTeacher.CourseId)
    INNER JOIN Person
        ON CourseTeacher.TeacherId = Person.Id)
    INNER JOIN Teacher
        ON CourseTeacher.TeacherId = Teacher.TId
        ORDER BY Person.Id ASC;";

            using var connection = new OleDbConnection(connectionString);
            using var command = new OleDbCommand(sql, connection);

            connection.Open();

            using var reader = command.ExecuteReader();

            while (reader!.Read())
            {
                CourseWithTeacher teacher = new CourseWithTeacher();
                {
                    teacher.course = new Course
                    {
                        CId = int.Parse(reader["CId"].ToString()),
                        CourseName = reader["CourseName"].ToString(),
                        CourseNumber = int.Parse(reader["CourseNumber"].ToString())

                    };
                    teacher.person = new Person
                    {
                        Name = reader["Name"] != DBNull.Value ? reader["Name"].ToString() : "",
                        FName = reader["FName"] != DBNull.Value ? reader["FName"].ToString() : "",
                        Id = reader["Id"] != DBNull.Value ? int.Parse(reader["Id"].ToString()) : 0
                    };
                    teacher.teacher = new Teacher
                    {
                        Expertise = reader["Expertise"] != DBNull.Value ? reader["Expertise"].ToString() : "",
                        TId = reader["TId"] != DBNull.Value ? int.Parse(reader["TId"].ToString()) : 0
                    }
                    ;
                }


                teachers.Add(teacher);
            }
            return teachers;
        }
        public int InsertNewTeacher(CourseWithTeacher newT)
        {
            int personId = CheckName(newT.person.Name, newT.person.FName);
            if (personId == 0) return 0;

            using var connection = new OleDbConnection(connectionString);
            connection.Open();
           
            using var transaction = connection.BeginTransaction();

            try
            {
                string sql1 = $"INSERT INTO Teacher (TId, Expertise) SELECT {personId}, ? FROM Person WHERE Person.Id = 19 "+
                    $"AND not EXISTS ( SELECT TId FROM Teacher WHERE Teacher.TId = {personId} ); ";

                using (OleDbCommand cmd = new OleDbCommand(sql1, connection, transaction))
                {
                    cmd.Parameters.AddWithValue("?", newT.teacher.Expertise);                    

                    cmd.ExecuteNonQuery();
                }
                
                
                int teacherId = 0;


                //@@IDENTITY returns the last AutoNumber value generated on the current database connection
                //using (OleDbCommand cmd = new OleDbCommand("SELECT @@IDENTITY", connection, transaction))
                //{
                //     teacherId = Convert.ToInt32(cmd.ExecuteScalar());
                //}
                string sql2 = $"Insert INTO CourseTeacher (CourseId, TeacherId) VALUES (?, {personId});";

                using (OleDbCommand cmd = new OleDbCommand(sql2, connection, transaction))
                {
                    cmd.Parameters.AddWithValue("?", newT.course.CId);                   

                    cmd.ExecuteNonQuery();
                }

                string sql3 = $"UPDATE person SET Teacher = TRUE WHERE Id = {personId};";
                using (OleDbCommand cmd = new OleDbCommand(sql3, connection, transaction))
                {                    
                    cmd.ExecuteNonQuery();
                }

                transaction.Commit();   
                return 1;
            }
            catch
            {
                transaction.Rollback();
                return 0;
            }
        }
        public int CheckName(string UName, string UFName)
        {
            int recordId = 0;
            string sql = $"SELECT Id FROM Person WHERE UserName = ? AND FName = ? ;";
            using var connection = new OleDbConnection(connectionString);
            using var command = new OleDbCommand(sql, connection);
            command.Parameters.AddWithValue("?", UName);
            command.Parameters.AddWithValue("?", UFName);
            connection.Open();
            object? result = command.ExecuteScalar();

            return result == null ? 0 : Convert.ToInt32(result);
        }
    }
}

