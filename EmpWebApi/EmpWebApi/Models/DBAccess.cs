using System;
using System.Configuration;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;
using System.Data;
namespace EmpWebApi.Models
{
    public class DBAccess
    {
        static string constr = ConfigurationManager.ConnectionStrings["constring"].ConnectionString;
        public SqlConnection con = new SqlConnection(constr);
        public SqlCommand cmd = null;
        public SqlDataReader sdr = null;
        public void OpenConnection()
        {
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
        }
        public void CloseConnection()
        {
            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }
        }
        public void InsertUpdateDelete(String query)
        {
            cmd = new SqlCommand(query, con);
            cmd.ExecuteNonQuery();
        }
        public SqlDataReader getData(String query)
        {
            cmd = new SqlCommand(query, con);
            sdr = cmd.ExecuteReader();
            return sdr;
        }
    }
}