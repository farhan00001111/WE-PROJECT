using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CookiesTestWebApp.Models;
using NaatsWebApp.Models;
namespace CookiesTestWebApp.Controllers
{
    public class BookStatusController : Controller
    {
        // GET: BookStatus
        DBAccess db = new DBAccess();
        [HttpGet]
        public ActionResult BookStatus()
        {
           List <BookStatus> bd=new List <BookStatus>();
            string query = "Select *from BookStatus";
            db.OpenConnection();
            SqlDataReader sdr=db.getData(query);
            while (sdr.Read()) {
                bd.Add
                    (
                    new BookStatus 
                    {
                        username = sdr["username"].ToString(),
                        booktitle = sdr["booktitle"].ToString(),
                        status= bool.Parse(sdr["status"].ToString())
                    }
                    );
            
            }
            db.CloseConnection();
            return View(bd);
        }
        [HttpPost]
        public ActionResult BookStatus(List<BookStatus> bd)
        {
            db.OpenConnection();
            foreach (var b in bd)
            { 
                string query = $"Update BookStatus set status='{b.status}' where username='{b.username}' and booktitle='{b.booktitle}'";
                db.InsertUpdateDelete(query);     
            }

            db.CloseConnection();
            return RedirectToAction("BookStatus",bd);
        }
    }
}