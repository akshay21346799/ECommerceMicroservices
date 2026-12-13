using System;
using System.Collections.Generic;
using System.Text;

namespace Order.Application.DTOs
{
    public class CreateOrderDto
    {

        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
