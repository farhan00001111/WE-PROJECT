using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NaatsWebApp.Models
{
    public class Naatkhuwaan
    {
        public string nid {  get; set; }
        public string fullname {  get; set; }
        public string city {  get; set; }
        public char gender {  get; set; }
        public bool alive {  get; set; }
        public string email {  get; set; }
        public string pwd {  get; set; }
    }
}