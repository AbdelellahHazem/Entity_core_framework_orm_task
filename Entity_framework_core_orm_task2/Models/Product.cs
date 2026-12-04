using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Entity_framework_core_orm_task2.Models
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }

        [Required]
        [MaxLength(50)]                         
        public string Name { get; set; } 

        public double Quantity { get; set; }    

        public decimal Price { get; set; }

        [Required]
        [MaxLength(250)]
        public string Description { get; set; } = "No description";
    }
}
