using AutoMapper;
using Order.Application.DTOs;
using Order.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Order.Application.Mappings
{
    public class OrderMappingProfile : Profile
    {
        public OrderMappingProfile()
        {
            CreateMap<OrderModel, OrderDto>();

            CreateMap<CreateOrderDto, OrderModel>();

            CreateMap<UpdateOrderDto, OrderModel>();
        }
    }
}
