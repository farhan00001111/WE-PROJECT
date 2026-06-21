using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
namespace EmpWebApi.Models
{
    public class Employee
    {
        public int Id { get; set; }
        [Display(Name ="Full Name")]
        [Required]
        public string fullName { get; set; }
        [Range(20,35,ErrorMessage ="Age should be between 18-35")]
        public int age {  get; set; }
        [DataType(DataType.Date)]
        public DateTime dob { get; set; }
        [EmailAddress]
        public string email {  get; set; }
        [MaxLength(15),MinLength(8)]
        public string password {  get; set; }
    }
}