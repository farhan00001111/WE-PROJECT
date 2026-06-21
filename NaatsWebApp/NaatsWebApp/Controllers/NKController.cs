using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using NaatsWebApp.Models;
using System.Data.SqlClient;
using System.Data;
using Microsoft.SqlServer.Server;
using System.Web.UI;
using System.Security.Cryptography;

namespace NaatsWebApp.Controllers
{
    public class NKController : Controller
    {
        DBAccess db=new DBAccess();
        // GET: NK
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Signup()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Signup(Naatkhuwaan n)
        {
            db.OpenConnection();
            n.nid = n.email.Split('@')[0];
            string query = "insert into naatkhuwaan values('"+n.nid+ "','"+n.fullname+"','"+n.city+"','"+n.gender+"','"+n.alive+"','"+n.email+"','"+n.pwd+"')";
            db.InsertUpdateDelete(query);
            db.CloseConnection();

            return View(n);
        }
        public ActionResult Signin()
        {
            return View();  
        }
        [HttpPost]
        public ActionResult Signin(Naatkhuwaan n)
        {
            db.OpenConnection();
            string query = "select nid,fullname from naatkhuwaan where nid='" + n.nid + "' and pwd='" + n.pwd + "'";
            SqlDataReader sdr = db.getData(query);
            if (sdr.HasRows)
            {
                sdr.Read();
                Session["nid"] = sdr["nid"].ToString();
                Session["fn"] = sdr["fullname"].ToString();
                sdr.Close();
            }
            else
            {
                Response.Write("<script>alert('Invalid User!');</script>");
            }
            db.CloseConnection();
            return RedirectToAction("Dashboard");
        }
        public ActionResult Dashboard()
        {
            if (Session["nid"] != null)
            {
                return View();
            }
            return RedirectToAction("Signup");
        }
        [HttpGet]
        public ActionResult AllNK()
        {
            List<Naatkhuwaan> nkList = new List<Naatkhuwaan>();
            db.OpenConnection();
            string q = "select nid,fullname from naatkhuwaan";
            SqlDataReader sdr= db.getData(q);
            while (sdr.Read())
            {
                Naatkhuwaan nk= new Naatkhuwaan();
                nk.nid = sdr["nid"].ToString();
                nk.fullname = sdr["fullname"].ToString();
                nkList.Add(nk);
            }
            sdr.Close();
            db.CloseConnection();
            return View(nkList);
        }
        [HttpPost]
        public ActionResult AllNK(string cities)
        {
            List<Naatkhuwaan> nkList = new List<Naatkhuwaan>();
            db.OpenConnection();
            string q = "select nid,fullname from naatkhuwaan where city = '"+cities+"'";
            SqlDataReader sdr = db.getData(q);
            while (sdr.Read())
            {
                Naatkhuwaan nk = new Naatkhuwaan();
                nk.nid = sdr["nid"].ToString();
                nk.fullname = sdr["fullname"].ToString();
                nkList.Add(nk);
            }
            sdr.Close();
            db.CloseConnection();
            return View(nkList);
        } 
        public ActionResult Delete(string nid)
        {
            db.OpenConnection();
            string q = "Delete from NaatKhuwaan where nid='" + nid + "'";
            db.InsertUpdateDelete(q);
            db.CloseConnection();
            return RedirectToAction("ALLNK");
        }
        [HttpGet]
        public ActionResult Detail(string nid)
        {
           
            return View(getNK(nid));
        }
        private Naatkhuwaan getNK(string nid)
        {
            db.OpenConnection();
            string q = "Select * from naatkhuwaan where nid='" + nid + "'";
            SqlDataReader sdr = db.getData(q);
            sdr.Read();
            Naatkhuwaan nk = new Naatkhuwaan() {
                nid = sdr["nid"].ToString(),
                fullname = sdr["fullname"].ToString(),
                city = sdr["city"].ToString(),
                alive = bool.Parse(sdr["alive"].ToString()),
                gender = char.Parse(sdr["gender"].ToString()),
                email = sdr["email"].ToString()
            };
            sdr.Close();
            db.CloseConnection();
            return nk;
        }
        [HttpGet]
        public ActionResult Edit(string nid)
        {
            return View(getNK(nid));
        }
        [HttpPost]
        public ActionResult Edit(Naatkhuwaan n)
        {
            string id = n.email.Split('@')[0];
            String q = $"update naatkhuwaan set nid='{id}', fullname='{n.fullname}',city='{n.city}',gender='{n.gender}',alive='{n.alive}',email='{n.email}' where nid='{n.nid}'";
            db.OpenConnection();
            db.InsertUpdateDelete(q);
            db.CloseConnection();
            return RedirectToAction("ALLNK");
        }
    }
}