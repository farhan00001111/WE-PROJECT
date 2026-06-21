using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using VeiwModelTEstWebApp.Models;
using VeiwModelTEstWebApp.VeiwModel;

namespace VeiwModelTEstWebApp.Controllers
{
    public class StudentController : Controller
    {
        // GET: Student
        static string constr = @"Integrated Security=SSPI;Persist Security Info=False;Initial Catalog=StdFeeDB;Data Source=DaAniii";
        SqlConnection con = new SqlConnection(constr);
        SqlCommand cmd = null;
        SqlDataReader sdr = null;

        public List<Student> StudentData()
        {
            List<Student> slist = new List<Student>();
            string q = "select rollno, fullname from student";
            con.Open();
            cmd = new SqlCommand(q, con);
            SqlDataReader sdr = cmd.ExecuteReader();
            while (sdr.Read())
            {
                Student s = new Student();
                s.rollno = int.Parse(sdr["rollno"].ToString());
                s.fname = sdr["fullname"].ToString();
                slist.Add(s);
            }
            sdr.Close();
            con.Close();
            return slist;
        }

        public ActionResult ShowStudent()
        {
            return View(StudentData());
        }
        [HttpPost]

        public ActionResult ShowStudent(string ntb)
        {
            List<Student> slist = new List<Student>();
            //string q = "Select rollno,fullname from student where fullname='" + ntb + "'";
            string q= "Select rollno,fullname from student where fullname like '%[n]'";
            con.Open();
            cmd = new SqlCommand(q, con);
            sdr = cmd.ExecuteReader();
            while (sdr.Read())
            {
                Student s = new Student();
                s.rollno = int.Parse(sdr["rollno"].ToString());
                s.fname = sdr["fullname"].ToString();
                slist.Add(s);
            }
            sdr.Close();
            con.Close();
            return View(slist);
        }

        public ViewResult Details(int id)
        {
            //Student Details
            Student s = new Student();
            string q = "select rollno,fullname,class,year,gender,job from student where rollno='" + id + "'";
            con.Open();
            cmd = new SqlCommand(q, con);
            sdr = cmd.ExecuteReader();
            if (sdr.Read())
            {
                s.rollno = int.Parse(sdr["rollno"].ToString());
                s.fname = sdr["fullname"].ToString();
                s.clas = int.Parse(sdr["class"].ToString());
                s.year = int.Parse(sdr["year"].ToString());
                s.gender = char.Parse(sdr["gender"].ToString());
                s.job = bool.Parse(sdr["job"].ToString());
            }
            sdr.Close();
            // Student Fee Details
            List<Fee> flist = new List<Fee>();
            q = "select rollno,class,amt from fee where rollno='" + id + "'";
            cmd = new SqlCommand(q, con);
            sdr = cmd.ExecuteReader();
            while (sdr.Read())
            {
                Fee f = new Fee();
                f.rollno = int.Parse(sdr["rollno"].ToString());
                f.clas = int.Parse(sdr["class"].ToString());
                f.amt = int.Parse(sdr["amt"].ToString());
                flist.Add(f);
            }
            sdr.Close();
            con.Close();
            //Creating the View model
            StudentFeeViewModel studentfeeViewModel = new StudentFeeViewModel()
            {
                fees = flist,
                students = s
            };
            //Pass the studentfeeVM to the view
            return View(studentfeeViewModel);
        }

    }
}