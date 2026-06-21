using EmpWebApi.Models;
using PartialTestWebApp.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PartialTestWebApp.Controllers
{
    public class StudentController : Controller
    {
        // GET: Student
        DBAccess db=new DBAccess();
        public ActionResult SignIn()
        {
            return View();
        }

        [HttpPost]
        public ActionResult SignIn(Users u)
        {
            db.OpenConnection();
            string q = "select uid,name from userss where uid='" + u.uid + "' and password='" + u.passward + "'";
            var sdr = db.getData(q);
            
         
            if (sdr.HasRows)
            {
                Session["uid"] = sdr["uid"].ToString();
                Session["name"] = sdr["name"].ToString();
            }
            else
            {
                Response.Write("<script>alert('Invalid User!');</script>");
            }
            sdr.Close();
            db.CloseConnection();

            return View(u);
        }

        public ActionResult SignUp()
        {
            return View();
        }

        [HttpPost]
        public ActionResult SignUp(Users u)
        {
            if (ModelState.IsValid)
            {
                db.OpenConnection();
                u.uid = u.email.Split('@')[0];
                string q = "insert into userss values('" + u.uid + "','" + u.name + "','" + u.age + "','" + u.email + "','" + u.passward + "')";
                db.InsertUpdateDelete(q);
                
                db.CloseConnection();
                Response.Write("<script>alert('" + u.name + " Registered!');</script>");
            }
            return View(u);
        }
        public ActionResult Partial()
        {
            return View();
        }

    }
}