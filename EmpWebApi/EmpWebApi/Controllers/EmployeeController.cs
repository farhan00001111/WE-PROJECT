using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using EmpWebApi.Models;

namespace EmpWebApi.Controllers
{
    public class EmployeeController : ApiController
    {
        DBAccess db = new DBAccess();
        [HttpGet]
        public IHttpActionResult GetEmp()
        {
            List<Employee> emplist = new List<Employee>();
            string q = "select id,fullName,dob,email from Employee";
            db.OpenConnection();
            SqlDataReader sdr = db.getData(q);
            while (sdr.Read())
            {
                Employee e = new Employee();
                e.Id = int.Parse(sdr["Id"].ToString());
                e.fullName = sdr["fullName"].ToString();
                e.email = sdr["email"].ToString();
                e.dob = DateTime.Parse(sdr["dob"].ToString());
                emplist.Add(e);
            }
            sdr.Close();
            db.CloseConnection();
            return Ok(emplist);
        }
        public IHttpActionResult Post([FromBody] Employee e)
        {
            string q = $"insert into Employee values('{e.fullName}','{e.age}','{e.dob}','{e.email}','{e.password}')";
            db.OpenConnection();
            db.InsertUpdateDelete(q);
            db.CloseConnection();
            return Ok("Registered Successfully!");
        }
        [HttpGet]
        public IHttpActionResult GetEmpById(int id)
        {
            string q =$"select id,fullName,dob,email from Employee where id='{id}'";
            db.OpenConnection();
            SqlDataReader sdr = db.getData(q);
            sdr.Read();
            Employee e = new Employee();
            e.Id = int.Parse(sdr["Id"].ToString());
            e.fullName = sdr["fullName"].ToString();
            e.email = sdr["email"].ToString();
            e.dob = DateTime.Parse(sdr["dob"].ToString());
            sdr.Close();
            db.CloseConnection();
            return Ok(e);
        }
        [HttpPost]
        public IHttpActionResult InsertUser([FromBody] User u)
        {
            string q = $"insert into Users values('{u.Name}','{u.Email}')";
            db.OpenConnection();
            db.InsertUpdateDelete(q);
            db.CloseConnection();
            return Ok("Registered Successfully!");
        }
    }
}
