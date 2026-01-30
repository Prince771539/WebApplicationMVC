using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace WebApplicationMVC.Models
{
    public class Student
    {
        [key]
        public int Student_Id { get; set; }
        [Required(ErrorMessage ="Name is required")]
        public string Student_Name { get; set; }
        public string Student_Branch { get; set; }
        public int Student_Sem { get; set; }
        public string Student_City { get; set; }
    }
}