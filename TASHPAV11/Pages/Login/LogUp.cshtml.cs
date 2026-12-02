using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using TASHPAV11.App_Code;
using TASHPAV11.Mapping;
using TASHPAV11.Model;

namespace TASHPAV11.Pages.Login
{
    public class LogUpModel : PageModel
    {
        [BindProperty]
        public string AdminYN { get; set; }
        [BindProperty]
        public string TeacherYN { get; set; }
        [BindProperty]
        public Person person { get; set; }
        public string msg { get; set; }
        [BindProperty]
        public bool confirmation { get; set; }
        public void OnGet()
        {
        }
        public IActionResult OnPost()
        {
            // בדיקה אם קיים שם משתמש
            string connectionString = Imp_Data.ConString;
            OleDbConnection con = new(connectionString);
            // בניית פקודת SQL            
            //string SQLStr = $"SELECT * FROM [Person] WHERE [UserName] = '{person.UserName}'";
            string SQLStr = $"SELECT * FROM [Person] WHERE [UserName] = ?;";
            OleDbCommand cmd = new(SQLStr, con);
            cmd.Parameters.AddWithValue("?", person.UserName);

            // בניית DataSet
            DataSet ds = new DataSet();

            // טעינת הנתונים
            OleDbDataAdapter adapter = new(cmd);
            adapter.Fill(ds, "names");

            int count = ds.Tables[0].Rows.Count;
            // בדיקה אם קיים שם משתמש
            if (count > 0 &&
            PasswordSecurity.VerifyPassword(ds.Tables[0].Rows[0]["HashedPassword"].ToString(), person.Password))
            {
                //msg.Style.Add("color", "red");
                msg = "User Name has been taken, try another one";
                return Page();
            }
            else
            {

                // בניית השורה להוספה
                DataRow dr = ds.Tables["names"].NewRow();
                string HashedPassword = PasswordSecurity.HashPassword(person.Password);

                try
                {
                   
                    dr["Name"] = person.Name;
                    dr["FName"] = person.FName;
                    dr["UserName"] = person.UserName;
                    dr["HashedPassword"] = HashedPassword;
                    bool aaa = confirmation;
                    //dr["Admin"] = bool.Parse('0');
                    //dr["Teacher"] = bool.Parse('0');
                    //dr["Admin"] = 0;
                    //dr["Teacher"] = 0;
                    ds.Tables["names"].Rows.Add(dr);


                    //// עדכון הדאטה סט בבסיס הנתונים
                    OleDbCommandBuilder builder = new OleDbCommandBuilder(adapter);
                    builder.QuotePrefix = "[";
                    builder.QuoteSuffix = "]";
                    adapter.InsertCommand = builder.GetInsertCommand();
                    
                    // Push changes to the database
                    adapter.Update(ds, "names");         // InsertCommand will be used for Added rows

                    return RedirectToPage("/Index");
                }
                catch
                {
                    return Page();

                }

            }
        }
    }
}
