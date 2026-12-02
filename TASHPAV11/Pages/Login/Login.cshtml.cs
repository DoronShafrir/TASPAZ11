using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Data;
using System.Data.OleDb;
using TASHPAV11.App_Code;
using TASHPAV11.Mapping;
using TASHPAV11.Model;


namespace TASHPAV11.Pages.Login
{
    public class LoginModel : PageModel
    {
        public string msg { get; set; }

        public void OnGet()
        {
        }
        public IActionResult OnPost(string userName, string password)
        {
            HttpContext.Session.SetString("Username", "");
            string connectionString = Imp_Data.ConString;
            
            OleDbConnection con = new(connectionString);

            // בניית פקודת SQL
            //string SQLStr = $"SELECT * FROM [Person] WHERE [UserName] = ? AND [Password] = ?;";
            string SQLStr = $"SELECT * FROM [Person] WHERE [UserName] = ?;";
            OleDbCommand cmd = new(SQLStr, con);
            cmd.Parameters.AddWithValue("?", userName);
            //cmd.Parameters.AddWithValue("?", password);


            // בניית DataSet
            DataSet ds = new DataSet();

            // טעינת הנתונים
            OleDbDataAdapter adapter = new(cmd);
            //SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            adapter.Fill(ds, "names");

            int count = ds.Tables[0].Rows.Count;
            if (count > 0 &&
            PasswordSecurity.VerifyPassword(ds.Tables[0].Rows[0]["HashedPassword"].ToString(), password))

            {

                Person person = new Person();
                person.Id = int.Parse(ds.Tables[0].Rows[0]["Id"].ToString());
                person.Name = ds.Tables[0].Rows[0]["Name"].ToString();
                person.FName = ds.Tables[0].Rows[0]["FName"].ToString();
                person.UserName = ds.Tables[0].Rows[0]["UserName"].ToString();
                person.Admin = bool.Parse(ds.Tables[0].Rows[0]["Admin"].ToString());
                person.Teacher = bool.Parse(ds.Tables[0].Rows[0]["Teacher"].ToString());
                string IsAdmin = person.Admin == true ? "Admin" : "NotAdmin";
                string IsTeacher = person.Teacher == true ? "Teacher" : "NotTeacher";
                
                HttpContext.Session.SetString("Admin", IsAdmin);
                HttpContext.Session.SetString("Teacher", IsTeacher);
                HttpContext.Session.SetString("PersonId", person.Id.ToString());
                HttpContext.Session.SetString("Username", person.UserName);
                HttpContext.Session.SetString("FirstName", person.Name);
                HttpContext.Session.SetString("LastName", person.FName);
               
                return RedirectToPage("/Index");
            }
            else
            {
                msg = "Wrong username or password";
                return Page();
            }                       

        }
        // This method hashes all passwords in the database that are not already hashed.
        public void OnPostHashAllPasswords()
        {
            string connectionString = Imp_Data.ConString;
            // Call the method to hash all passwords
            int updated = ConvertPaswwords.UpdatePasswordHashes(connectionString);
            // Optionally, you can set a message to indicate success
            msg = updated > 0 ? "All passwords have been hashed successfully." 
                : "No passwords were updated.";
            
        }


    }
}
    
