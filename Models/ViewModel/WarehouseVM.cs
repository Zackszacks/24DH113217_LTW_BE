using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplication1.Models.ViewModel
{
    public class WarehouseVM
    {
        public List<Product> InStock { get; set; }
        public List<Product> OutOfStock { get; set; }
    }
}