using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using NaatsWebApp.Models;
using System.IO;
using System.Data.SqlClient;
using System.Web.UI;
using System.Collections;
namespace NaatsWebApp.Controllers
{
    public class AlbumController : Controller
    {
        DBAccess db=new DBAccess();
        // GET: Album
        public ActionResult CreateAlbum()
        {
            return View();
        }
        [HttpPost]
        public ActionResult CreateAlbum(Album a)
        {
            if(ModelState.IsValid)
            {
                string fileName=a.imgfile.FileName;
                string ext=Path.GetExtension(fileName);
                var extallow = new[] { ".jpg", ".png", ".bmp", ".jpeg" };
                if(extallow.Contains(ext) )
                {
                    a.nid = Session["nid"].ToString();
                    string serverfilename = a.nid + "_" + a.ano + ext;
                    string serverPath=Path.Combine(Server.MapPath("~/Images"), serverfilename);
                    a.imgfile.SaveAs(serverPath);
                    a.imgpath = "/Images/" +serverfilename;
                    string q = $"insert into album values('{a.nid}','{a.ano}','{a.title}','{a.year}','{a.imgpath}')";
                    db.OpenConnection();
                    db.InsertUpdateDelete(q);
                    db.CloseConnection();
                }
                return View(a);
            }
            return View(a);
        }
        public ActionResult AllAlbums(String nid)
        {
            List<Album> alist = new List<Album>();
            string q = $"Select imgpath,ano,title,year from Album where nid='{nid}'";
            db.OpenConnection();
            SqlDataReader sdr = db.getData(q);
            while(sdr.Read())
            {
                Album a=new Album();
                a.imgpath = sdr["imgpath"].ToString() ;
                a.ano = int.Parse(sdr["ano"].ToString());
                a.title = sdr["title"].ToString() ;
                a.year = int.Parse(sdr["Year"].ToString());
                alist.Add(a);
            }
            sdr.Close();
            db.CloseConnection();
            return View(alist);
        }
    }
}