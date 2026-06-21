using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace NaatsWebApp.Models
{
    public class Album
    {
        public string nid { get; set; }
        [Display(Name ="Album No")]
        public int ano { get; set; }
        
        [Required(ErrorMessage ="Title must be there!")]
        [Display(Name ="Album Title")]
        public string title { get; set; }
        [Display(Name ="Release Year")]
        public int Year { get; set; }
        public string imgpath { get; set; }
        
        [Display(Name ="Choose Cover Photo")]
        public HttpPostedFileBase  imgfile { get; set; }
    }
}