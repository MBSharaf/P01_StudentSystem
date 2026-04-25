using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SolveTask.Models
{
    public class Course
    {
        public int CourseId { get; set; }
        [Unicode, MaxLength(80)]
        public string Name { get; set; }
        [Unicode]
        public string Description { get; set; }
        public DateTime StartDate { get; set; } = DateTime.Now;
        public DateTime EndDate { get; set; } = DateTime.Now;
        public decimal Price { get; set; }

        public ICollection<StudentCourse> StudentsEnrolled { get; set; }
        public ICollection<Resource> Resources { get; set; } 
        public ICollection<Homework> HomeworkSubmissions { get; set; } 


    }
}
