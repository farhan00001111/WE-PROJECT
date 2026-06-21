using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using VeiwModelTEstWebApp.Models;

namespace VeiwModelTEstWebApp.VeiwModel
{
    public class StudentFeeViewModel
    {
        public Student students { get; set; }
        public List<Fee> fees { get; set; }

    }
}