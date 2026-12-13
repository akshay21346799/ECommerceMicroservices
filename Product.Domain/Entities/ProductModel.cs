using System;
using System.Collections.Generic;
using System.Text;

namespace Product.Domain.Entities
{
    public class ProductModel
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public int Stock { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}
