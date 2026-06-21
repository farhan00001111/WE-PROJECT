using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Runtime.Versioning;
using System.Web;
using System.Web.Mvc;
using NaatsWebApp.Models;
namespace NaatsWebApp.Controllers
{
    public class NaatController : Controller
    {
        DBAccess db=new DBAccess();
        // GET: Naat
        public ActionResult AllNaats(string nid,int ano)
        {
            List<Naats> nlist = new List<Naats>();
            db.OpenConnection();
            string q = $"select nno,title,audiopath from naats where nid='{nid}'and ano='{ano}'";
            SqlDataReader sdr = db.getData(q);
            while(sdr.Read())
            {
                Naats n=new Naats();
                n.nno = int.Parse(sdr["nno"].ToString());
                n.title = sdr["title"].ToString();
                n.audiopath = sdr["audiopath"].ToString();
                nlist.Add(n);
            }
            sdr.Close();
            db.CloseConnection();
            return View(nlist);
        }
        public ActionResult CreateNaat()
        {
            return View();
        }
        [HttpPost]
        public ActionResult CreateNaat(Naats n,string albno)
        {
            n.nid = Session["nid"].ToString();
            n.ano = int.Parse(albno);
            string fname=n.audiofile.FileName;
            string ext=Path.GetExtension(fname);
            n.title=fname.Split('.')[0];
            if (ext == ".mp3")
            {
                string path=Path.Combine(Server.MapPath("~/Audio"),fname);
                n.audiofile.SaveAs(path);
                n.audiopath = $"/Audio/{fname}";
                string q = $"insert into Naats values ('{n.nid}','{n.ano}','{n.nno}','{n.title}','{n.audiopath}')";
                db.OpenConnection();
                db.InsertUpdateDelete(q);
                db.CloseConnection();
                return RedirectToAction("AllNaats",new { n.nid, n.ano });
            }
            return View(n);
        }
    }
}