using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace StudentMVC.Models
{
    public class Student
    {
        [Required][Key]
        public int StudentId {get;set;}
        [Required][MaxLength(length:100)]
        public string Name {get;set;}
        public int Age {get;set;}
    }
}