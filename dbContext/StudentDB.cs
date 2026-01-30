using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using WebApplicationMVC.Models;


namespace WebApplicationMVC.dbContext
{
    public class StudentDB
    {
        public void insert(Student s)
        {
            SqlConnection con = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=D:\\MCA2\\NET_B\\WebApplicationMVC\\App_Data\\Database1.mdf;Integrated Security=True");
            SqlCommand cmd = new SqlCommand("insert into Student values(@name,@branch,@sem,@city)", con);
            cmd.Parameters.AddWithValue("@name", s.Student_Name);
            cmd.Parameters.AddWithValue("@branch", s.Student_Branch);
            cmd.Parameters.AddWithValue("@sem", s.Student_Sem);
            cmd.Parameters.AddWithValue("@city", s.Student_City);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            
        }
    }
}