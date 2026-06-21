using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using NaatsWebApp.Models;

namespace NaatsWebApp.Controllers
{
    public class AlbumController : Controller
    {

        // GET: Album
        DBAccess db=new DBAccess();
        public ActionResult CreateAlbum()
        {
            if (Session["nid"]!=null && Session["fn"]!=null)
            {

            return View();
            }
            else
            {
                return RedirectToAction("Signin","nk");
            }
        }
        [HttpPost]
        public ActionResult CreateAlbum(Album a)
        {
            if (ModelState.IsValid)
            {
                string fname = a.imgfile.FileName;
                string ext = Path.GetExtension(fname);
                var allowExt = new[] { ".jpg", ".png", ".jpeg", ".bmp" };
                if (allowExt.Contains(ext))
                {
                    a.nid = Session["nid"].ToString();
                    string filename = a.nid + "_" + a.ano + ext;
                    string serverpath = Path.Combine(Server.MapPath("~/images"), filename);
                    a.imgfile.SaveAs(serverpath);
                    a.imgpath = "/images/" + filename;
                    string q = "insert into album values('" + a.nid + "','" + a.ano + "','" + a.title + "','" + a.Year + "','" + a.imgpath + "')";
                    db.OpenConnection();
                    db.InsertUpdateDelete(q);
                    db.CloseConnection();
                }
                return View(a);
            }
            return View(a);
        }
        public ActionResult AllAlbums(string nid)

        {
            if (Session["nid"] != null && Session["fn"] != null)
            {

            //string q = $"Select imgpath,ano,title,year from Album where nid='{nid}'";
            string q = $"Select imgpath,ano,title,year from Album where nid='{nid}'";
            db.OpenConnection();
           SqlDataReader sdr= db.getData(q);
            List<Album> alist = new List<Album>();
            while (sdr.Read())
            {
                alist.Add(new Album() { 
                    ano = int.Parse(sdr["ano"].ToString()) ,
                    imgpath = sdr["imgpath"].ToString(),
                    title = sdr["Title"].ToString(),
                    Year = int.Parse(sdr["Year"].ToString())
                }
                );
            }
            sdr.Close();
            db.CloseConnection();
            return View(alist);
            }
            else
            {
                return RedirectToAction("Signin","nk");
            }
        }

    }
}