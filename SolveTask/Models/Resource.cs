using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SolveTask.Models
{
    public enum ResourceType
    {
        Video,
        Presentation,
        Document,
        Other
    }
    public class Resource
    {
        public int ResourceId { get; set; }
        [Unicode, MaxLength(50)]
        public string Name { get; set; }
        public string Url { get; set; }
        public ResourceType ResourceType { get; set; }
        public int CourseId { get; set; }
        public Course Course { get; set; }
        public ICollection<StudentCourse> CourseEnrollments { get; set; } 
        public ICollection<Homework> HomeworkSubmissions { get; set; } 

    }
}
