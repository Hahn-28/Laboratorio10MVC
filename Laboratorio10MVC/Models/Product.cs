using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Laboratorio10MVC.Models
{
    public class Product
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public bool IsDeleted { get; set; } = true;
    }
}
