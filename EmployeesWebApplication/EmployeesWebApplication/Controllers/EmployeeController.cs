using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Net.Http;
using EmployeesWebApplication.Models;
using System.Security.Cryptography.X509Certificates;

namespace EmployeesWebApplication.Controllers
{
    public class EmployeeController : Controller
    {
       
        // GET: Employee
        public ActionResult AllEmployee()
        {
            List<Employee> emplist = null;
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:44359/api/");
                //HTTP GET
                //Specify Controller name as Parameter in Get Mehtod
                var responseTask = client.GetAsync("Employee/GetEmp");

                //Wait for response from WEB API 
                responseTask.Wait();
                //Retrieve result from API Response
                var result = responseTask.Result;
                //In case of Success
                if (result.IsSuccessStatusCode)
                {
                    //Read all contents and assign list data to read Task variable
                    //Variable name is upto you
                    var readTask = result.Content.ReadAsAsync<List<Employee>>();
                    //Wait until all data is assigned to readTaskvaribale
                    readTask.Wait();
                    //Assig all data in readTask to JobPosting List
                    emplist = readTask.Result;
                }
                return View(emplist);
            }
            
        }
 
        public ActionResult SaveEmp()
        {
            return View();
        }
        [HttpPost]
        public ActionResult SaveEmp(Employee e)
        {
            using(var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:44359/api/Employee/post");
                var postTask = client.PostAsJsonAsync<Employee>("Post", e);
                postTask.Wait();
                var result=postTask.Result;
                if(result.IsSuccessStatusCode)
                {
                    return RedirectToAction("AllEmployee");
                }
            }
            return View();
        }
        public ActionResult Details(int id)
        {
            using(var client = new HttpClient())
            {
                Employee e=null;
                client.BaseAddress = new Uri("https://localhost:44359/api/");
                var responseTask = client.GetAsync($"Employee/GetEmpById/{id}");
                responseTask.Wait();
                var result = responseTask.Result;
                if (result.IsSuccessStatusCode)
                {
                    var readTask = result.Content.ReadAsAsync<Employee>();
                    readTask.Wait();
                    e = readTask.Result;
                }
                return View(e);
            }
            return RedirectToAction("Allemployee");

        }
        public ActionResult SaveUser()
        {
            return View();
        }
        [HttpPost]
        public ActionResult SaveUser(User u)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:44359/api/Employee/InsertUser");
                var postTask = client.PostAsJsonAsync<User>("InsertUser",u);
                postTask.Wait();
                var result = postTask.Result;

            }
            return View();
        }
    }
    
}