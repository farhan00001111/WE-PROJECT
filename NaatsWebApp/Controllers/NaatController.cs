using NaatsWebApp.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NaatsWebApp.Controllers
{
    public class NaatController : Controller
    {
        DBAccess db=new DBAccess();
        // GET: Naat
        public ActionResult AllNaats(string nid,int ano,string title)
        {
            if (Session["fn"] != null && Session["nid"]!=null)
            {

            db.OpenConnection();
            string query = $"Select nno,title,audiopath from Naats where nid='{nid}' and ano={ano} ";
            SqlDataReader sdr = db.getData(query);
            List<Naats> nlist = new List<Naats>();
            while (sdr.Read()) {
                Naats n=new Naats() {
                    nno =int.Parse( sdr["nno"].ToString()),
                    title = sdr["title"].ToString(),
                    audiopath = sdr["audiopath"].ToString()
                };
                nlist.Add(n);
            }
            sdr.Close();
            db.CloseConnection();
            return View(nlist);
            }
            else
            {
                return RedirectToAction("Signin","nk");
            }
        }

        public ActionResult CreateNaat( int ano, string title )
        {
            if (Session["nid"] != null && Session["fn"]!=null)
            {


             return View();
            }
            else
            {
                return RedirectToAction("Signin","nk");
            }
        }

        [HttpPost]
        public ActionResult CreateNaat(Naats n,string albno,string title)
        {
            string audioname = n.audiofile.FileName;
            string ext=Path.GetExtension( audioname );
            if (ext==".mp3")
            {
                n.nid = Session["nid"].ToString();
                n.ano = int.Parse(albno);
                n.title = audioname.Split('.')[0];
                string serverpath = Path.Combine(Server.MapPath("~/Audios"),audioname);
                n.audiofile.SaveAs(serverpath);
                n.audiopath = "/Audios/" + audioname;
                string query = $"insert into Naats values ('{n.nid}',{n.ano},{n.nno},'{n.title}','{n.audiopath}')";
                db.OpenConnection();
                db.InsertUpdateDelete(query);
                db.CloseConnection();
                return RedirectToAction("AllNaats",new { n.nid,n.ano,title});
            }
           return View(n);
           
        }
    }
}