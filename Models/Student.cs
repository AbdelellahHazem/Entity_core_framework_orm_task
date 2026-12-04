using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Entity_core_framework_orm_task.Models
{
    public class Student
    {
        [Key]
        public int StudentId { get; set; }

        [Required]
        [MaxLength(100)]                       
        public string Name { get; set; } 

        [Column(TypeName = "char(10)")]      
        public string? PhoneNumber { get; set; } 

        public DateTime RegisteredOn { get; set; }

        public DateTime? Birthday { get; set; }
    }
}
