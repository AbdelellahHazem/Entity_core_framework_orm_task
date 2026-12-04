using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Entity_framework_core_orm_task2.Models
{
    public class Customer
    {
        [Key]
        public int CustomerId { get; set; }

        [Required]
        [MaxLength(100)]                        
        public string Name { get; set; } 

        [Required]
        [MaxLength(80)]
        [Unicode(false)]                        
        public string Email { get; set; } 

        [Required]
        public string CreditCardNumber { get; set; } 
    }
}
