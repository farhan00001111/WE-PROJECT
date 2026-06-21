using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CookiesTestWebApp.Models;

namespace CookiesTestWebApp.Controllers
{
    public class FruitController : Controller
    {
        // GET: Fruit
        [HttpGet]
        public ActionResult SaveFruitDay()
        {
            return View();
        }

        [HttpPost]
        
        public ActionResult SaveFruitDay(FruitDay fd)
        {
            HttpCookie mycookie = new HttpCookie("fdcookies");
            mycookie["day"] = fd.day;
            mycookie["fruit"] = fd.fruit;
            mycookie.Expires = DateTime.Now.AddMonths(3);
            Response.Cookies.Add(mycookie);
            return RedirectToAction("ShowDF");
            //return View();
        }

        [HttpGet]
        public ActionResult ShowDF()
        {
            //HttpCookie mycookie = Request.Cookies["fdcookie"];
            return View();
        }
    }
}