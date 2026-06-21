using NaatsWebApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.SqlClient;
using System.Data;
using System.Security.Cryptography;
using System.Security.Policy;

namespace NaatsWebApp.Controllers
{
    public class NKController : Controller
    {
        // GET: NK
        DBAccess db = new DBAccess();
        
        public ActionResult Signup()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Signup(Naatkhuwaan n)
        {
            db.OpenConnection();
            n.nid = n.email.Split('@')[0];
            string query = "insert into Naatkhuwaan values ('"+n.nid+"','"+n.fullname+"','"+n.city+"','"+n.gender+"','"+n.alive+"','"+n.email+"','"+n.pwd+"')";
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
            string q = "select nid,fullname from naatkhuwaan where nid='"+n.nid+"' and pwd='"+n.pwd+"'";
            SqlDataReader sdr = db.getData(q);
            if (sdr.HasRows)
            {
                sdr.Read();


                Session["nid"] = sdr["nid"].ToString();
                Session["fn"] = sdr["fullname"].ToString();

                sdr.Close();
            }
            else
            {
               
                Session.Clear();
               
                Response.Write("<script type='text/javascript'>alert('Invalid User');</script>");
                //Response.End();
            return View(n);
            }
            db.CloseConnection();

            return RedirectToAction("Dashboard");
        }


        public ActionResult Dashboard()
        { 
            if (Session["nid"] != null && Session["fn"]!=null)
            {
                
              return View();


            }
            else
            {
         
                return RedirectToAction("Signin");
            }
           

        }

        public ActionResult AllNK()
        {
           
           
            List<Naatkhuwaan> nklist=new List<Naatkhuwaan>();
            string query = "Select nid,fullname from NaatKhuwaan";
            db.OpenConnection();
            SqlDataReader sdr = db.getData(query);
            while(sdr.Read())
            {
                Naatkhuwaan nk=new Naatkhuwaan();
                nk.nid = sdr["nid"].ToString().Trim();
                nk.fullname = sdr["fullname"].ToString();
        
                nklist.Add(nk);
            }
            sdr.Close();
            db.CloseConnection();
            return View(nklist);
          
        }

        [HttpPost]
        public ActionResult AllNK(FormCollection f)
        {
            List<Naatkhuwaan> nklist = new List<Naatkhuwaan>();
            string query = "Select nid,fullname from NaatKhuwaan where city='" + f["cities"] +"' ";
            db.OpenConnection();
            SqlDataReader sdr = db.getData(query);
            while (sdr.Read())
            {
                Naatkhuwaan n = new Naatkhuwaan();
                n.nid = sdr["nid"].ToString().Trim();
                n.fullname = sdr["fullname"].ToString();
                nklist.Add(n);
            }
            sdr.Close();
            db.CloseConnection();
            return View(nklist);

          
            
        }
        [HttpGet]
        public ActionResult Delete(string nid )
        {
            string query = "Delete from NaatKhuwaan where nid='"+nid+"'";
            db.OpenConnection();
            db.InsertUpdateDelete(query);
            db.CloseConnection();
            return RedirectToAction("AllNK");
        }
       private Naatkhuwaan getNk(string nid)
        {
            string query = "Select *from NaatKhuwaan where nid='" + nid + "'";
            db.OpenConnection();
            SqlDataReader sdr = db.getData(query);
            sdr.Read();
            Naatkhuwaan n = new Naatkhuwaan()
            {
                nid = sdr["nid"].ToString(),
                fullname = sdr["fullname"].ToString(),
                city = sdr["city"].ToString(),
                gender = char.Parse(sdr["gender"].ToString()),
                alive = bool.Parse(sdr["alive"].ToString()),
                email = sdr["email"].ToString(),
            };
            db.CloseConnection();
            return n;
        }
        [HttpGet]
        public ActionResult Detail(string nid)
        {
            Naatkhuwaan n = new Naatkhuwaan();
            n = getNk(nid);
            return View(n);
        }

        [HttpGet]
        public ActionResult Edit(string nid)
        {
            Naatkhuwaan n = new Naatkhuwaan();
            n = getNk(nid);
            return View(n);
        }
        [HttpPost]
        public ActionResult Edit(Naatkhuwaan n )
        {
            db.OpenConnection();
            string query = $"Update NaatKhuwaan set fullname='{n.fullname}',city='{n.city}',gender='{n.gender}',alive='{n.alive}',email='{n.email}' where nid='{n.nid}'";
            db.InsertUpdateDelete(query);
            db.CloseConnection();
            //return View();
            return RedirectToAction("AllNK");
        }


    }
    
}